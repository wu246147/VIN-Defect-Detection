using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Lmi3d.GoSdk;
using Lmi3d.GoSdk.Messages;
using Lmi3d.GoSdk.Outputs;
using Lmi3d.Zen;
using Lmi3d.Zen.Io;

namespace Camera
{
    /// <summary>
    /// 保存一次 GoSDK 设备发现结果中的身份和地址信息，供直连及 Accelerator 目标匹配使用。
    /// Address 是 SDK 当前通信地址，PhysicalAddress 仅在 IsAccelerated 为 true 时用于匹配原物理相机。
    /// </summary>
    /// <remarks>
    /// 不持有 GoSensor 句柄或连接资源，字符串地址应由 SDK 规范化后填入。
    /// 这是调用期间使用的可变快照；填充后不得并发修改，数组顺序须与持锁期间的 SDK 设备列表一致。
    /// </remarks>
    internal sealed class LmiDiscoveryEntry
    {
        /// <summary>SDK 报告的物理设备序列号，用于日志及辨别设备身份。</summary>
        public uint Id;
        /// <summary>设备发现信息中的当前 IPv4 通信地址；加速时可能为加速电脑地址，不含端口。</summary>
        public string Address;
        /// <summary>加速设备报告的原物理相机 IPv4 地址；非加速设备可为 null。</summary>
        public string PhysicalAddress;
        /// <summary>SDK 工作模式是否为 ACCELERATOR；不把普通虚拟传感器当作加速设备。</summary>
        public bool IsAccelerated;
    }
    internal sealed class LmiRoiLimits
    {
        public double WidthMin, WidthMax, HeightMin, HeightMax;
        public double XMin, XMax, ZMin, ZMax;
    }
    internal sealed class LmiDeviceSettings
    {
        public LmiTriggerMode TriggerMode;
        public LmiFrameTriggerMode FrameTriggerMode;
        public LmiEncoderTriggerMode EncoderTriggerMode = LmiEncoderTriggerMode.跟踪后移;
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

    /// <summary>
    /// LMI 采集状态机与实际 GoSDK 设备之间的内部边界，提供身份、连接、配置、接收和停止操作。
    /// 实现拥有本设备连接；上层串行执行生命周期操作，并在接收任务退出后 Dispose。
    /// </summary>
    internal interface ILmiDevice : IDisposable
    {
        string Info { get; }
        /// <summary>已连接设备的 SDK 序列号；未连接或模拟实现不提供身份时为 null。</summary>
        uint? SensorId { get; }
        void Open(string ip);
        void Configure(LmiSubParam param, int index);
        LmiRoiLimits ReadRoiLimits();
        LmiDeviceSettings ReadSettings();
        void Arm();
        void Trigger();
        LmiFrame Receive(LmiSubParam param, CancellationToken cancellation);
        void Stop();
    }

    /// <summary>
    /// 封装一台独立 LMI 相机的 GoSDK 连接、硬件设置与曲面接收。
    /// 每个实例独占一个 GoSystem，按物理 IP 或唯一通信 IP 匹配直连/加速设备，避免影响网络上的其他设备。
    /// </summary>
    /// <remarks>
    /// system 拥有 sensor 的原生资源；成功 Open 后由上层 LmiCam 管理启动、接收、停止及 Dispose。
    /// sdkLock 仅保护进程内 SDK 的首次初始化，不保证其他成员可并发访问；调用方应串行执行连接和配置，
    /// 并在接收任务退出后释放本实例。softwareSurfaceTrigger 记录本次配置是否使用专用软件帧触发。
    /// </remarks>
    internal sealed class LmiDevice : ILmiDevice
    {
        private static readonly object sdkLock = new object();
        private static bool sdkReady;
        private GoSystem system;
        private GoSensor sensor;
        private string address;
        private bool softwareSurfaceTrigger;
        public string Info { get; private set; }
        /// <summary>返回当前传感器的 SDK 序列号，用于阻止 A/B 通过不同地址重复连接同一物理设备。</summary>
        /// <remarks>不拥有独立资源；未连接时为 null。仅在上层串行管理连接期间读取，不可与 Dispose 并发。</remarks>
        public uint? SensorId { get { return sensor == null ? (uint?)null : sensor.Id; } }

        // 官方 5.3 发布说明首次加入固定长度曲面的 Software StartTrigger。
        internal static bool SupportsSoftwareSurfaceTrigger(int major, int minor)
        { return major > 5 || major == 5 && minor >= 3; }
        internal static GoEncoderTriggerMode? ResolveEncoderTriggerMode(LmiEncoderTriggerMode mode)
        {
            switch (mode)
            {
                case LmiEncoderTriggerMode.保持相机设置: return null;
                case LmiEncoderTriggerMode.跟踪后移: return GoEncoderTriggerMode.TrackReverse;
                case LmiEncoderTriggerMode.忽略后移: return GoEncoderTriggerMode.IgnoreReverse;
                case LmiEncoderTriggerMode.双向触发: return GoEncoderTriggerMode.Bidirectional;
                default: throw new ArgumentOutOfRangeException(nameof(mode), "编码器触发行为不正确。");
            }
        }
        internal static LmiEncoderTriggerMode ReadEncoderTriggerMode(GoEncoderTriggerMode mode)
        {
            if (mode == GoEncoderTriggerMode.TrackReverse) return LmiEncoderTriggerMode.跟踪后移;
            if (mode == GoEncoderTriggerMode.IgnoreReverse) return LmiEncoderTriggerMode.忽略后移;
            if (mode == GoEncoderTriggerMode.Bidirectional) return LmiEncoderTriggerMode.双向触发;
            throw new InvalidOperationException("设备编码器触发行为无法由当前界面表示。");
        }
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

        /// <summary>
        /// 初始化共享 SDK，按指定 IP 匹配直连或已由现场 Accelerator 加速的设备，建立控制连接并开启数据通道。
        /// 逐步记录当前操作，失败时附带 IP、步骤及原始错误；清理失败不能遮蔽最初的连接错误。
        /// </summary>
        /// <param name="ip">目标相机物理 IPv4 地址，或唯一的 SDK 通信 IPv4 地址；不得为空且不含网页端口，通常由上层校验后传入。</param>
        /// <exception cref="InvalidOperationException">SDK 初始化、设备查找、控制连接、兼容性检查或数据通道开启失败。</exception>
        /// <remarks>
        /// 调用方应使用未连接的实例并串行调用。本方法分配 GoSystem 及连接资源，成功后必须调用 Dispose；
        /// 失败时尝试释放已创建的资源。不会应用曝光、ROI、采集长度或开始采集。
        /// </remarks>
        public void Open(string ip)
        {
            string stage = "初始化 Zen 运行库";
            try
            {
                lock (sdkLock)
                {
                    if (!sdkReady)
                    {
                        KApiLib.Construct();
                        stage = "初始化 GoSDK 运行库";
                        GoSdkLib.Construct();
                        sdkReady = true;
                    }
                }
                stage = "创建设备发现系统";
                system = new GoSystem();
                stage = "按 IP 查找相机（含 Accelerator）";
                string connectionInfo;
                sensor = FindSensor(system, ip, out connectionInfo);
                stage = "建立相机控制连接";
                sensor.Connect();
                stage = "检查固件兼容性";
                if (!sensor.IsCompatible()) throw new InvalidOperationException("设备固件与当前 GoSDK 不兼容，请使用与该设备固件匹配的 SDK。");
                stage = "读取设备型号与固件";
                string model;
#pragma warning disable 618
                // 型号仅用于显示；旧设备无法提供该字段时保留原来的兼容行为。
                try { model = sensor.Model; } catch { model = "未提供型号"; }
#pragma warning restore 618
                Info = string.Format("{0}，固件 {1}，{2}", model, sensor.FirmwareVersion, connectionInfo);
                stage = "检查独立相机模式";
                if (sensor.HasBuddy())
                    throw new InvalidOperationException("该设备已配置 Buddy。请先在设备端确认独立 A/B 相机配置，避免将合成数据当作单头数据再次拼接。");
                stage = "打开相机数据通道";
                sensor.EnableData(true);
                address = ip;
            }
            catch (Exception cause)
            {
                Exception cleanupError = null;
                try { Dispose(); }
                catch (Exception ex) { cleanupError = ex; }
                throw BuildConnectionException(ip, stage, cause, cleanupError);
            }
        }

        /// <summary>
        /// 从设备发现快照中选择目标：先按加速设备的物理 IP 匹配，再按当前通信 IP 匹配。
        /// 物理 IP 优先可区分同一加速电脑托管的多台相机，任何同级匹配歧义均报错，禁止随意取第一台。
        /// </summary>
        /// <param name="requestedIp">调用方已规范化的目标 IPv4 地址，不允许为空；本方法仅比较地址，不执行网络发现。</param>
        /// <param name="entries">本次发现的设备快照数组，不允许为 null 或含 null 元素；允许空数组，调用期间不得修改。</param>
        /// <returns>唯一匹配项在 entries 中的索引；未找到匹配项时为 -1。</returns>
        /// <exception cref="ArgumentException">目标地址为空，或数组包含空元素。</exception>
        /// <exception cref="ArgumentNullException">entries 为 null。</exception>
        /// <exception cref="InvalidOperationException">多项加速物理地址或多项通信地址同时匹配，无法安全识别目标。</exception>
        /// <remarks>不修改数组或相机，不分配原生资源；可对不同且未被并发修改的快照独立调用。</remarks>
        internal static int SelectSensorIndex(string requestedIp, LmiDiscoveryEntry[] entries)
        {
            if (string.IsNullOrWhiteSpace(requestedIp)) throw new ArgumentException("目标相机地址不能为空。", nameof(requestedIp));
            if (entries == null) throw new ArgumentNullException(nameof(entries));
            int selected = -1;
            for (int i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                if (entry == null) throw new ArgumentException("设备发现快照不能包含空元素。", nameof(entries));
                if (!entry.IsAccelerated || entry.PhysicalAddress != requestedIp) continue;
                if (selected >= 0) throw new InvalidOperationException("多个 Accelerator 设备报告相同物理 IP " + requestedIp + "，请核对现场序列号和加速配置。");
                selected = i;
            }
            if (selected >= 0) return selected;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Address != requestedIp) continue;
                if (selected >= 0) throw new InvalidOperationException("通信 IP " + requestedIp + " 对应多个设备，请在相机 IP 中填写目标相机的物理 IP，不要仅填写共用的加速电脑 IP。");
                selected = i;
            }
            return selected;
        }

        /// <summary>
        /// 持有 GoSystem 状态锁读取发现列表，按物理 IP 或唯一通信 IP 选取目标，并返回其原有 SDK 对象。
        /// 使用发现报文已携带的控制、数据等端口，不以网页 8080 端口猜测 SDK 端口，不启动或接管 Accelerator。
        /// </summary>
        /// <param name="owner">已经创建并完成首次自动发现的 GoSystem，不允许为 null；必须在返回对象使用期间保持存活。</param>
        /// <param name="ip">物理相机或唯一通信目标的有效 IPv4 字符串，不得为空，也不应包含 URL 或端口。</param>
        /// <param name="connectionInfo">成功时输出序列号、通信地址及加速映射；失败时为空字符串。</param>
        /// <returns>由 owner 拥有的 GoSensor 借用引用；调用方不得单独释放，不会在本方法中建立控制连接。</returns>
        /// <exception cref="ArgumentNullException">owner 为 null。</exception>
        /// <exception cref="KException">IP 解析或读取 SDK 发现信息失败。</exception>
        /// <exception cref="InvalidOperationException">未发现目标或目标不唯一；未发现时保留 ErrorNotFound 原始状态及当前发现列表。</exception>
        /// <remarks>
        /// 状态锁保证设备列表和返回索引一致，并在所有路径释放；调用方仍应避免并发 Refresh 或 Dispose owner。
        /// 不修改设备 IP、端口或加速状态；仅在打开连接、独立参数读回时使用，不进入逐帧接收路径。
        /// </remarks>
        internal static GoSensor FindSensor(GoSystem owner, string ip, out string connectionInfo)
        {
            if (owner == null) throw new ArgumentNullException(nameof(owner));
            connectionInfo = string.Empty;
            string requestedIp = KIpAddress.Parse(ip).ToString();
            owner.LockState();
            try
            {
                var entries = new LmiDiscoveryEntry[checked((int)owner.SensorCount)];
                for (int i = 0; i < entries.Length; i++)
                {
                    GoSensor candidate = owner.GetSensor(i);
                    bool accelerated = candidate.AccelerationOpMode == GoDiscoveryOpMode.ACCELERATOR;
                    entries[i] = new LmiDiscoveryEntry { Id = candidate.Id, Address = candidate.Address().Address.ToString(),
                        IsAccelerated = accelerated, PhysicalAddress = accelerated ? candidate.AccelerationIpAddress.ToString() : null };
                }
                int index = SelectSensorIndex(requestedIp, entries);
                if (index < 0)
                {
                    string discovered = entries.Length == 0 ? "无设备" : string.Join("；", entries.Select(x =>
                        "序列号 " + x.Id + "，通信 IP " + x.Address + (x.IsAccelerated ? "，Accelerator 物理 IP " + x.PhysicalAddress : "")));
                    var original = new KException(KStatus.ErrorNotFound);
                    throw new InvalidOperationException(original.Message + "\r\nSDK 未找到目标设备 " + requestedIp + "；当前发现：" + discovered +
                        "。请确认现场检测电脑能发现目标 Accelerator；浏览器能打开 8080 网页并不代表 SDK 发现通信可达。", original);
                }
                var selected = entries[index];
                GoSensor result = owner.GetSensor(index);
                connectionInfo = "序列号 " + selected.Id + "，通信 IP " + selected.Address;
                if (selected.IsAccelerated)
                {
                    GoPortInfo ports = result.AccelerationPortInfo;
                    connectionInfo += "，Accelerator 物理 IP " + selected.PhysicalAddress + "；SDK 控制端口 " + ports.ControlPort +
                        "，数据端口 " + ports.DataPort + "，健康端口 " + ports.HealthPort + "，网页端口 " + ports.WebPort;
                }
                return result;
            }
            finally { owner.UnlockState(); }
        }

        /// <summary>
        /// 将连接阶段的异常转换为包含设备地址、步骤和中文排查方向的错误，完整保留 SDK 原始名称与编号。
        /// 仅根据状态码解释其含义，不将网络、设备占用或版本问题推断为已经确认的根因。
        /// </summary>
        /// <param name="ip">本次尝试连接的地址，允许为空；仅写入错误说明，不解析或修改网络配置。</param>
        /// <param name="stage">失败时正在执行的中文操作说明，允许为空；由 Open 在调用 SDK 前更新。</param>
        /// <param name="cause">最初的连接异常，不允许为空；作为返回异常的 InnerException 保留。</param>
        /// <param name="cleanupError">释放失败连接时的额外异常；无清理错误时为 null。非空时同时写入说明和 Data。</param>
        /// <returns>新建的连接异常；原始异常保持不变，额外清理异常可由 Data["CleanupException"] 取得。</returns>
        /// <exception cref="ArgumentNullException">cause 为空。</exception>
        /// <remarks>仅创建错误说明，不操作相机、文件或共享状态；可从不同线程独立调用。</remarks>
        internal static InvalidOperationException BuildConnectionException(string ip, string stage, Exception cause, Exception cleanupError)
        {
            if (cause == null) throw new ArgumentNullException(nameof(cause));
            string hint = string.Empty;
            var sdkError = cause as KException;
            if (sdkError != null)
            {
                switch ((int)sdkError.Status)
                {
                    case KStatus.ErrorNotFound:
                        hint = "SDK 未找到目标设备，请核对相机物理 IP 和设备发现通信；已接入 Accelerator 时还需能发现加速设备，网页 8080 端口不是 SDK 采集端口。";
                        break;
                    case KStatus.ErrorTimeout:
                    case KStatus.ErrorNetwork:
                        hint = "SDK 通信超时或网络资源异常，请核对网线、网卡、路由及防火墙是否允许相机 SDK 通信。";
                        break;
                    case KStatus.ErrorVersion:
                        hint = "SDK 报告版本不兼容，请核对设备固件与所用 GoSDK 版本。";
                        break;
                    case KStatus.ErrorBusy:
                        hint = "设备报告忙状态，请核对其他相机客户端及设备当前工作状态。";
                        break;
                    case KStatus.ErrorState:
                        hint = "当前状态不允许此操作，请结合失败步骤核对设备和连接状态。";
                        break;
                }
            }
            string message = "IP " + ip + "；步骤：" + stage + "；" + cause.Message;
            if (hint.Length != 0) message += "\r\n" + hint;
            if (cleanupError != null) message += "\r\n连接失败后的资源清理也发生错误：" + cleanupError.Message;
            var result = new InvalidOperationException(message, cause);
            if (cleanupError != null) result.Data["CleanupException"] = cleanupError;
            return result;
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

        /// <summary>
        /// 通过独立 GoSystem 重新发现并匹配同一物理相机，读取当前可由参数界面表示的硬件设置和 ROI 范围。
        /// 与 Open 共用直连/Accelerator 匹配逻辑，避免加速后地址变化导致参数读回再次出现 -999。
        /// </summary>
        /// <returns>新建的设备参数快照；只含硬件读数，由上层合并保留的软件参数，不自动保存参数文件。</returns>
        /// <exception cref="KException">SDK 发现、建立独立控制连接或读参数失败。</exception>
        /// <exception cref="InvalidOperationException">目标未发现或有歧义，或设备模式无法由当前参数组完整表示。</exception>
        /// <remarks>
        /// 需在 Open 成功且停止采集后串行调用；临时 GoSystem 及所属传感器在方法退出时释放。
        /// 不应用采集或 ROI 设置，不启用数据、不启动或停止相机，不提交原连接中可能残留的失败配置。
        /// </remarks>
        public LmiDeviceSettings ReadSettings()
        {
            // 使用独立的只读连接：避免旧 SDK 缓存，以及 getter 同步时提交此前失败的配置。
            // 不启用数据、不调用 Configure/Flush/Stop；此连接没有任何待提交的 setter。
            using (var reader = new GoSystem())
            {
                GoSensor source = FindSensor(reader, address, out _);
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
                    result.EncoderTriggerMode = ReadEncoderTriggerMode(setup.EncoderTriggerMode);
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
                var behavior = ResolveEncoderTriggerMode(p.EncoderTriggerMode);
                if (behavior.HasValue) setup.EncoderTriggerMode = behavior.Value;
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
