using Camera;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;

internal static partial class Program
{
    private static void RunMotorTests()
    {
        Test("ALPHA7E Modbus uses manual CRC vectors and 32-bit data addresses", MotorProtocol);
        Test("ALPHA7E verifies direct absolute moves, signed zero targets, timeout and alarms", MotorController);
        Test("motor parameter groups clone, validate and persist independently", MotorSettings);
        Test("negative scan coordinates reach signed driver targets and finish acquisition", NegativeMotorScan);
        Test("scan waits for start arrival, triggers both cameras, waits for end and receive", MotorScanSequence);
        Test("motor start, end and receive failures stop the scan without publishing stale images", MotorScanFailures);
        Test("stop cancels motor travel and prevents a late camera trigger", MotorScanCancellation);
        Test("motor UI binds parameters, disables concurrent moves and supports debug without a camera", MotorUi);
        Test("first/repeated/reconnected scans and recovery move directly to the scan start", MotorDirectPositioning);
        Test("manual start/end/standby/zero buttons use absolute moves without ORG or parameter writes", MotorZeroPositioning);
        Test("hardware and mixed outputs are accepted; connection diagnostics still block incomplete or unready motion", MotorOutputCompatibility);
        Test("diagnostics persist packets, configuration, stages and failures; UI filters and copies context", MotorDiagnostics);
        Test("diagnostic files rotate and logging failures never interrupt control", MotorDiagnosticRotation);
        Test("parameterless settings form loads in a WinForms designer host with the motor page", MotorDesignerHost);
        Test("existing field mapping and absent ORG/home-complete mappings allow direct scans", MotorNoHomeMappings);
        Test("read-only status diagnoses an active oF alarm without control or reset writes", MotorReadOnlyDiagnostics);
        Test("background zero return starts after full acquisition and does not delay image processing", MotorBackgroundReturn);
        Test("next scan and manual move wait for the previous return without concurrent motor commands", MotorReturnSerialization);
        Test("stop and close cancel a background return without losing a completed image or disposing a moving motor", MotorReturnStop);
        Test("background return failure retains images, reports separately and gates only the next scan", MotorReturnFailure);
        Test("image merge failure after receipt does not interrupt the independent motor return", MotorReturnDuringMergeFailure);
    }
    private static void MotorProtocol()
    {
        using (var transport = new ProtocolFake())
        {
            var bus = new Alpha7Protocol(transport, 1);
            transport.Reply = new byte[] { 1, 3, 4, 0, 1, 0x86, 0xa0, 0xc9, 0xeb };
            Check(bus.Read(0x1006)[0] == 100000, "Manual read value differs");
            Check(transport.Last.SequenceEqual(new byte[] { 1, 3, 0x10, 6, 0, 2, 0x20, 0xca }), "Manual feedback position request differs");
            transport.Reply = Alpha7Protocol.WithCrc(new byte[] { 1, 0x10, 0x41, 0x12, 0, 2 });
            bus.Write(0x4112, 200000);
            Check(transport.Last.SequenceEqual(new byte[] { 1, 0x10, 0x41, 0x12, 0, 2, 4, 0, 3, 0x0d, 0x40, 0xba, 0x49 }), "Manual PA2_19 write vector differs");
            transport.Reply = Alpha7Protocol.WithCrc(new byte[] { 1, 0x10, 0x51, 0, 0, 6 });
            bus.Write(0x5100, 0, 500000, 50000);
            Check(transport.Last.SequenceEqual(new byte[] { 1, 0x10, 0x51, 0, 0, 6, 12, 0, 0, 0, 0, 0, 7, 0xa1, 0x20, 0, 0, 0xc3, 0x50, 0xd9, 0xec }), "Manual immediate ABS move differs");
            transport.Reply = Alpha7Protocol.WithCrc(new byte[] { 1, 3, 4, 0xff, 0xfe, 0x79, 0x60 });
            Check(bus.Read(0x1006)[0] == -100000, "Signed position lost");
            transport.Reply[3] ^= 1; ExpectIo(() => bus.Read(0x1006), "CRC");
            transport.Reply = Alpha7Protocol.WithCrc(new byte[] { 2, 3, 4, 0, 0, 0, 0 }); ExpectIo(() => bus.Read(0x1006), "局号");
            transport.Reply = Alpha7Protocol.WithCrc(new byte[] { 1, 0x83, 2 }); ExpectIo(() => bus.Read(0x1006), "0x02");
            transport.Reply = Alpha7Protocol.WithCrc(new byte[] { 1, 0x10, 0x51, 1, 0, 2 }); ExpectIo(() => bus.Write(0x5100, 0), "回执");
        }
    }
    private static void ExpectIo(Action action, string message)
    {
        try { action(); } catch (IOException ex) { Check(ex.Message.Contains(message), "Unexpected protocol error: " + ex.Message); return; }
        throw new Exception("Invalid Modbus response accepted");
    }
    private sealed class ProtocolFake : IAlpha7Transport
    {
        public byte[] Last, Reply;
        public byte[] Exchange(byte[] request) { Last = request; return Reply; }
        public void Dispose() { }
    }
    private static void MotorController()
    {
        var driver = new DriverFake(); var p = new LmiMotorParam { MoveTimeoutMs = 100 };
        using (var controller = new LmiMotor(_ => driver))
        {
            controller.Open(p); controller.MoveTo(10, 50, CancellationToken.None);
            Check(driver.Target == 6000 && driver.Speed == 60000 && controller.ReadPosition() == 10, "Controller units or absolute move differs");
            controller.Stop(); Check(driver.Cancelled, "Stop does not latch position cancel");
            controller.MoveTo(20, 50, CancellationToken.None); Check(!driver.Cancelled && controller.ReadPosition() == 20, "Retry did not release cancellation");
            controller.MoveTo(-20, 50, CancellationToken.None);
            Check(driver.Target == -12000 && controller.ReadPosition() == -20, "Signed absolute position was lost");
            controller.MoveTo(0, 50, CancellationToken.None);
            Check(driver.Target == 0 && controller.ReadPosition() == 0 && driver.ParameterWrites == 0, "Moving to zero changed drive parameters");
            driver.IgnoreMove = true; ExpectTimeout(() => controller.MoveTo(30, 50, CancellationToken.None));
            driver.IgnoreMove = false; controller.MoveTo(10, 50, CancellationToken.None);
            driver.Alarm = 0x25; int writesBeforeAlarm = driver.Writes;
            try { controller.MoveTo(40, 50, CancellationToken.None); throw new Exception("Alarm ignored"); }
            catch (InvalidOperationException ex) { Check(ex.Message.Contains("0x25") && ex.Message.Contains("oF") && driver.Writes == writesBeforeAlarm, "Alarm lost its meaning or allowed control writes"); }
            driver.Alarm = 0;
            driver.FailCommunication = true; ExpectIo(() => controller.ReadPosition(), "communication failure");
            driver.FailCommunication = false; controller.MoveTo(-10, 50, CancellationToken.None);
            controller.Stop(); controller.Dispose();
            Check(driver.HomeCoilWrites == 0 && driver.HomeParameterReads == 0 && driver.ParameterWrites == 0, "Movement/stop/dispose touched homing or parameter settings");
        }
        driver = new DriverFake { MissingStart = true };
        using (var controller = new LmiMotor(_ => driver))
        {
            controller.Open(p); Check(controller.ReadPosition() == 0 && controller.Info.Contains("START") && controller.Info.Contains("配置未完成"), "Incomplete mapping was misreported as serial failure");
            try { controller.MoveTo(10, 50, CancellationToken.None); throw new Exception("Missing START allowed motion"); }
            catch (InvalidOperationException ex) { Check(ex.Message.Contains("START") && driver.Writes == 0, "Incomplete setup sent a control command"); }
        }
    }
    private static void ExpectTimeout(Action action)
    {
        try { action(); } catch (TimeoutException) { return; }
        throw new Exception("Stale completion or missing arrival accepted");
    }
    // 独立于控制器的驱动器模型：使用手册的地址、信号与32位字节布局。
    private sealed class DriverFake : IAlpha7Transport
    {
        public int Target, Speed, Alarm, Writes, Starts, HardwareInversion, ParameterWrites, HomeCoilWrites, HomeParameterReads;
        public bool Cancelled, IgnoreMove, MissingStart, Disposed, FailCommunication, NotReady;
        public int[] CommunicationInputs = { 4, 5, 32, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        public int[] CommunicationOutputs = { 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        public int[] HardwareOutputs = { 1, 28, 2, 76, 0 };
        public readonly List<int> Targets = new List<int>();
        private int position, commandPosition, communicationControls;
        public byte[] Exchange(byte[] q)
        {
            if (FailCommunication) throw new IOException("communication failure");
            int address = q[2] * 256 + q[3];
            if (q[1] == 3)
            {
                int count = (q[4] * 256 + q[5]) / 2; var bytes = new List<byte> { q[0], 3, (byte)(count * 4) };
                for (int i = 0; i < count; i++)
                {
                    int a = address + i, value = 0;
                    if (a == 0x4000) value = 7;
                    if (a >= 0x4105 && a <= 0x4111) HomeParameterReads++;
                    if (a >= 0x4208 && a <= 0x4217) value = MissingStart && CommunicationInputs[a - 0x4208] == 4 ? 0 : CommunicationInputs[a - 0x4208];
                    if (a >= 0x4237 && a <= 0x4246) value = CommunicationOutputs[a - 0x4237];
                    if (a >= 0x4232 && a <= 0x4236) value = HardwareOutputs[a - 0x4232];
                    if (a == 0x4247) value = HardwareInversion;
                    if (a == 0x100) value = OutputBits(CommunicationOutputs);
                    if (a == 0x2001) value = OutputBits(HardwareOutputs);
                    if (a == 0x2101) value = 1;
                    if (a == 0x1006) value = position;
                    if (a == 0x1007) value = commandPosition;
                    if (a == 0x0000) value = communicationControls;
                    if (a == 0x2200) value = Alarm;
                    bytes.Add((byte)(value >> 24)); bytes.Add((byte)(value >> 16)); bytes.Add((byte)(value >> 8)); bytes.Add((byte)value);
                }
                return Alpha7Protocol.WithCrc(bytes);
            }
            if (q[1] == 0x10)
            {
                Writes++;
                if (address >= 0x4000 && address <= 0x43ff) ParameterWrites++;
                Func<int, int> data = index => unchecked((int)((uint)q[7 + index * 4] << 24 | (uint)q[8 + index * 4] << 16 | (uint)q[9 + index * 4] << 8 | q[10 + index * 4]));
                if (address == 0x5100) { Check(data(0) == 0, "Controller used incremental command"); Target = commandPosition = data(1); Speed = data(2); Targets.Add(Target); }
                return Alpha7Protocol.WithCrc(q.Take(6));
            }
            if (q[1] == 5)
            {
                Writes++; bool on = q[4] == 255; int index = address - 0x600;
                if (CommunicationInputs[index] == 5) { HomeCoilWrites++; throw new IOException("ORG writes are forbidden in direct positioning mode"); }
                communicationControls = on ? communicationControls | (1 << index) : communicationControls & ~(1 << index);
                if (CommunicationInputs[index] == 32) Cancelled = on;
                if (CommunicationInputs[index] == 4 && on) { Starts++; if (!IgnoreMove) position = Target; }
                return q;
            }
            throw new Exception("Unexpected driver command");
        }
        private int OutputBits(int[] assignments)
        {
            int bits = 0;
            for (int i = 0; i < assignments.Length; i++)
                if (assignments[i] == 1 && !NotReady || assignments[i] == 2) bits |= 1 << i;
            return bits;
        }
        public void Dispose() { Disposed = true; }
    }
    private static void MotorOutputCompatibility()
    {
        var p = new LmiMotorParam { MoveTimeoutMs = 100 };
        foreach (bool hardwareOnly in new[] { false, true })
        {
            var driver = new DriverFake(); driver.CommunicationOutputs[1] = 0;
            if (hardwareOnly)
            {
                Array.Clear(driver.CommunicationOutputs, 0, 16);
                driver.HardwareOutputs = new[] { 22, 28, 2, 76, 1 };
            }
            using (var controller = new LmiMotor(_ => driver))
            {
                controller.Open(p);
                Check(!controller.Info.Contains("配置未完成") && controller.Info.Contains(hardwareOnly ? "RDY=OUTH5" : "RDY=OUTH1") && driver.Writes == 0,
                    "Existing hardware RDY configuration was rejected or modified");
                controller.MoveTo(-10, 50, CancellationToken.None);
                Check(controller.ReadPosition() == -10 && driver.HomeCoilWrites == 0 && driver.Starts == 1, "Hardware/mixed output state was read from the wrong address or bit");
            }
        }
        var duplicate = new DriverFake(); duplicate.CommunicationOutputs[3] = 1;
        using (var controller = new LmiMotor(_ => duplicate))
        {
            controller.Open(p); Check(!controller.Info.Contains("配置未完成"), "Duplicate output assignments were incorrectly treated as conflicting inputs");
        }
        var unready = new DriverFake { NotReady = true }; unready.CommunicationOutputs[1] = 0;
        using (var controller = new LmiMotor(_ => unready))
        {
            controller.Open(p); Check(controller.ReadPosition() == 0 && unready.Writes == 0, "Unready driver could not be inspected without control writes");
            try { controller.MoveTo(0, 50, CancellationToken.None); throw new Exception("Hardware RDY=OFF allowed movement"); }
            catch (InvalidOperationException ex) { Check(ex.Message.Contains("未就绪") && unready.HomeCoilWrites == 0 && unready.Starts == 0, "Ready interlock was bypassed"); }
        }
        var missing = new DriverFake(); missing.CommunicationOutputs[1] = 0; missing.HardwareOutputs[0] = 0;
        using (var controller = new LmiMotor(_ => missing))
        {
            controller.Open(p); Check(controller.Info.Contains("RDY=未配置") && controller.Info.Contains("PA3_51～55"), "Missing RDY did not report actual assignments");
            try { controller.MoveTo(10, 50, CancellationToken.None); throw new Exception("No RDY allowed motion"); }
            catch (InvalidOperationException ex) { Check(ex.Message.Contains("RDY") && missing.Writes == 0, "Missing RDY was ignored"); }
        }
        var inverted = new DriverFake { HardwareInversion = 1 }; inverted.CommunicationOutputs[1] = 0;
        using (var controller = new LmiMotor(_ => inverted))
        {
            controller.Open(p); Check(controller.Info.Contains("反转"), "Inverted hardware RDY was interpreted as a normal logical signal");
            try { controller.MoveTo(0, 50, CancellationToken.None); throw new Exception("Ambiguous inverted RDY allowed movement"); }
            catch (InvalidOperationException ex) { Check(ex.Message.Contains("反转") && inverted.Writes == 0, "Inverted hardware signal bypassed interlock"); }
        }
        // 该通道反转不妨碍使用另一条未反转硬件输出，或优先使用通信 OUT。
        inverted.HardwareOutputs[4] = 1;
        using (var controller = new LmiMotor(_ => inverted)) { controller.Open(p); Check(controller.Info.Contains("RDY=OUTH5"), "Uninverted hardware alternative was not selected"); }
        inverted.CommunicationOutputs[1] = 1;
        using (var controller = new LmiMotor(_ => inverted)) { controller.Open(p); Check(controller.Info.Contains("RDY=OUTC2") && !controller.Info.Contains("配置未完成"), "Communication OUT did not take priority over inverted hardware"); }
    }
    private static void MotorDiagnostics()
    {
        var driver = new DriverFake(); driver.CommunicationOutputs[1] = 0;
        var cam = new LmiCam(() => new Fake("A"), Path.Combine(root, Guid.NewGuid().ToString("N")), () => new LmiMotor(_ => driver));
        cam.UpdateSettings(new LmiParam(), new LmiSubParam { CaptureRows = 2, ImageRows = 2, ImageColumns = 2, MotorScan = new LmiMotorScanParam { Enabled = true } });
        using (var form = new LmiFormCamSet(cam))
        {
            UiAction(form, "OnFormLoad"); UiAction(form, "MotorConnectClick"); UiAction(form, "Poll");
            Check(cam.IsMotorConnected && Field<TextBox>(form, "log").Text.Contains("RDY=OUTH1") && !Field<TextBox>(form, "log").Text.Contains(" TX "), "Summary view did not show the hardware mapping or incorrectly flooded packets");
            string file = File.ReadAllText(cam.DiagnosticLogPath);
            Check(file.Contains(" TX ") && file.Contains(" RX ") && file.Contains("address=0x4000") && file.Contains("station=1") &&
                file.Contains("PA3_51..55") && file.Contains("dataBits=8"), "Connection diagnostics omitted raw exchange or configuration");
            Field<CheckBox>(form, "motorShowProtocol").Checked = true;
            UiAction(form, "MotorReadClick"); UiAction(form, "Poll");
            Check(Field<TextBox>(form, "log").Text.Contains(" TX ") && Field<TextBox>(form, "log").Text.Contains(" RX "), "Detailed UI switch did not reveal raw transactions");
            string report = (string)typeof(LmiFormCamSet).GetMethod("BuildMotorDiagnosticText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(form, null);
            Check(report.Contains("界面编辑参数") && report.Contains("运行参数") && report.Contains("RDY=OUTH1") && report.Contains(cam.DiagnosticLogPath), "Copied diagnostic context is incomplete");
            UiAction(form, "ClearMotorLogClick"); Check(File.ReadAllText(cam.DiagnosticLogPath).Contains(" TX "), "Clearing UI deleted persistent diagnostics");
            Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
            WaitMotorReturn(cam);
            file = File.ReadAllText(cam.DiagnosticLogPath);
            Check(!file.Contains("HOME begin") && file.Contains("mode=absolute") && file.Contains("MOVE completed") && file.Contains("CAMERA A triggered") && file.Contains("CAPTURE finished") && file.Contains("RETURN completed") && file.Contains("sourceOp=") && file.Contains("op="), "Motion/camera/return correlation is incomplete");
            driver.FailCommunication = true;
            Check(!cam.ReadMotorPosition(), "Injected communication failure ignored");
            file = File.ReadAllText(cam.DiagnosticLogPath);
            Check(file.Contains("FAILED") && file.Contains("communication failure") && file.Contains("elapsed=") && file.Contains("System.IO.IOException"), "Failure lost packet context or stack trace");
            driver.FailCommunication = false;
        }
        cam.Close();
    }
    private static void MotorDiagnosticRotation()
    {
        string directory = Path.Combine(root, Guid.NewGuid().ToString("N"));
        var logger = new LmiDiagnosticLog(directory, 1024, 2);
        for (int i = 0; i < 80; i++) logger.Write("entry" + i + " " + new string('x', 80));
        Check(string.IsNullOrEmpty(logger.LastError) && Directory.GetFiles(directory).Length == 3 && File.ReadAllText(logger.FilePath).Contains("entry79"), "Diagnostic rotation lost newest logs or retained unbounded files");
        string blocked = Path.Combine(directory, "blocked"); File.WriteAllText(blocked, "file blocks directory creation");
        var failing = new LmiDiagnosticLog(Path.Combine(blocked, "subdirectory")); failing.Write("must not throw");
        Check(!string.IsNullOrEmpty(failing.LastError), "Logging failure was silently hidden from diagnostics");
        var driver = new DriverFake();
        using (var controller = new LmiMotor(_ => driver))
        {
            controller.Trace += _ => { throw new IOException("logging sink failure"); };
            controller.Open(new LmiMotorParam()); controller.MoveTo(-10, 50, CancellationToken.None);
            Check(controller.ReadPosition() == -10, "Logging subscriber failure interrupted control");
        }
    }
    private static void MotorDesignerHost()
    {
        using (var surface = new System.ComponentModel.Design.DesignSurface())
        {
            surface.BeginLoad(typeof(LmiFormCamSet));
            Check(surface.IsLoaded, "WinForms designer host did not load: " + string.Join(";", surface.LoadErrors.Cast<object>().Select(x => x.ToString())));
            var host = (System.ComponentModel.Design.IDesignerHost)surface.GetService(typeof(System.ComponentModel.Design.IDesignerHost));
            var form = (LmiFormCamSet)host.RootComponent;
            Check(Field<TabControl>(form, "settingsTabs").TabPages.Count == 2 && Field<ComboBox>(form, "motorDataBits").Items.Count == 4 &&
                Field<Button>(form, "motorCopyDiagnostics").Text == "复制诊断", "Designer host lost the motor controls");
        }
    }
    private static DriverFake ObservedDriveWithoutHomeOutput()
    {
        return new DriverFake
        {
            CommunicationInputs = new[] { 23, 36, 38, 4, 5, 51, 52, 53, 2, 3, 31, 32, 0, 0, 0, 0 },
            CommunicationOutputs = new[] { 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }
        };
    }
    private static void MotorNoHomeMappings()
    {
        foreach (bool orgMapped in new[] { false, true })
        {
            var driver = ObservedDriveWithoutHomeOutput();
            if (!orgMapped) driver.CommunicationInputs[4] = 0;
            using (var controller = new LmiMotor(_ => driver))
            {
                controller.Open(new LmiMotorParam { MoveTimeoutMs = 100 });
                Check(!controller.Info.Contains("配置未完成") && controller.Info.Contains("绝对定位") && controller.Info.Contains("RDY=OUTH1"), "Direct positioning required homing assignments");
                foreach (double target in new[] { -10.0, 0, 135 }) controller.MoveTo(target, 50, CancellationToken.None);
                controller.Stop();
                Check(driver.Starts == 3 && driver.Target == 81000 && driver.HomeCoilWrites == 0 && driver.HomeParameterReads == 0 && driver.ParameterWrites == 0,
                    "Direct movement touched ORG or drive parameters");
            }
        }
        var scanDriver = ObservedDriveWithoutHomeOutput(); scanDriver.CommunicationInputs[4] = 0;
        var cam = new LmiCam(() => new Fake("A"), Path.Combine(root, Guid.NewGuid().ToString("N")), () => new LmiMotor(_ => scanDriver));
        cam.UpdateSettings(new LmiParam(), new LmiSubParam { CaptureRows = 2, ImageRows = 2, ImageColumns = 2,
            MotorScan = new LmiMotorScanParam { Enabled = true, StartMm = -5, EndMm = 135 } });
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        WaitMotorReturn(cam);
        Check(cam.ImageFinish == 1 && scanDriver.Starts == 3 && scanDriver.Targets.SequenceEqual(new[] { -3000, 81000, 0 }), "Scan/return required an ORG/home-complete mapping: " + cam.ErrMsg);
        cam.Close();
        Check(scanDriver.HomeCoilWrites == 0 && scanDriver.HomeParameterReads == 0 && scanDriver.ParameterWrites == 0, "Scan/close touched homing or coordinate settings");
    }
    private static void MotorReadOnlyDiagnostics()
    {
        var driver = ObservedDriveWithoutHomeOutput(); driver.Alarm = 0x25;
        var cam = new LmiCam(() => new Fake("A"), Path.Combine(root, Guid.NewGuid().ToString("N")), () => new LmiMotor(_ => driver));
        Check(cam.ConnectMotor() && cam.ReadMotorPosition(), cam.ErrMsg);
        Check(cam.MotorDiagnosticInfo.Contains("0x25") && cam.MotorDiagnosticInfo.Contains("oF") && cam.MotorDiagnosticInfo.Contains("positionDeviation=") &&
            cam.MotorDiagnosticInfo.Contains("CONTH=") && cam.MotorDiagnosticInfo.Contains("electronicGear=") && driver.Writes == 0,
            "Read-only diagnosis reset an alarm, omitted fault context or sent a control command");
        driver.Alarm = 0;
        Check(cam.MoveMotor(-10), cam.ErrMsg); Wait(cam);
        Check(driver.Starts == 1 && driver.Target == -6000 && cam.MotorPositionMm == -10, "Direct movement still depended on a homing state");
        cam.Close();
        Check(driver.HomeCoilWrites == 0 && driver.HomeParameterReads == 0 && driver.ParameterWrites == 0, "Diagnosis/recovery touched ORG or parameters");
    }
    private static void MotorSettings()
    {
        var p = new LmiMotorParam(); Check(p.ToPosition(10) == 6000 && p.ToSpeed(50) == 60000, "Mechanical units differ");
        Check(p.ToPosition(-10) == -6000 && p.ToPosition(-150) == -90000, "Negative coordinates or negative travel boundary rejected");
        Throws(() => p.ToPosition(-151));
        Throws(() => new LmiMotorParam { TravelMm = 1000000, PulsesPerRevolution = 10001 }.ToPosition(-1000000));
        foreach (int bits in new[] { 5, 6, 7, 8 }) new LmiMotorParam { DataBits = bits }.Validate();
        Throws(() => new LmiMotorParam { DataBits = 4 }.Validate()); Throws(() => new LmiMotorParam { DataBits = 9 }.Validate());
        Throws(() => new LmiMotorParam { LeadMm = 0 }.Validate());
        Throws(() => new LmiMotorParam { PositionToleranceMm = double.NaN }.Validate());
        Throws(() => p.ToPosition(151)); Throws(() => new LmiMotorParam { Station = 0 }.Validate());
        var old = (LmiParam)new XmlSerializer(typeof(LmiParam)).Deserialize(new StringReader("<LmiParam><Ip0>192.168.1.10</Ip0></LmiParam>"));
        Check(old.Motor.PortName == "COM2" && old.Motor.DataBits == 8, "Old XML lost motor defaults");
        var oldMotor = (LmiParam)new XmlSerializer(typeof(LmiParam)).Deserialize(new StringReader("<LmiParam><Motor><PortName>COM3</PortName></Motor></LmiParam>"));
        Check(oldMotor.Motor.DataBits == 8, "Existing motor XML without data bits no longer defaults to 8");
        var oldScan = (LmiSubParam)new XmlSerializer(typeof(LmiSubParam)).Deserialize(new StringReader("<LmiSubParam />"));
        Check(!oldScan.MotorScan.Enabled, "Old profile unexpectedly enabled motion");
        var cam = MotorCamera(new FakeMotor(), new Fake("A")); cam.Param.Motor.PortName = "COM7"; cam.Param.Motor.DataBits = 7;
        cam.SubParam.MotorScan.Enabled = true; cam.SubParam.MotorScan.StartMm = -12; cam.SubParam.MotorScan.EndMm = -100;
        cam.CopyParam("默认", "scan2"); cam.ParamName = "scan2"; cam.SubParam.MotorScan.StartMm = -15;
        cam.ParamName = "默认"; Check(cam.SubParam.MotorScan.StartMm == -12, "Profile motor settings shared by reference");
        var copy = cam.Param.Clone(); copy.Motor.LeadMm = 8; Check(cam.Param.Motor.LeadMm == 5, "Connection clone is shallow");
        Check(cam.Save(), cam.ErrMsg);
        var loaded = new LmiCam(() => new Fake("A"), Field<string>(cam, "dataPath")); Check(loaded.Load(), loaded.ErrMsg);
        Check(loaded.Param.Motor.PortName == "COM7" && loaded.Param.Motor.DataBits == 7 && loaded.SubParam.MotorScan.StartMm == -12 &&
            loaded.SubParam.MotorScan.EndMm == -100 && loaded.SubParam.MotorScan.Enabled, "Signed motor settings or serial data bits not restored");
        loaded.ParamName = "scan2"; Check(loaded.SubParam.MotorScan.StartMm == -15, "Copied motor settings not restored");
        loaded.Param.Motor.TravelMm = 50; Check(!loaded.Save(), "Out of range enabled profile persisted");
    }
    private static void NegativeMotorScan()
    {
        foreach (var coordinates in new[] { new[] { -10.0, -130.0 }, new[] { -10.0, 130.0 }, new[] { 10.0, -130.0 } })
        {
            var driver = new DriverFake();
            var cam = new LmiCam(() => new Fake("A"), Path.Combine(root, Guid.NewGuid().ToString("N")), () => new LmiMotor(_ => driver));
            cam.UpdateSettings(new LmiParam(), new LmiSubParam { CaptureRows = 2, ImageRows = 2, ImageColumns = 2,
                MotorScan = new LmiMotorScanParam { Enabled = true, StartMm = coordinates[0], EndMm = coordinates[1] } });
            Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
            WaitMotorReturn(cam);
            Check(cam.CamFinish == 1 && cam.ImageFinish == 1 && driver.Targets.SequenceEqual(new[] { (int)(coordinates[0] * 600), (int)(coordinates[1] * 600), 0 }) &&
                cam.MotorPositionMm == 0 && driver.HomeCoilWrites == 0 && driver.ParameterWrites == 0, "Signed scan/return failed: " + cam.ErrMsg);
            cam.Close();
        }
    }
    private static LmiCam MotorCamera(FakeMotor motor, params Fake[] devices)
    {
        var queue = new Queue<Fake>(devices);
        var cam = new LmiCam(() => queue.Dequeue(), Path.Combine(root, Guid.NewGuid().ToString("N")), () => motor);
        cam.UpdateSettings(new LmiParam(), new LmiSubParam { CaptureRows = 2, ImageRows = 2, ImageColumns = 2, OutputGray = true,
            MotorScan = new LmiMotorScanParam { Enabled = true } }); return cam;
    }
    private static void Until(Func<bool> condition)
    {
        Check(SpinWait.SpinUntil(condition, 3000), "Expected asynchronous operation did not occur");
    }
    private static void WaitMotorReturn(LmiCam cam)
    {
        Until(() => !cam.IsMotorReturning);
        Check(string.IsNullOrEmpty(cam.MotorReturnError), cam.MotorReturnError);
    }
    private static void MotorScanSequence()
    {
        var motor = new FakeMotor { BlockStart = true, BlockEnd = true };
        var a = new Fake("A") { Block = true }; var b = new Fake("B") { Block = true };
        var cam = MotorCamera(motor, a, b); cam.SubParam.IsTwo = true; cam.SubParam.FrameTriggerMode = LmiFrameTriggerMode.IO;
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Until(() => motor.Starting);
        Check(cam.IsAcquiring && cam.CamFinish == 0 && !calls.Contains("A.arm"), "Camera armed before start arrival");
        motor.BlockStart = false; Until(() => motor.Ending);
        Check(calls.IndexOf("motor.start.arrived") < calls.IndexOf("A.arm") && calls.IndexOf("B.arm") < calls.IndexOf("A.trigger") &&
            calls.IndexOf("B.trigger") < calls.IndexOf("motor.end"), "Move/arm/trigger ordering differs");
        Check(a.ConfiguredFrameMode == LmiFrameTriggerMode.软触发 && cam.SubParam.FrameTriggerMode == LmiFrameTriggerMode.IO, "Motor scan did not use temporary software start");
        a.Block = b.Block = false; Until(() => !a.Receiving && !b.Receiving);
        Check(cam.CamFinish == 0 && cam.IsAcquiring, "Published before end arrival");
        motor.BlockEnd = false; Wait(cam); Check(cam.CamFinish == 1, cam.ErrMsg); cam.Close();

        motor = new FakeMotor(); a = new Fake("A") { Block = true }; cam = MotorCamera(motor, a);
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Until(() => motor.EndArrived);
        Check(cam.CamFinish == 0 && cam.IsAcquiring, "End arrival incorrectly replaced image completion");
        a.Block = false; Wait(cam); Check(cam.CamFinish == 1 && cam.ImageFinish == 1, cam.ErrMsg); cam.Close();
    }
    private static void MotorScanFailures()
    {
        foreach (int failure in new[] { 0, 1, 2, 3 })
        {
            var motor = new FakeMotor { FailOpen = failure == 0, FailStart = failure == 1, FailEnd = failure == 2, BlockEnd = failure == 3 };
            var cam = MotorCamera(motor, new Fake("A") { Block = failure == 2, FailReceive = failure == 3 });
            Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
            Check(cam.CamFinish < 0 && cam.ImageFinish < 0 && cam.GetHeightImage(0) == null, "Failure published scan output");
            Check(!cam.IsMotorReturning && !motor.Targets.Contains(0), "A failed scan started an automatic return");
            if (failure < 2) Check(!calls.Contains("A.arm"), "Start failure triggered camera");
            if (failure > 0) Check(motor.Stops > 0, "Failure did not stop motor");
            Check(cam.ErrMsg.Contains(failure == 3 ? "receive failure" : "motor failure"), "Original failure lost: " + cam.ErrMsg); cam.Close(); calls.Clear();
        }
    }
    private static void MotorScanCancellation()
    {
        foreach (bool end in new[] { false, true })
        {
            var motor = new FakeMotor { BlockStart = !end, BlockEnd = end };
            var cam = MotorCamera(motor, new Fake("A") { Block = true }); Check(cam.Open() && cam.Start(), cam.ErrMsg);
            Until(() => end ? motor.Ending : motor.Starting);
            Check(cam.Stop(), cam.ErrMsg); Check(!cam.IsAcquiring && cam.CamFinish < 0 && motor.Stops > 0, "Stop failed to cancel motor scan");
            if (!end) Check(!calls.Contains("A.arm"), "Cancelled start later triggered camera");
            Check(cam.Close() && motor.Disposed && !motor.MovingAtDispose, "Motor disposed while moving"); calls.Clear();
        }
    }
    private static void MotorUi()
    {
        var motor = new FakeMotor { BlockStart = true }; var cam = MotorCamera(motor);
        using (var form = new LmiFormCamSet(cam))
        {
            UiAction(form, "OnFormLoad");
            Field<TextBox>(form, "motorPort").Text = "COM8"; Field<NumericUpDown>(form, "motorStart").Value = -20;
            Field<NumericUpDown>(form, "motorEnd").Value = -100; Field<NumericUpDown>(form, "motorStandby").Value = -5;
            Field<ComboBox>(form, "motorDataBits").SelectedItem = 7;
            UiAction(form, "SaveSettingsClick");
            Check(cam.Param.Motor.PortName == "COM8" && cam.Param.Motor.DataBits == 7 && cam.SubParam.MotorScan.StartMm == -20 &&
                cam.SubParam.MotorScan.EndMm == -100 && cam.SubParam.MotorScan.StandbyMm == -5, "Signed motor UI edits or serial data bits not saved");
            typeof(LmiFormCamSet).GetMethod("EditProfile", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(form, null);
            Check(Field<NumericUpDown>(form, "motorStart").Value == -20 && Field<NumericUpDown>(form, "motorEnd").Value == -100 &&
                (int)Field<ComboBox>(form, "motorDataBits").SelectedItem == 7, "UI reload lost negative coordinates or serial data bits");
            // 不连接相机也能执行电机调试，且参数/运动按钮互锁，停止仍可用。
            Field<NumericUpDown>(form, "motorTarget").Value = -10; UiAction(form, "MotorMoveClick"); Until(() => motor.Starting);
            Check(!Field<Button>(form, "motorToZero").Enabled && !Field<NumericUpDown>(form, "motorStart").Enabled &&
                !Field<ComboBox>(form, "motorDataBits").Enabled && motor.OpenDataBits == 7 && Field<Button>(form, "motorStop").Enabled,
                "Debug operation does not lock out concurrent commands");
            UiAction(form, "StopClick"); Check(!cam.IsAcquiring, cam.ErrMsg);
            motor.BlockStart = false; UiAction(form, "MotorToZeroClick"); Wait(cam); UiAction(form, "Poll");
            Check(motor.Targets.SequenceEqual(new[] { -10.0, 0 }) && Field<Label>(form, "motorPosition").Text == "0.000" &&
                Field<Label>(form, "motorStage").Text.Contains("绝对坐标定位"), "Direct/zero-position debug status not updated");
        }
        cam.Close();
    }
    private static void MotorDirectPositioning()
    {
        var motor = new FakeMotor(); var cam = MotorCamera(motor, new Fake("A"), new Fake("A2"));
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        WaitMotorReturn(cam);
        Check(motor.Targets.SequenceEqual(new[] { 10.0, 130.0, 0 }) && calls.IndexOf("motor.start.arrived") < calls.IndexOf("A.trigger") && cam.ImageFinish == 1,
            "First scan did not go directly to its start coordinate");
        Check(cam.Start(), cam.ErrMsg); Wait(cam); WaitMotorReturn(cam);
        cam.CopyParam("默认", "direct-scan"); cam.ParamName = "direct-scan";
        Check(cam.Start(), cam.ErrMsg); Wait(cam); WaitMotorReturn(cam);
        Check(motor.Targets.Count == 9 && cam.ImageFinish == 1, "Repeated/profile scan added an unexpected movement");
        Check(cam.Close() && cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam); WaitMotorReturn(cam);
        Check(motor.Targets.Count == 12 && cam.ImageFinish == 1, "Reconnect added an unexpected movement");
        var connection = cam.Param.Clone(); connection.Motor.LeadMm = 6;
        cam.UpdateSettings(connection, cam.SubParam.Clone());
        Check(cam.Start(), cam.ErrMsg); Wait(cam); WaitMotorReturn(cam);
        Check(motor.Targets.Count == 15 && cam.ImageFinish == 1 && motor.Targets.All(x => x == 10 || x == 130 || x == 0), "Changed settings added an unexpected movement"); cam.Close();
        foreach (bool cancelled in new[] { false, true })
        {
            motor = new FakeMotor { FailStart = !cancelled, BlockStart = cancelled }; cam = MotorCamera(motor, new Fake("A"));
            Check(cam.Open() && cam.Start(), cam.ErrMsg);
            if (cancelled) { Until(() => motor.Starting); Check(cam.Stop(), cam.ErrMsg); } else Wait(cam);
            motor.FailStart = false; motor.BlockStart = false;
            Check(cam.Start(), cam.ErrMsg); Wait(cam); WaitMotorReturn(cam);
            Check(cam.ImageFinish == 1 && motor.Targets.SequenceEqual(new[] { 10.0, 10.0, 130.0, 0 }), "Failure/cancellation recovery added an unexpected movement");
            cam.Close(); calls.Clear();
        }
        motor = new FakeMotor(); cam = MotorCamera(motor, new Fake("A")); cam.SubParam.MotorScan.Enabled = false;
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam);
        Check(motor.Targets.Count == 0 && !cam.IsMotorConnected && cam.ImageFinish == 1, "Disabled motor scan moved the motor"); cam.Close();
    }
    private static void MotorZeroPositioning()
    {
        var driver = ObservedDriveWithoutHomeOutput();
        var cam = new LmiCam(() => new Fake("A"), Path.Combine(root, Guid.NewGuid().ToString("N")), () => new LmiMotor(_ => driver));
        var connection = new LmiParam(); connection.Motor.ReturnSpeedMmPerSecond = 12.5;
        cam.UpdateSettings(connection, new LmiSubParam { MotorScan = new LmiMotorScanParam { StartMm = -5, EndMm = 135, StandbyMm = 2 } });
        using (var form = new LmiFormCamSet(cam))
        {
            UiAction(form, "OnFormLoad");
            var targets = new[] { -5.0, 135, 2, 0 };
            var actions = new[] { "MotorToStartClick", "MotorToEndClick", "MotorToStandbyClick", "MotorToZeroClick" };
            for (int i = 0; i < actions.Length; i++)
            {
                UiAction(form, actions[i]); Wait(cam); UiAction(form, "Poll");
                Check(cam.MotorPositionMm == targets[i] && driver.Target == targets[i] * 600 && driver.Speed == 15000 && driver.Starts == i + 1,
                    "Manual preset/zero did not use a single absolute move at the return speed: " + actions[i]);
            }
            Check(Field<Button>(form, "motorToZero").Text == "原点定位" && Field<Label>(form, "motorPosition").Text == "0.000", "Zero-position button did not show the new semantics");
        }
        cam.Close();
        Check(driver.HomeCoilWrites == 0 && driver.HomeParameterReads == 0 && driver.ParameterWrites == 0, "Manual preset/zero/stop sent a homing or parameter command");
    }
    private static void MotorBackgroundReturn()
    {
        var motor = new FakeMotor { BlockReturn = true }; var device = new Fake("A") { Block = true };
        var cam = MotorCamera(motor, device);
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Until(() => motor.EndArrived);
        Check(!cam.IsMotorReturning && motor.Targets.SequenceEqual(new[] { 10.0, 130.0 }), "Return started before the image was received");
        device.Block = false; Wait(cam); Until(() => motor.Returning);
        Check(cam.IsMotorReturning && !cam.IsAcquiring && cam.CamFinish == 1 && cam.ImageFinish == 1,
            "A blocked return delayed acquisition/image completion");
        var pixels = cam.GetHeightImage(0).ToArray();
        using (var image = cam.GetMergeHeightHImage())
            Check(image != null && image.IsInitialized() && cam.GetGrayImage(0) != null, "Images were unavailable to processing while returning");
        using (var form = new LmiFormCamSet(cam))
        {
            UiAction(form, "OnFormLoad"); UiAction(form, "Poll");
            Check(!Field<Button>(form, "motorMove").Enabled && !Field<Button>(form, "motorConnect").Enabled && Field<Button>(form, "motorStop").Enabled &&
                Field<Label>(form, "motorStage").Text.Contains("后台返回"), "Return was hidden or allowed competing manual commands");
            motor.BlockReturn = false; WaitMotorReturn(cam); UiAction(form, "Poll");
            Check(Field<Button>(form, "motorMove").Enabled && cam.MotorPositionMm == 0, "Motor controls were not released after return");
        }
        Check(cam.CamFinish == 1 && cam.ImageFinish == 1 && cam.GetHeightImage(0).SequenceEqual(pixels) && !motor.ConcurrentMove, "Return changed captured data or overlapped moves");
        string log = File.ReadAllText(cam.DiagnosticLogPath);
        Check(log.Contains("RETURN scheduled") && log.Contains("RETURN completed") && log.Contains("sourceOp="), "Return lifecycle was not logged");
        cam.Close();
    }
    private static void MotorReturnSerialization()
    {
        foreach (bool manual in new[] { false, true })
        {
            var motor = new FakeMotor { BlockReturn = true }; var cam = MotorCamera(motor, new Fake("A"));
            Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam); Until(() => motor.Returning);
            Check(!cam.ReadMotorPosition() && !cam.ConnectMotor(), "Read/reconnect competed with the returning motor");
            cam.Param.Motor.ReturnSpeedMmPerSecond = 12;
            Check(manual ? cam.MoveMotor(25) : cam.Start(), cam.ErrMsg);
            Until(() => cam.AcquisitionStage.Contains("等待上一轮"));
            Check(cam.IsAcquiring && motor.Targets.SequenceEqual(new[] { 10.0, 130.0, 0 }) && !motor.Disposed && motor.LastSpeed == 50,
                "Next action overlapped/disposed the old return or changed its settings snapshot");
            motor.BlockReturn = false; Wait(cam); WaitMotorReturn(cam);
            Check(!motor.ConcurrentMove && !motor.MovingAtDispose && motor.Targets.SequenceEqual(manual ? new[] { 10.0, 130.0, 0, 25 } : new[] { 10.0, 130.0, 0, 10, 130, 0 }),
                "Queued motor operations ran out of order");
            if (!manual) Check(cam.CamFinish == 1 && cam.ImageFinish == 1, "Next scan failed after waiting for return");
            cam.Close(); calls.Clear();
        }
    }
    private static void MotorReturnStop()
    {
        foreach (bool close in new[] { false, true })
        {
            var motor = new FakeMotor { BlockReturn = true }; var cam = MotorCamera(motor, new Fake("A"));
            Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam); Until(() => motor.Returning);
            var pixels = cam.GetHeightImage(0).ToArray();
            Check(close ? cam.Close() : cam.Stop(), cam.ErrMsg);
            Check(!cam.IsMotorReturning && !motor.Moving && motor.Stops > 0 && !motor.MovingAtDispose && !motor.ConcurrentMove, "Stop/close did not join the returning motor");
            if (!close)
            {
                Check(cam.CamFinish == 1 && cam.ImageFinish == 1 && cam.GetHeightImage(0).SequenceEqual(pixels), "Cancelling return invalidated a completed image");
                Check(cam.MotorReturnStage.Contains("已停止"), "Return cancellation state was not reported");
                cam.Close();
            }
            else Check(motor.Disposed && !cam.IsMotorConnected, "Close did not release the idle motor");
            calls.Clear();
        }
        var queuedMotor = new FakeMotor { BlockReturn = true }; var queuedCam = MotorCamera(queuedMotor, new Fake("A"));
        Check(queuedCam.Open() && queuedCam.Start(), queuedCam.ErrMsg); Wait(queuedCam); Until(() => queuedMotor.Returning);
        Check(queuedCam.Start(), queuedCam.ErrMsg); Until(() => queuedCam.AcquisitionStage.Contains("等待上一轮"));
        Check(queuedCam.Stop(), queuedCam.ErrMsg);
        Check(!queuedCam.IsAcquiring && !queuedCam.IsMotorReturning && queuedCam.ImageFinish < 0 &&
            queuedMotor.Targets.SequenceEqual(new[] { 10.0, 130.0, 0 }) && !queuedMotor.ConcurrentMove,
            "Stop allowed a queued scan to start moving after cancellation");
        Check(queuedCam.Close() && !queuedMotor.MovingAtDispose, queuedCam.ErrMsg);
    }
    private static void MotorReturnFailure()
    {
        var motor = new FakeMotor { FailReturn = true }; var cam = MotorCamera(motor, new Fake("A"));
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Wait(cam); Until(() => !cam.IsMotorReturning);
        Check(cam.CamFinish == 1 && cam.ImageFinish == 1 && cam.GetHeightImage(0) != null && string.IsNullOrEmpty(cam.ErrMsg) &&
            cam.MotorReturnError.Contains("motor failure") && motor.Stops > 0, "Return fault changed image completion or was not reported separately");
        Check(File.ReadAllText(cam.DiagnosticLogPath).Contains("RETURN failed"), "Return fault was not persisted");
        Check(cam.Start(), cam.ErrMsg); Wait(cam);
        Check(cam.ImageFinish < 0 && motor.Targets.Count == 3 && cam.ErrMsg.Contains("后台返回0mm失败"), "A new scan ignored the previous return failure");
        motor.FailReturn = false;
        Check(cam.MoveMotorToZero(), cam.ErrMsg); Wait(cam);
        Check(string.IsNullOrEmpty(cam.MotorReturnError), "Successful manual recovery did not clear the return error");
        Check(cam.Start(), cam.ErrMsg); Wait(cam); WaitMotorReturn(cam);
        Check(cam.ImageFinish == 1 && motor.Targets.SequenceEqual(new[] { 10.0, 130.0, 0, 0, 10, 130, 0 }), "Recovery failed to resume scan/return");
        cam.Close();
    }
    private static void MotorReturnDuringMergeFailure()
    {
        var motor = new FakeMotor { BlockReturn = true }; var a = new Fake("A"); var b = new Fake("B") { Block = true };
        var cam = MotorCamera(motor, a, b); cam.SubParam.IsTwo = true;
        Check(cam.Open() && cam.Start(), cam.ErrMsg); Until(() => motor.EndArrived && !a.Receiving);
        Check(!cam.IsMotorReturning && motor.Targets.Count == 2, "Return did not wait for both cameras");
        b.Block = false; Wait(cam); Until(() => motor.Returning);
        Check(cam.CamFinish == 1 && cam.ImageFinish < 0 && cam.IsMotorReturning && cam.GetHeightImage(0) != null && cam.GetHeightImage(1) != null,
            "Merge failure interrupted return or lost calibration images");
        motor.BlockReturn = false; WaitMotorReturn(cam);
        Check(cam.CamFinish == 1 && cam.ImageFinish < 0 && cam.MotorPositionMm == 0, "Return changed image failure state");
        cam.Close();
    }
    private sealed class FakeMotor : ILmiMotor
    {
        public volatile bool BlockStart, BlockEnd, BlockReturn, Starting, Ending, Returning, EndArrived, Moving;
        public bool FailOpen, FailStart, FailEnd, FailReturn, Disposed, MovingAtDispose, ConcurrentMove;
        private int activeMoves;
        public string Info { get { return "模拟电机绝对定位信号分配"; } }
        public event Action<string> Trace { add { } remove { } }
        public event Action<double> PositionChanged { add { } remove { } }
        public int Stops, OpenDataBits;
        public double LastTarget, LastSpeed;
        public readonly List<double> Targets = new List<double>();
        private double position;
        private void Record(string message) { lock (calls) calls.Add("motor." + message); }
        public void Open(LmiMotorParam p) { OpenDataBits = p.DataBits; Record("open"); if (FailOpen) throw new IOException("motor failure open"); }
        public void MoveTo(double mm, double speed, CancellationToken token)
        {
            if (Interlocked.Increment(ref activeMoves) > 1)
            { ConcurrentMove = true; Interlocked.Decrement(ref activeMoves); throw new InvalidOperationException("Concurrent motor move"); }
            bool end = mm == 130, zero = mm == 0; Moving = true;
            try
            {
                token.ThrowIfCancellationRequested(); LastTarget = mm; LastSpeed = speed; Targets.Add(mm); Record(zero ? "return" : end ? "end" : "start");
                if (zero) Returning = true; else if (end) Ending = true; else Starting = true;
                if (zero ? FailReturn : end ? FailEnd : FailStart) throw new TimeoutException("motor failure move");
                while (zero ? BlockReturn : end ? BlockEnd : BlockStart) { token.ThrowIfCancellationRequested(); Thread.Sleep(5); }
                token.ThrowIfCancellationRequested(); position = mm;
                Record(zero ? "return.arrived" : end ? "end.arrived" : "start.arrived"); if (end) EndArrived = true;
            }
            finally { Moving = false; Returning = false; Interlocked.Decrement(ref activeMoves); }
        }
        public double ReadPosition() { return position; }
        public string ReadDiagnostics() { Record("diagnostics"); return "read-only driver diagnostics"; }
        public void Stop() { Stops++; Record("stop"); }
        public void Dispose() { MovingAtDispose = Moving; Disposed = true; }
    }
}
