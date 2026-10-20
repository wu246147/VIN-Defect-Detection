using HslCommunication;
using HslCommunication.Profinet.Melsec;
using IOSignal.HSL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace IOSignal
{
    public class MelsecPlc : ISignal, IHsl
    {
        PlcParam param = new PlcParam();
        Dictionary<string, IoAddress> ioDict = new Dictionary<string, IoAddress>();
        MelsecMcNet plc = new MelsecMcNet();
        bool _isOpen = false;
        public bool IsOpen => _isOpen;
        public PlcParam Param { get => param; set => param = value; }
        public Dictionary<string, IoAddress> IoDict { get => ioDict; set => ioDict = value; }
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;

        public MelsecPlc()
        {
            if (!HslCommunication.Authorization.SetAuthorizationCode("0293fde5-6e7c-4c76-bacd-e3bdb0ee6187"))
            {
                System.Windows.Forms.MessageBox.Show("active failed");
            }
            param.Port = 6000;
            param.DataFormat = plc.ByteTransform.DataFormat;
            param.IsStringReverseByteWord = plc.ByteTransform.IsStringReverseByteWord;
        }

        public void Close()
        {
            plc.ConnectClose();
            _isOpen = false;
        }

        public bool Load()
        {
            bool result = true;
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
            try
            {
                string paramPath = basePath + "MelsecPlcParam.xml";
                if (File.Exists(paramPath))
                {
                    XmlSerializer xml = new XmlSerializer(param.GetType());
                    using (FileStream stream = new FileStream(paramPath, FileMode.OpenOrCreate))
                    {
                        PlcParam _ = (PlcParam)xml.Deserialize(stream);
                        if (_ != null)
                        {
                            param = _;
                        }
                        else
                        {
                            _errMsg = paramPath + "文件格式异常";
                            result = false;
                        }
                    }
                }
                else
                {
                    _errMsg = paramPath + "文件不存在";
                    result = false;
                }
            }
            catch (Exception ex)
            {
                result = false;
                _errMsg = ex.ToString();
            }

            try
            {
                string paramPath = basePath + "MelsecIoParam.xml";
                if (File.Exists(paramPath))
                {
                    List<IoAddress> ios = new List<IoAddress>();
                    XmlSerializer xml = new XmlSerializer(ios.GetType());
                    using (FileStream stream = new FileStream(paramPath, FileMode.OpenOrCreate))
                    {
                        ios = (List<IoAddress>)xml.Deserialize(stream);
                    }
                    if (ios == null)
                    {
                        result = false;
                        _errMsg = paramPath + "文件格式异常";
                    }
                    else
                    {
                        ioDict = ios.ToDictionary(n => { return n.IoName; });
                    }
                }
                else
                {
                    result = false;
                    _errMsg = paramPath + "文件不存在";
                }
            }
            catch (Exception ex)
            {
                result = false;
                _errMsg = ex.ToString();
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

                string OpcParamPath = basePath + "MelsecPlcParam.xml";
                XmlSerializer xml = new XmlSerializer(param.GetType());
                using (FileStream stream = new FileStream(OpcParamPath, FileMode.Create))
                {
                    xml.Serialize(stream, param);
                }

                List<IoAddress> ios = ioDict.Values.ToList();
                string ioParamPath = basePath + "MelsecIoParam.xml";
                XmlSerializer ioXml = new XmlSerializer(ios.GetType());
                using (FileStream stream = new FileStream(ioParamPath, FileMode.Create))
                {
                    ioXml.Serialize(stream, ios);
                }
            }
            catch (Exception ex)
            {
                result = false;
                _errMsg = ex.ToString();
            }
            return result;
        }

        public bool Open()
        {
            plc.ConnectTimeOut = 2000;
            plc.NetworkNumber = 0;
            plc.NetworkStationNumber = 0;
            plc.EnableWriteBitToWordRegister = true;
            plc.ByteTransform.DataFormat = param.DataFormat;
            plc.ByteTransform.IsStringReverseByteWord = param.IsStringReverseByteWord;
            plc.IpAddress = param.IpAddress;
            plc.Port = param.Port;

            var result = plc.ConnectServer();
            if (result.IsSuccess)
            {
                _isOpen = true;
                return true;
            }
            else
            {
                _errMsg = result.Message;
                return false;
            }
        }

        public bool Read(DI eDI, out string value)
        {
            if (ioDict.ContainsKey(eDI.ToString()))
            {
                var result = plc.ReadString(ioDict[eDI.ToString()].Address, 19);
                if (result.IsSuccess)
                {
                    value = result.Content;
                    return true;
                }
                else
                {
                    _errMsg = result.Message;
                }
            }
            else
            {
                _errMsg = eDI.ToString() + "地址未分配";
            }
            value = "";
            return false;
        }

        public bool Read(DO eDO, out string value)
        {
            if (ioDict.ContainsKey(eDO.ToString()))
            {
                var result = plc.ReadString(ioDict[eDO.ToString()].Address, 19);
                if (result.IsSuccess)
                {
                    value = result.Content;
                    return true;
                }
                else
                {
                    _errMsg = result.Message;
                }
            }
            else
            {
                _errMsg = eDO.ToString() + "地址未分配";
            }
            value = "";
            return false;
        }

        public bool Read(DI eDI, out bool value)
        {
            if (ioDict.ContainsKey(eDI.ToString()))
            {
                var result = plc.ReadBool(ioDict[eDI.ToString()].Address);
                if (result.IsSuccess)
                {
                    value = result.Content;
                    return true;
                }
                else
                {
                    _errMsg = result.Message;
                }
            }
            else
            {
                _errMsg = eDI.ToString() + "地址未分配";
            }
            value = false;
            return false;
        }

        public bool Read(DO eDO, out bool value)
        {
            if (ioDict.ContainsKey(eDO.ToString()))
            {
                var result = plc.ReadBool(ioDict[eDO.ToString()].Address);
                if (result.IsSuccess)
                {
                    value = result.Content;
                    return true;
                }
                else
                {
                    _errMsg = result.Message;
                }
            }
            else
            {
                _errMsg = eDO.ToString() + "地址未分配";
            }
            value = false;
            return false;
        }

        public bool Read(DI eDI, out ushort value)
        {
            if (ioDict.ContainsKey(eDI.ToString()))
            {
                var result = plc.ReadUInt16(ioDict[eDI.ToString()].Address);
                if (result.IsSuccess)
                {
                    value = result.Content;
                    return true;
                }
                else
                {
                    _errMsg = result.Message;
                }
            }
            else
            {
                _errMsg = eDI.ToString() + "地址未分配";
            }
            value = 0;
            return false;
        }

        public bool Read(DO eDO, out ushort value)
        {
            if (ioDict.ContainsKey(eDO.ToString()))
            {
                var result = plc.ReadUInt16(ioDict[eDO.ToString()].Address);
                if (result.IsSuccess)
                {
                    value = result.Content;
                    return true;
                }
                else
                {
                    _errMsg = result.Message;
                }
            }
            else
            {
                _errMsg = eDO.ToString() + "地址未分配";
            }
            value = 0;
            return false;
        }

        public void ShowForm()
        {
            new HslForm(this, false).ShowDialog();
        }

        object iolock = new object();
        public bool Write(DO eDO, object value)
        {
            if (ioDict.ContainsKey(eDO.ToString()))
            {
                lock (iolock)
                {
                    OperateResult result;
                    if (value is bool)
                    {
                        result = plc.Write(ioDict[eDO.ToString()].Address, (bool)value);
                    }
                    else if (value is ushort)
                    {
                        result = plc.Write(ioDict[eDO.ToString()].Address, (ushort)value);
                    }
                    else if (value is string)
                    {
                        result = plc.Write(ioDict[eDO.ToString()].Address, (string)value);
                    }
                    else
                    {
                        _errMsg = "写入格式不支持";
                        return false;
                    }
                    if (result.IsSuccess)
                    {
                        return true;
                    }
                    else
                    {
                        _errMsg = result.Message;
                    }
                }
            }
            else
            {
                _errMsg = eDO.ToString() + "地址未分配";
            }
            return false;
        }
    }
}
