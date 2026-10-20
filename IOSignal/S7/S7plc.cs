using S7.Net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace IOSignal
{
    public class S7plc : ISignal
    {
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;

        Plc plc = null;
        public bool IsOpen { get { return plc != null && plc.IsConnected; } }
        public S7Param plcParam = new S7Param();
        Dictionary<string, IOParam> ioParam = new Dictionary<string, IOParam>();
        public Dictionary<string, IOParam> IOparam { get { return ioParam; } }
        public S7plc()
        {
            ////输入
            //for (int i = 0; i < 2; i++)
            //{
            //    ioParam.Add(Enum.GetName(typeof(DI), (DI)i), new IOParam(0, VarType.Bit, i));
            //}
            //ioParam.Add(Enum.GetName(typeof(DI), DI.CarNumber), new IOParam(2, VarType.Int, 0));
            //ioParam.Add(Enum.GetName(typeof(DI), DI.inVIN), new IOParam(4, VarType.String, 0));

            ////输出
            //for (int i = 0; i < 6; i++)
            //{
            //    ioParam.Add(Enum.GetName(typeof(DO), (DO)i), new IOParam(50, VarType.Bit, i));
            //}
            //ioParam.Add(Enum.GetName(typeof(DO), DO.outVIN), new IOParam(52, VarType.String, 0));


            //输入
            ioParam.Add(DI.Start.ToString(), new IOParam(0, VarType.Bit, 0));
            ioParam.Add(DI.Abort.ToString(), new IOParam(0, VarType.Bit, 1));
            ioParam.Add(DI.CarNumber.ToString(), new IOParam(2, VarType.Int, 0));
            ioParam.Add(DI.inVIN.ToString(), new IOParam(4, VarType.String, 0));

            //输出
            ioParam.Add(DO.Alive.ToString(), new IOParam(50, VarType.Bit, 0));
            ioParam.Add(DO.Light.ToString(), new IOParam(50, VarType.Bit, 1));
            ioParam.Add(DO.Ready.ToString(), new IOParam(50, VarType.Bit, 2));
            ioParam.Add(DO.Running.ToString(), new IOParam(50, VarType.Bit, 3));
            ioParam.Add(DO.Result.ToString(), new IOParam(50, VarType.Bit, 4));
            ioParam.Add(DO.IsRead.ToString(), new IOParam(50, VarType.Bit, 5));
            ioParam.Add(DO.outVIN.ToString(), new IOParam(52, VarType.String, 0));
        }
        public void ShowForm()
        {
            new S7Form(this).ShowDialog();
        }
        public bool Load()
        {
            bool result = true;
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
            try
            {
                string paramPath = basePath + "S7Param.xml";
                if (File.Exists(paramPath))
                {
                    XmlSerializer xml = new XmlSerializer(plcParam.GetType());
                    using (FileStream stream = new FileStream(paramPath, FileMode.OpenOrCreate))
                    {
                        plcParam = (S7Param)xml.Deserialize(stream);
                    }
                    if (plcParam == null)
                    {
                        plcParam = new S7Param();
                        result = false;
                        _errMsg = paramPath + "文件格式异常";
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

                string OpcParamPath = basePath + "S7Param.xml";
                XmlSerializer xml = new XmlSerializer(plcParam.GetType());
                using (FileStream stream = new FileStream(OpcParamPath, FileMode.Create))
                {
                    xml.Serialize(stream, plcParam);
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
            return Open(plcParam.cpu, plcParam.ip, plcParam.rack, plcParam.slot);
        }
        public bool Open(CpuType cpu, string ip, short rack, short slot)
        {
            try
            {
                plc = new Plc(cpu, ip, rack, slot);
                plc.ReadTimeout = 2000;
                plc.WriteTimeout = 2000;
                plc.Open();
                return true;
            }
            catch (Exception ex)
            {
                _errMsg = ex.ToString();
                return false;
            }
        }
        public void Close()
        {
            plc?.Close();
        }


        public bool Read(DI io, out string value)
        {
            try
            {
                value = Read(io).ToString();
                return true;
            }
            catch (Exception ex)
            {
                value = null;
                _errMsg = ex.ToString();
                return false;
            }
        }
        public bool Read(DO io, out string value)
        {
            try
            {
                value = Read(io).ToString();
                return true;
            }
            catch (Exception ex)
            {
                value = null;
                _errMsg = ex.ToString();
                return false;
            }
        }
        public bool Read(DI io, out bool value)
        {
            try
            {
                object obj = Read(io);
                if (obj is bool)
                {
                    value = (bool)obj;
                }
                else
                {
                    value = obj.ToString() != "0";
                }
                return true;
            }
            catch (Exception ex)
            {
                value = false;
                _errMsg = ex.ToString();
                return false;
            }
        }
        public bool Read(DO io, out bool value)
        {
            try
            {
                object obj = Read(io);
                if (obj is bool)
                {
                    value = (bool)obj;
                }
                else
                {
                    value = obj.ToString() != "0";
                }
                return true;
            }
            catch (Exception ex)
            {
                value = false;
                _errMsg = ex.ToString();
                return false;
            }
        }
        public bool Read(DI io, out ushort value)
        {
            try
            {
                string obj = Read(io).ToString();
                if (ushort.TryParse(obj, out value))
                {
                    return true;
                }
                else
                {
                    _errMsg = $"{obj}转换ushort失败";
                    return false;
                }
            }
            catch (Exception ex)
            {
                _errMsg = ex.ToString();
                value = 0;
                return false;
            }
        }
        public bool Read(DO io, out ushort value)
        {
            try
            {
                string obj = Read(io).ToString();
                if (ushort.TryParse(obj, out value))
                {
                    return true;
                }
                else
                {
                    _errMsg = $"{obj}转换ushort失败";
                    return false;
                }
            }
            catch (Exception ex)
            {
                _errMsg = ex.ToString();
                value = 0;
                return false;
            }
        }
        public object Read(DI eDI)
        {
            return Read(eDI.ToString(), plcParam.InDB);
        }
        public object Read(DO eDO)
        {
            return Read(eDO.ToString(), plcParam.OutDB);
        }
        object Read(string eIO, int db)
        {
            if (ioParam.ContainsKey(eIO))
            {
                IOParam io = ioParam[eIO];
                if (io.VarType == VarType.Bit)
                {
                    return plc.Read(DataType.DataBlock, db, io.Address, io.VarType, 1, (byte)io.Bit);
                }
                else if (io.VarType == VarType.String)
                {
                    byte readlenght = (byte)plc.Read(DataType.DataBlock, db, io.Address + 1, VarType.Byte, 1);
                    byte[] bytes = plc.ReadBytes(DataType.DataBlock, db, io.Address + 2, readlenght);
                    string str = Encoding.ASCII.GetString(bytes);
                    return str;
                }
                else
                {
                    return plc.Read(DataType.DataBlock, db, io.Address, io.VarType, 1);
                }
            }
            else
            {
                throw new Exception("该信号未分配");
            }
        }

        public bool Write(DO eDO, object value)
        {
            try
            {
                Write(eDO.ToString(), value);
                return true;
            }
            catch (Exception ex)
            {
                _errMsg = ex.ToString();
                return false;
            }
        }

        object iolock = new object();
        void Write(string eDO, object value)
        {
            if (ioParam.ContainsKey(eDO))
            {
                IOParam io = ioParam[eDO];
                lock (iolock)
                {
                    if (io.VarType == VarType.Bit)
                    {
                        plc.WriteBit(DataType.DataBlock, plcParam.OutDB, io.Address, io.Bit, (bool)value);
                    }
                    else if (io.VarType == VarType.String)
                    {
                        byte[] bytes = Encoding.ASCII.GetBytes((string)value);
                        //byte head = 19;
                        //plc.Write(DataType.DataBlock, plcParam.OutDB, io.Address, head);
                        plc.Write(DataType.DataBlock, plcParam.OutDB, io.Address + 1, (byte)bytes.Length);
                        plc.WriteBytes(DataType.DataBlock, plcParam.OutDB, io.Address + 2, bytes);
                    }
                    else
                    {
                        plc.Write(DataType.DataBlock, plcParam.OutDB, io.Address, value);
                    }
                }
            }
        }
    }

    [Serializable]
    public class S7Param
    {
        public CpuType cpu = CpuType.S71500;
        public string ip = "127.0.0.1";
        public short rack = 0;
        public short slot = 1;
        public int InDB = 1, OutDB = 2;
    }
    public class IOParam
    {
        public int Address;
        public VarType VarType;
        public int Bit;
        public IOParam(int address, VarType varType, int bit)
        {
            Address = address;
            VarType = varType;
            Bit = bit;
        }
    }
}
