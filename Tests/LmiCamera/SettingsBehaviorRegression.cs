using Camera;
using Lmi3d.GoSdk;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

internal static partial class Program
{
    private static void WriteLmiProfile(string dataPath, string name, LmiSubParam settings, bool backup = false)
    {
        string path = Path.Combine(dataPath, "CamSet", name); Directory.CreateDirectory(path);
        using (var stream = File.Create(Path.Combine(path, backup ? "LmiSubParam_bak.xml" : "LmiSubParam.xml")))
            new XmlSerializer(typeof(LmiSubParam)).Serialize(stream, settings);
    }
    private static void ExistingLmiProfiles()
    {
        string path = Path.Combine(root, "existing-lmi-profiles");
        WriteLmiProfile(path, "123", new LmiSubParam { Exposure = 321, HeightCenter = 17, AutoHeightCenter = false });
        WriteLmiProfile(path, "456", new LmiSubParam { Exposure = 654 });
        string legacy = Path.Combine(path, "CamSet", "原品牌车型"); Directory.CreateDirectory(legacy);
        File.WriteAllText(Path.Combine(legacy, "SubParam.xml"), "existing other-brand settings");
        Directory.CreateDirectory(Path.Combine(path, "CamSet", "默认"));
        var cam = new LmiCam(() => new Fake("A"), path);
        Check(cam.Load() && cam.ParamName == "123" && cam.GetParamNames().SequenceEqual(new[] { "123", "456" }), "Load invented a default/legacy profile");
        Check(cam.SubParam.Exposure == 321 && cam.SubParam.HeightCenter == 17, "Load replaced existing profile values");
        using (var form = new LmiFormCamSet(cam))
        {
            form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
            Check(Field<ComboBox>(form, "names").Items.Count == 2 && Field<ComboBox>(form, "names").Text == "123", "UI did not select the loaded profile");
            form.Close();
        }
        cam.ParamName = "456"; Check(cam.Load() && cam.ParamName == "456", "Reload lost an existing selected profile");
        Check(cam.Save(), cam.ErrMsg);
        Check(!File.Exists(Path.Combine(path, "CamSet", "默认", "LmiSubParam.xml")) && !File.Exists(Path.Combine(legacy, "LmiSubParam.xml")) &&
            File.ReadAllText(Path.Combine(legacy, "SubParam.xml")) == "existing other-brand settings", "Saving invented or overwrote a profile");
        var reload = new LmiCam(() => new Fake("A"), path);
        Check(reload.Load() && !reload.IsExistParamName("默认") && reload.GetParamNames().Length == 2, "Restart recreated the default");
        reload.Close(); cam.Close();
    }
    private static void LmiProfileBootstrap()
    {
        string path = Path.Combine(root, "lmi-bootstrap");
        Directory.CreateDirectory(Path.Combine(path, "CamSet", "原品牌车型"));
        var cam = new LmiCam(() => new Fake("A"), path);
        Check(cam.Load() && cam.GetParamNames().SequenceEqual(new[] { "默认" }) && !File.Exists(Path.Combine(path, "CamSet", "默认", "LmiSubParam.xml")), "Fresh bootstrap wrote files prematurely");
        cam.Close();
        WriteLmiProfile(path, "仅备份", new LmiSubParam { Exposure = 432 }, true);
        Check(cam.Load() && cam.ParamName == "仅备份" && cam.SubParam.Exposure == 432 && !cam.IsExistParamName("默认"), "Backup-only LMI profile was ignored or gained a default");
        Check(File.Exists(Path.Combine(path, "CamSet", "仅备份", "LmiSubParam.xml")), "Backup was not recovered");
        WriteLmiProfile(path, "默认", new LmiSubParam { Exposure = 765 });
        var savedDefault = new LmiCam(() => new Fake("A"), path);
        Check(savedDefault.Load() && savedDefault.ParamName == "默认" && savedDefault.SubParam.Exposure == 765, "An existing saved default was replaced");
        string damagedPath = Path.Combine(root, "damaged-lmi");
        WriteLmiProfile(damagedPath, "坏参数", new LmiSubParam());
        string damagedFile = Path.Combine(damagedPath, "CamSet", "坏参数", "LmiSubParam.xml"); File.WriteAllText(damagedFile, "damaged");
        var damaged = new LmiCam(() => new Fake("A"), damagedPath);
        Check(!damaged.Load() && File.ReadAllText(damagedFile) == "damaged" && !Directory.Exists(Path.Combine(damagedPath, "CamSet", "默认")), "A bad profile was silently replaced by defaults");
        damaged.Close(); savedDefault.Close(); cam.Close();
    }
    private static void EncoderBehaviorSettings()
    {
        var old = (LmiSubParam)new XmlSerializer(typeof(LmiSubParam)).Deserialize(new StringReader("<LmiSubParam><TriggerMode>编码器</TriggerMode></LmiSubParam>"));
        Check(old.EncoderTriggerMode == LmiEncoderTriggerMode.保持相机设置 && !LmiDevice.ResolveEncoderTriggerMode(old.EncoderTriggerMode).HasValue,
            "Old XML still forces track-reverse mode onto the device");
        var modes = new[] { LmiEncoderTriggerMode.跟踪后移, LmiEncoderTriggerMode.忽略后移, LmiEncoderTriggerMode.双向触发 };
        var sdkModes = new[] { GoEncoderTriggerMode.TrackReverse, GoEncoderTriggerMode.IgnoreReverse, GoEncoderTriggerMode.Bidirectional };
        for (int i = 0; i < modes.Length; i++)
        {
            Check(LmiDevice.ResolveEncoderTriggerMode(modes[i]).Value == sdkModes[i] && LmiDevice.ReadEncoderTriggerMode(sdkModes[i]) == modes[i], "SDK encoder behavior mapping is wrong");
            var settings = new LmiSubParam { EncoderTriggerMode = modes[i] }; settings.Validate();
            var restored = (LmiSubParam)new XmlSerializer(typeof(LmiSubParam)).Deserialize(new StringReader(SettingsText(settings)));
            Check(restored.EncoderTriggerMode == modes[i] && restored.Clone().EncoderTriggerMode == modes[i], "Encoder behavior was lost in XML or clone");
        }
        Throws(() => new LmiSubParam { EncoderTriggerMode = (LmiEncoderTriggerMode)99 }.Validate());
        Throws(() => LmiDevice.ResolveEncoderTriggerMode((LmiEncoderTriggerMode)99));
        var cam = Camera(); cam.SubParam.EncoderTriggerMode = LmiEncoderTriggerMode.忽略后移;
        cam.CopyParam("默认", "双向组"); cam.ParamName = "双向组"; cam.SubParam.EncoderTriggerMode = LmiEncoderTriggerMode.双向触发;
        Check(cam.Save() && cam.Load(), cam.ErrMsg);
        Check(cam.SubParam.EncoderTriggerMode == LmiEncoderTriggerMode.双向触发, "Selected group behavior was lost");
        cam.ParamName = "默认"; Check(cam.SubParam.EncoderTriggerMode == LmiEncoderTriggerMode.忽略后移, "Groups shared encoder behavior"); cam.Close();
    }
    private static void EncoderBehaviorUi()
    {
        var device = new Fake("A"); var cam = Camera(device); Check(cam.Open(), cam.ErrMsg);
        using (var form = new LmiFormCamSet(cam))
        {
            form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
            var behavior = Field<ComboBox>(form, "encoderBehavior");
            Check(behavior.Visible && behavior.Items.Count == 4 && behavior.SelectedIndex == 0 && !Field<Control>(form, "frequency").Visible,
                "Encoder behavior choices/default are missing or overlap frequency");
            foreach (LmiEncoderTriggerMode mode in Enum.GetValues(typeof(LmiEncoderTriggerMode)))
            {
                behavior.SelectedIndex = (int)mode; UiAction(form, "SaveSettingsClick");
                Check(cam.SubParam.EncoderTriggerMode == mode && cam.Start(), cam.ErrMsg); Wait(cam);
                Check(device.ConfiguredEncoderBehavior == mode && cam.ImageFinish == 1, "UI/capture forced a different encoder behavior");
            }
            Field<ComboBox>(form, "triggerMode").SelectedIndex = 1;
            Check(!behavior.Visible && Field<Control>(form, "frequency").Visible, "Time-trigger UI did not hide encoder behavior");
            Field<ComboBox>(form, "triggerMode").SelectedIndex = 0;
            Check(behavior.SelectedIndex == 3 && behavior.Visible, "Toggling trigger source discarded encoder behavior");
            UiAction(form, "SaveSettingsClick");
            device.Settings = device.ReadSettings(); device.Settings.EncoderTriggerMode = LmiEncoderTriggerMode.忽略后移;
            UiAction(form, "ReadSettingsClick");
            Check(behavior.SelectedIndex == 2 && cam.SubParam.EncoderTriggerMode == LmiEncoderTriggerMode.双向触发, "Readback failed to stage device behavior or committed without Save");
            UiAction(form, "SaveSettingsClick");
            Check(cam.SubParam.EncoderTriggerMode == LmiEncoderTriggerMode.忽略后移 && cam.Load() && cam.SubParam.EncoderTriggerMode == LmiEncoderTriggerMode.忽略后移, "Readback choice did not persist");
            form.Close();
        }
        cam.Close();
    }
}
