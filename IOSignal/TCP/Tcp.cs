using HslCommunication.Profinet.LSIS;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace IOSignal
{
    public class Tcp : ISignal
    {
        // 开关锁串行处理Open/Close；连接锁保护监听线程、接收线程共用的Socket引用。
        readonly object connectionLock = new object();
        readonly object operationLock = new object();
        // socket只负责收发：客户端模式主动连接，服务器模式由Accept取得。
        Socket socket;
        // listenSocket只负责服务器监听，不参与业务数据收发。
        Socket listenSocket;
        Thread threadClient;
        Thread threadServer;
        public TcpParam param = new TcpParam();
        Dictionary<DI, string> _DI = new Dictionary<DI, string>();
        Dictionary<DO, string> _DO = new Dictionary<DO, string>();
        Dictionary<DO, sbyte> _IsRecv = new Dictionary<DO, sbyte>();
        /// <summary>
        /// 是否已建立实际收发连接；服务器仅启动监听时返回false。
        /// </summary>
        public bool IsOpen
        {
            get
            {
                lock (connectionLock)
                {
                    bool isServer = string.Equals(param.type, "Server", StringComparison.OrdinalIgnoreCase);

                    return socket != null && socket.Connected;

                }
            }
        }
        /// <summary>
        /// 服务器是否正在监听；即使还没有客户端接入，也可以通过Close停止监听。
        /// </summary>
        public bool IsListening
        {
            get
            {
                lock (connectionLock)
                {
                    return listenSocket != null;
                }
            }
        }
        public event Action<string> OnRecvMsg;
        public event Action<string> OnClose;
        public event Action<string> OnSendMsg;
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;

        /// <summary>
        /// 关闭当前收发连接和服务器监听，允许随后切换模式或重新打开。
        /// </summary>
        public void Close()
        {
            lock (operationLock)
            {
                CloseSockets();
                OnClose?.Invoke("主动断开连接");
            }
        }

        /// <summary>
        /// 先清除连接引用，再关闭Socket以唤醒阻塞中的Accept/Receive，最后等待线程退出。
        /// </summary>
        void CloseSockets()
        {
            Socket connection;
            Socket listener;
            Thread receiver;
            Thread acceptor;
            lock (connectionLock)
            {
                connection = socket;
                listener = listenSocket;
                receiver = threadClient;
                acceptor = threadServer;
                socket = null;
                listenSocket = null;
                threadClient = null;
                threadServer = null;
            }
            CloseSocket(listener);
            CloseSocket(connection);
            // 在线程退出前不建立新连接，避免旧连接尚未处理完的数据影响下一次通讯。
            WaitForExit(acceptor);
            WaitForExit(receiver);
        }

        static void WaitForExit(Thread thread)
        {
            if (thread != null && thread != Thread.CurrentThread && thread.IsAlive)
            {
                thread.Join();
            }
        }

        /// <summary>
        /// 同时兼容未连接的监听Socket、正常连接及已经被远端关闭的连接。
        /// </summary>
        static void CloseSocket(Socket connection)
        {
            if (connection == null) return;
            try
            {
                connection.Shutdown(SocketShutdown.Both);
            }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
            connection.Close();
        }

        // 接收线程固定使用建立时的Socket，不能在模式切换后误操作新的连接。
        bool IsCurrentConnection(Socket connection)
        {
            lock (connectionLock)
            {
                return socket == connection;
            }
        }

        /// <summary>
        /// 远端断开时仅释放对应的收发连接，服务器继续监听，等待客户端再次接入。
        /// </summary>
        bool _close(Socket connection)
        {
            lock (connectionLock)
            {
                if (socket != connection) return false;
                socket = null;
            }
            CloseSocket(connection);
            return true;
        }

        public virtual bool Load()
        {
            bool result = true;
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
            try
            {
                string paramPath = basePath + "TcpParam.xml";
                if (File.Exists(paramPath))
                {
                    XmlSerializer xml = new XmlSerializer(param.GetType());
                    using (FileStream stream = new FileStream(paramPath, FileMode.OpenOrCreate))
                    {
                        param = (TcpParam)xml.Deserialize(stream);
                    }
                    if (param == null)
                    {
                        param = new TcpParam();
                        result = false;
                    }
                }
                else
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                result = false;
                System.Windows.Forms.MessageBox.Show(ex.ToString());
            }
            return result;
        }
        public virtual bool Save()
        {
            bool result = true;
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                }

                string OpcParamPath = basePath + "TcpParam.xml";
                XmlSerializer xml = new XmlSerializer(param.GetType());
                using (FileStream stream = new FileStream(OpcParamPath, FileMode.Create))
                {
                    xml.Serialize(stream, param);
                }

            }
            catch (Exception ex) { result = false; System.Windows.Forms.MessageBox.Show(ex.ToString()); }
            return result;
        }

        /// <summary>
        /// Client主动连接远端；Server绑定本机IP和端口，在后台等待客户端接入。
        /// 服务器返回true表示监听启动成功，实际连接状态仍由IsOpen判断。
        /// </summary>
        public bool Open()
        {
            lock (operationLock)
            {
                Socket newSocket = null;
                try
                {
                    IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse(param.ip), param.com);
                    if (param.com < 1)
                    {
                        throw new ArgumentOutOfRangeException("com", "端口号必须在1到65535之间");
                    }
                    bool isServer = string.Equals(param.type, "Server", StringComparison.OrdinalIgnoreCase);
                    lock (connectionLock)
                    {
                        // 主程序在未连接时会反复调用Open，不能因此重启正在等待客户端的监听。
                        if (isServer && listenSocket != null && listenSocket.LocalEndPoint.Equals(endPoint))
                        {
                            return true;
                        }
                    }
                    CloseSockets();
                    if (_DI.Count == 0)
                    {
                        IniDI();
                    }
                    newSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    if (isServer)
                    {
                        newSocket.Bind(endPoint);
                        newSocket.Listen(10);
                        lock (connectionLock)
                        {
                            listenSocket = newSocket;
                        }
                        threadServer = new Thread(() => AcceptClients(newSocket));
                        threadServer.IsBackground = true;
                        threadServer.Start();
                    }
                    else
                    {
                        newSocket.Connect(endPoint);
                        lock (connectionLock)
                        {
                            socket = newSocket;
                        }
                        StartReceive(newSocket);
                    }
                    _errMsg = string.Empty;
                    return true;
                }
                catch (Exception ex)
                {
                    CloseSockets();
                    CloseSocket(newSocket);
                    _errMsg = ex.Message;
                    return false;
                }
            }
        }

        /// <summary>
        /// 持续接受客户端连接；接入后直接交给原有RecvMsg处理，不改变通讯协议。
        /// 当前控制端断开后监听仍保留，后续客户端可以重新连接。
        /// </summary>
        void AcceptClients(Socket listener)
        {
            try
            {
                while (true)
                {
                    Socket connection = listener.Accept();
                    lock (connectionLock)
                    {
                        if (listenSocket != listener)
                        {
                            CloseSocket(connection);
                            return;
                        }
                        // 当前IO协议对应一套控制端，已有连接时不替换正在收发的Socket。
                        if (socket != null)
                        {
                            CloseSocket(connection);
                            continue;
                        }
                        socket = connection;
                        StartReceive(connection);
                    }
                }
            }
            catch (Exception ex)
            {
                Socket connection;
                lock (connectionLock)
                {
                    // 主动停止或切换模式引起的Accept异常属于正常退出，不再关闭新连接。
                    if (listenSocket != listener) return;
                    listenSocket = null;
                    connection = socket;
                    socket = null;
                }
                CloseSocket(listener);
                CloseSocket(connection);
                _errMsg = ex.Message;
                OnClose?.BeginInvoke("监听异常：" + ex.Message, null, null);
            }
        }

        /// <summary>
        /// 两种模式共用同一个接收入口，线程持有自己的Socket，不读取可被替换的全局引用。
        /// </summary>
        void StartReceive(Socket connection)
        {
            lock (connectionLock)
            {
                if (socket != connection) return;
                threadClient = new Thread(() => RecvMsg(connection));
                threadClient.IsBackground = true;
                threadClient.Start();
            }
        }
        public event Action<string> reserveInfoSignal;
        public event Action<string> sendInfoSignal;

        public void resetSignal()
        {
            _DI[DI.Start] = "0";
        }

        void RecvMsg(Socket connection)
        {
            try
            {
                while (IsCurrentConnection(connection)) //客户端和服务器共用原有收发、解析逻辑
                {
                    //定义一个1M的内存缓冲区 用于临时性存储接收到的信息
                    byte[] arrRecMsg = new byte[1024 * 1024];
                    //将当前连接接收到的数据存入内存缓冲区, 并获取其长度
                    int length = connection.Receive(arrRecMsg);
                    // 主动关闭后不再解析该连接的数据，也不重复报告断开事件。
                    if (!IsCurrentConnection(connection))
                    {
                        return;
                    }
                    if (length > 0)
                    {
                        //将套接字获取到的字节数组转换为人可以看懂的字符串
                        string strRecMsg = Encoding.Default.GetString(arrRecMsg, 0, length);


                        if (reserveInfoSignal != null)
                        {
                            reserveInfoSignal(strRecMsg);
                        }
                        OnRecvMsg?.BeginInvoke(strRecMsg, null, null);
                        //信息解析

                        if (strRecMsg.StartsWith("{"))
                        {
                            //打刻机信息解析
                            var info = JObject.Parse(strRecMsg);
                            // VIN码
                            if (info.ContainsKey("vin"))
                            {
                                if (_DI.ContainsKey(DI.inVIN))
                                {
                                    _DI[DI.inVIN] = "~" +info["vin"].ToString() + "~";
                                }
                            }
                            // 车型
                            if (info.ContainsKey("Type"))
                            {
                                if (_DI.ContainsKey(DI.CarNumber))
                                {
                                    _DI[DI.CarNumber] = info["Type"].ToString();
                                }
                            }

                            //回复输入
                            if (info.Count > 0)
                            {
                                Dictionary<string, object> data = new Dictionary<string, object>();
                                data["code"] = 0;
                                data["msg"] = "OK";

                                data["vin"] = info["vin"].ToString();
                                data["Type"] = (int)(info["Type"]);

                                string json = JsonConvert.SerializeObject(data);
                                SendMsg(json);
                            }
                        }
                        else
                        {
                            //机器人信息解析
                            var info = strRecMsg.Split(',');
                            if (info.Length > 0)
                            {
                                if (info[0] == "1")
                                {
                                    if (_DI.ContainsKey(DI.Start))
                                    {
                                        _DI[DI.Start] = info[2];
                                    }
                                }
                            }
                        }


                    }
                    else
                    {
                        if (_close(connection))
                        {
                            OnClose?.BeginInvoke("接收数据长度为0，连接已断开", null, null);
                        }
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!_close(connection))
                {
                    return;
                }
                OnClose?.BeginInvoke("接收数据异常：" + ex.Message, null, null);
            }
        }
        public bool SendMsg(string strMsg)
        {
            try
            {
                Socket connection;
                lock (connectionLock)
                {
                    connection = socket;
                }
                if (connection == null)
                {
                    _errMsg = "未连接";
                    return false;
                }
                //将输入的内容字符串转换为机器可以识别的字节数组
                byte[] arrClientSendMsg = Encoding.Default.GetBytes(strMsg);
                //客户端连接和服务器接受的连接使用相同的发送逻辑
                connection.Send(arrClientSendMsg);
                OnSendMsg?.BeginInvoke(strMsg, null, null);
                if (sendInfoSignal != null)
                {
                    sendInfoSignal(strMsg);
                }
            }
            catch (Exception ex)
            {
                _errMsg = ex.Message;
                return false;
            }
            return true;
        }

        public bool InitDO()
        {
            _DO.Clear();
            foreach (DO item in Enum.GetValues(typeof(DO)))
            {
                _DO.Add(item, "0");
            }
            return AllWriteAgain();
        }
        public bool 对表()
        {
            if (SendMsg("GetAll"))
            {
                if (AllWriteAgain())
                {
                    return true;
                }
            }
            return false;
        }

        public bool Read(DI eDI, out string value)
        {
            if (IsOpen)
            {
                if (_DI.ContainsKey(eDI))
                {
                    value = _DI[eDI];
                    return true;
                }
                else
                {
                    _errMsg = eDI.ToString() + "信号不存在";
                }
            }
            else
            {
                _errMsg = "未连接";
            }
            value = null;
            return false;
        }
        public bool Read(DO eDO, out string value)
        {
            if (IsOpen)
            {
                if (_DO.ContainsKey(eDO))
                {
                    value = _DO[eDO];
                    return true;
                }
                else
                {
                    _errMsg = eDO.ToString() + "信号不存在";
                }
            }
            else
            {
                _errMsg = "未连接";
            }
            value = null;
            return false;
        }
        public bool Read(DI eDI, out bool value)
        {
            if (IsOpen)
            {
                if (_DI.ContainsKey(eDI))
                {
                    if (int.TryParse(_DI[eDI], out int r))
                    {
                        value = r != 0;
                        if (value && eDI == DI.Start)
                        {
                            _DI[eDI] = "0";//主动关闭Start
                        }
                        return true;
                    }
                    else
                    {
                        _errMsg = $"{_DI[eDI]}转换为bool失败";
                    }
                }
                else
                {
                    _errMsg = eDI.ToString() + "信号不存在";
                }
            }
            else
            {
                _errMsg = "未连接";
            }
            value = false;
            return false;
        }
        public bool Read(DO eDO, out bool value)
        {
            if (IsOpen)
            {
                if (_DO.ContainsKey(eDO))
                {
                    if (int.TryParse(_DO[eDO], out int r))
                    {
                        value = r != 0;
                        return true;
                    }
                    else
                    {
                        _errMsg = $"{_DO[eDO]}转换为bool失败";
                    }
                }
                else
                {
                    _errMsg = eDO.ToString() + "信号不存在";
                }
            }
            else
            {
                _errMsg = "未连接";
            }
            value = false;
            return false;
        }
        public bool Read(DI eDI, out ushort value)
        {
            if (IsOpen)
            {
                if (_DI.ContainsKey(eDI))
                {
                    if (ushort.TryParse(_DI[eDI], out ushort r))
                    {
                        value = r;
                        return true;
                    }
                    else
                    {
                        _errMsg = $"{_DI[eDI]}转换为ushort失败";
                    }
                }
                else
                {
                    _errMsg = eDI.ToString() + "信号不存在";
                }
            }
            else
            {
                _errMsg = "未连接";
            }
            value = 0;
            return false;
        }
        public bool Read(DO eDO, out ushort value)
        {
            if (IsOpen)
            {
                if (_DO.ContainsKey(eDO))
                {
                    if (ushort.TryParse(_DO[eDO], out ushort r))
                    {
                        value = r;
                        return true;
                    }
                    else
                    {
                        _errMsg = $"{_DO[eDO]}转换为ushort失败";
                    }
                }
                else
                {
                    _errMsg = eDO.ToString() + "信号不存在";
                }
            }
            else
            {
                _errMsg = "未连接";
            }
            value = 0;
            return false;
        }
        public void ShowForm()
        {
            new TcpForm(this).ShowDialog();
        }
        public bool Write(DO eDO, object value)
        {
            return Write(eDO, value, 2000);
        }
        public bool Write(DO eDO, object value, int timeout = -1)
        {
            string s;
            if (value is bool)
            {
                bool b = (bool)value;
                s = b ? "1" : "0";
            }
            else
            {
                s = value.ToString();
            }


            // 只需要返回结果
            if (eDO != DO.Result)
            {
                return true;
            }

            string strMsg = s + ",0,0,0,0,0,0,0,0,";

            if (SendMsg(strMsg))
            {
                //System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
                //while (_IsRecv[eDO] == 0)
                //{
                //    if (timeout != -1 && stopwatch.ElapsedMilliseconds > timeout)
                //    {
                //        _errMsg = $"反馈信号{eDO}接受超时";
                //        return false;
                //    }
                //    Thread.Sleep(5);
                //}
                //if (_IsRecv[eDO] == 1)
                //{
                //    return true;
                //}
                //else
                //{
                //    _errMsg = $"反馈信号{eDO}与发送不一致";
                //    return false;
                //}
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool AllWriteAgain(int timeout = -1)
        {
            string re = string.Empty;
            foreach (var item in _DO.Keys)
            {
                re += item.ToString() + ":" + _DO[item] + ";";
                _IsRecv[item] = 0;
            }
            if (SendMsg(re))
            {
                foreach (var item in _IsRecv.Keys)
                {
                    System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
                    while (_IsRecv[item] == 0)
                    {
                        if (timeout != -1 && stopwatch.ElapsedMilliseconds > timeout)
                        {
                            _errMsg = $"反馈信号{item}接受超时";
                            return false;
                        }
                        Thread.Sleep(5);
                    }
                    if (_IsRecv[item] == -1)
                    {
                        _errMsg = $"反馈信号{item}与发送不一致";
                        return false;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        public void IniDI()
        {
            foreach (DI eDI in Enum.GetValues(typeof(DI)))
            {
                if (_DI.ContainsKey(eDI))
                {
                    _DI[eDI] = "0";
                }
                else
                {
                    _DI.Add(eDI, "0");
                }
            }
        }
    }

    public class Tcp2 : Tcp
    {
        public override bool Load()
        {
            bool result = true;
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
            try
            {
                string paramPath = basePath + "TcpParam2.xml";
                if (File.Exists(paramPath))
                {
                    XmlSerializer xml = new XmlSerializer(param.GetType());
                    using (FileStream stream = new FileStream(paramPath, FileMode.OpenOrCreate))
                    {
                        param = (TcpParam)xml.Deserialize(stream);
                    }
                    if (param == null)
                    {
                        param = new TcpParam();
                        result = false;
                    }
                }
                else
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                result = false;
                System.Windows.Forms.MessageBox.Show(ex.ToString());
            }
            return result;
        }
        public override bool Save()
        {
            bool result = true;
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                }

                string OpcParamPath = basePath + "TcpParam2.xml";
                XmlSerializer xml = new XmlSerializer(param.GetType());
                using (FileStream stream = new FileStream(OpcParamPath, FileMode.Create))
                {
                    xml.Serialize(stream, param);
                }

            }
            catch (Exception ex) { result = false; System.Windows.Forms.MessageBox.Show(ex.ToString()); }
            return result;
        }

    }


    /// <summary>
    /// 两种模式共用的连接参数，保留原XML字段以兼容已有配置。
    /// </summary>
    [Serializable]
    public class TcpParam
    {
        // Client：主动连接远端；Server：在本机建立监听。
        public string type = "Client";
        // 客户端填写远端IP；服务器填写本机IP，0.0.0.0表示监听所有本机IPv4网卡。
        public string ip = "127.0.0.1";
        // TCP端口号，有效范围为1～65535。
        public int com = 9050;
    }
}
