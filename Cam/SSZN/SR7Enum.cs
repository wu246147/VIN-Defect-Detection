using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace Camera
{

    /*******接口函数返回值**********/
    enum SR7IF_ERROR
    {
        SR7IF_ERROR_NOT_FOUND = (-999),                  // Item is not found.
        SR7IF_ERROR_COMMAND = (-998),                  // Command not recognized.
        SR7IF_ERROR_PARAMETER = (-997),                  // Parameter is invalid.
        SR7IF_ERROR_UNIMPLEMENTED = (-996),                  // Feature not implemented.
        SR7IF_ERROR_HANDLE = (-995),                  // Handle is invalid.
        SR7IF_ERROR_MEMORY = (-994),                  // Out of memory.
        SR7IF_ERROR_TIMEOUT = (-993),                  // Action timed out.
        SR7IF_ERROR_DATABUFFER = (-992),                  // Buffer not large enough for data.
        SR7IF_ERROR_STREAM = (-991),                  // Error in stream.
        SR7IF_ERROR_CLOSED = (-990),                  // Resource is no longer avaiable.
        SR7IF_ERROR_VERSION = (-989),                  // Invalid version number.
        SR7IF_ERROR_ABORT = (-988),                  // Operation aborted.
        SR7IF_ERROR_ALREADY_EXISTS = (-987),                  // Conflicts with existing item.
        SR7IF_ERROR_FRAME_LOSS = (-986),                  // Loss of frame.
        SR7IF_ERROR_ROLL_DATA_OVERFLOW = (-985),                  // Continue mode Data overflow.
        SR7IF_ERROR_ROLL_BUSY = (-984),                  // Read Busy.
        SR7IF_ERROR_MODE = (-983),                  // Err mode.
        SR7IF_ERROR_CAMERA_NOT_ONLINE = (-982),                  // Camera not online.
        SR7IF_ERROR = (-1),                    // General error.
        SR7IF_OK = (0),                     // Operation successful.
        SR7IF_NORMAL_STOP = (-100)                //A normal stop caused by external IO or other causes

    }

    //SetSetting GetSetting
   public enum SR7IF_SETTING_ITEM
    {
        /// <summary>
        /// 触发模式
        /// </summary>
        TRIG_MODE = 0x0001,
        /// <summary>
        /// 采样周期，10~67000
        /// </summary>
        SAMPLED_CYCLE = 0x0002,
        /// <summary>
        /// 批处理开关，0为OFF，1为ON
        /// </summary>
        BATCH_ON_OFF = 0x0003,
        /// <summary>
        /// 编码器类型
        /// </summary>
        ENCODER_TYPE = 0x0007,
        /// <summary>
        /// 细化点数，1~10000
        /// </summary>
        REFINING_POINTS = 0x0009,
        /// <summary>
        /// 批处理点数，50~15000
        /// </summary>
        BATCH_POINT = 0x000A,
        /// <summary>
        /// 感光灵敏度
        /// </summary>
        SENSITIVITY = 0x0105,
        /// <summary>
        /// 曝光时间 
        /// </summary>
        EXP_TIME = 0x0106,
        /// <summary>
        /// 光亮控制 
        /// </summary>
        LIGHT_CONTROL = 0x010B,
        /// <summary>
        /// 激光亮度上限,0~99
        /// </summary>
        LIGHT_MAX = 0x010C,
        /// <summary>
        /// 激光亮度下限,0~99
        /// </summary>
        LIGHT_MIN = 0x010D,
        /// <summary>
        /// 峰值灵敏度
        /// </summary>
        PEAK_SENSITIVITY = 0x010F,
        /// <summary>
        /// 峰值选择
        /// </summary>
        PEAK_SELECT = 0x0111,
        /// <summary>
        /// X轴中位数滤波
        /// </summary>
        FILTER_X_MEDIAN = 0x020A,
        /// <summary>
        /// X轴平滑滤波
        /// </summary>
        FILTER_X_SMOOTH = 0x020B,
        /// <summary>
        /// Y轴中位数滤波
        /// </summary>
        FILTER_Y_MEDIAN = 0x020C,
        /// <summary>
        /// Y轴平滑滤波
        /// </summary>
        FILTER_Y_SMOOTH = 0x020D,
        /// <summary>
        /// X数据宽度(单位像素)
        /// </summary>
        X_PIXEL = 0x3001,
        /// <summary>
        /// X 分辨率
        /// </summary>
        X_RESOLUTION = 0x3002
    }

    /// <summary>
    /// 触发模式
    /// </summary>
    enum SR7IF_TRIG_MODE
    {
        /// <summary>
        /// 连续触发
        /// </summary>
        CONTINUE = 0,
        /// <summary>
        /// 外部触发
        /// </summary>
        EXT_TRIGGER = 1,
        /// <summary>
        /// 编码器触发
        /// </summary>
        ENCODER = 2,
    }

    //采集周期
    //100 200 400 600 1000 1500 2000 2500

    /// <summary>
    /// 批处理开关
    /// </summary>
    enum SR7IF_BATCH_ON_OFF
    {
        OFF = 0,
        ON = 1
    }

    //编码器类型
    enum SR7IF_ENCODER_TYPE
    {
        /// <summary>
        /// 1 相 1 递增
        /// </summary>
        E_1_1 = 0,
        /// <summary>
        /// 2 相 1 递增
        /// </summary>
        E_2_1 = 1,
        /// <summary>
        /// 2 相 2 递增
        /// </summary>
        E_2_2 = 2,
        /// <summary>
        /// 2 相 4 递增
        /// </summary>
        E_2_4 = 3 
    }

    //细化点数   1 -- 
    //批处理点数 1 -- 

    /// <summary>
    /// 感光灵敏度
    /// </summary>
    enum SR7IF_SENSITIVITY
    {
        HIGH = 0,
        HIGH_RANGE_1 = 1,
        HIGH_RANGE_2 = 2,
        HIGH_RANGE_3 = 3,
        HIGH_RANGE_4 = 4,
        CUSTOMIZATION = 5
    }

    /// <summary>
    /// 曝光时间
    /// </summary>
    enum SR7IF_EXP_TIME
    {
        T10US = 0,
        T15US = 1,
        T30US = 2,
        T60US = 3,
        T120US = 4,
        T240US = 5,
        T480US = 6,
        T960US = 7,
        T1920US = 8,
        T2400US = 9,
        T4900US = 10,
        T9800US = 11,

    }

    /// <summary>
    /// 光亮控制 
    /// </summary>
    enum SR7IF_LIGHT_CONTROL
    {
        AUTO = 0,
        MAN = 1
    }

    //激光亮度上限 0-99
    //激光亮度下限 0-99

    /// <summary>
    /// 峰值灵敏度，数值越大，灵敏度越高
    /// </summary>
    enum SR7IF_PEAK_SENSITIVITY
    {
        N_1 = 1,
        N_2 = 2,
        N_3 = 3,
        N_4 = 4,
        N_5 = 5
    }

    /// <summary>
    /// 峰值选择
    /// </summary>
    enum SR7IF_PEAK_SELECT
    {
        /// <summary>
        /// 最大的峰值
        /// </summary>
        STANDARD = 0,
        /// <summary>
        /// 最近端(传感头近端)的峰值
        /// </summary>
        NEAR = 1,
        /// <summary>
        /// 最远端(传感头远端)的峰值
        /// </summary>
        FAR = 2,
        /// <summary>
        /// 使之转为无效数据
        /// </summary>
        BE_NULL = 3,
        /// <summary>
        /// 连续
        /// </summary>
        CONTINUE = 4,
        /// <summary>
        /// 胶水
        /// </summary>
        GLUE = 5

    }

    /// <summary>
    /// X轴中位数滤波
    /// </summary>
    enum SR7IF_FILTER_X_MEDIAN
    {
        OFF = 1,
        N3 = 3,
        N5 = 5,
        N7 = 7,
        N9 = 9
    }

    /// <summary>
    /// Y轴中位数滤波
    /// </summary>
    enum SR7IF_FILTER_Y_MEDIAN
    {
        OFF = 1,
        N3 = 3,
        N5 = 5,
        N7 = 7,
        N9 = 9
    }

    /// <summary>
    /// X轴平滑滤波
    /// </summary>
    enum SR7IF_FILTER_X_SMOOTH
    {

        N1 = 1,
        N2 = 2,
        N4 = 4,
        N8 = 8,
        N16 = 16,
        N32 = 32,
        N64 = 64

    }

    /// <summary>
    /// Y轴平滑滤波
    /// </summary>
    enum SR7IF_FILTER_Y_SMOOTH
    {

        N1 = 1,
        N2 = 2,
        N4 = 4,
        N8 = 8,
        N16 = 16,
        N32 = 32,
        N64 = 64,
        N128 = 128,
        N256 = 256

    }

}
