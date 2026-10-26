using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Camera
{
    public sealed class LmiCam : ICam
    {
        private sealed class Profile
        {
            public LmiSubParam Param = new LmiSubParam();
            public byte[] Calibration;
            public Calib Calib;
        }
        private readonly object gate = new object();
        private readonly Dictionary<string, Profile> profiles = new Dictionary<string, Profile>();
        private readonly Func<ILmiDevice> createDevice;
        private readonly string dataPath;
        private readonly ILmiDevice[] devices = new ILmiDevice[2];
        private string connectedA, connectedB, paramName = "默认";
        private CancellationTokenSource cancellation;
        private Task acquisition;
        private volatile int camFinish, imageFinish;
        private volatile bool acquiring;
        private LmiFrame[] frames = new LmiFrame[2];
        private LmiFrame[] absoluteFrames = new LmiFrame[2];
        public string HeightInfo { get; private set; } = string.Empty;
        private int[] merged32;
        private ushort[] merged16;
        private LmiSubParam capturedParam;
        private string error = string.Empty;

        public LmiCam() : this(() => new LmiDevice(), Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data")) { }
        internal LmiCam(Func<ILmiDevice> factory, string path)
        {
            createDevice = factory;
            dataPath = path;
            profiles.Add(paramName, new Profile());
        }

        public LmiParam Param { get; set; } = new LmiParam();
        public LmiSubParam SubParam { get { return profiles[paramName].Param; } }
        public bool IsConnect { get { return devices[0] != null; } }
        public bool IsAcquiring { get { return acquiring; } }
        public string DeviceInfo { get { return string.Join("；", devices.Where(x => x != null).Select(x => x.Info)); } }
        internal LmiRoiLimits ReadRoiLimits(int index)
        {
            lock (gate)
            {
                if (acquiring || index < 0 || index >= devices.Length || devices[index] == null) return null;
                return devices[index].ReadRoiLimits();
            }
        }
        internal LmiReadResult ReadCurrentSettings(LmiParam connection, LmiSubParam local)
        {
            lock (gate)
            {
                if (acquiring) throw new InvalidOperationException("请先停止采集再读取相机参数。");
                if (!IsConnect || (local.IsTwo && devices[1] == null)) throw new InvalidOperationException("请先连接当前模式需要的 A/B 相机。");
                if (connectedA != connection.Ip0 || (local.IsTwo && connectedB != connection.Ip1) || (!local.IsTwo && devices[1] != null))
                    throw new InvalidOperationException("界面 IP 或单双相机模式与连接不一致，请先重新连接。");
                var snapshots = new LmiDeviceSettings[local.IsTwo ? 2 : 1];
                for (int i = 0; i < snapshots.Length; i++)
                {
                    try { snapshots[i] = devices[i].ReadSettings(); ValidateReadSettings(snapshots[i]); }
                    catch (Exception ex) { throw new InvalidOperationException("相机 " + (i == 0 ? "A" : "B") + " 参数读取失败：" + ex.Message, ex); }
                }
                var a = snapshots[0];
                if (snapshots.Length == 2) CheckReadCompatibility(a, snapshots[1]);
                var result = local.Clone();
                result.OutputGray = a.OutputGray; result.TriggerMode = a.TriggerMode; result.FrameTriggerMode = a.FrameTriggerMode;
                result.Exposure = a.Exposure; result.XSpacing = a.XSpacing; result.YSpacing = a.YSpacing;
                if (a.TriggerMode == LmiTriggerMode.编码器) result.EncoderResolution = a.EncoderResolution;
                else result.FrameRate = a.FrameRate;
                if (a.FrameTriggerMode == LmiFrameTriggerMode.IO) result.InputIndex = a.InputIndex;
                result.RoiWidth = a.RoiWidth; result.RoiHeight = a.RoiHeight; result.RoiAX = a.RoiX; result.RoiAZ = a.RoiZ;
                if (snapshots.Length == 2) { result.RoiBX = snapshots[1].RoiX; result.RoiBZ = snapshots[1].RoiZ; }
                double totalRows = Math.Round(a.FixedLength / a.YSpacing, MidpointRounding.AwayFromZero);
                if (totalRows > int.MaxValue || totalRows <= local.StartOffset)
                    throw new InvalidOperationException("设备固定长度不足以容纳本地开始偏移，或换算行数超出范围；参数组未覆盖。");
                result.CaptureRows = (int)totalRows - local.StartOffset;
                var notes = new List<string> { "已读取设备硬件参数；请点击“保存参数”保留到当前组。软件截取、超时、深度刻度、零位、标定和硬件 ROI 写入开关已保留。" };
                if ((long)result.ImageOffset + result.ImageRows > result.CaptureRows)
                    notes.Add("设备采集长度为 " + result.CaptureRows + " 行，本地图像截取超出此长度，请调整图像起点/高度后保存或采集。");
                if (Math.Abs(totalRows * a.YSpacing - a.FixedLength) > 1e-8)
                    notes.Add("固定长度 " + a.FixedLength.ToString("G8") + " mm 已按 Y 间距换算为整数行，存在不足一行的取整。");
                if (snapshots.Any(x => x.MaxFrameRateEnabled)) notes.Add("设备启用了最大帧率，已读回当前最大频率；本界面再次应用时将按该数值设置固定频率。");
                return new LmiReadResult { Settings = result, Limits = snapshots.Select(x => x.Limits).ToArray(), Info = string.Join("\r\n", notes) };
            }
        }
        private static void ValidateReadSettings(LmiDeviceSettings s)
        {
            if (s == null) throw new InvalidOperationException("设备没有返回参数。");
            foreach (double value in new[] { s.Exposure, s.XSpacing, s.YSpacing, s.FixedLength, s.RoiWidth, s.RoiHeight,
                s.TriggerMode == LmiTriggerMode.编码器 ? s.EncoderResolution : s.FrameRate })
                if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0) throw new InvalidOperationException("设备返回的曝光、间距、频率、运动速度或尺寸无效，无法换算到参数组。");
            if (!Enum.IsDefined(typeof(LmiTriggerMode), s.TriggerMode) || !Enum.IsDefined(typeof(LmiFrameTriggerMode), s.FrameTriggerMode) || s.InputIndex < 0 ||
                double.IsNaN(s.RoiX) || double.IsInfinity(s.RoiX) || double.IsNaN(s.RoiZ) || double.IsInfinity(s.RoiZ))
                throw new InvalidOperationException("设备返回的触发或 ROI 起点无效。");
        }
        private static void CheckReadCompatibility(LmiDeviceSettings a, LmiDeviceSettings b)
        {
            if (a.TriggerMode != b.TriggerMode || a.FrameTriggerMode != b.FrameTriggerMode || a.OutputGray != b.OutputGray ||
                a.FrameTriggerMode == LmiFrameTriggerMode.IO && a.InputIndex != b.InputIndex)
                throw new InvalidOperationException("A/B 触发方式、灰度输出或输入索引不同，当前参数组共用这些参数，未覆盖原参数。");
            var shared = new[] {
                new { Name = "曝光", A = a.Exposure, B = b.Exposure }, new { Name = "X 间距", A = a.XSpacing, B = b.XSpacing },
                new { Name = "Y 间距", A = a.YSpacing, B = b.YSpacing }, new { Name = "固定长度", A = a.FixedLength, B = b.FixedLength },
                new { Name = "X 视野宽度", A = a.RoiWidth, B = b.RoiWidth }, new { Name = "Z 测量范围", A = a.RoiHeight, B = b.RoiHeight },
                new { Name = a.TriggerMode == LmiTriggerMode.编码器 ? "编码器分辨率" : "连续频率",
                    A = a.TriggerMode == LmiTriggerMode.编码器 ? a.EncoderResolution : a.FrameRate,
                    B = b.TriggerMode == LmiTriggerMode.编码器 ? b.EncoderResolution : b.FrameRate } };
            foreach (var item in shared)
                if (Math.Abs(item.A - item.B) > 1e-8 * Math.Max(1, Math.Max(Math.Abs(item.A), Math.Abs(item.B))))
                    throw new InvalidOperationException("A/B 的" + item.Name + "不一致（" + item.A.ToString("G8") + " / " + item.B.ToString("G8") + "），当前参数组共用此项，未覆盖原参数。");
        }
        public string ErrMsg { get { return error; } }
        public event Action<string> ErrStr;
        public int CamFinish { get { return camFinish; } }
        public int ImageFinish { get { return imageFinish; } }
        public bool IsTwo { get { return (capturedParam ?? SubParam).IsTwo; } }
        public bool IsOutPutGray { get { return (capturedParam ?? SubParam).OutputGray; } }
        public int ImageWidth { get { return frames[0] == null ? SubParam.ImageColumns : frames[0].Width; } }
        public int ImageHeight { get { return frames[0] == null ? SubParam.ImageRows : frames[0].Height; } }
        public double XInterval { get { return frames[0] == null ? SubParam.XSpacing : frames[0].XInterval; } }
        public double YInterval { get { return frames[0] == null ? SubParam.YSpacing : frames[0].YInterval; } }
        public double DepthKen { get { return (capturedParam ?? SubParam).DepthRange; } }
        public byte[] Calibration
        {
            get { return profiles[paramName].Calibration; }
            set { profiles[paramName].Calibration = value; if (value != null) SubParam.CalibrationHeightCenter = SubParam.HeightCenter; }
        }
        public Calib Calib
        {
            get { return profiles[paramName].Calib; }
            set { profiles[paramName].Calib = value; if (value != null) SubParam.LinearCalibrationHeightCenter = SubParam.HeightCenter; }
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name != name.Trim() || name == "." || name == ".." || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.EndsWith("."))
                throw new ArgumentException("参数名称为空或包含无效路径字符。");
        }
        public string ParamName
        {
            get { return paramName; }
            set
            {
                lock (gate)
                {
                    ValidateName(value);
                    if (value == paramName) return;
                    if (!StopCore()) throw new InvalidOperationException(ErrMsg);
                    if (!profiles.ContainsKey(value)) profiles.Add(value, new Profile());
                    paramName = value;
                    ClearDataCore();
                }
            }
        }
        public string[] GetParamNames() { lock (gate) return profiles.Keys.OrderBy(x => x).ToArray(); }
        public bool IsExistParamName(string name) { lock (gate) return name != null && profiles.ContainsKey(name); }
        public void CopyParam(string source, string target)
        {
            lock (gate)
            {
                ValidateName(target);
                if (acquiring) throw new InvalidOperationException("请先停止采集再复制参数。");
                Profile p;
                if (!profiles.TryGetValue(source, out p)) throw new ArgumentException("源相机参数不存在。");
                profiles[target] = new Profile { Param = p.Param.Clone(), Calibration = p.Calibration == null ? null : (byte[])p.Calibration.Clone(), Calib = p.Calib == null ? null : p.Calib.Clone() };
                if (target == paramName) ClearDataCore();
            }
        }
        public void UpdateSettings(LmiParam connection, LmiSubParam settings)
        {
            lock (gate)
            {
                if (acquiring) throw new InvalidOperationException("请先停止采集再修改参数。");
                settings.Validate(); connection.Validate(settings.IsTwo);
                Param = connection.Clone(); profiles[paramName].Param = settings.Clone(); ClearDataCore();
            }
        }
        private bool Fail(string message)
        {
            error = message;
            // 订阅者异常不能破坏设备清理或采集状态。
            try { ErrStr?.Invoke(message); } catch { }
            return false;
        }

        public bool Load()
        {
            lock (gate)
            {
                if (acquiring) return Fail("采集中不能加载相机参数。");
                try
                {
                    var connection = ReadXml<LmiParam>(Path.Combine(dataPath, "LmiParam.xml")) ?? new LmiParam();
                    var loaded = new Dictionary<string, Profile>();
                    string directory = Path.Combine(dataPath, "CamSet");
                    if (Directory.Exists(directory))
                    {
                        foreach (string path in Directory.GetDirectories(directory))
                        {
                            string name = Path.GetFileName(path); ValidateName(name);
                            var profile = new Profile { Param = ReadXml<LmiSubParam>(Path.Combine(path, "LmiSubParam.xml")) ?? new LmiSubParam() };
                            profile.Param.Validate();
                            profile.Calibration = ReadBackup(Path.Combine(path, "LmiCalibration.bin"), ReadCalibration);
                            profile.Calib = ReadBackup(Path.Combine(path, "LmiCalib.lin"), file =>
                            {
                                using (var stream = File.OpenRead(file)) return (Calib)new BinaryFormatter().Deserialize(stream);
                            });
                            loaded.Add(name, profile);
                        }
                    }
                    if (!loaded.ContainsKey(paramName)) loaded.Add(paramName, new Profile());
                    connection.Validate(loaded.Values.Any(x => x.Param.IsTwo));
                    Param = connection; profiles.Clear();
                    foreach (var item in loaded) profiles.Add(item.Key, item.Value);
                    ClearDataCore(); error = string.Empty; return true;
                }
                catch (Exception ex) { return Fail("LMI 参数加载失败：" + ex.Message); }
            }
        }

        private static string BackupName(string file) { return Path.Combine(Path.GetDirectoryName(file), Path.GetFileNameWithoutExtension(file) + "_bak" + Path.GetExtension(file)); }
        private static T ReadBackup<T>(string file, Func<string, T> read) where T : class
        {
            string backup = BackupName(file);
            if (!File.Exists(file) && !File.Exists(backup)) return null;
            try { return read(file); }
            catch
            {
                if (!File.Exists(backup)) throw;
                T restored = read(backup);
                File.Copy(backup, file, true);
                return restored;
            }
        }
        private static T ReadXml<T>(string file) where T : class
        {
            return ReadBackup(file, path => { using (var stream = File.OpenRead(path)) return (T)new XmlSerializer(typeof(T)).Deserialize(stream); });
        }
        private static byte[] ReadCalibration(string file)
        {
            byte[] bytes = File.ReadAllBytes(file);
            if (bytes.Length <= 4) throw new InvalidDataException("LMI 标定文件长度异常。");
            byte[] content = bytes.Take(bytes.Length - 4).ToArray();
            using (var md5 = MD5.Create())
                if (!md5.ComputeHash(content).Skip(12).SequenceEqual(bytes.Skip(bytes.Length - 4))) throw new InvalidDataException("LMI 标定文件校验失败。");
            return content;
        }
        private static void WriteFile(string file, Action<Stream> write)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            string temporary = file + ".tmp";
            try
            {
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write)) { write(stream); stream.Flush(true); }
                if (File.Exists(file)) File.Replace(temporary, file, BackupName(file), true);
                else { File.Move(temporary, file); File.Copy(file, BackupName(file), true); }
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
        public bool Save()
        {
            lock (gate)
            {
                if (acquiring) return Fail("请先停止采集再保存参数。");
                try
                {
                    Param.Validate(profiles.Values.Any(x => x.Param.IsTwo));
                    foreach (var p in profiles.Values) p.Param.Validate();
                    WriteFile(Path.Combine(dataPath, "LmiParam.xml"), s => new XmlSerializer(typeof(LmiParam)).Serialize(s, Param));
                    foreach (var item in profiles)
                    {
                        string path = Path.Combine(dataPath, "CamSet", item.Key);
                        WriteFile(Path.Combine(path, "LmiSubParam.xml"), s => new XmlSerializer(typeof(LmiSubParam)).Serialize(s, item.Value.Param));
                        if (item.Value.Calibration != null)
                            WriteFile(Path.Combine(path, "LmiCalibration.bin"), s =>
                            {
                                byte[] bytes = item.Value.Calibration;
                                s.Write(bytes, 0, bytes.Length);
                                using (var md5 = MD5.Create()) { byte[] hash = md5.ComputeHash(bytes); s.Write(hash, 12, 4); }
                            });
                        if (item.Value.Calib != null)
                            WriteFile(Path.Combine(path, "LmiCalib.lin"), s => new BinaryFormatter().Serialize(s, item.Value.Calib));
                    }
                    error = string.Empty; return true;
                }
                catch (Exception ex) { return Fail("LMI 参数保存失败：" + ex.Message); }
            }
        }

        public bool Open()
        {
            lock (gate)
            {
                if (!CloseCore()) return false;
                return OpenCore();
            }
        }
        private bool OpenCore()
        {
            try
            {
                SubParam.Validate(); Param.Validate(SubParam.IsTwo);
                devices[0] = createDevice(); devices[0].Open(Param.Ip0); connectedA = Param.Ip0;
                if (SubParam.IsTwo) { devices[1] = createDevice(); devices[1].Open(Param.Ip1); connectedB = Param.Ip1; }
                error = string.Empty; return true;
            }
            catch (Exception ex) { DisposeDevices(); return Fail("LMI 相机连接失败：" + ex.Message); }
        }
        private void DisposeDevices()
        {
            for (int i = 0; i < devices.Length; i++)
            {
                try { devices[i]?.Dispose(); }
                catch (Exception ex) { Fail("LMI 相机释放失败：" + ex.Message); }
                finally { devices[i] = null; }
            }
            connectedA = connectedB = null;
        }
        public bool Close() { lock (gate) return CloseCore(); }
        private bool CloseCore()
        {
            if (!StopCore()) return false;
            DisposeDevices(); ClearDataCore(); return true;
        }
        public bool InitSet()
        {
            lock (gate)
            {
                if (acquiring) return Fail("请先停止采集再应用参数。");
                return ConfigureCore(SubParam.Clone());
            }
        }
        private bool ConfigureCore(LmiSubParam p)
        {
            try
            {
                p.Validate(); Param.Validate(p.IsTwo);
                if (!IsConnect) throw new InvalidOperationException("请先连接相机。");
                // 车型切换可能改变单双相机或 IP，重新建立所需连接。
                if (connectedA != Param.Ip0 || (p.IsTwo && (devices[1] == null || connectedB != Param.Ip1)) || (!p.IsTwo && devices[1] != null))
                {
                    DisposeDevices();
                    if (!OpenCore()) return false;
                }
                for (int i = 0; i < (p.IsTwo ? 2 : 1); i++)
                {
                    try { devices[i].Configure(p, i); }
                    catch (Exception ex) { throw new InvalidOperationException("相机 " + (i == 0 ? "A" : "B") + " 参数设置失败：" + ex.Message, ex); }
                }
                return true;
            }
            catch (Exception ex) { StopDevices(); return Fail(ex.Message); }
        }
        private void ClearDataCore()
        {
            frames = new LmiFrame[2]; absoluteFrames = new LmiFrame[2]; HeightInfo = string.Empty;
            merged32 = null; merged16 = null; capturedParam = null; camFinish = 0; imageFinish = 0;
        }
        public void ClearData()
        {
            lock (gate) { if (!StopCore()) throw new InvalidOperationException(ErrMsg); ClearDataCore(); }
        }
        public bool Start() { return StartCore(SubParam.FrameTriggerMode, SubParam.StartOffset, SubParam.ImageOffset); }
        public bool Start(bool ioStart, int startOffset, int imageOffset)
        { return StartCore(ioStart ? LmiFrameTriggerMode.IO : LmiFrameTriggerMode.软触发, startOffset, imageOffset); }
        private bool StartCore(LmiFrameTriggerMode frameTrigger, int startOffset, int imageOffset)
        {
            lock (gate)
            {
                if (acquiring || (acquisition != null && !acquisition.IsCompleted)) return Fail("上一轮 LMI 采集尚未结束。");
                cancellation?.Dispose(); cancellation = new CancellationTokenSource();
                ClearDataCore(); error = string.Empty;
                var p = SubParam.Clone(); p.FrameTriggerMode = frameTrigger; p.StartOffset = startOffset; p.ImageOffset = imageOffset;
                if (!ConfigureCore(p)) { camFinish = -1; imageFinish = -1; return false; }
                try
                {
                    // 只有软触发发送帧开始命令；顺序和 IO 模式只启动设备。
                    for (int i = 0; i < (p.IsTwo ? 2 : 1); i++) devices[i].Arm();
                    if (p.FrameTriggerMode == LmiFrameTriggerMode.软触发)
                        for (int i = 0; i < (p.IsTwo ? 2 : 1); i++) devices[i].Trigger();
                    capturedParam = p; acquiring = true;
                    byte[] calibration = Calibration == null ? null : (byte[])Calibration.Clone();
                    Calib calib = Calib == null ? null : Calib.Clone();
                    Profile profile = profiles[paramName];
                    acquisition = Task.Run(() => Capture(p, profile, calibration, calib, cancellation.Token));
                    return true;
                }
                catch (Exception ex) { StopDevices(); acquiring = false; camFinish = -1; imageFinish = -1; return Fail("LMI 开始失败：" + ex.Message); }
            }
        }
        private void Capture(LmiSubParam p, Profile profile, byte[] calibration, Calib calib, CancellationToken token)
        {
            try
            {
                var tasks = Enumerable.Range(0, p.IsTwo ? 2 : 1).Select(i => Task.Run(() =>
                {
                    try { return devices[i].Receive(p, token); }
                    catch { cancellation.Cancel(); throw; }
                })).ToArray();
                try { Task.WaitAll(tasks); }
                catch (AggregateException ex)
                {
                    Exception cause = ex.Flatten().InnerExceptions.FirstOrDefault(e => !(e is OperationCanceledException));
                    if (cause != null) throw cause;
                    throw new OperationCanceledException(token);
                }
                token.ThrowIfCancellationRequested();
                string stopError = StopDevices();
                if (stopError != null) throw new InvalidOperationException(stopError);
                var result = new LmiFrame[2]; for (int i = 0; i < tasks.Length; i++) result[i] = tasks[i].Result;
                if (p.IsTwo && (result[0].Width != result[1].Width || result[0].Height != result[1].Height ||
                    Math.Abs(result[0].XInterval - result[1].XInterval) > 1e-9 || Math.Abs(result[0].YInterval - result[1].YInterval) > 1e-9))
                    throw new InvalidOperationException("A/B 图像尺寸或实际分辨率不同，不能进行标定拼接。");
                double min, max;
                LmiFrame.HeightBounds(result, out min, out max);
                if (p.AutoHeightCenter) p.HeightCenter = LmiFrame.ResolveHeightCenter(result, p.DepthRange);
                var centered = new LmiFrame[2];
                for (int i = 0; i < tasks.Length; i++) centered[i] = result[i].WithHeightCenter(p.HeightCenter, p.DepthScale);
                token.ThrowIfCancellationRequested();
                if (p.AutoHeightCenter)
                {
                    // 只确定一次并保存在当前参数组；由界面的“保存参数”持久化。
                    p.AutoHeightCenter = false;
                    profile.Param.HeightCenter = p.HeightCenter; profile.Param.AutoHeightCenter = false;
                }
                HeightInfo = string.Format("原始 Z：{0:F5}～{1:F5} mm；固定高度零位：{2:F5} mm；图像 Z：{3:F5}～{4:F5} mm。",
                    min, max, p.HeightCenter, min - p.HeightCenter, max - p.HeightCenter);
                absoluteFrames = result; frames = centered;
                camFinish = 1; // 所有旧接口一致使用固定零位后的 10 nm 高度，不改变旧算法或深度刻度。
                if (p.IsTwo)
                {
                    bool linear = calib != null && calib.Enable;
                    double calibrationCenter = linear ? p.LinearCalibrationHeightCenter : p.CalibrationHeightCenter;
                    if ((linear || calibration != null) && Math.Abs(calibrationCenter - p.HeightCenter) > 0.000005)
                        throw new InvalidOperationException("高度零位已改变，请重新进行 LMI 双相机标定；原标定文件已保留。");
                    int rc;
                    if (calib != null && calib.Enable)
                        rc = PointAndPointMerge(centered[0].Heights, centered[1].Heights, ImageWidth, ImageHeight, p.DepthScale, calib, out merged16);
                    else
                    {
                        if (calibration == null) throw new InvalidOperationException("当前 LMI 双相机参数尚未标定，请打开标定界面。");
                        rc = PointAndPointMerge(centered[0].Heights, centered[1].Heights, ImageWidth, ImageHeight, XInterval, YInterval, calibration, out merged32);
                    }
                    if (rc != 0) throw new InvalidOperationException("LMI 图像拼接失败：" + ComCamFun.GetMergeErr(rc));
                }
                token.ThrowIfCancellationRequested(); imageFinish = 1;
            }
            catch (OperationCanceledException) { camFinish = -2; imageFinish = -1; Fail("LMI 采集已取消。"); }
            catch (Exception ex)
            {
                // 拼接失败仍保留完整的 A/B 原始图，可用于首次标定；主程序根据 ImageFinish 拦截检测。
                if (camFinish != 1) camFinish = -1;
                imageFinish = -1; Fail("LMI 采集/拼接失败：" + ex.Message);
            }
            finally
            {
                string stopError = StopDevices();
                if (stopError != null) { camFinish = -1; imageFinish = -1; Fail(stopError); }
                acquiring = false;
            }
        }
        private string StopDevices()
        {
            var errors = new List<string>();
            for (int i = 0; i < devices.Length; i++)
            {
                try { devices[i]?.Stop(); }
                catch (Exception ex) { errors.Add((i == 0 ? "A" : "B") + "：" + ex.Message); }
            }
            return errors.Count == 0 ? null : "LMI 停止失败 " + string.Join("；", errors);
        }
        public bool Stop() { lock (gate) return StopCore(); }
        private bool StopCore()
        {
            cancellation?.Cancel();
            if (acquisition != null && !acquisition.IsCompleted && !acquisition.Wait(10000))
                return Fail("LMI 接收线程未退出，暂不能重新开始或释放连接。");
            string stopError = StopDevices();
            if (stopError != null) return Fail(stopError);
            return true;
        }

        public int[] GetHeightImage(int index) { return camFinish == 1 && index >= 0 && index < 2 ? frames[index]?.Heights : null; }
        public int[] GetAbsoluteHeightImage(int index) { return camFinish == 1 && index >= 0 && index < 2 ? absoluteFrames[index]?.Heights : null; }
        public byte[] GetGrayImage(int index) { return camFinish == 1 && index >= 0 && index < 2 ? frames[index]?.Gray : null; }
        public HImage GetHeightHImage(int index) { return Int32ToHImage(GetHeightImage(index)); }
        public HImage GetGrayHImage(int index) { return ComCamFun.ByteToHImage(GetGrayImage(index), ImageWidth, ImageHeight); }
        public HImage Int32ToHImage(int[] data) { return ComCamFun.Int32ToHImage(data, ImageWidth, ImageHeight, DepthKen / ushort.MaxValue); }
        public HImage GetHeightPreviewImage(int index, bool color)
        {
            int[] data = index == 2 ? GetMergedHeightImage() : GetHeightImage(index);
            if (data == null) return null;
            ushort[] pixels = ComCamFun.Int32ToUInt16(data, DepthKen / ushort.MaxValue);
            ushort min = ushort.MaxValue, max = 0;
            foreach (ushort value in pixels)
            {
                if (value == 0) continue;
                min = Math.Min(min, value); max = Math.Max(max, value);
            }
            if (max == 0) throw new InvalidOperationException("没有可显示的有效高度，请检查高度零位和深度视野。");
            if (color)
            {
                // 恒高平面也应可见；避免旧 AutoScale 在 max == min 时除零。只处理 LMI 预览。
                ushort low = min == max && min > 1 ? (ushort)(min - 1) : min;
                ushort high = min == max && max < ushort.MaxValue ? (ushort)(max + 1) : max;
                return ComCamFun.UInt16ToColorHImage(pixels, ImageWidth, ImageHeight, low, high);
            }
            var gray = new byte[pixels.Length];
            for (int i = 0; i < gray.Length; i++)
                if (pixels[i] != 0) gray[i] = min == max ? (byte)128 : (byte)(1 + (pixels[i] - min) * 254 / (max - min));
            return ComCamFun.ByteToHImage(gray, ImageWidth, ImageHeight);
        }
        public HImage GetMergeHeightHImage()
        {
            if (imageFinish != 1) return null;
            if (!IsTwo) return GetHeightHImage(0);
            return merged16 != null ? ComCamFun.UInt16ToHImage(merged16, ImageWidth, ImageHeight) : Int32ToHImage(merged32);
        }
        public int[] GetMergedHeightImage()
        {
            if (imageFinish != 1) return null;
            if (!IsTwo) return GetHeightImage(0);
            return merged32 ?? ComCamFun.UInt16ToInt32(merged16, DepthKen / ushort.MaxValue);
        }
        public void ShowCamSetForm() { using (var form = new LmiFormCamSet(this)) form.ShowDialog(); }
        public void ShowCalibrationForm()
        {
            if (!Stop()) return;
            using (var form = new FormCalibration(this, false)) form.ShowDialog();
        }

        public int PointAndPointCalibration(int[] a, int[] b, int width, int height, double x, double y, out byte[] calibration)
        { return ComCamFun.PointAndPointCalibration(a, b, width, height, x, y, out calibration); }
        public int PointAndPointMerge(int[] a, int[] b, int width, int height, double x, double y, byte[] calibration, out int[] result)
        { return ComCamFun.PointAndPointMerge(a, b, width, height, x, y, calibration, out result); }
        public int PointAndPointMerge(IntPtr a, IntPtr b, int width, int height, double x, double y, byte[] calibration, IntPtr result)
        { return ComCamFun.PointAndPointMerge(a, b, width, height, x, y, calibration, result); }
        public int PointAndPointCalibration(int[] a, int[] b, int width, int height, double x, double y, double depthScale, out Calib calib)
        { return ComCamFun.PointAndPointCalibration(a, b, width, height, x, y, depthScale, out calib); }
        public int PointAndPointMerge(int[] a, int[] b, int width, int height, double depthScale, Calib calib, out ushort[] result)
        { return ComCamFun.PointAndPointMerge(a, b, width, height, depthScale, calib, out result); }
        public int PointAndPointMerge(int[] a, int[] b, int width, int height, double depthScale, Calib calib, out int[] result)
        { return ComCamFun.PointAndPointMerge(a, b, width, height, depthScale, calib, out result); }
        public int PointAndPointMerge(int[] a, int[] b, int width, int height, double depthScale, Calib calib, out HImage result)
        { return ComCamFun.PointAndPointMerge(a, b, width, height, depthScale, calib, out result); }
    }
}
