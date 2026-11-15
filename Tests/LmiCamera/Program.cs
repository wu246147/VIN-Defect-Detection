using Camera;
using HalconDotNet;
using Lmi3d.GoSdk;
using Lmi3d.GoSdk.Messages;
using Lmi3d.Zen;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;

internal static partial class Program
{
    private static int passed;
    private static readonly string root = Path.Combine(Path.GetTempPath(), "LmiCameraTests-" + Guid.NewGuid().ToString("N"));
    private static readonly List<string> calls = new List<string>();
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length > 0 && args[0] == "--native") { NativeSmoke(); return 0; }
            if (args.Length > 0 && args[0] == "--motor")
            {
                RunMotorTests();
                if (args.Length > 1) { Render(args[1], false); Render(Path.Combine(Path.GetDirectoryName(args[1]), "lmi-motor-ui-dual.png"), true); }
                Console.WriteLine("PASS: " + passed + " tests"); return 0;
            }
            Test("height units, invalid sentinel, negative values and large intermediates", HeightUnits);
            Test("ROI crop and height/gray alignment", Crop);
            Test("coordinate based X resampling", Resample);
            Test("absolute Z offset is centered without changing old quantizer or raw data", HeightMapping);
            Test("fixed shared center preserves A/B relative heights", SharedHeightCenter);
            Test("height center is chosen once, stays fixed and persists", FixedHeightCenter);
            Test("changed height center rejects stale calibration and retains calibration files", StaleHeightCalibration);
            Test("parameter validation", Validation);
            Test("legacy firmware uses sequential start; 5.3+ allows dedicated software trigger", LegacyFirmware);
            Test("profiles, copy, persistence, backup and brand isolation", Persistence);
            Test("existing LMI profiles load without inventing a default or importing other camera folders", ExistingLmiProfiles);
            Test("fresh/default/backup-only LMI profiles retain their intended initialization behavior", LmiProfileBootstrap);
            Test("encoder behavior maps all SDK modes, preserves old device settings and persists per profile", EncoderBehaviorSettings);
            Test("encoder behavior UI saves, reads back and reaches capture without being forced to track reverse", EncoderBehaviorUi);
            Test("single camera success, stale frame reset and repeat capture", Single);
            Test("both cameras armed before software triggers; initial calibration images retained", Dual);
            Test("IO start arms both devices without sending software triggers", IoStart);
            Test("three frame trigger modes preserve old XML and SDK firmware mappings", FrameTriggerPersistence);
            Test("single/dual frame start commands and immediate override match selected mode", FrameTriggerCapture);
            Test("three UI frame choices and parameter hover descriptions stay consistent", FrameTriggerUi);
            Test("mismatched dual resolutions cannot publish images", ResolutionMismatch);
            Test("B connection failure rolls back both devices", OpenFailure);
            Test("B start failure stops both and exposes no old image", StartFailure);
            Test("receive failure cancels other device; supports retry", ReceiveFailure);
            Test("stop cancels promptly and closes without disposing an active receiver", Stop);
            Test("profile switch changes required device count", Switch);
            Test("SDK native runtime loads and dataset disposes", NativeSmoke);
            Test("nonblack 16-bit PNG, color preview and intZip round trips", HeightImageFiles);
            Test("flat LMI plane remains visible and invalid pixels stay black", FlatHeightPreview);
            Test("default PNG export stays uint2 for every preview mode and A/B selection", DefaultHeightExport);
            Test("exported LMI PNG runs the unchanged legacy horizontal and vertical correction", HeightExportWithLegacyAdjust);
            Test("UI fields match single/dual, encoder/time and ROI settings", UiFields);
            Test("Active Area selects A/B limits without applying or losing ROI settings", RoiDeviceLayout);
            Test("readback imports hardware values while retaining software settings and calibration", ReadHardwareSettings);
            Test("dual readback preserves independent origins and rejects partial or incompatible results", ReadDualSettings);
            Test("readback rejects invalid values and reports rounded length and crop conflicts", ReadInvalidSettings);
            Test("readback requires matching connected idle cameras without reconnecting", ReadConnectionGuards);
            Test("read button stages current group, saves explicitly and follows connection/capture state", ReadSettingsUi);
            Test("failed read leaves all edited controls unchanged", ReadSettingsUiFailure);
            Test("stopping before UI poll preserves the resolved center when saving other settings", StopBeforeUiPoll);
            RunMotorTests();
            if (args.Length > 0)
            {
                Render(args[0], false);
                Render(Path.Combine(Path.GetDirectoryName(args[0]), Path.GetFileNameWithoutExtension(args[0]) + "-dual.png"), true);
            }
            Console.WriteLine("PASS: " + passed + " tests");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetType().FullName);
            Console.Error.WriteLine(ex.Message);
            if (ex.InnerException != null) { Console.Error.WriteLine(ex.InnerException.GetType().FullName); Console.Error.WriteLine(ex.InnerException.Message); }
            return 1;
        }
    }
    private static void Test(string name, Action action) { calls.Clear(); action(); passed++; Console.WriteLine("PASS " + name); }
    private static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    private static void Throws(Action action) { bool thrown = false; try { action(); } catch (ArgumentException) { thrown = true; } Check(thrown, "Expected validation failure"); }
    private static LmiCam Camera(params Fake[] devices)
    {
        var queue = new Queue<Fake>(devices);
        var cam = new LmiCam(() => queue.Dequeue(), Path.Combine(root, Guid.NewGuid().ToString("N")));
        cam.UpdateSettings(new LmiParam(), new LmiSubParam { CaptureRows = 2, ImageRows = 2, ImageColumns = 2, OutputGray = true });
        return cam;
    }
    private static void Wait(LmiCam cam)
    {
        var until = DateTime.UtcNow.AddSeconds(5);
        while (cam.IsAcquiring && DateTime.UtcNow < until) Thread.Sleep(5);
        Check(!cam.IsAcquiring, "Capture did not finish");
    }
    private static void HeightUnits()
    {
        var h = LmiFrame.ConvertHeights(new short[] { short.MinValue, -100, 0, 100, short.MaxValue }, 1000, -5000);
        Check(h.SequenceEqual(new[] { -1000000000, -510000, -500000, -490000, 2776700 }), "10 nm conversion incorrect");
        Check(LmiFrame.ConvertHeights(new short[] { 1 }, 1000000, 10000000)[0] == 1000100000, "Large offset intermediate overflow");
        Throws(() => LmiFrame.ConvertHeights(new short[] { 1 }, 0, 0));
    }
    private static void Crop()
    {
        var frame = new LmiFrame { Width = 3, Height = 4, XInterval = .1, YInterval = .2,
            Heights = Enumerable.Range(0, 12).ToArray(), Gray = Enumerable.Range(0, 12).Select(x => (byte)x).ToArray() };
        var p = new LmiSubParam { CaptureRows = 3, StartOffset = 1, ImageOffset = 1, ImageRows = 2, ImageColumns = 2, OutputGray = true };
        var result = frame.Crop(p);
        Check(result.Heights.SequenceEqual(new[] { 6, 7, 9, 10 }) && result.Gray.SequenceEqual(new byte[] { 6, 7, 9, 10 }), "Crop misaligned");
        p.ImageRows = 3; Throws(() => frame.Crop(p));
        p.ImageRows = 1; frame.Gray = null; Throws(() => frame.Crop(p));
    }
    private static void Resample()
    {
        var frame = new LmiFrame { Width = 5, Height = 2, XInterval = .01, YInterval = .02,
            Heights = new[] { 0, 1, -1000000000, 3, 4, 5, 6, 7, 8, 9 }, Gray = Enumerable.Range(0, 10).Select(x => (byte)x).ToArray() };
        var output = frame.ResampleX(.02);
        Check(output.Width == 3 && output.XInterval == .02 && output.YInterval == .02, "Resampling dimensions/scale");
        Check(output.Heights.SequenceEqual(new[] { 0, -1000000000, 4, 5, 7, 9 }) && output.Gray.SequenceEqual(new byte[] { 0, 2, 4, 5, 7, 9 }), "Resampling correspondence");
    }
    private static void Validation()
    {
        Throws(() => new LmiParam { Ip0 = "bad" }.Validate(false));
        Throws(() => new LmiParam { Ip1 = "192.168.1.10" }.Validate(true));
        Throws(() => new LmiSubParam { YSpacing = double.NaN }.Validate());
        Throws(() => new LmiSubParam { ImageOffset = 9999 }.Validate());
        Throws(() => new LmiSubParam { ImageColumns = int.MaxValue }.Validate());
        var cam = Camera(); Throws(() => cam.ParamName = "../outside");
    }
    private static void HeightMapping()
    {
        int[] absolute = { 9990000, 10000000, 10010000, LmiFrame.InvalidHeight };
        double scale = 12.0 / ushort.MaxValue;
        Check(ComCamFun.Int32ToUInt16(absolute, scale).All(x => x == 0), "Regression setup must reproduce black image");
        var frame = new LmiFrame { Width = 2, Height = 2, Heights = absolute };
        double center = LmiFrame.ResolveHeightCenter(new[] { frame }, 12);
        var mapped = frame.WithHeightCenter(center, scale);
        Check(center == 100 && mapped.Heights.SequenceEqual(new[] { -10000, 0, 10000, LmiFrame.InvalidHeight }), "Fixed center/unit mapping");
        Check(ComCamFun.Int32ToUInt16(mapped.Heights, scale).Count(x => x != 0) == 3, "Valid heights still became invalid");
        Check(absolute[0] == 9990000 && absolute[3] == LmiFrame.InvalidHeight, "Absolute data mutated");
        var negative = new LmiFrame { Width = 2, Height = 1, Heights = new[] { -10000000, -9990000 } };
        Check(LmiFrame.ResolveHeightCenter(new[] { negative }, 12) == -99.95, "Negative offset mapping");
    }
    private static void SharedHeightCenter()
    {
        var a = new LmiFrame { Width = 2, Height = 1, Heights = new[] { 10000000, 10001000 } };
        var b = new LmiFrame { Width = 2, Height = 1, Heights = new[] { 10100000, 10101000 } };
        double center = LmiFrame.ResolveHeightCenter(new[] { a, b }, 12);
        var aa = a.WithHeightCenter(center, 12.0 / ushort.MaxValue);
        var bb = b.WithHeightCenter(center, 12.0 / ushort.MaxValue);
        Check(bb.Heights[0] - aa.Heights[0] == 100000 && aa.Heights[1] - aa.Heights[0] == 1000, "A/B relation or local depth changed");
    }
    private static void FixedHeightCenter()
    {
        var device = new Fake("A") { Heights = new[] { 9990000, 10000000, 10010000, LmiFrame.InvalidHeight } };
        var cam = Camera(device); Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        Check(cam.CamFinish == 1 && cam.SubParam.HeightCenter == 100 && !cam.SubParam.AutoHeightCenter && cam.DepthKen == 12, cam.ErrMsg);
        Check(cam.GetAbsoluteHeightImage(0)[0] == 9990000 && cam.GetHeightImage(0)[0] == -10000, "Raw/project height contracts inconsistent");
        device.Heights = new[] { 10090000, 10100000, 10110000, LmiFrame.InvalidHeight };
        Check(cam.Start(), cam.ErrMsg); Wait(cam);
        Check(cam.SubParam.HeightCenter == 100 && cam.GetHeightImage(0)[1] == 100000, "Height was re-centered each frame");
        Check(cam.Save() && cam.Load(), cam.ErrMsg);
        Check(cam.SubParam.HeightCenter == 100 && !cam.SubParam.AutoHeightCenter, "Height center did not survive save/reload"); cam.Close();
        var manual = Camera(new Fake("A") { Heights = device.Heights }); manual.SubParam.AutoHeightCenter = false;
        Check(manual.Open() && manual.Start(), manual.ErrMsg); Wait(manual);
        Check(manual.CamFinish < 0 && manual.ErrMsg.Contains("高度零位"), "Out-of-range heights silently published a black image"); manual.Close();
    }
    private static void StaleHeightCalibration()
    {
        var a = new Fake("A") { Heights = new[] { 9990000, 10000000, 10010000, LmiFrame.InvalidHeight } };
        var b = new Fake("B") { Heights = (int[])a.Heights.Clone() };
        var cam = Camera(a, b); cam.SubParam.IsTwo = true; cam.Calibration = new byte[] { 1, 2, 3 };
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        Check(cam.CamFinish == 1 && cam.ImageFinish == -1 && cam.ErrMsg.Contains("高度零位已改变"), "Stale calibration was used");
        Check(cam.Calibration.SequenceEqual(new byte[] { 1, 2, 3 }) && cam.GetHeightImage(1) != null, "Calibration or raw frames lost");
        cam.Calib = new Calib { Enable = false };
        Check(cam.SubParam.LinearCalibrationHeightCenter == 100 && cam.SubParam.CalibrationHeightCenter == 0, "Different calibration centers were conflated");
        Check(cam.Start(), cam.ErrMsg); Wait(cam);
        Check(cam.ImageFinish == -1 && cam.ErrMsg.Contains("高度零位已改变"), "Updating linear calibration marked old binary calibration valid"); cam.Close();
    }
    private static void HeightImageFiles()
    {
        var cam = Camera(new Fake("A") { Heights = new[] { 9990000, 10000000, 10010000, LmiFrame.InvalidHeight } });
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        string png = Path.Combine(root, "height-regression.png"), zip = Path.Combine(root, "height-regression.intZipA");
        using (HImage image = cam.GetHeightHImage(0)) image.WriteImage("png 1", 0, png);
        int width, height;
        using (var reloaded = new HImage(png))
        {
            ushort[] pixels = ComCamFun.HImageToUInt16(reloaded, out width, out height);
            Check(width == 2 && height == 2 && pixels.Count(x => x != 0) == 3 && pixels[0] < pixels[1] && pixels[1] < pixels[2], "PNG lost valid heights");
        }
        using (var form = new LmiFormCamSet(cam))
        {
            typeof(LmiFormCamSet).GetMethod("OnFormLoad", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, new object[] { null, EventArgs.Empty });
            using (var preview = (HImage)typeof(LmiFormCamSet).GetMethod("DisplayImage", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, new object[] { 0 }))
                Check(preview != null && preview.CountChannels() == 3, "Color preview did not receive valid height image");
        }
        new Int32Image(cam.ImageWidth, cam.ImageHeight, cam.XInterval, cam.YInterval, cam.DepthKen, cam.GetHeightImage(0)).Save(zip);
        Int32Image loaded = Int32Image.Load(zip);
        Check(loaded.Data.SequenceEqual(cam.GetHeightImage(0)) && loaded.DepthKen == 12 &&
            ComCamFun.Int32ToUInt16(loaded.Data, loaded.DepthScale).Count(x => x != 0) == 3, "Old raw file conversion disagrees with LMI interface");
        Console.WriteLine("PNG regression artifact: " + png); cam.Close();
    }
    private static void FlatHeightPreview()
    {
        var cam = Camera(new Fake("A") { Heights = new[] { 10000000, 10000000, 10000000, LmiFrame.InvalidHeight } });
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        using (var gray = cam.GetHeightPreviewImage(0, false))
        {
            int width, height;
            byte[] pixels = ComCamFun.HImageToByte(gray, out width, out height);
            Check(pixels.SequenceEqual(new byte[] { 128, 128, 128, 0 }), "Flat surface became black or invalid point became valid");
        }
        using (var color = cam.GetHeightPreviewImage(0, true)) Check(color != null && color.CountChannels() == 3, "Flat color preview absent");
        cam.Close();
    }
    private static void DefaultHeightExport()
    {
        foreach (bool two in new[] { false, true })
        {
            var devices = two ? new[] { new Fake("A"), new Fake("B") } : new[] { new Fake("A") };
            foreach (var device in devices) device.Heights = new[] { 9990000, 10000000, 10010000, LmiFrame.InvalidHeight };
            var cam = Camera(devices); cam.SubParam.IsTwo = two;
            Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
            using (var form = new LmiFormCamSet(cam))
            {
                typeof(LmiFormCamSet).GetMethod("OnFormLoad", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, new object[] { null, EventArgs.Empty });
                for (int index = 0; index < devices.Length; index++)
                {
                    Field<ComboBox>(form, "cameraSelection").SelectedIndex = index;
                    foreach (string mode in new[] { "高度彩色", "高度灰度", "16位高度", "灰度强度" })
                    {
                        Field<ComboBox>(form, "displayMode").SelectedItem = mode;
                        Check(Field<ComboBox>(form, "displayMode").Text == mode, "Requested preview mode was not available");
                        using (var dialog = (SaveFileDialog)typeof(LmiFormCamSet).GetMethod("CreateSaveImageDialog", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null))
                        {
                            Check(dialog.FilterIndex == 2 && dialog.Filter.Contains("16位高度图（检测用）") && dialog.Filter.Contains("仅预览，不用于检测"), "Default export offers a preview as the detection image");
                            string path = Path.Combine(root, (two ? "dual-" : "single-") + index + "-" + mode + ".png");
                            SaveImageFile(form, path, dialog.FilterIndex);
                            using (var loaded = new HImage(path))
                            {
                                int width, height;
                                Check(loaded.CountChannels() == 1, "Default export contains RGB channels");
                                ushort[] pixels = ComCamFun.HImageToUInt16(loaded, out width, out height);
                                Check(width == 2 && height == 2 && pixels.SequenceEqual(ComCamFun.Int32ToUInt16(cam.GetHeightImage(index), cam.DepthKen / ushort.MaxValue)), "Default export changed measured heights or invalid pixels");
                            }
                        }
                    }
                }
                Field<ComboBox>(form, "displayMode").SelectedItem = "高度彩色";
                string previewPath = Path.Combine(root, two ? "dual-preview.png" : "single-preview.png");
                SaveImageFile(form, previewPath, 3);
                using (var preview = new HImage(previewPath))
                {
                    string type; int width, height;
                    preview.GetImagePointer1(out type, out width, out height);
                    Check(type == "byte" && preview.CountChannels() == 3, "Explicit color preview export was removed");
                }
            }
            cam.Close();
        }
    }
    private static void SaveImageFile(LmiFormCamSet form, string path, int format)
    {
        typeof(LmiFormCamSet).GetMethod("SaveImageFile", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, new object[] { path, format });
    }
    private static void HeightExportWithLegacyAdjust()
    {
        var device = new Fake("A") { Width = 64, Height = 64,
            Heights = Enumerable.Range(0, 64 * 64).Select(i => 10000000 + (i % 64 - 32) * 300 + (i / 64 - 32) * 100).ToArray() };
        device.Heights[0] = LmiFrame.InvalidHeight;
        var cam = Camera(device);
        cam.SubParam.CaptureRows = cam.SubParam.ImageRows = cam.SubParam.ImageColumns = 64;
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        string heightPath = Path.Combine(root, "legacy-adjust-height.png");
        using (var form = new LmiFormCamSet(cam))
        {
            typeof(LmiFormCamSet).GetMethod("OnFormLoad", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, new object[] { null, EventArgs.Empty });
            Check(Field<ComboBox>(form, "displayMode").Text == "高度彩色", "Default preview is not color");
            using (var dialog = (SaveFileDialog)typeof(LmiFormCamSet).GetMethod("CreateSaveImageDialog", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null))
                SaveImageFile(form, heightPath, dialog.FilterIndex);
        }
        string visionPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\输出文件\Vision.dll"));
        LegacyAdjustRegression.Run(heightPath, visionPath);
        Console.WriteLine("Legacy adjustment regression PNG: " + heightPath);
        cam.Close();
    }
    private static void LegacyFirmware()
    {
        Check(!LmiDevice.SupportsSoftwareSurfaceTrigger(4, 9), "4.x selected an unsupported trigger");
        Check(!LmiDevice.SupportsSoftwareSurfaceTrigger(5, 2), "5.2 selected an unsupported trigger");
        Check(LmiDevice.SupportsSoftwareSurfaceTrigger(5, 3) && LmiDevice.SupportsSoftwareSurfaceTrigger(6, 0), "Modern trigger disabled");
    }
    private static void Persistence()
    {
        string path = Path.Combine(root, "persist");
        var cam = new LmiCam(() => new Fake("A"), path);
        Check(cam.Load(), cam.ErrMsg);
        cam.ParamName = "车型 A"; cam.SubParam.DepthRange = 20; cam.Calibration = new byte[] { 1, 2, 3 };
        cam.CopyParam(cam.ParamName, "车型 B"); cam.ParamName = "车型 B"; cam.Calibration[0] = 9; cam.SubParam.DepthRange = 30;
        cam.ParamName = "车型 A"; Check(cam.Calibration[0] == 1 && cam.SubParam.DepthRange == 20, "Copy aliases original");
        Check(cam.Save(), cam.ErrMsg);
        cam.SubParam.DepthRange = 21; Check(cam.Save(), cam.ErrMsg);
        File.WriteAllText(Path.Combine(path, "CamSet", "车型 A", "LmiSubParam.xml"), "corrupt");
        File.WriteAllBytes(Path.Combine(path, "CamSet", "车型 A", "Calibration.bin"), new byte[] { 99 });
        var restored = new LmiCam(() => new Fake("A"), path); Check(restored.Load(), restored.ErrMsg); restored.ParamName = "车型 A";
        Check(restored.SubParam.DepthRange == 20 && restored.Calibration.SequenceEqual(new byte[] { 1, 2, 3 }), "Backup or brand isolation failed");
        Check(restored.GetParamNames().Contains("车型 B"), "Saved profile not visible to VIN selector");
    }
    private static void Single()
    {
        var device = new Fake("A"); var cam = Camera(device); Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        Check(cam.CamFinish == 1 && cam.ImageFinish == 1 && cam.GetGrayImage(0).Length == 4 && cam.XInterval == .02, "Single result");
        Check(cam.Stop(), cam.ErrMsg);
        device.Block = true; Check(cam.Start(), cam.ErrMsg); Check(cam.CamFinish == 0 && cam.GetHeightImage(0) == null, "Old frame visible in new capture");
        Check(!cam.Start(), "Concurrent start accepted"); Check(cam.Stop(), cam.ErrMsg); device.Block = false;
        Check(cam.Start(), cam.ErrMsg); Wait(cam); Check(cam.CamFinish == 1, cam.ErrMsg); Check(cam.Close(), cam.ErrMsg);
    }
    private static void Dual()
    {
        var cam = Camera(new Fake("A"), new Fake("B")); cam.SubParam.IsTwo = true;
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        Check(calls.IndexOf("B.arm") < calls.IndexOf("A.trigger"), "A triggered before B armed");
        Check(cam.CamFinish == 1 && cam.ImageFinish == -1 && cam.GetHeightImage(1) != null, "First calibration raw frames unavailable");
        Check(cam.GetMergeHeightHImage() == null && cam.ErrMsg.Contains("尚未标定"), "Uncalibrated merge accepted");
        Check(cam.Close(), cam.ErrMsg);
    }
    private static void OpenFailure()
    {
        var a = new Fake("A"); var b = new Fake("B") { FailOpen = true }; var cam = Camera(a, b); cam.SubParam.IsTwo = true;
        Check(!cam.Open() && !cam.IsConnect && a.Disposed && b.Disposed, "Connection rollback failed");
    }
    private static void IoStart()
    {
        var cam = Camera(new Fake("A"), new Fake("B")); cam.SubParam.IsTwo = true; cam.SubParam.IoStart = true;
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        Check(calls.Contains("A.arm") && calls.Contains("B.arm") && !calls.Any(x => x.EndsWith(".trigger")), "IO start sent a software trigger"); cam.Close();
    }
    private static void FrameTriggerPersistence()
    {
        var serializer = new XmlSerializer(typeof(LmiSubParam));
        foreach (bool io in new[] { false, true })
        {
            using (var xml = new StringReader("<LmiSubParam><IoStart>" + io.ToString().ToLowerInvariant() + "</IoStart></LmiSubParam>"))
            {
                var legacy = (LmiSubParam)serializer.Deserialize(xml);
                Check(legacy.FrameTriggerMode == (io ? LmiFrameTriggerMode.IO : LmiFrameTriggerMode.软触发), "Old IO/software XML changed meaning");
            }
        }
        using (var xml = new StringReader("<LmiSubParam><FrameTriggerMode>顺序</FrameTriggerMode><IoStart>false</IoStart></LmiSubParam>"))
            Check(((LmiSubParam)serializer.Deserialize(xml)).FrameTriggerMode == LmiFrameTriggerMode.顺序, "Legacy false field overwrote sequential mode");
        foreach (LmiFrameTriggerMode mode in Enum.GetValues(typeof(LmiFrameTriggerMode)))
        {
            string path = Path.Combine(root, "frame-mode-" + mode);
            var cam = new LmiCam(() => new Fake("A"), path); cam.SubParam.FrameTriggerMode = mode;
            Check(cam.Save(), cam.ErrMsg);
            var loaded = new LmiCam(() => new Fake("A"), path); Check(loaded.Load(), loaded.ErrMsg);
            Check(loaded.SubParam.FrameTriggerMode == mode && loaded.SubParam.IoStart == (mode == LmiFrameTriggerMode.IO), "New frame mode lost during save/reload");
            foreach (int minor in new[] { 2, 3 })
            {
                var expected = mode == LmiFrameTriggerMode.IO ? GoSurfaceGenerationStartTrigger.Digital :
                    mode == LmiFrameTriggerMode.软触发 && minor >= 3 ? GoSurfaceGenerationStartTrigger.Software : GoSurfaceGenerationStartTrigger.Sequential;
                Check(LmiDevice.ResolveFrameTrigger(mode, 5, minor) == expected, "Frame mode mapped to wrong SDK start trigger");
            }
        }
        Throws(() => new LmiSubParam { FrameTriggerMode = (LmiFrameTriggerMode)99 }.Validate());
    }
    private static void FrameTriggerCapture()
    {
        foreach (bool two in new[] { false, true })
            foreach (LmiFrameTriggerMode mode in Enum.GetValues(typeof(LmiFrameTriggerMode)))
            {
                calls.Clear();
                var devices = two ? new[] { new Fake("A"), new Fake("B") } : new[] { new Fake("A") };
                var cam = Camera(devices); cam.SubParam.IsTwo = two; cam.SubParam.FrameTriggerMode = mode;
                Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
                Check(cam.CamFinish == 1 && devices.All(d => d.ConfiguredFrameMode == mode), "Selected frame mode not passed to devices");
                Check(calls.Count(x => x.EndsWith(".trigger")) == (mode == LmiFrameTriggerMode.软触发 ? devices.Length : 0), "Sequential/IO sent a software command, or software command missing");
                if (two && mode == LmiFrameTriggerMode.软触发)
                    Check(calls.IndexOf("B.arm") < calls.IndexOf("A.trigger"), "Software frame triggered before both sensors armed");
                cam.Close();
            }
        foreach (LmiFrameTriggerMode savedMode in new[] { LmiFrameTriggerMode.顺序, LmiFrameTriggerMode.IO })
        {
            var device = new Fake("A"); var cam = Camera(device); cam.SubParam.FrameTriggerMode = savedMode;
            Check(cam.Open() && cam.Start(false, 0, 0), cam.ErrMsg); Wait(cam);
            Check(device.ConfiguredFrameMode == LmiFrameTriggerMode.软触发 && cam.SubParam.FrameTriggerMode == savedMode, "Immediate capture changed the stored mode or kept waiting for IO");
            calls.Clear(); Check(cam.Start(), cam.ErrMsg); Wait(cam);
            Check(device.ConfiguredFrameMode == savedMode && !calls.Any(x => x.EndsWith(".trigger")), "Normal start did not restore selected sequential/IO mode"); cam.Close();
        }
    }
    private static void FrameTriggerUi()
    {
        var cam = Camera();
        using (var form = new LmiFormCamSet(cam))
        {
            form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
            foreach (var selection in new[] {
                new { Name = "sequentialStart", Mode = LmiFrameTriggerMode.顺序 },
                new { Name = "ioStart", Mode = LmiFrameTriggerMode.IO },
                new { Name = "softwareStart", Mode = LmiFrameTriggerMode.软触发 } })
            {
                Field<RadioButton>(form, selection.Name).Checked = true;
                Check(Field<Control>(form, "inputIndex").Visible == (selection.Mode == LmiFrameTriggerMode.IO), "IO index displayed for wrong frame mode");
                Check((bool)typeof(LmiFormCamSet).GetMethod("Apply", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null), "UI frame choice rejected");
                Check(cam.SubParam.FrameTriggerMode == selection.Mode, "UI frame mode differs from saved parameter");
                typeof(LmiFormCamSet).GetMethod("EditProfile", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null);
                Check(Field<RadioButton>(form, selection.Name).Checked, "Reloaded frame choice differs from saved parameter");
            }
            var tooltip = Field<ToolTip>(form, "toolTip");
            foreach (string group in new[] { "groupAcquisition", "groupImage", "roiSettings" })
                foreach (Control control in Descendants(Field<Control>(form, group)))
                    if (control is NumericUpDown || control is ComboBox || control is TextBox || control is CheckBox || control is RadioButton)
                        Check(!string.IsNullOrWhiteSpace(tooltip.GetToolTip(control)), "Missing parameter hover description: " + control.Name + " type=" + control.GetType().Name + " parent=" + control.Parent.Name);
            Check(tooltip.AutoPopDelay >= 10000 && tooltip.IsBalloon, "Descriptions close too quickly or do not use a floating tooltip");
        }
    }
    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (Control nested in Descendants(child)) yield return nested;
        }
    }
    private static void ResolutionMismatch()
    {
        var cam = Camera(new Fake("A"), new Fake("B") { XInterval = .03 }); cam.SubParam.IsTwo = true;
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        Check(cam.CamFinish < 0 && cam.GetHeightImage(0) == null && cam.ErrMsg.Contains("分辨率"), "Mismatched geometries accepted"); cam.Close();
    }
    private static void StartFailure()
    {
        var a = new Fake("A"); var b = new Fake("B") { FailArm = true }; var cam = Camera(a, b); cam.SubParam.IsTwo = true;
        Check(cam.Open() && !cam.Start() && cam.CamFinish < 0, "B start failure not reported");
        Check(calls.Contains("A.stop") && calls.Contains("B.stop") && cam.GetHeightImage(0) == null, "Partial start not stopped");
        cam.Close();
    }
    private static void ReceiveFailure()
    {
        var a = new Fake("A") { Block = true }; var b = new Fake("B") { FailReceive = true }; var cam = Camera(a, b); cam.SubParam.IsTwo = true;
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        Check(cam.CamFinish < 0 && cam.ImageFinish == -1 && cam.ErrMsg.Contains("receive failure"), "Original receive failure lost");
        a.Block = false; b.FailReceive = false;
        Check(cam.Start(), cam.ErrMsg); Wait(cam); Check(cam.CamFinish == 1, cam.ErrMsg); cam.Close();
    }
    private static void Stop()
    {
        var device = new Fake("A") { Block = true }; var cam = Camera(device); Check(cam.Open() && cam.Start(), cam.ErrMsg);
        var start = DateTime.UtcNow; Check(cam.Stop(), cam.ErrMsg);
        Check((DateTime.UtcNow - start).TotalSeconds < 2 && !cam.IsAcquiring && cam.CamFinish < 0, "Cancellation slow or incorrect");
        Check(cam.Close() && device.Disposed && !device.ReceivingAtDispose, "Device disposed during receive");
    }
    private static void Switch()
    {
        var oldA = new Fake("oldA"); var a = new Fake("A"); var b = new Fake("B"); var cam = Camera(oldA, a, b);
        Check(cam.Open(), cam.ErrMsg); cam.ParamName = "双头";
        cam.SubParam.CaptureRows = cam.SubParam.ImageRows = 2; cam.SubParam.IsTwo = true;
        Check(cam.Start(), cam.ErrMsg); Wait(cam); Check(oldA.Disposed && calls.Contains("B.open"), "Dual profile did not open B"); cam.Close();
    }
    private static void NativeSmoke()
    {
        Console.WriteLine("SDK: KApi construct"); KApiLib.Construct();
        Console.WriteLine("SDK: GoSdk construct"); GoSdkLib.Construct();
        // 新建的空数据集尚未分配 SDK 内部消息列表，不能对其调用 Count。
        Console.WriteLine("SDK: dataset create/dispose"); using (var data = new GoDataSet()) { }
        Console.WriteLine("SDK: success");
    }
    private static void UiFields()
    {
        var cam = Camera();
        using (var form = new LmiFormCamSet(cam))
        {
            form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
            Check(!Field<Control>(form, "frequency").Visible && !Field<Control>(form, "ipB").Visible, "Single/encoder controls incorrect");
            Check(!Field<Control>(form, "groupPreviewB").Visible && Field<TabControl>(form, "previews").TabPages.Count == 1, "B preview visible in single mode");
            Field<CheckBox>(form, "twoCameras").Checked = true;
            Field<ComboBox>(form, "triggerMode").SelectedIndex = 1;
            Field<CheckBox>(form, "setRoi").Checked = true;
            Field<RadioButton>(form, "ioStart").Checked = true;
            Check(Field<Control>(form, "ipB").Visible && Field<Control>(form, "groupPreviewB").Visible, "B controls not shown");
            Check(Field<Control>(form, "calibration").Visible && Field<TabControl>(form, "previews").TabPages.Count == 2, "Dual functions absent");
            Check(!Field<Control>(form, "encoderResolution").Visible && Field<Control>(form, "frequency").Visible && Field<Control>(form, "roiBX").Enabled, "Mode controls wrong");
            Check(Field<Control>(form, "inputIndex").Visible, "IO input selector absent");
            Field<CheckBox>(form, "autoHeightCenter").Checked = false;
            Field<NumericUpDown>(form, "heightCenter").Value = 100;
            Check(Field<NumericUpDown>(form, "xSpacing").Right <= Field<Control>(form, "groupImage").ClientSize.Width - 5, "Numeric input exceeds its group");
            Field<TabControl>(form, "previews").SelectedIndex = 1;
            Check(!Field<ComboBox>(form, "displayMode").Items.Contains("灰度强度"), "Merged preview offers unavailable gray output");
            Field<TabControl>(form, "previews").SelectedIndex = 0;
            Check((bool)typeof(LmiFormCamSet).GetMethod("Apply", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null), "UI settings failed to apply");
            Check(cam.SubParam.IsTwo && cam.SubParam.IoStart && cam.SubParam.SetRoi && cam.SubParam.TriggerMode == LmiTriggerMode.连续, "UI not mapped to driver");
            Check(cam.SubParam.HeightCenter == 100 && !cam.SubParam.AutoHeightCenter, "Height center controls not mapped");
        }
    }
    private static T Field<T>(object owner, string name) { return (T)owner.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(owner); }
    private static void RoiDeviceLayout()
    {
        var a = new Fake("A");
        var b = new Fake("B") { RoiLimits = new LmiRoiLimits { WidthMin = 1, WidthMax = 28, HeightMin = 2, HeightMax = 18, XMin = -17, XMax = -6, ZMin = -13, ZMax = 3 } };
        var cam = Camera(a, b); cam.SubParam.IsTwo = true;
        Check(cam.Open(), cam.ErrMsg);
        int configured = calls.Count(x => x.EndsWith(".configure"));
        using (var form = new LmiFormCamSet(cam))
        {
            form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
            var table = Field<TableLayoutPanel>(form, "roiTable");
            Check(table.GetRow(Field<Control>(form, "roiWidth")) == 1 && table.GetRow(Field<Control>(form, "roiHeight")) == 2 &&
                table.GetRow(Field<Control>(form, "roiXValue")) == 3 && table.GetRow(Field<Control>(form, "roiZValue")) == 4, "Active Area row mapping differs from device UI");
            Check(Field<Label>(form, "roiWidthMax").Text == a.RoiLimits.WidthMax.ToString("F3") &&
                Field<Label>(form, "roiZMin").Text == a.RoiLimits.ZMin.ToString("F3"), "A limits are not from A device");
            Check(Field<Control>(form, "heightCenter").Parent == Field<Control>(form, "groupHeightMapping"), "Software zero is inside hardware ROI");
            Field<CheckBox>(form, "autoHeightCenter").Checked = false;
            Check(Field<Control>(form, "heightCenter").Enabled && !Field<Control>(form, "roiWidth").Enabled, "Hardware ROI toggle controls software zero");
            Field<CheckBox>(form, "setRoi").Checked = true;
            Field<NumericUpDown>(form, "roiWidth").Value = 23.305m;
            Field<NumericUpDown>(form, "roiHeight").Value = 10.028m;
            Field<NumericUpDown>(form, "roiAX").Value = -11.582m;
            Field<NumericUpDown>(form, "roiAZ").Value = -5.085m;
            Field<ComboBox>(form, "roiCameraSelection").SelectedIndex = 1;
            Check(Field<Control>(form, "roiBX").Visible && !Field<Control>(form, "roiAX").Visible, "B selection displays A origin");
            Check(Field<Label>(form, "roiWidthMax").Text == b.RoiLimits.WidthMax.ToString("F3") &&
                Field<Label>(form, "roiZMin").Text == b.RoiLimits.ZMin.ToString("F3"), "B limits still belong to A");
            Field<NumericUpDown>(form, "roiBX").Value = -12;
            Field<NumericUpDown>(form, "roiBZ").Value = -4;
            Field<ComboBox>(form, "roiCameraSelection").SelectedIndex = 0;
            Check(Field<NumericUpDown>(form, "roiAX").Value == -11.582m && Field<NumericUpDown>(form, "roiAZ").Value == -5.085m, "Switching sensor loses A origin");
            Check((bool)typeof(LmiFormCamSet).GetMethod("Apply", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null), "ROI edits did not apply");
            Check(cam.SubParam.RoiWidth == 23.305 && cam.SubParam.RoiHeight == 10.028 && cam.SubParam.RoiAX == -11.582 &&
                cam.SubParam.RoiAZ == -5.085 && cam.SubParam.RoiBX == -12 && cam.SubParam.RoiBZ == -4, "Device labels map to the wrong persisted parameters");
            Check(calls.Count(x => x.EndsWith(".configure")) == configured, "Viewing or editing limits unexpectedly writes device configuration");
            Field<CheckBox>(form, "twoCameras").Checked = false;
            Check(Field<ComboBox>(form, "roiCameraSelection").Items.Count == 1 && !Field<Control>(form, "roiBX").Visible, "Single camera still offers B ROI");
            Field<CheckBox>(form, "setRoi").Checked = false;
            Check(!Field<Control>(form, "roiAX").Enabled && !Field<Control>(form, "roiHeight").Enabled && Field<Control>(form, "heightCenter").Enabled, "ROI disable state is inconsistent");
            typeof(LmiFormCamSet).GetMethod("DisconnectClick", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, new object[] { null, EventArgs.Empty });
            Check(Field<Label>(form, "roiWidthMax").Text == "—", "Disconnected device leaves stale limits");
            // Do not show the interactive unsaved-edits prompt when disposing this test form.
        }
        cam.Close();
    }
    private static void StopBeforeUiPoll()
    {
        var cam = Camera(new Fake("A") { Heights = new[] { 9990000, 10000000, 10010000, LmiFrame.InvalidHeight } });
        Check(cam.Open(), cam.ErrMsg);
        using (var form = new LmiFormCamSet(cam))
        {
            Action<string> invoke = name => typeof(LmiFormCamSet).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, new object[] { null, EventArgs.Empty });
            invoke("OnFormLoad"); invoke("StartClick"); Wait(cam); invoke("StopClick");
            Check(Field<NumericUpDown>(form, "heightCenter").Value == 100 && !Field<CheckBox>(form, "autoHeightCenter").Checked, "Stopped capture left stale center controls");
            Field<NumericUpDown>(form, "exposure").Value = 120; invoke("SaveSettingsClick");
            Check(cam.SubParam.HeightCenter == 100 && !cam.SubParam.AutoHeightCenter && cam.SubParam.Exposure == 120, "Saving exposure reverted the fixed center");
        }
        cam.Close();
    }
    private static void Render(string path, bool two)
    {
        Console.WriteLine("UI: create form");
        var cam = new LmiCam(() => new Fake("A"), Path.Combine(root, "render"));
        cam.SubParam.IsTwo = two; cam.SubParam.OutputGray = two;
        cam.SubParam.FrameTriggerMode = LmiFrameTriggerMode.顺序;
        cam.SubParam.SetRoi = true; cam.SubParam.RoiWidth = 23.305; cam.SubParam.RoiHeight = 10.028;
        cam.SubParam.RoiAX = -11.582; cam.SubParam.RoiAZ = -5.085;
        cam.SubParam.RoiBX = -12; cam.SubParam.RoiBZ = -4;
        Check(cam.Open(), cam.ErrMsg);
        using (var form = new LmiFormCamSet(cam))
        {
            Console.WriteLine("UI: load form");
            form.ShowInTaskbar = false; form.Opacity = 0;
            form.Show(); Application.DoEvents();
            Console.WriteLine("UI: draw");
            using (var bitmap = new Bitmap(form.Width, form.Height)) { form.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height)); bitmap.Save(path); }
            Field<TabControl>(form, "settingsTabs").SelectedIndex = 1; Application.DoEvents();
            using (var bitmap = new Bitmap(form.Width, form.Height)) { form.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height)); bitmap.Save(Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + "-motor.png")); }
            form.Close();
            Console.WriteLine("UI: success");
        }
        cam.Close();
    }
    private sealed class Fake : ILmiDevice
    {
        private readonly string name;
        public bool FailOpen, FailArm, FailReceive, FailRead, Block, Disposed, ReceivingAtDispose, Receiving;
        public LmiDeviceSettings Settings;
        public double XInterval = .02;
        public int Width = 2, Height = 2;
        public LmiFrameTriggerMode ConfiguredFrameMode;
        public LmiEncoderTriggerMode ConfiguredEncoderBehavior;
        public LmiRoiLimits RoiLimits = new LmiRoiLimits { WidthMin = 0, WidthMax = 27.832, HeightMin = 0, HeightMax = 17.585,
            XMin = -16.25, XMax = -7.055, ZMin = -12.5, ZMax = 2.472 };
        public int[] Heights = { 100, 200, 300, 400 };
        public Fake(string id) { name = id; }
        public string Info { get { return name + " test device"; } }
        public uint? SensorId { get { return null; } }
        private void Record(string op) { lock (calls) calls.Add(name + "." + op); }
        public void Open(string ip) { Record("open"); if (FailOpen) throw new Exception("open failure"); }
        public void Configure(LmiSubParam p, int index) { ConfiguredFrameMode = p.FrameTriggerMode; ConfiguredEncoderBehavior = p.EncoderTriggerMode; Record("configure"); }
        public LmiRoiLimits ReadRoiLimits() { return RoiLimits; }
        public LmiDeviceSettings ReadSettings()
        {
            Record("read");
            if (FailRead) throw new InvalidOperationException("read failure");
            return Settings ?? new LmiDeviceSettings { TriggerMode = LmiTriggerMode.编码器, FrameTriggerMode = LmiFrameTriggerMode.顺序,
                Exposure = 250, XSpacing = .02, YSpacing = .02, EncoderResolution = .001, FixedLength = .04,
                RoiX = -11.582, RoiZ = -5.085, RoiWidth = 23.305, RoiHeight = 10.028, Limits = RoiLimits };
        }
        public void Arm() { Record("arm"); if (FailArm) throw new Exception("arm failure"); }
        public void Trigger() { Record("trigger"); }
        public LmiFrame Receive(LmiSubParam p, CancellationToken token)
        {
            Receiving = true;
            try
            {
                if (FailReceive) throw new Exception("receive failure");
                while (Block) { token.ThrowIfCancellationRequested(); Thread.Sleep(5); }
                return new LmiFrame { Width = Width, Height = Height, XInterval = XInterval, YInterval = .02, Heights = (int[])Heights.Clone(), Gray = Enumerable.Range(0, Heights.Length).Select(i => (byte)((i + 1) % 256)).ToArray() };
            }
            finally { Receiving = false; }
        }
        public void Stop() { Record("stop"); }
        public void Dispose() { ReceivingAtDispose = Receiving; Disposed = true; Record("dispose"); }
    }
}
