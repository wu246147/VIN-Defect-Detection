using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Camera
{
    [Serializable]
    public class LJX8Param
    {
        public string ip0 = "192.168.0.1"; public ushort port0 = 24691;
        public string ip1 = "192.168.0.2"; public ushort port1 = 24691;
        //public string TRIG_MODE = Enum.GetName(typeof(E触发模式), E触发模式.编码器触发);
        //public string xProportion = Enum.GetName(typeof(E测量范围X方向), E测量范围X方向.四分之三);
        //public ushort xCentre = 500;
        //public string zProportion = Enum.GetName(typeof(E测量范围Z方向), E测量范围Z方向.十六分之一);
        //public ushort zCentre = 500;
        //public string hz = Enum.GetName(typeof(Hz), Hz._8KHz);
        //public bool isOutPutGray = false;

        ///// <summary>
        ///// 批处理宽度
        ///// </summary>
        //public int camWidth = 2400;
        ///// <summary>
        ///// 是否双头
        ///// </summary>
        //public bool isTwo = true;
        ///// <summary>
        ///// 是否硬件开始
        ///// </summary>
        //public bool isIOstart = false;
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
        //public int encoderScale = 10;
        ///// <summary>
        ///// X向分辨率
        ///// </summary>
        //public double xInterval = 0.0125;
        ///// <summary>
        ///// Y向分辨率
        ///// </summary>
        //public double yInterval = 0.01;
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
        //public double depthKen = 41;
        ///// <summary>
        ///// 多少mm每灰度
        ///// </summary>
        //public double depthScale => depthKen / ushort.MaxValue;
    }

    [Serializable]
    public class LJX8SubParam
    {
        public LJX8SubParam Clone() { return (LJX8SubParam)this.MemberwiseClone(); }

        public string TRIG_MODE = Enum.GetName(typeof(E触发模式), E触发模式.编码器触发);
        public string xProportion = Enum.GetName(typeof(E测量范围X方向), E测量范围X方向.四分之三);
        public ushort xCentre = 500;
        public string zProportion = Enum.GetName(typeof(E测量范围Z方向), E测量范围Z方向.十六分之一);
        public ushort zCentre = 500;
        public string hz = Enum.GetName(typeof(Hz), Hz._8KHz);
        public bool isOutPutGray = false;

        /// <summary>
        /// 批处理宽度
        /// </summary>
        public int camWidth = 2400;
        /// <summary>
        /// 是否双头
        /// </summary>
        public bool isTwo = true;
        /// <summary>
        /// 是否硬件开始
        /// </summary>
        public bool isIOstart = false;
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
        public int encoderScale = 10;
        /// <summary>
        /// X向分辨率
        /// </summary>
        public double xInterval = 0.0125;
        /// <summary>
        /// Y向分辨率
        /// </summary>
        public double yInterval = 0.01;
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
        public double depthKen = 41;
        /// <summary>
        /// 多少mm每灰度
        /// </summary>
        public double depthScale => depthKen / ushort.MaxValue;
    }
}
