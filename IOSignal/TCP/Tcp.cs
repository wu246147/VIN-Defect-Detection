using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace IOSignal
{
    public class Tcp : ISignal
    {
        Thread threadClient = null;
        Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        public TcpParam param = new TcpParam();
        Dictionary<DI, string> _DI = new Dictionary<DI, string>();
        Dictionary<DO, string> _DO = new Dictionary<DO, string>();
        Dictionary<DO, sbyte> _IsRecv = new Dictionary<DO, sbyte>();
        public bool IsOpen => socket.Connected;
        public event Action<string> OnRecvMsg;
        public event Action<string> OnClose;
        public event Action<string> OnSendMsg;
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;

        bool bRecv = false;
        public void Close()
        {
            bRecv = false;
            socket.Close();
            OnClose?.Invoke("主动断开连接");
            while (threadClient != null && threadClient.IsAlive) { Thread.Sleep(5); }
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }
        void _close()
        {
            socket.Close();
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }

        public bool Load()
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
        public bool Save()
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

        public bool Open()
        {
            if (IsOpen)
            {
                Close();
            }
            try
            {
                if (_DI.Count == 0)
                {
                    IniDI();
                }
                socket.Connect(System.Net.IPAddress.Parse(param.ip), param.com);
            }
            catch (Exception ex)
            {
                _errMsg = ex.Message;
                return false;
            }
            bRecv = true;
            threadClient = new Thread(RecvMsg);
            //将窗体线程设置为与后台同步
            threadClient.IsBackground = true;
            //启动线程
            threadClient.Start();

            return true;
        }

        void RecvMsg()
        {
            try
            {
                while (IsOpen) //持续监听服务端发来的消息
                {
                    //定义一个1M的内存缓冲区 用于临时性存储接收到的信息
                    byte[] arrRecMsg = new byte[1024 * 1024];
                    //将客户端套接字接收到的数据存入内存缓冲区, 并获取其长度
                    int length = socket.Receive(arrRecMsg);
                    if (!bRecv)
                    {
                        return;
                    }
                    if (length > 0)
                    {
                        //将套接字获取到的字节数组转换为人可以看懂的字符串
                        string strRecMsg = Encoding.Default.GetString(arrRecMsg, 0, length);
                        OnRecvMsg?.BeginInvoke(strRecMsg, null, null);
                        //信息解析
                        List<DI> listDI = new List<DI>();
                        string[] strings = strRecMsg.Split(';');
                        for (int i = 0; i < strings.Length; i++)
                        {
                            string[] keyValue = strings[i].Split(':');
                            if (keyValue.Length == 2)
                            {
                                if (Enum.TryParse<DI>(keyValue[0].Trim(), out DI eDI))
                                {
                                    if (_DI.ContainsKey(eDI))
                                    {
                                        _DI[eDI] = keyValue[1].Trim();
                                    }
                                    else
                                    {
                                        _DI.Add(eDI, keyValue[1].Trim());
                                    }
                                    listDI.Add(eDI);
                                }
                                else if (Enum.TryParse<DO>(keyValue[0].Trim(), out DO eDO))
                                {
                                    //输出信号在收到回复后改变
                                    if (_IsRecv.ContainsKey(eDO))
                                    {
                                        if (_DO[eDO] == keyValue[1].Trim())
                                        {
                                            _IsRecv[eDO] = 1;
                                        }
                                        else
                                        {
                                            _IsRecv[eDO] = -1;
                                        }
                                    }
                                }
                            }
                        }
                        //回复输入
                        if (listDI.Count > 0)
                        {
                            string re = string.Empty;
                            foreach (var item in listDI)
                            {
                                re += item.ToString() + ":" + _DI[item] + ";";
                            }
                            SendMsg(re);
                        }
                    }
                    else
                    {
                        _close();
                        OnClose?.BeginInvoke("接收数据长度为0，连接已断开", null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                _close();
                if (!bRecv)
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
                //将输入的内容字符串转换为机器可以识别的字节数组
                byte[] arrClientSendMsg = Encoding.Default.GetBytes(strMsg);
                //调用客户端套接字发送字节数组
                socket.Send(arrClientSendMsg);
                OnSendMsg?.BeginInvoke(strMsg, null, null);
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
            //立即改变
            if (_DO.ContainsKey(eDO))
            {
                _DO[eDO] = s;
                _IsRecv[eDO] = 0;
            }
            else
            {
                _DO.Add(eDO, s);
                _IsRecv.Add(eDO, 0);
            }
            string strMsg = eDO.ToString() + ":" + s + ";";

            if (SendMsg(strMsg))
            {
                System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
                while (_IsRecv[eDO] == 0)
                {
                    if (timeout != -1 && stopwatch.ElapsedMilliseconds > timeout)
                    {
                        _errMsg = $"反馈信号{eDO}接受超时";
                        return false;
                    }
                    Thread.Sleep(5);
                }
                if (_IsRecv[eDO] == 1)
                {
                    return true;
                }
                else
                {
                    _errMsg = $"反馈信号{eDO}与发送不一致";
                    return false;
                }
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

    [Serializable]
    public class TcpParam
    {
        public string type = "Client";
        public string ip = "127.0.0.1";
        public int com = 9050;
    }
}
