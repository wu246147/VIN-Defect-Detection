using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Threading;

namespace Camera
{
    internal interface ILmiMotor : IDisposable
    {
        string Info { get; }
        event Action<string> Trace;
        event Action<double> PositionChanged;
        void Open(LmiMotorParam settings);
        void MoveTo(double positionMm, double speedMmPerSecond, CancellationToken token);
        double ReadPosition();
        string ReadDiagnostics();
        void Stop();
    }

    internal interface IAlpha7Transport : IDisposable { byte[] Exchange(byte[] request); }

    // ALPHA7E VV，手册第13章。一个数据地址对应一个32位值，寄存器数量为数据数量×2。
    internal sealed class Alpha7Protocol
    {
        private readonly IAlpha7Transport transport;
        private readonly byte station;
        private readonly Action<string> trace;
        private long transaction;
        internal Alpha7Protocol(IAlpha7Transport transport, int station, Action<string> trace = null) { this.transport = transport; this.station = checked((byte)station); this.trace = trace; }
        private void Log(string message) { try { trace?.Invoke(message); } catch { } }
        internal static byte[] WithCrc(IEnumerable<byte> data)
        {
            var bytes = data.ToList(); ushort crc = 0xffff;
            foreach (byte b in bytes)
            {
                crc ^= b;
                for (int i = 0; i < 8; i++) crc = (ushort)((crc >> 1) ^ ((crc & 1) != 0 ? 0xa001 : 0));
            }
            bytes.Add((byte)crc); bytes.Add((byte)(crc >> 8)); return bytes.ToArray();
        }
        private byte[] Send(byte[] request)
        {
            long id = Interlocked.Increment(ref transaction); var watch = Stopwatch.StartNew();
            string command = "station=" + request[0] + " FC=0x" + request[1].ToString("X2") + " address=0x" + request[2].ToString("X2") + request[3].ToString("X2");
            Log("RTU #" + id + " TX " + command + " bytes=" + BitConverter.ToString(request).Replace('-', ' '));
            try
            {
            byte[] response = transport.Exchange(request);
            Log("RTU #" + id + " RX elapsed=" + watch.ElapsedMilliseconds + "ms bytes=" + (response == null ? "<null>" : BitConverter.ToString(response).Replace('-', ' ')));
            if (response == null || response.Length < 5 || !WithCrc(response.Take(response.Length - 2)).SequenceEqual(response))
                throw new IOException("电机 Modbus 响应长度或 CRC 校验错误。");
            if (response[0] != station) throw new IOException("电机 Modbus 响应局号不匹配。");
            if (response[1] == (request[1] | 0x80)) throw new IOException("电机 Modbus 异常响应：0x" + response[2].ToString("X2"));
            if (response[1] != request[1]) throw new IOException("电机 Modbus 响应功能码不匹配。");
            return response;
            }
            catch (Exception ex) { Log("RTU #" + id + " FAILED " + command + " elapsed=" + watch.ElapsedMilliseconds + "ms " + ex); throw; }
        }
        internal int[] Read(ushort address, int count = 1)
        {
            if (count < 1 || count > 45) throw new ArgumentOutOfRangeException(nameof(count));
            byte[] response = Send(WithCrc(new byte[] { station, 3, (byte)(address >> 8), (byte)address, 0, (byte)(count * 2) }));
            if (response.Length != 5 + count * 4 || response[2] != count * 4) throw new IOException("电机 Modbus 读回数据长度错误。");
            var result = new int[count];
            for (int i = 0; i < count; i++)
            {
                int at = 3 + i * 4;
                result[i] = unchecked((int)((uint)response[at] << 24 | (uint)response[at + 1] << 16 | (uint)response[at + 2] << 8 | response[at + 3]));
            }
            Log("RTU READ address=0x" + address.ToString("X4") + " values=[" + string.Join(",", result) + "]");
            return result;
        }
        internal void Write(ushort address, params int[] values)
        {
            if (values.Length < 1 || values.Length > 9) throw new ArgumentOutOfRangeException(nameof(values));
            var bytes = new List<byte> { station, 0x10, (byte)(address >> 8), (byte)address, 0, (byte)(values.Length * 2), (byte)(values.Length * 4) };
            foreach (int value in values) { bytes.Add((byte)(value >> 24)); bytes.Add((byte)(value >> 16)); bytes.Add((byte)(value >> 8)); bytes.Add((byte)value); }
            byte[] response = Send(WithCrc(bytes));
            if (response.Length != 8 || !response.Take(6).SequenceEqual(bytes.Take(6))) throw new IOException("电机 Modbus 写入回执地址或数量不匹配。");
        }
        internal void SetCoil(int index, bool value)
        {
            ushort address = checked((ushort)(0x600 + index));
            byte[] request = WithCrc(new byte[] { station, 5, (byte)(address >> 8), (byte)address, value ? (byte)0xff : (byte)0, 0 });
            if (!Send(request).SequenceEqual(request)) throw new IOException("电机 Modbus 线圈写入回执不匹配。");
        }
    }

    internal sealed class Alpha7SerialTransport : IAlpha7Transport
    {
        private readonly SerialPort port;
        private readonly object sync = new object();
        private readonly int timeout;
        private readonly Stopwatch sinceResponse = Stopwatch.StartNew();
        internal Alpha7SerialTransport(LmiMotorParam p)
        {
            timeout = p.CommunicationTimeoutMs;
            port = new SerialPort(p.PortName, p.BaudRate, p.Parity, p.DataBits, p.StopBits) { ReadTimeout = timeout, WriteTimeout = timeout };
            try { port.Open(); }
            catch (Exception ex) { port.Dispose(); throw new IOException("打开电机串口失败（" + p + "）：" + ex.Message, ex); }
        }
        public byte[] Exchange(byte[] request)
        {
            lock (sync)
            {
                // 手册13.5.2：低波特率切换至少10ms，覆盖FC10写参数后的等待。
                int delay = 20 - (int)sinceResponse.ElapsedMilliseconds;
                if (delay > 0) Thread.Sleep(delay);
                port.DiscardInBuffer();
                port.Write(request, 0, request.Length);
                var watch = Stopwatch.StartNew();
                var data = new List<byte>();
                try
                {
                    int length = 3;
                    while (data.Count < length)
                    {
                        int remaining = timeout - (int)watch.ElapsedMilliseconds;
                        if (remaining <= 0) throw new TimeoutException("电机串口响应超时。");
                        port.ReadTimeout = remaining;
                        data.Add((byte)port.ReadByte());
                        if (data.Count == 3)
                        {
                            length = (data[1] & 0x80) != 0 ? 5 : data[1] == 3 ? data[2] + 5 : 8;
                            if (length > 185) throw new IOException("电机 Modbus 响应长度超限。");
                        }
                    }
                    return data.ToArray();
                }
                catch (Exception ex)
                {
                    throw new IOException("电机串口收发失败，已接收 " + data.Count + " 字节，partial RX=" + BitConverter.ToString(data.ToArray()).Replace('-', ' ') +
                        "，elapsed=" + watch.ElapsedMilliseconds + "ms，timeout=" + timeout + "ms：" + ex.Message, ex);
                }
                finally { sinceResponse.Restart(); }
            }
        }
        public void Dispose() { lock (sync) port.Dispose(); }
    }

    internal sealed class LmiMotor : ILmiMotor
    {
        private readonly Func<LmiMotorParam, IAlpha7Transport> factory;
        private IAlpha7Transport transport;
        private Alpha7Protocol bus;
        private LmiMotorParam settings;
        public string Info { get; private set; } = string.Empty;
        public event Action<string> Trace;
        public event Action<double> PositionChanged;
        private void Log(string message) { try { Trace?.Invoke(message); } catch { } }
        private int? lastOutputState;
        private string motionConfigurationError;
        private int start = -1, cancel = -1;
        private const int inPosition = 1, ready = 2;
        private OutputSignal positionOutput, readyOutput;
        private sealed class OutputSignal
        {
            internal bool Hardware;
            internal int Index;
            internal string Name { get { return (Hardware ? "OUTH" : "OUTC") + (Index + 1); } }
            internal bool IsOn(int communication, int hardware) { return ((Hardware ? hardware : communication) & (1 << Index)) != 0; }
        }
        internal LmiMotor() : this(p => new Alpha7SerialTransport(p)) { }
        internal LmiMotor(Func<LmiMotorParam, IAlpha7Transport> factory) { this.factory = factory; }
        public void Open(LmiMotorParam p)
        {
            Info = string.Empty; motionConfigurationError = null;
            start = cancel = -1; positionOutput = readyOutput = null;
            p.Validate(); settings = p.Clone();
            Log("OPEN begin " + settings); var opening = Stopwatch.StartNew(); lastOutputState = null;
            try
            {
                transport = factory(settings); bus = new Alpha7Protocol(transport, settings.Station, Log);
                // 通信建立与自动运动条件分开：只读取现场设置，不改写驱动器分配。
                int mode = bus.Read(0x4000)[0], positioning = bus.Read(0x4127)[0];
                var inputs = bus.Read(0x4208, 16); var outputs = bus.Read(0x4237, 16);
                var hardwareOutputs = bus.Read(0x4232, 5);
                int inversion = bus.Read(0x4247)[0]; // PA3_72，十进制各位对应 OUTH1～5。
                Log("CONFIG PA1_01=" + mode + " PA2_40=" + positioning + " PA3_09..24=[" + string.Join(",", inputs) + "] PA3_51..55=[" +
                    string.Join(",", hardwareOutputs) + "] PA3_56..71=[" + string.Join(",", outputs) + "] PA3_72=" + inversion.ToString("D5"));
                var errors = new List<string>();
                if (mode != 7 || positioning % 10 != 0)
                    errors.Add("需设置 PA1_01=7（定位运行）、PA2_40 末位=0（立即值运行）；当前值分别为 " + mode + "、" + positioning);
                start = FindInput(inputs, 4, "自动起动 START", errors); cancel = FindInput(inputs, 32, "定位取消", errors);
                positionOutput = FindOutput(outputs, hardwareOutputs, inversion, 2, "定位结束 INP", errors);
                readyOutput = FindOutput(outputs, hardwareOutputs, inversion, 1, "运行准备结束 RDY", errors);
                if (errors.Count > 0) motionConfigurationError = "串口通信已建立，但自动运动配置未完成：" + string.Join("；", errors);
                int alarm = bus.Read(0x2200)[0];
                Info = "串口通信已建立。START=" + InputName(start) + "，定位取消=" + InputName(cancel) +
                    "；INP=" + OutputName(positionOutput) + "，RDY=" + OutputName(readyOutput) + "。运动方式=立即值绝对定位；原点定位=移动到0mm，不执行ORG原点复归。" +
                    (motionConfigurationError == null ? "自动运动信号配置检查通过。" : motionConfigurationError) +
                    (alarm == 0 ? "" : " 当前驱动器报警：0x" + alarm.ToString("X2") + "，解除前不能运动。");
                Log("OPEN completed elapsed=" + opening.ElapsedMilliseconds + "ms " + Info);
            }
            catch (Exception ex) { Log("OPEN failed elapsed=" + opening.ElapsedMilliseconds + "ms " + ex); Dispose(); throw; }
        }
        private static string InputName(int index) { return index < 0 ? "未配置" : "CONTC" + (index + 1); }
        private static string OutputName(OutputSignal signal) { return signal == null ? "未配置" : signal.Name; }
        private static int FindInput(int[] assignments, int function, string name, List<string> errors)
        {
            int index = Array.IndexOf(assignments, function);
            if (index < 0 || Array.LastIndexOf(assignments, function) != index)
            {
                errors.Add("请在通信 CONT（PA3_09～24）中唯一分配“" + name + "”，当前值=[" + string.Join(",", assignments) + "]");
                return -1;
            }
            return index;
        }
        private static OutputSignal FindOutput(int[] communication, int[] hardware, int inversion, int function, string name, List<string> errors)
        {
            // 输出允许同一功能分配到多个端子，优先使用不受硬件极性影响的通信 OUT。
            int index = Array.IndexOf(communication, function);
            if (index >= 0) return new OutputSignal { Index = index };
            int digits = inversion;
            for (int i = 0; i < hardware.Length; i++, digits /= 10)
                if (hardware[i] == function && digits % 10 == 0 && inversion >= 0)
                    return new OutputSignal { Hardware = true, Index = i };
            string detail = Array.IndexOf(hardware, function) >= 0 ? "对应硬件输出设置了反转，不能直接将该端子电平作为逻辑完成状态；请在通信 OUT 另行分配此功能" :
                "未在通信 OUT（PA3_56～71）或硬件 OUTH（PA3_51～55）中找到该功能";
            errors.Add(name + "：" + detail + "。当前 PA3_51～55=[" + string.Join(",", hardware) + "]，PA3_56～71=[" +
                string.Join(",", communication) + "]，PA3_72=" + inversion.ToString("D5"));
            return null;
        }
        private void CheckAlarm()
        {
            int alarm = bus.Read(0x2200)[0];
            if (alarm != 0) throw new InvalidOperationException("电机驱动器报警：" + DescribeAlarm(alarm));
        }
        private static string DescribeAlarm(int code)
        {
            // 手册13.3.4的报警代码表；保留原始码，未知代码不推测含义。
            string detail = code == 0 ? "无报警" : code == 0x25 ? "oF，位置偏差超出：指令位置与反馈位置未跟随" :
                code == 0x03 ? "oS，超速" : code == 0x0f ? "oL1，过载1" : code == 0x10 ? "oL2，过载2" :
                code == 0x21 ? "LuP，主电路欠电压" : "请对照驱动器报警表";
            return "0x" + code.ToString("X2") + "（" + detail + "）";
        }
        public string ReadDiagnostics()
        {
            // 只读快照可在驱动器已有报警时使用，不发送ORG/START/取消/复位，不清除报警。
            var parts = new List<string>();
            Action<string> record = value => { parts.Add(value); Log("DIAGNOSTIC " + value); };
            Log("DIAGNOSTIC read-only begin; no control or parameter writes");
            try
            {
                int[] alarms = bus.Read(0x2200, 4);
                record("currentAlarm=" + DescribeAlarm(alarms[0]) + " history1..3=[" + string.Join(",", alarms.Skip(1).Select(DescribeAlarm)) + "]");
                int[] modes = bus.Read(0x2100, 2);
                record("controlMode=" + modes[0] + " actionMode=" + modes[1]);
                int[] monitoring = bus.Read(0x1000, 9);
                record("feedbackSpeed=" + monitoring[0] + "rpm commandSpeed=" + monitoring[1] + "rpm torque=" + monitoring[2] +
                    "% current=" + monitoring[4] + "% feedbackPosition=" + monitoring[6] + " commandPosition=" + monitoring[7] + " positionDeviation=" + monitoring[8]);
                int communicationInputs = bus.Read(0x0000)[0], communicationOutputs = bus.Read(0x0100)[0];
                int[] hardware = bus.Read(0x2000, 2);
                record("CONTC=0x" + communicationInputs.ToString("X4") + " OUTC=0x" + communicationOutputs.ToString("X4") +
                    " CONTH=0x" + hardware[0].ToString("X4") + " OUTH=0x" + hardware[1].ToString("X4"));
                record("PA3_01..24 inputFunctions=[" + string.Join(",", bus.Read(0x4200, 24)) + "] (CONTH1..8, CONTC1..16; raw states retained)");
                record("PA1_04 direction=" + bus.Read(0x4003)[0] + " PA1_06..07 electronicGear=[" + string.Join(",", bus.Read(0x4005, 2)) +
                    "] PA2_69 deviationLimit=" + bus.Read(0x4144)[0]);
                return string.Join(Environment.NewLine, parts);
            }
            catch (Exception ex) { Log("DIAGNOSTIC incomplete (no control writes): " + ex); throw; }
        }
        private int Outputs()
        {
            CheckAlarm();
            var signals = new[] { positionOutput, readyOutput }.Where(x => x != null).ToArray();
            int communication = signals.Any(x => !x.Hardware) ? bus.Read(0x100)[0] : 0;
            int hardware = signals.Any(x => x.Hardware) ? bus.Read(0x2001)[0] : 0;
            int state = (positionOutput.IsOn(communication, hardware) ? inPosition : 0) |
                (readyOutput.IsOn(communication, hardware) ? ready : 0);
            if (lastOutputState != state)
            {
                lastOutputState = state;
                Log("STATE OUTC=0x" + communication.ToString("X4") + " OUTH=0x" + hardware.ToString("X2") +
                    " RDY=" + ((state & ready) != 0) + "(" + readyOutput.Name + ") INP=" + ((state & inPosition) != 0) + "(" + positionOutput.Name +
                    ")");
            }
            return state;
        }
        public double ReadPosition()
        {
            try
            {
                int raw = bus.Read(0x1006)[0]; double mm = raw * settings.LeadMm / settings.PulsesPerRevolution;
                try { PositionChanged?.Invoke(mm); } catch { }
                Log("RTU POSITION raw=" + raw + " actual=" + mm.ToString("G10", System.Globalization.CultureInfo.InvariantCulture) + "mm");
                return mm;
            }
            catch (Exception ex) { Log("POSITION failed. " + ex); throw; }
        }
        public void MoveTo(double positionMm, double speedMmPerSecond, CancellationToken token)
        {
            var watch = Stopwatch.StartNew();
            try
            {
                int target = settings.ToPosition(positionMm), speed = settings.ToSpeed(speedMmPerSecond);
                Log("MOVE begin mode=absolute target=" + positionMm + "mm raw=" + target + " speed=" + speedMmPerSecond + "mm/s rawSpeed=" + speed);
                Prepare(token);
                bus.Write(0x5100, 0, target, speed, (int)Math.Round(settings.AccelerationMs * 10), (int)Math.Round(settings.DecelerationMs * 10));
                Pulse(start, token);
                WaitUntil(() => (Outputs() & (ready | inPosition)) == (ready | inPosition) &&
                    Math.Abs(ReadPosition() - positionMm) <= settings.PositionToleranceMm && bus.Read(0x1000)[0] == 0, token, "移动到 " + positionMm + " mm");
                Log("MOVE completed target=" + positionMm + "mm elapsed=" + watch.ElapsedMilliseconds + "ms");
            }
            catch (Exception ex) { Log("MOVE failed elapsed=" + watch.ElapsedMilliseconds + "ms " + ex); throw; }
        }
        private void Prepare(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (motionConfigurationError != null) throw new InvalidOperationException(motionConfigurationError);
            CheckAlarm(); // 已有报警时不先释放定位取消，更不发送运动指令。
            bus.SetCoil(cancel, false);
            int state = Outputs();
            if ((state & (ready | inPosition)) != (ready | inPosition)) throw new InvalidOperationException("电机未就绪或尚未到位：RDY=" +
                ((state & ready) != 0) + "（" + readyOutput.Name + "），INP=" + ((state & inPosition) != 0) + "（" + positionOutput.Name + "），请检查伺服使能、限位、停止信号。");
        }
        private void Pulse(int coil, CancellationToken token, Action observe = null)
        {
            token.ThrowIfCancellationRequested(); bus.SetCoil(coil, false);
            token.ThrowIfCancellationRequested(); bus.SetCoil(coil, true);
            try
            {
                var hold = Stopwatch.StartNew();
                do { observe?.Invoke(); if (token.WaitHandle.WaitOne(10)) token.ThrowIfCancellationRequested(); } while (hold.ElapsedMilliseconds < 50);
            }
            finally { bus.SetCoil(coil, false); }
        }
        private void WaitUntil(Func<bool> completed, CancellationToken token, string operation)
        {
            var watch = Stopwatch.StartNew();
            while (true)
            {
                token.ThrowIfCancellationRequested();
                if (completed()) { token.ThrowIfCancellationRequested(); return; }
                if (watch.ElapsedMilliseconds >= settings.MoveTimeoutMs) throw new TimeoutException("电机" + operation + "超时，未收到有效到位状态。");
                if (token.WaitHandle.WaitOne(30)) token.ThrowIfCancellationRequested();
            }
        }
        public void Stop()
        {
            if (bus == null || cancel < 0) return;
            Log("STOP begin cancel=" + InputName(cancel));
            try
            {
                // 定位取消为ON时中断运行；保持ON直至下一次明确的移动请求。
                bus.SetCoil(cancel, true);
                if (start >= 0) bus.SetCoil(start, false);
                Log("STOP completed");
            }
            catch (Exception ex) { Log("STOP failed. " + ex); throw; }
        }
        public void Dispose() { Log("CLOSE motor connection"); transport?.Dispose(); transport = null; bus = null; }
    }
}
