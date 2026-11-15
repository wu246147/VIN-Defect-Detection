using Camera;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Serialization;

internal static partial class Program
{
    private static string SettingsText(LmiSubParam value)
    {
        using (var writer = new StringWriter()) { new XmlSerializer(typeof(LmiSubParam)).Serialize(writer, value); return writer.ToString(); }
    }
    private static string ReadFailure(Action action)
    {
        try { action(); }
        catch (InvalidOperationException ex) { return ex.Message; }
        throw new Exception("Expected readback rejection");
    }
    private static void UiAction(LmiFormCamSet form, string name)
    {
        typeof(LmiFormCamSet).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, new object[] { null, EventArgs.Empty });
    }
    private static void ReadHardwareSettings()
    {
        var device = new Fake("A");
        device.Settings = device.ReadSettings();
        device.Settings.TriggerMode = LmiTriggerMode.编码器; device.Settings.FrameTriggerMode = LmiFrameTriggerMode.IO;
        device.Settings.InputIndex = 2; device.Settings.OutputGray = true;
        device.Settings.XSpacing = .015; device.Settings.YSpacing = .03; device.Settings.EncoderResolution = .002;
        device.Settings.EncoderTriggerMode = LmiEncoderTriggerMode.双向触发;
        device.Settings.FixedLength = .6;
        var cam = Camera(device); cam.ParamName = "123";
        cam.UpdateSettings(cam.Param, new LmiSubParam { CaptureRows = 12, StartOffset = 5, ImageOffset = 2, ImageRows = 8, ImageColumns = 120,
            TimeoutMs = 90000, FrameRate = 1777, InputIndex = 8, DepthRange = 15, HeightCenter = 22, AutoHeightCenter = false,
            CalibrationHeightCenter = 22, LinearCalibrationHeightCenter = 22, SetRoi = false, RoiBX = -123, RoiBZ = -99 });
        var binary = new byte[] { 1, 2, 3 }; var linear = new Calib();
        cam.Calibration = binary; cam.Calib = linear;
        Check(cam.Open(), cam.ErrMsg);
        string before = SettingsText(cam.SubParam); calls.Clear();
        var result = cam.ReadCurrentSettings(cam.Param.Clone(), cam.SubParam.Clone()); var s = result.Settings;
        Check(s.Exposure == 250 && s.XSpacing == .015 && s.YSpacing == .03 && s.EncoderResolution == .002 && s.CaptureRows == 15,
            "Hardware exposure/spacing/length incorrectly imported");
        Check(s.TriggerMode == LmiTriggerMode.编码器 && s.EncoderTriggerMode == LmiEncoderTriggerMode.双向触发 && s.FrameTriggerMode == LmiFrameTriggerMode.IO && s.InputIndex == 2 && s.OutputGray,
            "Hardware trigger/intensity incorrectly imported");
        Check(s.RoiAX == -11.582 && s.RoiAZ == -5.085 && s.RoiWidth == 23.305 && s.RoiHeight == 10.028 && s.RoiBX == -123 && s.RoiBZ == -99,
            "Single hardware ROI lost its values or overwrote inactive B origin");
        Check(s.StartOffset == 5 && s.ImageOffset == 2 && s.ImageRows == 8 && s.ImageColumns == 120 && s.TimeoutMs == 90000 && s.FrameRate == 1777,
            "Software crop/timeout or inactive time frequency overwritten");
        Check(s.DepthRange == 15 && s.HeightCenter == 22 && !s.AutoHeightCenter && !s.SetRoi && s.CalibrationHeightCenter == 22 && s.LinearCalibrationHeightCenter == 22,
            "Readback changed height mapping, calibration zero or hardware ROI write policy");
        Check(object.ReferenceEquals(binary, cam.Calibration) && object.ReferenceEquals(linear, cam.Calib), "Calibration objects changed on read");
        // 诊断日志允许持续写入；设备读回仍不能提前保存连接参数或参数组文件。
        string dataDirectory = Field<string>(cam, "dataPath");
        Check(SettingsText(cam.SubParam) == before && cam.ParamName == "123" && !File.Exists(Path.Combine(dataDirectory, "LmiParam.xml")) &&
            !Directory.Exists(Path.Combine(dataDirectory, "CamSet")), "Readback committed profile or parameter files prematurely");
        Check(calls.SequenceEqual(new[] { "A.read" }), "Readback configured, restarted, triggered or stopped a device");
        Check(object.ReferenceEquals(result.Limits[0], device.Settings.Limits), "Readback lost bounds from the same snapshot");
        cam.Close();
    }
    private static void ReadDualSettings()
    {
        var a = new Fake("A"); var b = new Fake("B");
        a.Settings = a.ReadSettings(); b.Settings = b.ReadSettings();
        b.Settings.RoiX = -12; b.Settings.RoiZ = -4;
        var cam = Camera(a, b); cam.SubParam.IsTwo = true;
        Check(cam.Open(), cam.ErrMsg); string before = SettingsText(cam.SubParam); calls.Clear();
        var result = cam.ReadCurrentSettings(cam.Param, cam.SubParam);
        Check(result.Settings.IsTwo && result.Settings.RoiAX == -11.582 && result.Settings.RoiBX == -12 && result.Settings.RoiBZ == -4 && result.Limits.Length == 2,
            "Dual origins or bounds merged incorrectly");
        Check(calls.SequenceEqual(new[] { "A.read", "B.read" }), "Dual readback issued unexpected commands");
        b.FailRead = true;
        Check(ReadFailure(() => cam.ReadCurrentSettings(cam.Param, cam.SubParam)).Contains("相机 B"), "B read error lacks device context");
        b.FailRead = false; b.Settings.Exposure = 251;
        Check(ReadFailure(() => cam.ReadCurrentSettings(cam.Param, cam.SubParam)).Contains("曝光"), "Different shared exposures accepted");
        b.Settings.Exposure = a.Settings.Exposure; b.Settings.FrameTriggerMode = LmiFrameTriggerMode.IO;
        Check(ReadFailure(() => cam.ReadCurrentSettings(cam.Param, cam.SubParam)).Contains("触发"), "Different shared trigger modes accepted");
        b.Settings.FrameTriggerMode = a.Settings.FrameTriggerMode; b.Settings.EncoderTriggerMode = LmiEncoderTriggerMode.双向触发;
        Check(ReadFailure(() => cam.ReadCurrentSettings(cam.Param, cam.SubParam)).Contains("触发"), "Different encoder behaviors accepted");
        b.Settings.EncoderTriggerMode = a.Settings.EncoderTriggerMode;
        b.Settings.FrameTriggerMode = a.Settings.FrameTriggerMode; b.Settings.RoiWidth = 20;
        Check(ReadFailure(() => cam.ReadCurrentSettings(cam.Param, cam.SubParam)).Contains("视野宽度"), "Different shared ROI sizes accepted");
        Check(SettingsText(cam.SubParam) == before, "Failed dual read partially overwrote current profile");
        cam.Close();
    }
    private static void ReadInvalidSettings()
    {
        var device = new Fake("A"); device.Settings = device.ReadSettings();
        var cam = Camera(device); Check(cam.Open(), cam.ErrMsg);
        foreach (double invalid in new[] { 0.0, -1, double.NaN, double.PositiveInfinity })
        {
            device.Settings.YSpacing = invalid;
            ReadFailure(() => cam.ReadCurrentSettings(cam.Param, cam.SubParam));
        }
        device.Settings.YSpacing = .02; device.Settings.FixedLength = double.MaxValue;
        ReadFailure(() => cam.ReadCurrentSettings(cam.Param, cam.SubParam));
        device.Settings.FixedLength = .04;
        var local = cam.SubParam.Clone(); local.StartOffset = 2;
        ReadFailure(() => cam.ReadCurrentSettings(cam.Param, local));
        device.Settings.FixedLength = .051; // 2.55 -> 3 rows; local crop remains untouched and requires user adjustment.
        local.StartOffset = 0; local.ImageRows = 8;
        var result = cam.ReadCurrentSettings(cam.Param, local);
        Check(result.Settings.CaptureRows == 3 && result.Settings.ImageRows == 8 && result.Info.Contains("取整") && result.Info.Contains("截取超出"),
            "Length rounding or preserved out-of-range local crop is not explained");
        device.Settings.TriggerMode = LmiTriggerMode.连续; device.Settings.FrameTriggerMode = LmiFrameTriggerMode.软触发;
        device.Settings.FrameRate = 4031.496; device.Settings.MaxFrameRateEnabled = true;
        device.Settings.YSpacing = .025; device.Settings.FixedLength = .1;
        local = cam.SubParam.Clone(); local.EncoderResolution = .007; local.EncoderTriggerMode = LmiEncoderTriggerMode.忽略后移; local.InputIndex = 4;
        result = cam.ReadCurrentSettings(cam.Param, local);
        Check(result.Settings.FrameRate == 4031.496 && result.Settings.YSpacing == .025 && result.Settings.CaptureRows == 4 &&
            result.Settings.EncoderResolution == .007 && result.Settings.EncoderTriggerMode == LmiEncoderTriggerMode.忽略后移 && result.Settings.InputIndex == 4 && result.Info.Contains("最大帧率"),
            "Time mode lost effective frequency or changed inactive encoder/IO values");
        Check(cam.SubParam.CaptureRows == 2 && cam.SubParam.FrameRate == 1000, "Readback modified original profile");
        cam.Close();
    }
    private static void ReadConnectionGuards()
    {
        var device = new Fake("A") { Block = true }; var cam = Camera(device);
        ReadFailure(() => cam.ReadCurrentSettings(cam.Param, cam.SubParam));
        Check(calls.Count == 0 && !cam.IsConnect, "Readback implicitly opened a camera");
        Check(cam.Open(), cam.ErrMsg); calls.Clear();
        var address = cam.Param.Clone(); address.Ip0 = "192.168.1.12";
        ReadFailure(() => cam.ReadCurrentSettings(address, cam.SubParam));
        var two = cam.SubParam.Clone(); two.IsTwo = true;
        ReadFailure(() => cam.ReadCurrentSettings(cam.Param, two));
        Check(calls.Count == 0, "Mismatch readback reconnected or read the wrong camera");
        Check(cam.Start(), cam.ErrMsg); calls.Clear();
        Check(ReadFailure(() => cam.ReadCurrentSettings(cam.Param, cam.SubParam)).Contains("停止采集"), "Acquiring readback not blocked");
        Check(calls.Count == 0 && cam.IsAcquiring, "Readback interrupted acquisition");
        cam.Close();
        var a = new Fake("A"); var b = new Fake("B"); cam = Camera(a, b); cam.SubParam.IsTwo = true; Check(cam.Open(), cam.ErrMsg);
        var single = cam.SubParam.Clone(); single.IsTwo = false;
        ReadFailure(() => cam.ReadCurrentSettings(cam.Param, single)); cam.Close();
    }
    private static void ReadSettingsUi()
    {
        foreach (string group in new[] { "默认", "123" })
        {
            var device = new Fake("A") { Block = true }; var cam = Camera(device);
            if (group != "默认") { cam.CopyParam("默认", group); cam.ParamName = group; }
            Check(cam.Save(), cam.ErrMsg);
            string path = Path.Combine(Field<string>(cam, "dataPath"), "CamSet", group, "LmiSubParam.xml");
            string saved = File.ReadAllText(path);
            using (var form = new LmiFormCamSet(cam))
            {
                form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
                var read = Field<Button>(form, "buttonReadSettings");
                Check(!read.Enabled && !string.IsNullOrWhiteSpace(Field<ToolTip>(form, "toolTip").GetToolTip(read)), "Disconnected read enabled or hover help absent");
                UiAction(form, "ConnectClick"); Check(read.Enabled, "Connected read button disabled");
                Field<NumericUpDown>(form, "timeout").Value = 12345;
                Field<NumericUpDown>(form, "heightCenter").Value = 42;
                Field<CheckBox>(form, "autoHeightCenter").Checked = false;
                calls.Clear(); read.PerformClick();
                Check(Field<NumericUpDown>(form, "exposure").Value == 250 && Field<RadioButton>(form, "sequentialStart").Checked &&
                    Field<NumericUpDown>(form, "roiAX").Value == -11.582m && !Field<CheckBox>(form, "setRoi").Checked, "Readback UI did not populate hardware values");
                Check(Field<NumericUpDown>(form, "timeout").Value == 12345 && Field<NumericUpDown>(form, "heightCenter").Value == 42 &&
                    !Field<CheckBox>(form, "autoHeightCenter").Checked, "Readback UI discarded unsaved local software edits");
                Check(cam.SubParam.Exposure == 100 && File.ReadAllText(path) == saved && Field<bool>(form, "dirty") && Field<bool>(form, "pendingEdit"),
                    "Reading silently saved or cleared the pending edit state");
                Check(calls.SequenceEqual(new[] { "A.read" }), "Read UI changed device settings");
                UiAction(form, "SaveSettingsClick");
                Check(cam.SubParam.Exposure == 250 && cam.SubParam.TimeoutMs == 12345 && !Field<bool>(form, "dirty") && !Field<bool>(form, "pendingEdit"), "Read result not saved to current group");
                var loaded = new LmiCam(() => new Fake("load"), Field<string>(cam, "dataPath"));
                Check(loaded.Load(), loaded.ErrMsg); loaded.ParamName = group;
                Check(loaded.SubParam.Exposure == 250 && loaded.SubParam.HeightCenter == 42 && loaded.SubParam.FrameTriggerMode == LmiFrameTriggerMode.顺序,
                    "Saved readback lost after reload");
                if (group == "123") { loaded.ParamName = "默认"; Check(loaded.SubParam.Exposure == 100, "Read result overwrote another group"); }
                Check(calls.SequenceEqual(new[] { "A.read" }), "Saving readback wrote device configuration");
                UiAction(form, "StartClick"); Check(cam.IsAcquiring && !read.Enabled, "Read remains enabled during acquisition");
                UiAction(form, "StopClick"); Check(read.Enabled, "Read not re-enabled after stop");
                UiAction(form, "DisconnectClick"); Check(!read.Enabled && Field<Label>(form, "roiWidthMax").Text == "—", "Disconnect retains readback state");
            }
            cam.Close();
        }
    }
    private static void ReadSettingsUiFailure()
    {
        var a = new Fake("A"); var b = new Fake("B"); b.Settings = b.ReadSettings();
        var cam = Camera(a, b); cam.SubParam.IsTwo = true; Check(cam.Open(), cam.ErrMsg);
        using (var form = new LmiFormCamSet(cam))
        {
            form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
            Field<NumericUpDown>(form, "exposure").Value = 123;
            string original = SettingsText(Field<LmiSubParam>(form, "editingSettings"));
            b.FailRead = true; UiAction(form, "ReadSettingsClick");
            Check(SettingsText(Field<LmiSubParam>(form, "editingSettings")) == original && Field<TextBox>(form, "log").Text.Contains("相机 B"), "B failure partially changed UI");
            b.FailRead = false; b.Settings.Exposure = 251; UiAction(form, "ReadSettingsClick");
            Check(SettingsText(Field<LmiSubParam>(form, "editingSettings")) == original && Field<NumericUpDown>(form, "exposure").Value == 123,
                "Dual conflict replaced edited controls");
            b.Settings.Exposure = 250; var local = Field<LmiSubParam>(form, "editingSettings"); local.IsTwo = false;
            UiAction(form, "ReadSettingsClick"); Check(SettingsText(Field<LmiSubParam>(form, "editingSettings")) == SettingsText(local), "Mode mismatch changed edit values");
        }
        cam.Close();
        a = new Fake("A"); a.Settings = a.ReadSettings(); a.Settings.Exposure = 1e15;
        cam = Camera(a); Check(cam.Open(), cam.ErrMsg);
        using (var form = new LmiFormCamSet(cam))
        {
            UiAction(form, "OnFormLoad"); string original = SettingsText(Field<LmiSubParam>(form, "editingSettings"));
            UiAction(form, "ReadSettingsClick");
            Check(SettingsText(Field<LmiSubParam>(form, "editingSettings")) == original && Field<NumericUpDown>(form, "exposure").Value == 100 &&
                Field<TextBox>(form, "log").Text.Contains("界面可表示"), "Unsupported UI numeric range partially clamped or filled controls");
        }
        cam.Close();
    }
}
