using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Camera
{
    static public class Setting
    {
        /// <summary>
        /// 环境设定
        /// </summary>
        static public class Environment
        {
            /// <summary>
            /// 高速通讯时MTU，即帧大小
            /// </summary>
            static public class HighSpeedCommunicationMTU
            {
                static public SettingData Get(ushort size)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)SettingType.Environment;
                    sd.targetSetting.byItem = 0x03;
                    sd.data[0] = (byte)size;
                    sd.data[1] = (byte)(size >> 8);
                    return sd;
                }
            }
            /// <summary>
            /// IP地址
            /// </summary>
            static public class IpAddress
            {
                static public SettingData Get(string ipAddress)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)SettingType.Environment;
                    sd.targetSetting.byItem = 0x04;
                    string[] ips = ipAddress.Split(new char[] { '.' });
                    sd.data = new byte[] { Convert.ToByte(ips[0]), Convert.ToByte(ips[1]), Convert.ToByte(ips[2]), Convert.ToByte(ips[3]) };
                    return sd;
                }
            }
            /// <summary>
            /// 子网掩码
            /// </summary>
            static public class SubnetMask
            {
                static public SettingData Get(string subnetMask)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)SettingType.Environment;
                    sd.targetSetting.byItem = 0x05;
                    string[] sms = subnetMask.Split(new char[] { '.' });
                    sd.data = new byte[] { Convert.ToByte(sms[0]), Convert.ToByte(sms[1]), Convert.ToByte(sms[2]), Convert.ToByte(sms[3]) };
                    return sd;
                }
            }
            /// <summary>
            /// TCP指令端口编号
            /// </summary>
            static public class TCPInstructionPortNumber
            {
                static public SettingData Get(ushort portNumber)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)SettingType.Environment;
                    sd.targetSetting.byItem = 0x07;
                    sd.data[0] = (byte)portNumber;
                    sd.data[1] = (byte)(portNumber >> 8);
                    return sd;
                }
            }
            /// <summary>
            /// TCP高速端口编号
            /// </summary>
            static public class TCPHighSpeedPortNumber
            {
                static public SettingData Get(ushort portNumber)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)SettingType.Environment;
                    sd.targetSetting.byItem = 0x08;
                    sd.data[0] = (byte)portNumber;
                    sd.data[1] = (byte)(portNumber >> 8);
                    return sd;
                }
            }
        }

        /// <summary>
        /// 通用设定
        /// </summary>
        static public class Common
        {
            /// <summary>
            /// 灰度输出
            /// </summary>
            static public class 灰度输出
            {
                static public SettingData Get(bool value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)SettingType.Common;
                    sd.targetSetting.byItem = 0x0b;
                    sd.data[0] = Convert.ToByte(value);
                    return sd;
                }
            }
        }

        /// <summary>
        /// 程序设定
        /// </summary>
        static public class Program
        {
            /// <summary>
            /// 触发模式
            /// </summary>
            static public class 触发模式
            {
                static public SettingData Get(ProgramNumber programNumber, E触发模式 value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byItem = 0x01;
                    sd.data[0] = (byte)value;
                    return sd;
                }
            }
            /// <summary>
            /// 采样周期
            /// </summary>
            static public class 采样周期
            {
                static public SettingData Get(ProgramNumber programNumber, Hz hz)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byItem = 0x02;
                    sd.data[0] = (byte)hz;
                    return sd;
                }
            }
            /// <summary>
            /// 批处理测量
            /// </summary>
            static public class 批处理测量
            {
                static public SettingData Get(ProgramNumber programNumber, bool value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byItem = 0x03;
                    sd.data[0] = Convert.ToByte(value);
                    return sd;
                }
            }
            /// <summary>
            /// 批处理点数
            /// </summary>
            static public class 批处理点数
            {
                static public SettingData Get(ProgramNumber programNumber, ushort value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byItem = 0x0a;
                    sd.data[0] = (byte)value;
                    sd.data[1] = (byte)(value >> 8);
                    return sd;
                }
            }
            /// <summary>
            /// 间隔
            /// </summary>
            static public class 间隔
            {
                static public SettingData Get(ProgramNumber programNumber, bool value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byItem = 0x08;
                    sd.data[0] = Convert.ToByte(value);
                    return sd;
                }
            }
            /// <summary>
            /// 间隔点数
            /// </summary>
            static public class 间隔点数
            {
                /// <summary>
                /// 
                /// </summary>
                /// <param name="programNumber"></param>
                /// <param name="value"></param>
                /// <returns></returns>
                static public SettingData Get(ProgramNumber programNumber, ushort value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byItem = 0x09;
                    sd.data[0] = (byte)value;
                    sd.data[1] = (byte)(value >> 8);
                    return sd;
                }
            }

            static public class 测量范围X方向
            {
                /// <summary>
                /// 测量范围X方向参数
                /// </summary>
                /// <param name="programNumber">程序号</param>
                /// <param name="value">范围值</param>
                /// <param name="centre">范围中心位置，0~1000</param>
                /// <returns></returns>
                static public SettingData Get(ProgramNumber programNumber, E测量范围X方向 value, ushort centre = 500)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byCategory = 0x01;
                    sd.targetSetting.byItem = 0x02;
                    sd.data[0] = (byte)value;

                    sd.data[2] = (byte)centre;
                    sd.data[3] = (byte)(centre >> 8);
                    return sd;
                }
            }
            /// <summary>
            /// 测量范围Z方向参数
            /// </summary>
            /// <param name="programNumber">程序号</param>
            /// <param name="value">范围值</param>
            /// <param name="centre">范围中心位置，0~1000</param>
            /// <returns></returns>
            static public class 测量范围Z方向
            {
                static public SettingData Get(ProgramNumber programNumber, E测量范围Z方向 value, ushort centre = 500)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byCategory = 0x01;
                    sd.targetSetting.byItem = 0x03;
                    sd.data = new byte[8] { 0, 0, 0, 0, 0, 1, 0, 0 };
                    sd.data[0] = (byte)value;

                    sd.data[2] = (byte)centre;
                    sd.data[3] = (byte)(centre >> 8);
                    return sd;
                }
            }

            static public class 曝光时间
            {
                static public SettingData Get(ProgramNumber programNumber, E曝光时间 value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byCategory = 0x01;
                    sd.targetSetting.byItem = 0x06;
                    sd.data[0] = (byte)value;
                    return sd;
                }
            }

            static public class 曝光模式
            {
                static public SettingData Get(ProgramNumber programNumber, E曝光模式 value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byCategory = 0x01;
                    sd.targetSetting.byItem = 0x07;
                    sd.data[0] = (byte)value;
                    return sd;
                }
            }

            static public class 无效数据插补点数
            {
                static public SettingData Get(ProgramNumber programNumber, byte value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byCategory = 0x01;
                    sd.targetSetting.byItem = 0x10;
                    sd.data[0] = value;
                    return sd;
                }
            }

            static public class 干扰光抑制功能
            {
                static public SettingData Get(ProgramNumber programNumber, bool value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byCategory = 0x01;
                    sd.targetSetting.byItem = 0x14;
                    sd.data[0] = Convert.ToByte(value);
                    return sd;
                }
            }

            static public class 死角数据插补
            {
                static public SettingData Get(ProgramNumber programNumber, 死角数据插补方式 value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byCategory = 0x02;
                    sd.targetSetting.byItem = 0x05;
                    sd.data[0] = (byte)value;
                    return sd;
                }
            }

            static public class 反转X
            {
                static public SettingData Get(ProgramNumber programNumber, bool value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byCategory = 0x02;
                    sd.targetSetting.byItem = 0x06;
                    sd.data[0] = Convert.ToByte(value);
                    return sd;
                }
            }

            static public class 反转Z
            {
                static public SettingData Get(ProgramNumber programNumber, bool value)
                {
                    SettingData sd = new SettingData();
                    sd.targetSetting.byType = (byte)programNumber;
                    sd.targetSetting.byCategory = 0x02;
                    sd.targetSetting.byItem = 0x07;
                    sd.data[0] = Convert.ToByte(value);
                    return sd;
                }
            }
        }
    }

    public class SettingData
    {
        public LJX8IF_TARGET_SETTING targetSetting;
        public byte[] data;
        public SettingData()
        {
            targetSetting.byType = 0x00;
            targetSetting.byCategory = 0x00;
            targetSetting.byItem = 0x00;
            targetSetting.byTarget1 = 0x00;
            targetSetting.byTarget2 = 0x00;
            targetSetting.byTarget3 = 0x00;
            targetSetting.byTarget4 = 0x00;
            data = new byte[4] { 0x00, 0x00, 0x00, 0x00 };
        }
    }

    public enum ProgramNumber : byte
    {
        Program00 = 0x10,
        Program01,
        Program02,
        Program03,
        Program04,
        Program05,
        Program06,
        Program07,
        Program08,
        Program09,
        Program10,
        Program11,
        Program12,
        Program13,
        Program14,
        Program15
    }

    public enum Hz : byte
    {
        _10Hz = 0x00,
        _20Hz,
        _50Hz,
        _100Hz,
        _200Hz,
        _500Hz,
        _1KHz,
        _2KHz,
        _4KHz,
        _8KHz,
        _16KHz,
    }

    public enum E触发模式 : byte
    {
        连续触发 = 0x00,
        外部触发,
        编码器触发
    }

    public enum E测量范围X方向 : byte
    {
        FULL = 0x00,
        四分之三,
        二分之一,
        四分之一
    }

    public enum E测量范围Z方向 : byte
    {
        FULL = 0x00,
        二分之一,
        四分之一,
        八分之一,
        十六分之一,
        三十二分之一,
    }

    public enum E曝光时间 : byte
    {
        _15us = 0x00,
        _30us,
        _60us,
        _120us,
        _240us,
        _480us,
        _960us,
        _1700us,
        _4800us,
        _9600us
    }

    public enum E曝光模式 : byte
    {

        标准 = 0x00,
        多重发光_合成,
        多重发光_光量最佳化
    }

    public enum 死角数据插补方式 : byte
    {
        不进行插补 = 0x00,
        直线插补,
        垂直插补
    }
}
