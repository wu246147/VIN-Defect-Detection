using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Camera
{
    public enum Hik_Rc
    {
        MV3D_LP_OK = 0,

        错误或无效的句柄 = -2147090432,
        不支持的功能,
        缓存已满,
        函数调用顺序错误,
        错误的参数,
        资源申请失败,
        无数据,
        前置条件有误或运行环境已发生变化,
        版本不匹配,
        传入的内存空间不足,
        异常图像可能是丢包导致图像不完整,
        动态导入DLL失败,
        算法错误,
        设备离线,
        设备无访问权限,
        值超出范围,

        未知的错误 = -2147090177,
    }
    /// <summary>
    /// 选择图像的ROI区域
    /// </summary>
    public enum ImageROISelector
    {
        Custom = 0,
        Full,
        Middle,
        Small,
    }
    /// <summary>
    /// 设置设备光敏度
    /// </summary>
    public enum Photosensitivity
    {
        HighPrecision_1 = 0,
        HighPrecision_2,
        WideDynamic_1,
        WideDynamic_2,
        CustomMode,
        WideDynamic_3,
        WideDynamic_4,
    }
    /// <summary>
    /// 选择要查看的图像类型
    /// </summary>
    public enum ImageMode
    {
        Origin = 1,
        PointCloud3D = 4,
        Range3DImage = 7,
    }
    /// <summary>
    /// 曝光模式
    /// </summary>
    public enum ExposureModeSelector
    {
        SingleMode = 0,
        CustomHighDynamicMode = 3,
    }
    /// <summary>
    /// 设置增益档位
    /// </summary>
    public enum PreampGain
    {
        gain_1x = 100,
        gain_2x = 200,
        gain_4x = 400,
    }
    /// <summary>
    /// 选择要配置的触发器类型
    /// </summary>
    public enum TriggerSelector
    {
        FrameBurstStart = 6,
        LineStart = 9,
    }
    /// <summary>
    /// 控制所选触发器是否处于活动状态
    /// </summary>
    public enum TriggerMode
    {
        Off = 0,
        On = 1,
    }
    /// <summary>
    /// 指定用作触发源的内部信号或物理输入线路。所选触发器的触发模式必须设置为“开”。
    /// </summary>
    public enum TriggerSource
    {
        /// <summary>
        /// FrameBurstStart Only
        /// </summary>
        Software = 7,
        Line0 = 0,
        Line3 = 3,
        Line6 = 15,
        /// <summary>
        /// LineStart Only
        /// </summary>
        FrequencyConverter = 8,
    }
    /// <summary>
    /// 指定触发器的激活模式
    /// </summary>
    public enum TriggerActivation
    {
        /// <summary>
        /// 上升沿
        /// </summary>
        RisingEdge = 0,
        /// <summary>
        /// 下降沿
        /// </summary>
        FallingEdge = 1,
        /// <summary>
        /// 高电平
        /// </summary>
        LevelHigh = 2,
        /// <summary>
        /// 低电平
        /// </summary>
        LevelLow = 3,
    }
    /// <summary>
    /// 选择输入源
    /// </summary>
    public enum InputSource
    {
        Line0 = 0,
        Line3 = 3,
        Line6 = 6,
        EncoderModuleOut = 7,
    }
    /// <summary>
    /// 选择接收信号和生成信号之间的信号转换关系
    /// </summary>
    public enum SignalAlignment
    {
        /// <summary>
        /// 上升沿
        /// </summary>
        RisingEdge = 0,
        /// <summary>
        /// 下降沿
        /// </summary>
        FallingEdge = 1,
    }
    /// <summary>
    /// 选择输入线作为轴编码器模块的信号源
    /// </summary>
    public enum EncoderSource
    {
        Line0 = 0,
        Line3 = 3,
        Line6 = 15,
    }
    /// <summary>
    /// 此枚举值选择轴编码器模块输出触发信号的情况
    /// </summary>
    public enum EncoderOutputMode
    {
        /// <summary>
        /// 任何方向
        /// </summary>
        AnyDirection = 0,
        /// <summary>
        /// 只能向前
        /// </summary>
        ForwardOnly = 1,
        /// <summary>
        /// 只能向后
        /// </summary>
        BackwardOnly = 2,
    }
    /// <summary>
    /// 选择轴编码器模块刻度计数器的计数模式
    /// </summary>
    public enum EncoderCounterMode
    {
        /// <summary>
        /// 忽略方向
        /// </summary>
        IgnoreDirection = 0,
        /// <summary>
        /// 正方向
        /// </summary>
        FollowDirection = 1,
        /// <summary>
        /// 反方向
        /// </summary>
        BackwardOnly = 2,
    }
    /// <summary>
    /// 选择消抖动时间的线路
    /// </summary>
    public enum LineDebouncerSelector
    {
        Line0 = 0,
        Line3 = 3,
        Line6 = 13,
    }
}
