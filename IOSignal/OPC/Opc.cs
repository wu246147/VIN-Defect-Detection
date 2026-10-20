using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using OpcRcw.Da;
using System.Xml.Serialization;

namespace IOSignal
{
    public class Opc : ISignal
    {
        public string ErrMsg => _errMsg;
        string _errMsg;

        COPCServer _OPCSvr = new COPCServer();
        string[] _ItemName;
        int[] _CH;
        int[] _SH;
        object[] _oVal;
        OpcRcw.Da.FILETIME[] _dTime;
        short[] _wQuality;

        /// <summary>
        /// 常规参数
        /// </summary>
        public OpcParam opcParam = new OpcParam();

        /// <summary>
        /// OPC项表
        /// </summary>
        public Dictionary<string, OpcItem> OpcItems = new Dictionary<string, OpcItem>();

        /// <summary>
        /// IO项表
        /// </summary>
        public Dictionary<string, IoItem> IoItems = new Dictionary<string, IoItem>();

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

                string OpcParamPath = basePath + "OpcParam.xml";
                XmlSerializer xml = new XmlSerializer(opcParam.GetType());
                using (FileStream stream = new FileStream(OpcParamPath, FileMode.Create))
                {
                    xml.Serialize(stream, opcParam);
                }
                File.Copy(OpcParamPath, basePath + "OpcParam_bak.xml", true);

                List<OpcItem> listOpcItems = OpcItems.Values.ToList();
                string OpcItemPath = basePath + "OpcItem.xml";
                XmlSerializer xmlOpcItem = new XmlSerializer(listOpcItems.GetType());
                using (FileStream stream = new FileStream(OpcItemPath, FileMode.Create))
                {
                    xmlOpcItem.Serialize(stream, listOpcItems);
                }
                File.Copy(OpcItemPath, basePath + "OpcItem_bak.xml", true);

                List<IoItem> listIoItems = IoItems.Values.ToList();
                string IoItemPath = basePath + "IoItem.xml";
                XmlSerializer xmlIoItem = new XmlSerializer(listIoItems.GetType());
                using (FileStream stream = new FileStream(IoItemPath, FileMode.Create))
                {
                    xmlIoItem.Serialize(stream, listIoItems);
                }
                File.Copy(IoItemPath, basePath + "IoItem_bak.xml", true);
            }
            catch (Exception ex) { result = false; _errMsg = ex.ToString(); }
            return result;
        }

        public bool Load()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";

            bool result = true;
            try
            {
                string opcParamPath = basePath + "OpcParam.xml";
                if (File.Exists(opcParamPath))
                {
                    XmlSerializer xml = new XmlSerializer(opcParam.GetType());
                    using (FileStream stream = new FileStream(opcParamPath, FileMode.OpenOrCreate))
                    {
                        opcParam = (OpcParam)xml.Deserialize(stream);
                    }
                    if (opcParam == null)
                    {
                        opcParam = new OpcParam();
                        result = false;
                        _errMsg = opcParamPath + "文件格式异常";
                    }
                }
                else
                {
                    _errMsg = opcParamPath + "文件不存在";
                    result = false;
                }
            }
            catch (Exception ex)
            {
                result = false;
                _errMsg = ex.ToString();
            }
            if (!result)
            {
                result = true;
                try
                {
                    string opcParamPath = basePath + "OpcParam_bak.xml";
                    if (File.Exists(opcParamPath))
                    {
                        XmlSerializer xml = new XmlSerializer(opcParam.GetType());
                        using (FileStream stream = new FileStream(opcParamPath, FileMode.OpenOrCreate))
                        {
                            opcParam = (OpcParam)xml.Deserialize(stream);
                        }
                        if (opcParam == null)
                        {
                            opcParam = new OpcParam();
                            result = false;
                        }
                        else
                        {
                            File.Copy(opcParamPath, basePath + "OpcParam.xml", true);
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
                    _errMsg = ex.ToString();
                }
            }

            bool result2 = true;
            try
            {
                string OpcItemPath = basePath + "OpcItem.xml";
                if (File.Exists(OpcItemPath))
                {
                    List<OpcItem> listOpcItems = new List<OpcItem>();
                    XmlSerializer xmlOpcItem = new XmlSerializer(listOpcItems.GetType());
                    using (FileStream stream = new FileStream(OpcItemPath, FileMode.OpenOrCreate))
                    {
                        listOpcItems = (List<OpcItem>)xmlOpcItem.Deserialize(stream);
                        //stream.Close();
                    }
                    if (listOpcItems == null)
                    {
                        listOpcItems = new List<OpcItem>();
                        result2 = false;
                        _errMsg = OpcItemPath + "文件格式异常";
                    }
                    else
                    {
                        OpcItems = listOpcItems.ToDictionary(n => { return n.Name; });
                    }
                }
                else
                {
                    _errMsg = OpcItemPath + "文件不存在";
                    result2 = false;
                }
            }
            catch (Exception ex)
            {
                result2 = false;
                _errMsg = ex.ToString();
            }
            if (!result2)
            {
                result2 = true;
                try
                {
                    string OpcItemPath = basePath + "OpcItem_bak.xml";
                    if (File.Exists(OpcItemPath))
                    {
                        List<OpcItem> listOpcItems = new List<OpcItem>();
                        XmlSerializer xmlOpcItem = new XmlSerializer(listOpcItems.GetType());
                        using (FileStream stream = new FileStream(OpcItemPath, FileMode.OpenOrCreate))
                        {
                            listOpcItems = (List<OpcItem>)xmlOpcItem.Deserialize(stream);
                            //stream.Close();
                        }
                        if (listOpcItems == null)
                        {
                            listOpcItems = new List<OpcItem>();
                            result2 = false;
                        }
                        else
                        {
                            OpcItems = listOpcItems.ToDictionary(n => { return n.Name; });
                            File.Copy(OpcItemPath, basePath + "OpcItem.xml", true);
                        }
                    }
                    else
                    {
                        result2 = false;
                    }
                }
                catch (Exception ex)
                {
                    result2 = false;
                    _errMsg = ex.ToString();
                }
            }

            bool result3 = true;
            try
            {
                string IoItemPath = basePath + "IoItem.xml";
                if (File.Exists(IoItemPath))
                {
                    List<IoItem> listIoItems = new List<IoItem>();
                    XmlSerializer xmlIoItem = new XmlSerializer(listIoItems.GetType());
                    using (FileStream stream = new FileStream(IoItemPath, FileMode.OpenOrCreate))
                    {
                        listIoItems = (List<IoItem>)xmlIoItem.Deserialize(stream);
                        //stream.Close();
                    }
                    if (listIoItems == null)
                    {
                        listIoItems = new List<IoItem>();
                        result3 = false;
                        _errMsg = IoItemPath + "文件格式异常";
                    }
                    else
                    {
                        IoItems = listIoItems.ToDictionary(n => { return n.Key; });
                    }
                }
                else
                {
                    _errMsg = IoItemPath + "文件不存在";
                    result3 = false;
                }
            }
            catch (Exception ex)
            {
                result3 = false;
                _errMsg = ex.ToString();
            }
            if (!result3)
            {
                try
                {
                    string IoItemPath = basePath + "IoItem_bak.xml";
                    if (File.Exists(IoItemPath))
                    {
                        List<IoItem> listIoItems = new List<IoItem>();
                        XmlSerializer xmlIoItem = new XmlSerializer(listIoItems.GetType());
                        using (FileStream stream = new FileStream(IoItemPath, FileMode.OpenOrCreate))
                        {
                            listIoItems = (List<IoItem>)xmlIoItem.Deserialize(stream);
                            //stream.Close();
                        }
                        if (listIoItems == null)
                        {
                            listIoItems = new List<IoItem>();
                            result3 = false;
                        }
                        else
                        {
                            IoItems = listIoItems.ToDictionary(n => { return n.Key; });
                            File.Copy(IoItemPath, basePath + "IoItem.xml", true);
                        }
                    }
                    else
                    {
                        result3 = false;
                    }
                }
                catch (Exception ex)
                {
                    result3 = false;
                    _errMsg = ex.ToString();
                }
            }

            return result && result2 && result3;
        }

        public void ShowOpcSetFrom()
        {
            new FormOpcSet().ShowDialog();
        }
        public void ShowIoSetFrom()
        {
            new FormIoSet().ShowDialog();
        }


        #region 方法


        [StructLayoutAttribute(LayoutKind.Explicit)]
        private struct JointInt
        {
            // long (int * 2 and long * 1 share the same memory (64bits)
            [FieldOffsetAttribute(0)]
            public long lJoint;

            // int (int * 2 and long * 1 share the same memory (64bits)
            [FieldOffsetAttribute(0)]
            public int iLo;
            [FieldOffsetAttribute(4)]
            public int iHi;
            /*
                        public JointInt()
                        {
                            lJoint = 0;
                            iLo = 0;
                            iHi = 0;
                        }
            */
        }

        private enum DEF_COPY_DIR
        {
            DISP_TO_MEM = 0,	// display to memory
            MEM_TO_DISP,		// memory to display
        }

        /// <summary>
        /// 读取所有项数值
        /// </summary>
        /// <returns></returns>
        public bool ReadSync()
        {
            bool resultFlag = false;
            try
            {
                if (OpcItems.Count > 0)
                {
                    if (_OPCSvr.SyncRead(OPCDATASOURCE.OPC_DS_DEVICE, _SH, _oVal, _dTime, _wQuality))
                    {
                        if (_oVal.Length > 0)
                        {
                            for (int itemIndex = 0; itemIndex < _oVal.Length; itemIndex++)
                            {
                                if (_oVal[itemIndex] != null)
                                {
                                    if (_oVal[itemIndex] is Array)
                                    {
                                        string sBufGet = "";
                                        Array ary = (Array)_oVal[itemIndex];
                                        for (int j = 0; j < ary.Length; j++)
                                        {
                                            sBufGet = sBufGet + ary.GetValue(j) + ",";	//05/03/10 Change value to string
                                        }
                                        OpcItems[_ItemName[itemIndex]].Value = sBufGet;
                                    }
                                    else
                                    {
                                        OpcItems[_ItemName[itemIndex]].Value = _oVal[itemIndex].ToString();
                                    }
                                    JointInt joFt = new JointInt();
                                    joFt.iHi = _dTime[itemIndex].dwHighDateTime;
                                    joFt.iLo = _dTime[itemIndex].dwLowDateTime;
                                    DateTime dt = DateTime.FromFileTime(joFt.lJoint);
                                    OpcItems[_ItemName[itemIndex]].Time = dt.ToString();
                                    OpcItems[_ItemName[itemIndex]].Quality = _wQuality[itemIndex].ToString();
                                }
                            }
                            resultFlag = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultFlag = false;
                _errMsg = ex.ToString();
            }
            return resultFlag;
        }

        /// <summary>
        /// 写入所有项数值
        /// </summary>
        /// <returns></returns>
        public bool WriteSync()
        {
            bool resultFlag = false;
            try
            {
                if (OpcItems.Count > 0)
                {
                    for (int itemIndex = 0; itemIndex < OpcItems.Count; itemIndex++)
                    {
                        if (_oVal[itemIndex] is Array)
                        {
                            //erase sBufPut
                            string[] sBufPut = OpcItems[_ItemName[itemIndex]].Value.Split(',');
                            // get temporal array pointer
                            Array ary = (Array)_oVal[itemIndex];
                            object[] oAry = new object[ary.Length];
                            for (int j = 0; j < ary.Length; j++)
                            {
                                if (j >= sBufPut.Length)
                                    break;

                                // confirm change double (as "IsNumeric")
                                //double d;
                                //if (double.TryParse(sBufPut[j],
                                //	System.Globalization.NumberStyles.Any,
                                //	System.Globalization.NumberFormatInfo.InvariantInfo,
                                //	out d))
                                try
                                {
                                    if (_oVal[itemIndex] is UInt16)
                                    {
                                        oAry[j] = UInt16.Parse(sBufPut[j]);
                                    }
                                    else if (_oVal[itemIndex] is UInt32)
                                    {
                                        oAry[j] = UInt32.Parse(sBufPut[j]);
                                    }
                                    else
                                    {
                                        oAry[j] = (object)sBufPut[j];
                                    }
                                }
                                catch
                                {
                                }
                            }
                            _oVal[itemIndex] = oAry;
                        }
                        else
                        {
                            // confirm change double (as "IsNumeric")
                            try
                            {
                                if (_oVal[itemIndex] is UInt16)
                                {
                                    _oVal[itemIndex] = UInt16.Parse(OpcItems[_ItemName[itemIndex]].Value);
                                }
                                else if (_oVal[itemIndex] is UInt32)
                                {
                                    _oVal[itemIndex] = UInt32.Parse(OpcItems[_ItemName[itemIndex]].Value);
                                }
                                else
                                {
                                    _oVal[itemIndex] = OpcItems[_ItemName[itemIndex]].Value;
                                }
                            }
                            catch
                            {
                            }
                        }

                    }
                    if (_OPCSvr.SyncWrite(_SH, _oVal))
                    {
                        resultFlag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errMsg = ex.ToString();
                resultFlag = false;
            }
            return resultFlag;
        }

        /// <summary>
        /// 读取项数值,返回读取是否成功
        /// </summary>
        /// <param name="di">DI信号</param>
        /// <param name="val">输出值</param>
        /// <returns></returns>
        public bool ReadSync(DI di, out string val)
        {
            if (IoItems.ContainsKey(di.ToString()))
            {
                return ReadSync(IoItems[di.ToString()].IO, out val);
            }
            else
            {
                val = "0";
                return true;
            }
        }

        /// <summary>
        /// 读取项数值
        /// </summary>
        /// <param name="opcItemName">要读取得项名称</param>
        /// <param name="val">读取的值</param>
        /// <returns></returns>
        public bool ReadSync(string opcItemName, out string val)
        {
            val = null;
            bool resultFlag = false;
            try
            {
                OpcItem opcItem = OpcItems[opcItemName];
                if (opcItem != null)
                {
                    int[] sh = new int[1];
                    object[] oval = new object[1];
                    OpcRcw.Da.FILETIME[] dtime = new OpcRcw.Da.FILETIME[1];
                    short[] wquality = new short[1];
                    sh[0] = opcItem.SH;

                    _OPCSvr.SyncRead(OPCDATASOURCE.OPC_DS_DEVICE, sh, oval, dtime, wquality);
                    if (oval.Length > 0)
                    {
                        for (int itemIndex = 0; itemIndex < oval.Length; itemIndex++)
                        {
                            if (oval[itemIndex] != null)
                            {
                                if (oval[itemIndex] is Array)
                                {
                                    string sBufGet = "";
                                    Array ary = (Array)oval[itemIndex];
                                    for (int j = 0; j < ary.Length; j++)
                                    {
                                        sBufGet = sBufGet + ary.GetValue(j) + ",";	//05/03/10 Change value to string
                                    }
                                    opcItem.Value = sBufGet;
                                }
                                else
                                {
                                    opcItem.Value = oval[itemIndex].ToString();
                                }
                                JointInt joFt = new JointInt();
                                joFt.iHi = dtime[itemIndex].dwHighDateTime;
                                joFt.iLo = dtime[itemIndex].dwLowDateTime;
                                DateTime dt = DateTime.FromFileTime(joFt.lJoint);
                                opcItem.Time = dt.ToString();
                                opcItem.Quality = wquality[itemIndex].ToString();

                                val = opcItem.Value;
                                resultFlag = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errMsg = ex.ToString();
                resultFlag = false;
            }
            return resultFlag;
        }

        public bool WriteSync(DO _do, string val)
        {
            if (IoItems.ContainsKey(_do.ToString()))
            {
                return WriteSync(IoItems[_do.ToString()].IO, val);
            }
            else//没有分配的忽略
            {
                return true;
            }
        }

        /// <summary>
        /// 写入项数值
        /// </summary>
        /// <param name="opcItemName">要写入得项名称</param>
        /// <param name="val">要写入的值</param>
        /// <returns></returns>
        public bool WriteSync(string opcItemName, string val)
        {
            bool resultFlag = false;
            try
            {
                OpcItem opcItem = OpcItems[opcItemName];
                if (opcItem != null)
                {
                    opcItem.Value = val;

                    int[] sh = new int[1];
                    sh[0] = opcItem.SH;
                    object[] oval = new object[1];
                    oval[0] = _oVal[Array.IndexOf(_ItemName, opcItem.Name)];
                    if (oval[0] is Array)
                    {
                        //erase sBufPut
                        string[] sBufPut = opcItem.Value.Split(',');
                        // get temporal array pointer
                        Array ary = (Array)oval[0];
                        object[] oAry = new object[ary.Length];
                        for (int j = 0; j < ary.Length; j++)
                        {
                            if (j >= sBufPut.Length)
                                break;

                            // confirm change double (as "IsNumeric")
                            //double d;
                            //if (double.TryParse(sBufPut[j],
                            //	System.Globalization.NumberStyles.Any,
                            //	System.Globalization.NumberFormatInfo.InvariantInfo,
                            //	out d))
                            try
                            {
                                if (oval[0] is UInt16)
                                {
                                    oAry[j] = UInt16.Parse(sBufPut[j]);
                                }
                                else if (oval[0] is UInt32)
                                {
                                    oAry[j] = UInt32.Parse(sBufPut[j]);
                                }
                                else
                                {
                                    oAry[j] = (object)sBufPut[j];
                                }
                            }
                            catch
                            {
                            }
                        }
                        oval[0] = oAry;
                    }
                    else
                    {
                        // confirm change double (as "IsNumeric")
                        try
                        {
                            if (oval[0] is UInt16)
                            {
                                oval[0] = UInt16.Parse(opcItem.Value);
                            }
                            else if (_oVal[0] is UInt32)
                            {
                                oval[0] = UInt32.Parse(opcItem.Value);
                            }
                            else
                            {
                                oval[0] = opcItem.Value;
                            }
                        }
                        catch
                        {
                        }
                    }
                    if (_OPCSvr.SyncWrite(sh, oval))
                    {
                        resultFlag = true;
                    }
                }

            }
            catch (Exception ex)
            {
                _errMsg = ex.ToString();
                resultFlag = false;
            }
            return resultFlag;
        }

        /// <summary>
        /// 连接OPC通讯
        /// </summary>
        public bool Connect()
        {
            bool resultFlag = false;
            try
            {
                if (OpcItems.Count > 0)
                {
                    #region 创建OPC通讯服务器
                    if (_OPCSvr.IsConnect())
                    {
                        _OPCSvr.Disconnect();
                    }

                    // --- connect OPCServer
                    if (_OPCSvr.Connect(opcParam.Version, opcParam.NodeName, opcParam.ServerName, opcParam.GroupName, opcParam.UpdateRate))
                    {
                        //添加项信息
                        if (OpcItems.Count > 0)
                        {
                            _ItemName = OpcItems.Keys.ToArray();
                            _CH = new int[_ItemName.Length];
                            _SH = new int[_ItemName.Length];
                            _oVal = new object[_ItemName.Length];
                            _dTime = new OpcRcw.Da.FILETIME[_ItemName.Length];
                            _wQuality = new short[_ItemName.Length];

                            for (int i = 0; i < _CH.Length; i++)
                            {
                                _CH[i] = i;
                            }
                            if (_OPCSvr.AddItem(_ItemName, _CH, _SH))
                            {
                                for (int i = 0; i < OpcItems.Count; i++)
                                {
                                    OpcItems[_ItemName[i]].SH = _SH[i];
                                }
                                resultFlag = true;
                            }
                            else
                            {
                                _OPCSvr.Disconnect();
                            }
                        }
                    }
                    else
                    {
                        _OPCSvr.Disconnect();
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                resultFlag = false;
                _errMsg = ex.ToString();
            }

            return resultFlag;
        }

        /// <summary>
        /// 断开OPC通讯
        /// </summary>
        public void DisConnect()
        {
            try
            {
                if (_OPCSvr.IsConnect())
                {
                    _OPCSvr.Disconnect();
                }
            }
            catch (Exception ex) { _errMsg = ex.ToString(); }
        }

        public bool IsConnect()
        {
            return _OPCSvr.IsConnect();
        }
        public bool IsOpen => IsConnect();
        public void ShowForm()
        {
            ShowOpcSetFrom();
        }

        public bool Open()
        {
            bool result = Connect();
            ReadSync();
            return result;
        }

        public void Close()
        {
            DisConnect();
        }

        public bool Read(DI eDI, out string value)
        {
            return ReadSync(eDI, out value);
        }

        public bool Read(DO eDO, out string value)
        {
            if (IoItems.ContainsKey(eDO.ToString()))
            {
                return ReadSync(IoItems[eDO.ToString()].IO, out value);
            }
            else
            {
                value = "0";
                return true;
            }
        }
        public bool Read(DI eDI, out bool value)
        {
            if (Read(eDI, out string val))
            {
                if (int.TryParse(val, out int r))
                {
                    value = r != 0;
                    return true;
                }
                else
                {
                    _errMsg = $"{val}转换为bool失败";
                }
            }
            value = false;
            return false;
        }
        public bool Read(DO eDO, out bool value)
        {
            if (Read(eDO, out string val))
            {
                if (int.TryParse(val, out int r))
                {
                    value = r != 0;
                    return true;
                }
                else
                {
                    _errMsg = $"{val}转换为bool失败";
                }
            }
            value = false;
            return false;
        }
        public bool Read(DI eDI, out ushort value)
        {
            if (Read(eDI, out string val))
            {
                if (ushort.TryParse(val, out ushort r))
                {
                    value = r;
                    return true;
                }
                else
                {
                    _errMsg = $"{val}转换为ushort失败";
                }
            }
            value = 0;
            return false;
        }
        public bool Read(DO eDO, out ushort value)
        {
            if (Read(eDO, out string val))
            {
                if (ushort.TryParse(val, out ushort r))
                {
                    value = r;
                    return true;
                }
                else
                {
                    _errMsg = $"{val}转换为ushort失败";
                }
            }
            value = 0;
            return false;
        }
        public bool Write(DO eDO, object value)
        {
            if (value is bool b)
            {
                return WriteSync(eDO, b ? "1" : "0");
            }
            return WriteSync(eDO, value.ToString());
        }
        #endregion

    }

    [Serializable]
    public class OpcParam
    {
        public DEF_OPCDA Version { get; set; }
        public string NodeName { get; set; }
        public string ServerName { get; set; }
        public string DeviceName { get; set; }
        public string GroupName { get; set; }
        public int UpdateRate { get; set; }

        public OpcParam()
        {
            Version = DEF_OPCDA.VER_30;
            NodeName = "localhost";
            ServerName = "Takebishi.Dxp.5";
            DeviceName = "Device1";
            GroupName = "Group1";
            UpdateRate = 1000;
        }
    }

    [Serializable]
    public class OpcItem
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Time { get; set; }
        public string Quality { get; set; }
        //public int CH { get; set; }
        public int SH { get; set; }

        public OpcItem() { }
        public OpcItem(string itemName)
        {
            this.Name = itemName;
        }
    }

    [Serializable]
    public class IoItem
    {
        public string Key;
        public string IO;
        public IoItem() { }
        public IoItem(string key, string io)
        {
            this.Key = key;
            this.IO = io;
        }
    }


}
