using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Camera
{
    [Serializable]
    public class SR7Param
    {
        public string ip = "192.168.0.10";
        //public string TRIG_MODE = Enum.GetName(typeof(SR7IF_TRIG_MODE), SR7IF_TRIG_MODE.ENCODER);
        //public int hz = 8000;
        ///// <summary>
        ///// 批处理宽度
        ///// </summary>
        //public int camWidth = 2400;
        ///// <summary>
        ///// 是否硬件开始
        ///// </summary>
        //public bool isIOstart = false;
        ///// <summary>
        ///// 是否双头
        ///// </summary>
        //public bool isTwo = false;
        ///// <summary>
        ///// 是否输出灰度图
        ///// </summary>
        //public bool isOutPutGray = false;      
        ///// <summary>
        ///// 批处理开始前的行数
        ///// </summary>
        //public int startOffset = 0;
        ///// <summary>
        ///// 批处理长度
        ///// </summary>
        //public int camLength = 15000;
        ///// <summary>
        ///// 图像开始截取的行数
        ///// </summary>
        //public int imageOffset = 0;
        ///// <summary>
        ///// 图像宽度
        ///// </summary>
        //public int imageWidth = 1000;
        ///// <summary>
        ///// 图像长（高）度
        ///// </summary>
        //public int imageHeight = 9000;
        ///// <summary>
        ///// 间隔多少个编码器值一条轮廓（细化点数）
        ///// </summary>
        //public int encoderScale = 20;
        ///// <summary>
        ///// X向分辨率
        ///// </summary>
        //public double xInterval = 0.02;
        ///// <summary>
        ///// Y向分辨率
        ///// </summary>
        //public double yInterval = 0.02;
        ///// <summary>
        ///// A图像X向偏移
        ///// </summary>
        //public int aOffX = 0;
        ///// <summary>
        ///// B图像X向偏移
        ///// </summary>
        //public int bOffX = 0;

        ///// <summary>
        ///// 深度视野范围（mm）
        ///// </summary>
        //public double depthKen = 12;
        ///// <summary>
        ///// 多少mm每灰度
        ///// </summary>
        //public double depthScale => depthKen / ushort.MaxValue;
    }

    [Serializable]
    public class SR7SubParam
    {
        public SR7SubParam Clone() { return (SR7SubParam)this.MemberwiseClone(); }

        public int ProgramNum = 1;
        public string TRIG_MODE = Enum.GetName(typeof(SR7IF_TRIG_MODE), SR7IF_TRIG_MODE.ENCODER);
        public int hz = 8000;
        /// <summary>
        /// 批处理宽度
        /// </summary>
        public int camWidth = 2400;
        /// <summary>
        /// 是否硬件开始
        /// </summary>
        public bool isIOstart = false;
        /// <summary>
        /// 是否双头
        /// </summary>
        public bool isTwo = false;
        /// <summary>
        /// 是否输出灰度图
        /// </summary>
        public bool isOutPutGray = false;
        /// <summary>
        /// 批处理开始前的行数
        /// </summary>
        public int startOffset = 0;
        /// <summary>
        /// 批处理长度
        /// </summary>
        public int camLength = 15000;
        /// <summary>
        /// 图像开始截取的行数
        /// </summary>
        public int imageOffset = 0;
        /// <summary>
        /// 图像宽度
        /// </summary>
        public int imageWidth = 1000;
        /// <summary>
        /// 图像长（高）度
        /// </summary>
        public int imageHeight = 9000;
        /// <summary>
        /// 间隔多少个编码器值一条轮廓（细化点数）
        /// </summary>
        public int encoderScale = 20;
        /// <summary>
        /// X向分辨率
        /// </summary>
        public double xInterval = 0.02;
        /// <summary>
        /// Y向分辨率
        /// </summary>
        public double yInterval = 0.02;
        /// <summary>
        /// A图像X向偏移
        /// </summary>
        public int aOffX = 0;
        /// <summary>
        /// B图像X向偏移
        /// </summary>
        public int bOffX = 0;

        /// <summary>
        /// 深度视野范围（mm）
        /// </summary>
        public double depthKen = 12;
        /// <summary>
        /// 多少mm每灰度
        /// </summary>
        public double depthScale => depthKen / ushort.MaxValue;
    }
}
