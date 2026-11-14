using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace Camera
{
    public sealed partial class LmiFormCamSet
    {
        private bool motorDebug;
        private void ProtocolLogChanged(object sender, EventArgs e)
        {
            showProtocolMessages = motorShowProtocol.Checked;
            WriteLog("界面通信报文显示：" + (showProtocolMessages ? "开启" : "关闭") + "；完整通信记录始终写入文件。");
        }
        private string BuildMotorDiagnosticText()
        {
            FlushDiagnosticMessages();
            return DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz") + Environment.NewLine +
                "Camera=" + typeof(LmiCam).Assembly.FullName + Environment.NewLine +
                "参数组=" + cam.ParamName + " 相机已连接=" + cam.IsConnect + " 电机已连接=" + cam.IsMotorConnected +
                " 运动方式=立即值绝对定位 执行中=" + cam.IsAcquiring + " 阶段=" + cam.AcquisitionStage + " 位置=" + cam.MotorPositionMm + Environment.NewLine +
                "后台返回=" + cam.IsMotorReturning + " 返回状态=" + cam.MotorReturnStage + " 返回错误=" + cam.MotorReturnError + Environment.NewLine +
                "界面编辑参数：" + editingConnection.Motor + Environment.NewLine +
                "联动=" + editingSettings.MotorScan.Enabled + " 起点=" + editingSettings.MotorScan.StartMm + " 终点=" + editingSettings.MotorScan.EndMm +
                " 待命=" + editingSettings.MotorScan.StandbyMm + Environment.NewLine +
                "运行参数：" + cam.Param.Motor + Environment.NewLine + "映射：" + cam.MotorInfo + Environment.NewLine +
                "最近错误：" + cam.ErrMsg + Environment.NewLine + "完整日志：" + cam.DiagnosticLogPath + Environment.NewLine +
                "最近只读诊断：" + Environment.NewLine + cam.MotorDiagnosticInfo + Environment.NewLine +
                "日志写入状态：" + (string.IsNullOrEmpty(cam.DiagnosticLogError) ? "正常" : cam.DiagnosticLogError) + Environment.NewLine +
                "最近界面日志：" + Environment.NewLine + log.Text;
        }
        private void CopyMotorDiagnosticClick(object sender, EventArgs e)
        {
            TryUiAction(() => { Clipboard.SetText(BuildMotorDiagnosticText()); WriteLog("已复制诊断信息，包括界面参数、运行参数、信号映射和最近日志。"); });
        }
        private void OpenMotorLogClick(object sender, EventArgs e)
        {
            TryUiAction(() =>
            {
                string directory = System.IO.Path.GetDirectoryName(cam.DiagnosticLogPath); System.IO.Directory.CreateDirectory(directory);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = directory, UseShellExecute = true });
            });
        }
        private void ClearMotorLogClick(object sender, EventArgs e)
        {
            lock (diagnosticMessages) diagnosticMessages.Clear();
            log.Clear(); WriteLog("已清空界面显示，文件日志仍保留。");
        }
        private void FillMotorSettings()
        {
            var m = editingConnection.Motor; var s = editingSettings.MotorScan;
            motorPort.Text = m.PortName; motorBaud.SelectedItem = m.BaudRate;
            motorDataBits.SelectedItem = m.DataBits;
            motorParity.SelectedIndex = m.Parity == Parity.None ? 0 : m.Parity == Parity.Odd ? 1 : 2;
            motorStopBits.SelectedIndex = m.StopBits == StopBits.One ? 0 : 1;
            motorStation.Value = m.Station; motorCommunicationTimeout.Value = m.CommunicationTimeoutMs; motorMoveTimeout.Value = m.MoveTimeoutMs;
            motorPulses.Value = m.PulsesPerRevolution; motorLead.Value = (decimal)m.LeadMm; motorTravel.Value = (decimal)m.TravelMm;
            motorReturnSpeed.Value = (decimal)m.ReturnSpeedMmPerSecond; motorRunSpeed.Value = (decimal)m.RunSpeedMmPerSecond;
            motorTolerance.Value = (decimal)m.PositionToleranceMm; motorAcceleration.Value = (decimal)m.AccelerationMs; motorDeceleration.Value = (decimal)m.DecelerationMs;
            motorEnabled.Checked = s.Enabled; motorStart.Value = (decimal)s.StartMm; motorEnd.Value = (decimal)s.EndMm; motorStandby.Value = (decimal)s.StandbyMm;
        }
        private void MotorChanged(object sender, EventArgs e)
        {
            if (editingUi || editingConnection == null || editingSettings == null) return;
            var m = editingConnection.Motor; var s = editingSettings.MotorScan;
            m.PortName = motorPort.Text.Trim().ToUpperInvariant(); if (motorBaud.SelectedItem != null) m.BaudRate = (int)motorBaud.SelectedItem;
            if (motorDataBits.SelectedItem != null) m.DataBits = (int)motorDataBits.SelectedItem;
            m.Parity = motorParity.SelectedIndex == 0 ? Parity.None : motorParity.SelectedIndex == 1 ? Parity.Odd : Parity.Even;
            m.StopBits = motorStopBits.SelectedIndex == 0 ? StopBits.One : StopBits.Two;
            m.Station = (int)motorStation.Value; m.CommunicationTimeoutMs = (int)motorCommunicationTimeout.Value; m.MoveTimeoutMs = (int)motorMoveTimeout.Value;
            m.PulsesPerRevolution = (int)motorPulses.Value; m.LeadMm = (double)motorLead.Value; m.TravelMm = (double)motorTravel.Value;
            m.ReturnSpeedMmPerSecond = (double)motorReturnSpeed.Value; m.RunSpeedMmPerSecond = (double)motorRunSpeed.Value;
            m.PositionToleranceMm = (double)motorTolerance.Value; m.AccelerationMs = (double)motorAcceleration.Value; m.DecelerationMs = (double)motorDeceleration.Value;
            s.Enabled = motorEnabled.Checked; s.StartMm = (double)motorStart.Value; s.EndMm = (double)motorEnd.Value; s.StandbyMm = (double)motorStandby.Value;
            dirty = pendingEdit = true;
        }
        private void MotorConnectClick(object sender, EventArgs e)
        {
            if (Apply() && Run(cam.ConnectMotor, "电机串口通信已建立，已读取当前位置")) WriteLog(cam.MotorInfo);
            RefreshMotorStatus();
        }
        private void MotorReadClick(object sender, EventArgs e) { if (Apply()) Run(cam.ReadMotorPosition, "已读取位置、报警及只读诊断，未发送运动或复位指令"); RefreshMotorStatus(); }
        private void MotorMoveClick(object sender, EventArgs e) { StartMotorDebug(() => cam.MoveMotor((double)motorTarget.Value)); }
        private void MotorToZeroClick(object sender, EventArgs e) { StartMotorDebug(cam.MoveMotorToZero); }
        private void MotorToStartClick(object sender, EventArgs e) { StartMotorDebug(() => cam.MoveMotor(editingSettings.MotorScan.StartMm)); }
        private void MotorToEndClick(object sender, EventArgs e) { StartMotorDebug(() => cam.MoveMotor(editingSettings.MotorScan.EndMm)); }
        private void MotorToStandbyClick(object sender, EventArgs e) { StartMotorDebug(() => cam.MoveMotor(editingSettings.MotorScan.StandbyMm)); }
        private void MotorCaptureClick(object sender, EventArgs e) { motorEnabled.Checked = true; Start(true); }
        private void StartMotorDebug(Func<bool> action)
        {
            if (cam.IsAcquiring || !Apply()) return;
            if (Run(action, "电机操作已启动")) { motorDebug = true; ownCapture = true; waiting = true; SetEditing(false); }
        }
        private void SetMotorEditing(bool enabled)
        {
            enabled = enabled && (cam == null || !cam.IsMotorReturning);
            // 停止按钮保留可用；采集时禁止修改参数和启动另一条手动运动。
            foreach (var number in new NumericUpDown[] { motorStation, motorCommunicationTimeout, motorMoveTimeout, motorPulses, motorLead, motorTravel,
                motorReturnSpeed, motorRunSpeed, motorTolerance, motorAcceleration, motorDeceleration, motorStart, motorEnd, motorStandby, motorTarget }) number.Enabled = enabled;
            foreach (var control in new Control[] { motorPort, motorBaud, motorDataBits, motorParity, motorStopBits, motorEnabled, motorConnect, motorRead, motorMove, motorToZero,
                motorToStart, motorToEnd, motorToStandby, motorCapture }) control.Enabled = enabled;
            motorStop.Enabled = true;
        }
        private void RefreshMotorStatus()
        {
            var position = cam.MotorPositionMm;
            motorPosition.Text = position.HasValue ? position.Value.ToString("F3") : "未读取";
            motorStage.Text = cam.IsMotorReturning || !string.IsNullOrEmpty(cam.MotorReturnError) ? cam.MotorReturnStage :
                cam.IsAcquiring ? cam.AcquisitionStage : !string.IsNullOrEmpty(cam.MotorReturnStage) ? cam.MotorReturnStage : cam.IsMotorConnected ?
                "电机已连接，绝对坐标定位；" + cam.AcquisitionStage : "电机未连接";
        }
    }
}
