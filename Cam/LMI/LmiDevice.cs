using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Lmi3d.GoSdk;
using Lmi3d.GoSdk.Messages;
using Lmi3d.GoSdk.Outputs;
using Lmi3d.Zen;
using Lmi3d.Zen.Io;

namespace Camera
{
    internal sealed class LmiRoiLimits
    {
        public double WidthMin, WidthMax, HeightMin, HeightMax;
        public double XMin, XMax, ZMin, ZMax;
    }
    internal sealed class LmiDeviceSettings
    {
        public LmiTriggerMode TriggerMode;
        public LmiFrameTriggerMode FrameTriggerMode;
        public bool OutputGray, MaxFrameRateEnabled;
        public int InputIndex;
        public double Exposure, FrameRate, XSpacing, YSpacing, EncoderResolution, FixedLength;
        public double RoiWidth, RoiHeight, RoiX, RoiZ;
        public LmiRoiLimits Limits;
    }
    internal sealed class LmiReadResult
    {
        public LmiSubParam Settings;
        public LmiRoiLimits[] Limits;
        public string Info;
    }

    internal interface ILmiDevice : IDisposable
    {
        string Info { get; }
        void Open(string ip);
        void Configure(LmiSubParam param, int index);
        LmiRoiLimits ReadRoiLimits();
        LmiDeviceSettings ReadSettings();
        void Arm();
        void Trigger();
        LmiFrame Receive(LmiSubParam param, CancellationToken cancellation);
        void Stop();
    }

    // 每台独立相机各用一个 GoSystem，仅操作显式连接的 sensor，避免启动网络上的其他设备。
    internal sealed class LmiDevice : ILmiDevice
    {
        private static readonly object sdkLock = new object();
        private static bool sdkReady;
        private GoSystem system;
        private GoSensor sensor;
        private string address;
        private bool softwareSurfaceTrigger;
        public string Info { get; private set; }

        // 官方 5.3 发布说明首次加入固定长度曲面的 Software StartTrigger。
        internal static bool SupportsSoftwareSurfaceTrigger(int major, int minor)
        { return major > 5 || major == 5 && minor >= 3; }
        internal static GoSurfaceGenerationStartTrigger ResolveFrameTrigger(LmiFrameTriggerMode mode, int major, int minor)
        {
            switch (mode)
            {
                case LmiFrameTriggerMode.顺序: return GoSurfaceGenerationStartTrigger.Sequential;
                case LmiFrameTriggerMode.IO: return GoSurfaceGenerationStartTrigger.Digital;
                case LmiFrameTriggerMode.软触发:
                    return SupportsSoftwareSurfaceTrigger(major, minor) ? GoSurfaceGenerationStartTrigger.Software : GoSurfaceGenerationStartTrigger.Sequential;
                default: throw new ArgumentOutOfRangeException(nameof(mode), "帧触发方式不正确。");
            }
        }

        public void Open(string ip)
        {
            lock (sdkLock)
            {
                if (!sdkReady)
                {
                    KApiLib.Construct();
                    GoSdkLib.Construct();
                    sdkReady = true;
                }
            }
            try
            {
                system = new GoSystem();
                sensor = system.FindSensorByIpAddress(KIpAddress.Parse(ip));
                sensor.Connect();
                if (!sensor.IsCompatible()) throw new InvalidOperationException("设备固件与当前 GoSDK 不兼容，请使用与该设备固件匹配的 SDK。");
                string model;
#pragma warning disable 618
                try { model = sensor.Model; } catch { model = "未提供型号"; }
#pragma warning restore 618
                Info = string.Format("{0}，固件 {1}，IP {2}", model, sensor.FirmwareVersion, ip);
                if (sensor.HasBuddy())
                    throw new InvalidOperationException("该设备已配置 Buddy。请先在设备端确认独立 A/B 相机配置，避免将合成数据当作单头数据再次拼接。");
                sensor.EnableData(true);
                address = ip;
            }
            catch { Dispose(); throw; }
        }

        private static void CheckRange(string name, double value, double min, double max)
        {
            if (value < min || value > max)
                throw new ArgumentOutOfRangeException(name, string.Format("{0}={1}，设备允许范围为 {2}～{3}。", name, value, min, max));
        }

        public LmiRoiLimits ReadRoiLimits()
        {
            return ReadRoiLimits(sensor.Setup);
        }
        private static LmiRoiLimits ReadRoiLimits(GoSetup setup)
        {
            return new LmiRoiLimits
            {
                WidthMin = setup.GetActiveAreaWidthLimitMin(GoRole.Main), WidthMax = setup.GetActiveAreaWidthLimitMax(GoRole.Main),
                HeightMin = setup.GetActiveAreaHeightLimitMin(GoRole.Main), HeightMax = setup.GetActiveAreaHeightLimitMax(GoRole.Main),
                XMin = setup.GetActiveAreaXLimitMin(GoRole.Main), XMax = setup.GetActiveAreaXLimitMax(GoRole.Main),
                ZMin = setup.GetActiveAreaZLimitMin(GoRole.Main), ZMax = setup.GetActiveAreaZLimitMax(GoRole.Main)
            };
        }

        public LmiDeviceSettings ReadSettings()
        {
            // 使用独立的只读连接：避免旧 SDK 缓存，以及 getter 同步时提交此前失败的配置。
            // 不启用数据、不调用 Configure/Flush/Stop；此连接没有任何待提交的 setter。
            using (var reader = new GoSystem())
            {
                GoSensor source = reader.FindSensorByIpAddress(KIpAddress.Parse(address));
                source.Connect();
                if (!source.IsCompatible() || source.HasBuddy())
                    throw new InvalidOperationException("设备 SDK 不兼容或已配置 Buddy，无法作为独立相机读取。");
                GoSetup setup = source.Setup;
                if (setup.ScanMode != GoMode.Surface || !setup.UniformSpacingEnabled)
                    throw new InvalidOperationException("设备当前不是等间距曲面模式；本界面不能完整表示该模式，参数组未覆盖。");
                if (setup.GetExposureMode(GoRole.Main) != GoExposureMode.Single)
                    throw new InvalidOperationException("设备当前不是单次曝光模式，本界面不能完整表示多曝光参数。");
                var generation = setup.GetSurfaceGeneration();
                if (generation.GenerationType != GoSurfaceGenerationType.FixedLength)
                    throw new InvalidOperationException("设备当前不是固定长度曲面，无法换算当前界面的采集行数。");
                var result = new LmiDeviceSettings
                {
                    OutputGray = setup.IntensityEnabled, Exposure = setup.GetExposure(GoRole.Main),
                    XSpacing = setup.GetSpacingIntervalUsed(GoRole.Main) ? setup.GetSpacingInterval(GoRole.Main) : setup.GetSpacingIntervalSystemValue(GoRole.Main),
                    FixedLength = generation.FixedLengthLength,
                    RoiWidth = setup.GetActiveAreaWidth(GoRole.Main), RoiHeight = setup.GetActiveAreaHeight(GoRole.Main),
                    RoiX = setup.GetActiveAreaX(GoRole.Main), RoiZ = setup.GetActiveAreaZ(GoRole.Main), Limits = ReadRoiLimits(setup)
                };
                if (setup.TriggerSource == GoTrigger.Encoder)
                {
                    result.TriggerMode = LmiTriggerMode.编码器;
                    result.YSpacing = setup.EncoderSpacing; result.EncoderResolution = source.Transform.EncoderResolution;
                }
                else if (setup.TriggerSource == GoTrigger.Time)
                {
                    result.TriggerMode = LmiTriggerMode.连续; result.MaxFrameRateEnabled = setup.MaxFrameRateEnabled;
                    result.FrameRate = result.MaxFrameRateEnabled ? setup.FrameRateLimitMax : setup.FrameRate;
                    result.YSpacing = source.Transform.Speed / result.FrameRate;
                }
                else throw new InvalidOperationException("设备轮廓触发不是编码器或时间模式，当前参数组无法表示。");
                if (generation.FixedLengthStartTrigger == GoSurfaceGenerationStartTrigger.Sequential) result.FrameTriggerMode = LmiFrameTriggerMode.顺序;
                else if (generation.FixedLengthStartTrigger == GoSurfaceGenerationStartTrigger.Digital)
                {
                    result.FrameTriggerMode = LmiFrameTriggerMode.IO;
                    result.InputIndex = generation.FixedLengthTriggerExternalInputIndexUsed ? generation.FixedLengthTriggerExternalInputIndex : 0;
                }
                else if (generation.FixedLengthStartTrigger == GoSurfaceGenerationStartTrigger.Software) result.FrameTriggerMode = LmiFrameTriggerMode.软触发;
                else throw new InvalidOperationException("设备帧触发方式无法由当前参数组表示。");
                return result;
            }
        }

        public void Configure(LmiSubParam p, int index)
        {
            sensor.Stop();
            GoSetup setup = sensor.Setup;
            setup.ScanMode = GoMode.Surface;
            if (!setup.UniformSpacingAvailable)
                throw new InvalidOperationException("设备当前配置不支持等间距曲面，请检查设备型号与扫描模式。");
            setup.UniformSpacingEnabled = true;
            setup.SetExposureMode(GoRole.Main, GoExposureMode.Single);
            CheckRange("曝光 (μs)", p.Exposure, setup.GetExposureLimitMin(GoRole.Main), setup.GetExposureLimitMax(GoRole.Main));
            setup.SetExposure(GoRole.Main, p.Exposure);
            if (p.SetRoi)
            {
                // 先缩小尺寸再移动起点，避免旧尺寸叠加新起点超界。
                setup.SetActiveAreaWidth(GoRole.Main, setup.GetActiveAreaWidthLimitMin(GoRole.Main));
                setup.SetActiveAreaHeight(GoRole.Main, setup.GetActiveAreaHeightLimitMin(GoRole.Main));
                setup.SetActiveAreaX(GoRole.Main, index == 0 ? p.RoiAX : p.RoiBX);
                setup.SetActiveAreaZ(GoRole.Main, index == 0 ? p.RoiAZ : p.RoiBZ);
                setup.SetActiveAreaWidth(GoRole.Main, p.RoiWidth);
                setup.SetActiveAreaHeight(GoRole.Main, p.RoiHeight);
            }
            if (setup.GetSpacingIntervalTypeUsed(GoRole.Main))
            {
                setup.SetSpacingIntervalType(GoRole.Main, GoSpacingIntervalType.Custom);
                CheckRange("X 采样间距 (mm)", p.XSpacing, setup.GetSpacingIntervalLimitMin(GoRole.Main), setup.GetSpacingIntervalLimitMax(GoRole.Main));
                setup.SetSpacingInterval(GoRole.Main, p.XSpacing);
            }
            setup.IntensityEnabled = p.OutputGray;
            setup.TriggerSource = p.TriggerMode == LmiTriggerMode.编码器 ? GoTrigger.Encoder : GoTrigger.Time;
            if (p.TriggerMode == LmiTriggerMode.编码器)
            {
                // Transform 的 setter 写入设备闪存，仅值改变时执行。
                if (Math.Abs(sensor.Transform.EncoderResolution - p.EncoderResolution) > 1e-12)
                    sensor.Transform.EncoderResolution = p.EncoderResolution;
                setup.EncoderTriggerMode = GoEncoderTriggerMode.TrackReverse;
                CheckRange("编码器采样间距 (mm)", p.YSpacing, setup.EncoderSpacingLimitMin, setup.EncoderSpacingLimitMax);
                setup.EncoderSpacing = p.YSpacing;
            }
            else
            {
                setup.MaxFrameRateEnabled = false;
                CheckRange("连续采集频率 (Hz)", p.FrameRate, setup.FrameRateLimitMin, setup.FrameRateLimitMax);
                setup.FrameRate = p.FrameRate;
                double speed = p.FrameRate * p.YSpacing;
                if (Math.Abs(sensor.Transform.Speed - speed) > 1e-9) sensor.Transform.Speed = speed;
            }
            GoSurfaceGeneration generation = setup.GetSurfaceGeneration();
            generation.GenerationType = GoSurfaceGenerationType.FixedLength;
            var frameTrigger = ResolveFrameTrigger(p.FrameTriggerMode, sensor.FirmwareVersion.Major, sensor.FirmwareVersion.Minor);
            softwareSurfaceTrigger = frameTrigger == GoSurfaceGenerationStartTrigger.Software;
            generation.FixedLengthStartTrigger = frameTrigger;
            if (p.FrameTriggerMode == LmiFrameTriggerMode.IO)
            {
                if (generation.FixedLengthTriggerExternalInputIndexUsed) generation.FixedLengthTriggerExternalInputIndex = p.InputIndex;
                else if (p.InputIndex != 0) throw new ArgumentException("该设备仅支持默认开始输入，输入索引应为 0。");
            }
            double length = ((long)p.StartOffset + p.CaptureRows) * p.YSpacing;
            CheckRange("固定曲面长度 (mm)", length, generation.FixedLengthLengthLimitMin, generation.FixedLengthLengthLimitMax);
            generation.FixedLengthLength = length;
            GoEthernet ethernet;
#pragma warning disable 618
            // 旧固件的 XML 可能没有新的 outputUsed 字段，沿用旧单输出对象。
            ethernet = sensor.Output.EthernetCount > 0 ? sensor.Output.GetEthernetAt(0) : sensor.Output.GetEthernet();
#pragma warning restore 618
            SelectSource(ethernet, GoOutputSource.Surface, true);
            SelectSource(ethernet, GoOutputSource.SurfaceIntensity, p.OutputGray);
            sensor.Flush();
        }

        private static void SelectSource(GoEthernet ethernet, GoOutputSource type, bool enabled)
        {
            if (enabled)
            {
                bool found = false;
                for (long i = 0; i < ethernet.GetOptionCount(type); i++)
                    if (ethernet.GetOption(type, i) == (uint)GoDataSource.Top) { found = true; break; }
                if (!found) throw new InvalidOperationException("设备不提供所选以太网输出：" + type + "。请检查设备配置。");
            }
            ethernet.ClearSources(type);
            if (enabled) ethernet.AddSource(type, (uint)GoDataSource.Top);
        }

        public void Arm()
        {
            system.ClearData(); // SDK 会关闭并重开数据通道，清掉上一轮的缓存。
            sensor.Start();
        }
        public void Trigger()
        {
            // 旧固件由 sensor.Start() 启动固定长度曲面，不发送其不支持的专用软件触发命令。
            if (softwareSurfaceTrigger) sensor.Trigger();
        }
        public void Stop() { if (sensor != null && sensor.IsConnected()) sensor.Stop(); }

        public LmiFrame Receive(LmiSubParam p, CancellationToken cancellation)
        {
            var watch = Stopwatch.StartNew();
            while (watch.ElapsedMilliseconds < p.TimeoutMs)
            {
                cancellation.ThrowIfCancellationRequested();
                GoDataSet data;
                try { data = system.ReceiveData(100000); } // μs；短等待使停止/断开可及时退出。
                catch (KException ex) when (ex.Status == KStatus.ErrorTimeout) { continue; }
                using (data)
                {
                    LmiFrame frame = null;
                    byte[] gray = null;
                    long grayWidth = 0, grayHeight = 0;
                    int grayXRes = 0, grayYRes = 0, grayXOff = 0, grayYOff = 0, xOff = 0, yOff = 0;
                    for (long i = 0; i < data.Count; i++)
                    {
                        GoDataMsg message = (GoDataMsg)data.Get(i);
                        if (message.MessageType == GoDataMessageType.UniformSurface)
                        {
                            var surface = (GoUniformSurfaceMsg)message;
                            if (surface.Source != GoDataSource.Top) continue;
                            if (frame != null) throw new InvalidOperationException("一个数据集中收到多个高度曲面，无法确定检测帧。");
                            int width = checked((int)surface.Width), height = checked((int)surface.Length);
                            if (width <= 0 || height <= 0 || surface.XResolution <= 0 || surface.YResolution <= 0)
                                throw new InvalidOperationException("设备返回空曲面或无效分辨率。");
                            var ranges = new short[checked(width * height)];
                            Marshal.Copy(surface.Data, ranges, 0, ranges.Length);
                            frame = new LmiFrame { Width = width, Height = height,
                                XInterval = surface.XResolution / 1000000.0, YInterval = surface.YResolution / 1000000.0,
                                Heights = LmiFrame.ConvertHeights(ranges, surface.ZResolution, surface.ZOffset) };
                            xOff = surface.XOffset; yOff = surface.YOffset;
                        }
                        else if (p.OutputGray && message.MessageType == GoDataMessageType.SurfaceIntensity)
                        {
                            var intensity = (GoSurfaceIntensityMsg)message;
                            if (intensity.Source != GoDataSource.Top) continue;
                            if (gray != null) throw new InvalidOperationException("一个数据集中收到多个灰度曲面。");
                            grayWidth = intensity.Width; grayHeight = intensity.Length;
                            grayXRes = intensity.XResolution; grayYRes = intensity.YResolution;
                            grayXOff = intensity.XOffset; grayYOff = intensity.YOffset;
                            gray = new byte[checked((int)(grayWidth * grayHeight))];
                            Marshal.Copy(intensity.Data, gray, 0, gray.Length);
                        }
                    }
                    if (frame == null) continue;
                    // 仅配对同一个 GoDataSet 中的高度和灰度，禁止跨帧拼接。
                    if (p.OutputGray && (gray == null || grayWidth != frame.Width || grayHeight != frame.Height ||
                        grayXRes / 1000000.0 != frame.XInterval || grayYRes / 1000000.0 != frame.YInterval || grayXOff != xOff || grayYOff != yOff))
                        throw new InvalidOperationException("高度与灰度曲面未在同帧配对，或尺寸/分辨率/起点不一致。");
                    frame.Gray = gray;
                    cancellation.ThrowIfCancellationRequested();
                    return frame.ResampleX(p.XSpacing).Crop(p);
                }
            }
            throw new TimeoutException("LMI 采集超时：未收到完整曲面，请检查开始信号、编码器、扫描长度和网络输出。");
        }

        public void Dispose()
        {
            try { if (sensor != null && sensor.IsConnected()) sensor.Disconnect(); }
            finally { sensor = null; if (system != null) { system.Dispose(); system = null; } }
        }
    }
}
