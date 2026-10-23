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
    internal interface ILmiDevice : IDisposable
    {
        string Info { get; }
        void Open(string ip);
        void Configure(LmiSubParam param, int index);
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
        private bool softwareSurfaceTrigger;
        public string Info { get; private set; }

        // 官方 5.3 发布说明首次加入固定长度曲面的 Software StartTrigger。
        internal static bool SupportsSoftwareSurfaceTrigger(int major, int minor)
        { return major > 5 || major == 5 && minor >= 3; }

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
            }
            catch { Dispose(); throw; }
        }

        private static void CheckRange(string name, double value, double min, double max)
        {
            if (value < min || value > max)
                throw new ArgumentOutOfRangeException(name, string.Format("{0}={1}，设备允许范围为 {2}～{3}。", name, value, min, max));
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
            softwareSurfaceTrigger = !p.IoStart && SupportsSoftwareSurfaceTrigger(sensor.FirmwareVersion.Major, sensor.FirmwareVersion.Minor);
            generation.FixedLengthStartTrigger = p.IoStart ? GoSurfaceGenerationStartTrigger.Digital :
                softwareSurfaceTrigger ? GoSurfaceGenerationStartTrigger.Software : GoSurfaceGenerationStartTrigger.Sequential;
            if (p.IoStart)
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
