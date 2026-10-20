using HslCommunication.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IOSignal.HSL
{
    public interface IHsl
    {
        PlcParam Param { get; set; }
        Dictionary<string, IoAddress> IoDict { get; set; }
        bool IsOpen { get; }
        string ErrMsg { get; }
        bool Load();
        bool Open();
        void Close();
        bool Read(DI eDI, out string value);
        bool Read(DO eDO, out string value);
        bool Read(DI eDI, out bool value);
        bool Read(DO eDO, out bool value);
        bool Read(DI eDI, out ushort value);
        bool Read(DO eDO, out ushort value);
        bool Write(DO eDO, object value);
        bool Save();
    }

    [Serializable]
    public class PlcParam
    {
        public string IpAddress = "127.0.0.1";
        public int Port = 2000;
        public byte DA2 = 0;
        public DataFormat DataFormat = new DataFormat();
        public bool IsStringReverseByteWord = false;
    }
    [Serializable]
    public class IoAddress
    {
        public string IoName;
        public string Address;
    }
}
