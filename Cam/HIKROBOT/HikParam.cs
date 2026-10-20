using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Camera
{
    [Serializable]
    public class HikParam
    {
        public string ip0 = "192.168.0.1";
        public string ip1 = "192.168.0.2";
        //public string TRIG_MODE = "编码器触发";
        //public int hz = 8000;
        //public bool isOutPutGray = false;
        ///// <summary>
        ///// 批处理宽度
        ///// </summary>
        ////public int camWidth = 1280;
        ///// <summary>
        ///// 是否硬件开始
        ///// </summary>
        //public bool isIOstart = false;
        ///// <summary>
        ///// 是否双头
        ///// </summary>
        //public bool isTwo = false;
        ///// <summary>
        ///// 批处理开始前的行数
        ///// </summary>
        //public int startOffset = 0;
        ///// <summary>
        ///// 批处理长度
        ///// </summary>
        //public int camLength = 10000;
        ///// <summary>
        ///// 图像开始截取的行数
        ///// </summary>
        //public int imageOffset = 0;
        ///// <summary>
        ///// 图像宽度
        ///// </summary>
        //public int imageWidth = 1280;
        ///// <summary>
        ///// 图像长（高）度
        ///// </summary>
        //public int imageHeight = 9000;
        ///// <summary>
        ///// 预分频器子模块的预分频器值（1-128）
        ///// </summary>
        //public int PreDivider = 1;
        ///// <summary>
        ///// 乘法器子模块的乘法器值（1-32）
        ///// </summary>
        //public int Multiplier = 1;
        ///// <summary>
        ///// 后分频器子模块的后分频器值（1-128）
        ///// </summary>
        //public int PostDivider = 1;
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
        ///// A图像Z向偏移
        ///// </summary>
        //public int aOffZ = 0;
        ///// <summary>
        ///// B图像Z向偏移
        ///// </summary>
        //public int bOffZ = 0;
        ///// <summary>
        ///// ROI图像X向宽度
        ///// </summary>
        //public int WidthX = 600;
        ///// <summary>
        ///// ROI图像Z向高度
        ///// </summary>
        //public int HeightZ = 600;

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
    public class HikSubParam
    {
        public HikSubParam Clone() { return (HikSubParam)this.MemberwiseClone(); }

        public string TRIG_MODE = "编码器触发";
        public int hz = 8000;
        public bool isOutPutGray = false;
        /// <summary>
        /// 批处理宽度
        /// </summary>
        //public int camWidth = 1280;
        /// <summary>
        /// 是否硬件开始
        /// </summary>
        public bool isIOstart = false;
        /// <summary>
        /// 是否双头
        /// </summary>
        public bool isTwo = false;
        /// <summary>
        /// 批处理开始前的行数
        /// </summary>
        public int startOffset = 0;
        /// <summary>
        /// 批处理长度
        /// </summary>
        public int camLength = 10000;
        /// <summary>
        /// 图像开始截取的行数
        /// </summary>
        public int imageOffset = 0;
        /// <summary>
        /// 图像宽度
        /// </summary>
        public int imageWidth = 1280;
        /// <summary>
        /// 图像长（高）度
        /// </summary>
        public int imageHeight = 9000;
        /// <summary>
        /// 预分频器子模块的预分频器值（1-128）
        /// </summary>
        public int PreDivider = 1;
        /// <summary>
        /// 乘法器子模块的乘法器值（1-32）
        /// </summary>
        public int Multiplier = 1;
        /// <summary>
        /// 后分频器子模块的后分频器值（1-128）
        /// </summary>
        public int PostDivider = 1;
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
        /// A图像Z向偏移
        /// </summary>
        public int aOffZ = 0;
        /// <summary>
        /// B图像Z向偏移
        /// </summary>
        public int bOffZ = 0;
        /// <summary>
        /// ROI图像X向宽度
        /// </summary>
        public int WidthX = 600;
        /// <summary>
        /// ROI图像Z向高度
        /// </summary>
        public int HeightZ = 600;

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
