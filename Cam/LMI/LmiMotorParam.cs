using System;
using System.IO.Ports;

namespace Camera
{
    [Serializable]
    public sealed class LmiMotorParam
    {
        public string PortName { get; set; } = "COM2";
        public int BaudRate { get; set; } = 38400;
        public int DataBits { get; set; } = 8;
        public Parity Parity { get; set; } = Parity.Even;
        public StopBits StopBits { get; set; } = StopBits.One;
        public int Station { get; set; } = 1;
        public int CommunicationTimeoutMs { get; set; } = 1000;
        public int MoveTimeoutMs { get; set; } = 30000;
        public int PulsesPerRevolution { get; set; } = 3000;
        public double LeadMm { get; set; } = 5;
        public double TravelMm { get; set; } = 150;
        public double ReturnSpeedMmPerSecond { get; set; } = 50;
        public double RunSpeedMmPerSecond { get; set; } = 50;
        public double PositionToleranceMm { get; set; } = 0.02;
        public double AccelerationMs { get; set; } = 100;
        public double DecelerationMs { get; set; } = 100;
        public LmiMotorParam Clone() { return (LmiMotorParam)MemberwiseClone(); }
        public override string ToString()
        {
            return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "port={0}, baud={1}, dataBits={2}, parity={3}, stopBits={4}, station={5}, communicationTimeout={6}ms, moveTimeout={7}ms, " +
                "pulses/rev={8}, lead={9}mm, travel={10}mm, returnSpeed={11}mm/s, runSpeed={12}mm/s, tolerance={13}mm, acceleration={14}ms, deceleration={15}ms",
                PortName, BaudRate, DataBits, Parity, StopBits, Station, CommunicationTimeoutMs, MoveTimeoutMs, PulsesPerRevolution,
                LeadMm, TravelMm, ReturnSpeedMmPerSecond, RunSpeedMmPerSecond, PositionToleranceMm, AccelerationMs, DecelerationMs);
        }
        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(PortName) || !System.Text.RegularExpressions.Regex.IsMatch(PortName, @"^COM[1-9][0-9]*$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                throw new ArgumentException("电机串口号应为 COM1、COM2 等。");
            if (BaudRate != 9600 && BaudRate != 19200 && BaudRate != 38400 && BaudRate != 115200)
                throw new ArgumentException("电机波特率应为 9600、19200、38400 或 115200。");
            if (Station < 1 || Station > 31 || (Parity != Parity.None && Parity != Parity.Even && Parity != Parity.Odd) ||
                (StopBits != StopBits.One && StopBits != StopBits.Two) || DataBits < 5 || DataBits > 8 || CommunicationTimeoutMs < 100 || CommunicationTimeoutMs > 5000 ||
                MoveTimeoutMs < 100 || MoveTimeoutMs > 3600000 || PulsesPerRevolution <= 0)
                throw new ArgumentException("电机局号、串口格式、超时或每转脉冲数无效。");
            foreach (double value in new[] { LeadMm, TravelMm, ReturnSpeedMmPerSecond, RunSpeedMmPerSecond, PositionToleranceMm })
                if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0) throw new ArgumentException("电机导程、行程、速度和到位容差必须为有限正数。");
            if (PositionToleranceMm >= TravelMm || double.IsNaN(AccelerationMs) || double.IsInfinity(AccelerationMs) || AccelerationMs < 0 || AccelerationMs > 99999.9 ||
                double.IsNaN(DecelerationMs) || double.IsInfinity(DecelerationMs) || DecelerationMs < 0 || DecelerationMs > 99999.9)
                throw new ArgumentException("电机到位容差或加减速时间无效。");
            ToPosition(TravelMm); ToSpeed(ReturnSpeedMmPerSecond); ToSpeed(RunSpeedMmPerSecond);
        }
        internal int ToPosition(double mm)
        {
            if (double.IsNaN(mm) || double.IsInfinity(mm) || Math.Abs(mm) > TravelMm) throw new ArgumentException("电机目标坐标必须在 -行程～+行程范围内。");
            double value = Math.Round(mm / LeadMm * PulsesPerRevolution, MidpointRounding.AwayFromZero);
            if (double.IsNaN(value) || double.IsInfinity(value) || Math.Abs(value) > 2000000000) throw new ArgumentException("电机目标超出驱动器 ±2000000000 单位量范围。");
            return checked((int)value);
        }
        internal int ToSpeed(double mmPerSecond)
        {
            double value = Math.Round(mmPerSecond / LeadMm * 6000, MidpointRounding.AwayFromZero);
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 1 || value > int.MaxValue) throw new ArgumentException("电机速度无法表示为驱动器 0.01 r/min 单位。");
            return checked((int)value);
        }
    }

    [Serializable]
    public sealed class LmiMotorScanParam
    {
        public bool Enabled { get; set; }
        public double StartMm { get; set; } = 10;
        public double EndMm { get; set; } = 130;
        public double StandbyMm { get; set; }
        public LmiMotorScanParam Clone() { return (LmiMotorScanParam)MemberwiseClone(); }
        internal void Validate(LmiMotorParam motor)
        {
            foreach (double value in new[] { StartMm, EndMm, StandbyMm })
                if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentException("电机拍照坐标必须为有限数值。");
            if (!Enabled) return;
            motor.Validate(); motor.ToPosition(StartMm); motor.ToPosition(EndMm); motor.ToPosition(StandbyMm);
            if (Enabled && Math.Abs(StartMm - EndMm) <= motor.PositionToleranceMm)
                throw new ArgumentException("拍照起点与终点的距离必须大于到位容差。");
        }
    }
}
