//#define 丰田一厂

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IOSignal
{
    public interface ISignal
    {
        string ErrMsg { get; }
        bool IsOpen { get; }
        void ShowForm();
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


    public enum DO
    {
        /// <summary>
        /// 心跳信号
        /// </summary>
        Alive,

        /// <summary>
        /// 准备好信号
        /// </summary>
        Ready,

        /// <summary>
        /// 运行信号
        /// </summary>
        Running,

        /// <summary>
        /// 光源信号
        /// </summary>
        Light,

        /// <summary>
        /// 检测结果
        /// </summary>
        Result,

        /// <summary>
        /// 结果可读信号
        /// </summary>
        IsRead,

        /// <summary>
        /// 车架号
        /// </summary>
        outVIN,

#if 丰田一厂
        /// <summary>
        /// 车架号
        /// </summary>
        Char0,
        Char1,
        Char2,
        Char3,
        Char4,
        Char5,
        Char6,
        Char7,
        Char8,
        Char9,
        Char10,
        Char11,
        Char12,
        Char13,
        Char14,
        Char15,
        Char16,
        Char17,
        Char18,

        /// <summary>
        /// 字符结果低位寄存器
        /// </summary>
        OcrSListL,

        /// <summary>
        /// 字符结果高位寄存器
        /// </summary>
        OcrSListH,
#endif
    }

    public enum DI
    {
        /// <summary>
        /// 开始信号
        /// </summary>
        Start,

        /// <summary>
        /// 中断信号
        /// </summary>
        Abort,

        /// <summary>
        /// 车型号
        /// </summary>
        CarNumber,

        /// <summary>
        /// 车架号
        /// </summary>
        inVIN,

        /// <summary>
        /// 连番号
        /// </summary>
        VINID,

#if 丰田一厂
        /// <summary>
        /// 字符判断完成信号
        /// </summary>
        GetResult,
        /// <summary>
        /// 字符判断结果信号
        /// </summary>
        OcrJudgeResult,
        /// <summary>
        /// 连番号
        /// </summary>
        VINID,

        VIN0,
        VIN1,
        VIN2,
        VIN3,
        VIN4,
        VIN5,
        VIN6,
        VIN7,
        VIN8,
        VIN9,
        VIN10,
        VIN11,
        VIN12,
        VIN13,
        VIN14,
        VIN15,
        VIN16,
        VIN17,
        VIN18,
#endif
    }

    public enum IONameEnum
    {
        OPC,

        S7,

        TCP,

        SharedMemory,

        OmronPlc,

        ToyotaPlc,

        MelsecPlc,
    }
}
