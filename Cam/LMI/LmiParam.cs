using System;
using System.ComponentModel;
using System.Net;
using System.Net.Sockets;

namespace Camera
{
    public enum LmiTriggerMode { 编码器, 连续 }
    public enum LmiFrameTriggerMode { 顺序, IO, 软触发 }
    public enum LmiEncoderTriggerMode { 保持相机设置, 跟踪后移, 忽略后移, 双向触发 }

    [Serializable]
    public class LmiParam
    {
        [Category("连接"), DisplayName("相机 A IP")]
        public string Ip0 { get; set; } = "192.168.1.10";
        [Category("连接"), DisplayName("相机 B IP")]
        public string Ip1 { get; set; } = "192.168.1.11";
        public LmiMotorParam Motor { get; set; } = new LmiMotorParam();
        public LmiParam Clone() { var copy = (LmiParam)MemberwiseClone(); copy.Motor = Motor.Clone(); return copy; }

        internal void Validate(bool two)
        {
            if (Motor == null) throw new ArgumentException("电机连接参数不能为空。");
            Motor.Validate();
            IPAddress address;
            if (!IPAddress.TryParse(Ip0, out address) || address.AddressFamily != AddressFamily.InterNetwork)
                throw new ArgumentException("相机 A IP 地址不正确。");
            if (two && (!IPAddress.TryParse(Ip1, out address) || address.AddressFamily != AddressFamily.InterNetwork || IPAddress.Parse(Ip0).Equals(address)))
                throw new ArgumentException("相机 B 需要有效且与相机 A 不同的 IPv4 地址。");
        }
    }

    [Serializable]
    public class LmiSubParam
    {
        public LmiMotorScanParam MotorScan { get; set; } = new LmiMotorScanParam();
        [Category("1. 采集"), DisplayName("双相机")]
        public bool IsTwo { get; set; }
        [Category("1. 采集"), DisplayName("输出灰度")]
        public bool OutputGray { get; set; }
        [Category("1. 采集"), DisplayName("轮廓触发模式")]
        public LmiTriggerMode TriggerMode { get; set; } = LmiTriggerMode.编码器;
        [Category("1. 采集"), DisplayName("编码器触发行为"), Description("保持相机设置：不改写设备行为；其余选项明确应用跟踪后移、忽略后移或双向触发。仅编码器轮廓触发时有效。")]
        public LmiEncoderTriggerMode EncoderTriggerMode { get; set; } = LmiEncoderTriggerMode.保持相机设置;
        // 保留旧 XML 的 IoStart 字段；新模式写在其后，读取旧参数时保持原来的 IO/软件行为。
        [Browsable(false)]
        public bool IoStart
        {
            get { return FrameTriggerMode == LmiFrameTriggerMode.IO; }
            set
            {
                if (value) FrameTriggerMode = LmiFrameTriggerMode.IO;
                else if (FrameTriggerMode == LmiFrameTriggerMode.IO) FrameTriggerMode = LmiFrameTriggerMode.软触发;
            }
        }
        [Category("1. 采集"), DisplayName("帧触发方式"), Description("顺序：启动后自动生成固定长度曲面；IO：等待外部数字输入；软触发：由程序发送帧开始命令。每次采集接收一帧后停止。")]
        public LmiFrameTriggerMode FrameTriggerMode { get; set; } = LmiFrameTriggerMode.软触发;
        [Category("1. 采集"), DisplayName("开始输入索引"), Description("设备支持多个数字输入时使用；单输入设备保持 0。")]
        public int InputIndex { get; set; }
        [Category("1. 采集"), DisplayName("连续采集频率 (Hz)")]
        public double FrameRate { get; set; } = 1000;
        [Category("1. 采集"), DisplayName("曝光 (μs)")]
        public double Exposure { get; set; } = 100;
        [Category("1. 采集"), DisplayName("采集超时 (ms)")]
        public int TimeoutMs { get; set; } = 60000;
        [Category("2. 分辨率"), DisplayName("X 输出间距 (mm)"), Description("支持时设置硬件间距，否则依据实际 X 坐标最近邻重采样；灰度使用同样的坐标映射。增大分辨率不会增加原始测量信息。")]
        public double XSpacing { get; set; } = 0.02;
        [Category("2. 分辨率"), DisplayName("Y 采样间距 (mm)"), Description("编码器模式为每条轮廓的移动距离；连续模式按该间距与频率设置移动速度。实际图像分辨率以返回数据为准。")]
        public double YSpacing { get; set; } = 0.02;
        [Category("2. 分辨率"), DisplayName("编码器分辨率 (mm/tick)"), Description("应与编码器和机械机构匹配；替代其他厂商的编码器分频设置。仅值改变时写入设备。")]
        public double EncoderResolution { get; set; } = 0.001;
        [Category("2. 分辨率"), DisplayName("深度视野 (mm)"), Description("高度图采用固定高度零位两侧的该范围，不改变毫米/灰度刻度。")]
        public double DepthRange { get; set; } = 12;
        [Category("2. 分辨率"), DisplayName("高度零位 (mm)"), Description("LMI 绝对 Z 减去该固定值后进入原有接口；A/B 共用，保持相对高度。修改后需要重新标定。")]
        public double HeightCenter { get; set; }
        [Category("2. 分辨率"), DisplayName("下次采集确定高度零位"), Description("仅使用下一次有效采集确定一次，随后关闭；不逐帧自动归零。请在确定后保存参数。")]
        public bool AutoHeightCenter { get; set; } = true;
        [Browsable(false)]
        public double CalibrationHeightCenter { get; set; }
        [Browsable(false)]
        public double LinearCalibrationHeightCenter { get; set; }
        [Category("3. 图像截取"), DisplayName("采集行数")]
        public int CaptureRows { get; set; } = 10000;
        [Category("3. 图像截取"), DisplayName("开始偏移行数"), Description("额外采集并丢弃的前导行；与图像起点相加后截取。")]
        public int StartOffset { get; set; }
        [Category("3. 图像截取"), DisplayName("图像起点 (行)")]
        public int ImageOffset { get; set; }
        [Category("3. 图像截取"), DisplayName("图像高度 (行)")]
        public int ImageRows { get; set; } = 9000;
        [Category("3. 图像截取"), DisplayName("图像宽度 (像素)"), Description("0 使用设备返回的完整宽度；非 0 时从左侧截取指定宽度。")]
        public int ImageColumns { get; set; }
        [Category("4. 硬件 ROI"), DisplayName("设置硬件 ROI"), Description("关闭时保留设备原有 ROI。所有 ROI 数值单位为 mm。")]
        public bool SetRoi { get; set; }
        [Category("4. 硬件 ROI"), DisplayName("A X Start (mm)")]
        public double RoiAX { get; set; }
        [Category("4. 硬件 ROI"), DisplayName("A Z Start (mm)")]
        public double RoiAZ { get; set; }
        [Category("4. 硬件 ROI"), DisplayName("B X Start (mm)")]
        public double RoiBX { get; set; }
        [Category("4. 硬件 ROI"), DisplayName("B Z Start (mm)")]
        public double RoiBZ { get; set; }
        [Category("4. 硬件 ROI"), DisplayName("X Field of View (mm)"), Description("设备 Active Area 的 X 视野宽度；双相机共用尺寸。")]
        public double RoiWidth { get; set; } = 20;
        [Category("4. 硬件 ROI"), DisplayName("Measurement Range (mm)"), Description("设备 Active Area 的 Z 测量范围；与软件灰度转换的深度视野分别设置。")]
        public double RoiHeight { get; set; } = 12;
        [Browsable(false)]
        public double DepthScale { get { return DepthRange / ushort.MaxValue; } }
        public LmiSubParam Clone() { var copy = (LmiSubParam)MemberwiseClone(); copy.MotorScan = MotorScan.Clone(); return copy; }

        internal void Validate()
        {
            if (MotorScan == null) throw new ArgumentException("电机拍照参数不能为空。");
            if (!Enum.IsDefined(typeof(LmiTriggerMode), TriggerMode)) throw new ArgumentException("轮廓触发模式不正确。");
            if (!Enum.IsDefined(typeof(LmiEncoderTriggerMode), EncoderTriggerMode)) throw new ArgumentException("编码器触发行为不正确。");
            if (!Enum.IsDefined(typeof(LmiFrameTriggerMode), FrameTriggerMode)) throw new ArgumentException("帧触发方式不正确。");
            foreach (double value in new[] { FrameRate, Exposure, XSpacing, YSpacing, EncoderResolution, DepthRange, RoiWidth, RoiHeight })
                if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0) throw new ArgumentException("频率、曝光、间距、深度和 ROI 尺寸必须为有限正数。");
            foreach (double value in new[] { RoiAX, RoiAZ, RoiBX, RoiBZ })
                if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentException("ROI 起点必须为有限数值。");
            foreach (double value in new[] { HeightCenter, CalibrationHeightCenter, LinearCalibrationHeightCenter })
                if (double.IsNaN(value) || double.IsInfinity(value) || Math.Abs(value) > int.MaxValue / 100000.0)
                    throw new ArgumentException("高度零位超出项目高度格式可表达的范围。");
            if (TimeoutMs < 100 || TimeoutMs > 3600000 || CaptureRows <= 0 || StartOffset < 0 || ImageOffset < 0 || ImageRows <= 0 || ImageColumns < 0 || InputIndex < 0)
                throw new ArgumentException("采集超时、行数、图像尺寸或输入索引不正确。");
            if ((long)ImageOffset + ImageRows > CaptureRows || (long)StartOffset + CaptureRows > int.MaxValue)
                throw new ArgumentException("图像起点加图像高度不能超过采集行数。");
            if ((long)ImageColumns * ImageRows > int.MaxValue) throw new ArgumentException("图像像素数过大。");
        }
    }
}
