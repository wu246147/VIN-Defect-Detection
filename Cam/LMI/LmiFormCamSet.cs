using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Camera
{
    public sealed partial class LmiFormCamSet : Form
    {
        private readonly LmiCam cam;
        private readonly HWindowControl[] windows = new HWindowControl[3];
        private LmiParam editingConnection;
        private LmiSubParam editingSettings;
        private LmiRoiLimits[] readLimits;
        private bool dirty, pendingEdit, switching, editingUi, waiting, ownCapture;
        private string restoreName;
        private readonly Queue<string> diagnosticMessages = new Queue<string>();
        private volatile bool showProtocolMessages;

        public LmiFormCamSet()
        {
            InitializeComponent();
            windows[0] = windowA; windows[1] = windowB; windows[2] = windowMerged;
        }
        public LmiFormCamSet(LmiCam camera) : this()
        {
            cam = camera ?? throw new ArgumentNullException(nameof(camera)); restoreName = cam.ParamName;
            cam.ErrStr += OnError;
            cam.DiagnosticLog += OnDiagnosticLog;
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            if (cam == null) return; // 无设备的构造函数供 VS 设计器使用。
            RefreshNames(); EditProfile();
            WriteLog("诊断日志：" + cam.DiagnosticLogPath);
            if (!string.IsNullOrEmpty(cam.DiagnosticLogError)) WriteLog("日志写入失败：" + cam.DiagnosticLogError);
            if (cam.IsAcquiring) { waiting = true; SetEditing(false); }
            timer.Start();
        }
        private void ConnectClick(object sender, EventArgs e)
        {
            readLimits = null;
            if (Run(() => Apply() && cam.Open(), "连接成功")) WriteLog(cam.DeviceInfo);
            RefreshRoiLimits(); RefreshReadButton();
        }
        private void DisconnectClick(object sender, EventArgs e) { Run(cam.Close, "已断开"); readLimits = null; RefreshRoiLimits(); RefreshReadButton(); }
        private void ApplyClick(object sender, EventArgs e) { readLimits = null; Run(() => Apply() && cam.InitSet(), "参数已应用"); RefreshRoiLimits(); RefreshReadButton(); }
        private void ReadSettingsClick(object sender, EventArgs e)
        {
            Run(() =>
            {
                var result = cam.ReadCurrentSettings(editingConnection, editingSettings);
                ValidateReadControls(result.Settings);
                editingSettings = result.Settings; readLimits = result.Limits;
                FillEditingSettings();
                dirty = pendingEdit = true;
                WriteLog(result.Info);
                return true;
            }, "已读入当前参数组“" + cam.ParamName + "”的编辑值，尚未保存。");
            RefreshReadButton();
        }
        private void SaveSettingsClick(object sender, EventArgs e) { if (Run(() => Apply() && cam.Save(), "参数已保存")) dirty = false; }
        private void StartClick(object sender, EventArgs e) { Start(false); }
        private void ImmediateClick(object sender, EventArgs e) { Start(true); }
        private void StopClick(object sender, EventArgs e)
        {
            bool sync = ownCapture || waiting;
            if (Run(cam.Stop, "已停止"))
            {
                if (sync) SyncHeightCenter();
                ownCapture = false; waiting = false; SetEditing(true);
                motorDebug = false; RefreshMotorStatus();
            }
        }
        private void CalibrationClick(object sender, EventArgs e)
        {
            if (!Apply() || !Run(cam.Save, "参数已保存")) return;
            dirty = false;
            TryUiAction(() => { cam.ShowCalibrationForm(); EditProfile(); RefreshPreview(); });
        }
        private void NewProfileClick(object sender, EventArgs e) { TryUiAction(NewProfile); }
        private void SaveImageClick(object sender, EventArgs e) { TryUiAction(SaveImage); }
        private void Show3DClick(object sender, EventArgs e) { TryUiAction(Show3D); }
        private void PreviewChanged(object sender, EventArgs e)
        {
            if (sender == previews) RefreshDisplayModes();
            RefreshPreview();
        }
        private void TryUiAction(Action action)
        {
            try { action(); }
            catch (Exception ex) { WriteLog(ex.Message); MessageBox.Show(this, ex.Message, "LMI 相机", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private bool Run(Func<bool> action, string success)
        {
            try
            {
                bool result = action();
                WriteLog(result ? success : cam.ErrMsg);
                return result;
            }
            catch (Exception ex) { WriteLog(ex.Message); return false; }
        }
        private void OnError(string message)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(new Action(() => { if (!IsDisposed) WriteLog(message); })); }
            catch (InvalidOperationException) { }
        }
        private void WriteLog(string message)
        {
            status.Text = message;
            cam?.RecordUiDiagnostic(message);
            AppendDiagnosticText(DateTime.Now.ToString("HH:mm:ss.fff") + " " + message + Environment.NewLine);
        }
        private void OnDiagnosticLog(string message, bool detail)
        {
            if (detail && !showProtocolMessages) return;
            lock (diagnosticMessages)
            {
                diagnosticMessages.Enqueue(message);
                while (diagnosticMessages.Count > 1000) diagnosticMessages.Dequeue();
            }
        }
        private void FlushDiagnosticMessages()
        {
            var lines = new StringBuilder();
            lock (diagnosticMessages)
                for (int i = 0; i < 200 && diagnosticMessages.Count > 0; i++) lines.AppendLine(diagnosticMessages.Dequeue());
            if (lines.Length > 0) AppendDiagnosticText(lines.ToString());
        }
        private void AppendDiagnosticText(string text)
        {
            log.AppendText(text);
            if (log.TextLength > 160000)
            {
                int end = log.Text.IndexOf('\n', log.TextLength - 120000);
                log.Select(0, end < 0 ? log.TextLength - 120000 : end + 1); log.SelectedText = string.Empty;
            }
            log.SelectionStart = log.TextLength; log.ScrollToCaret();
        }
        private void RefreshNames()
        {
            switching = true;
            names.Items.Clear(); names.Items.AddRange(cam.GetParamNames()); names.SelectedItem = cam.ParamName;
            switching = false;
        }
        private void EditProfile()
        {
            editingConnection = cam.Param.Clone(); editingSettings = cam.SubParam.Clone();
            readLimits = null;
            FillEditingSettings();
            dirty = pendingEdit = false;
        }
        private void FillEditingSettings()
        {
            editingUi = true;
            try
            {
                ipA.Text = editingConnection.Ip0; ipB.Text = editingConnection.Ip1;
                twoCameras.Checked = editingSettings.IsTwo; outputGray.Checked = editingSettings.OutputGray;
                triggerMode.SelectedIndex = editingSettings.TriggerMode == LmiTriggerMode.编码器 ? 0 : 1;
                encoderBehavior.SelectedIndex = (int)editingSettings.EncoderTriggerMode;
                sequentialStart.Checked = editingSettings.FrameTriggerMode == LmiFrameTriggerMode.顺序;
                ioStart.Checked = editingSettings.FrameTriggerMode == LmiFrameTriggerMode.IO;
                softwareStart.Checked = editingSettings.FrameTriggerMode == LmiFrameTriggerMode.软触发;
                frequency.Value = (decimal)editingSettings.FrameRate; exposure.Value = (decimal)editingSettings.Exposure;
                inputIndex.Value = editingSettings.InputIndex; timeout.Value = editingSettings.TimeoutMs;
                xSpacing.Value = (decimal)editingSettings.XSpacing; ySpacing.Value = (decimal)editingSettings.YSpacing;
                encoderResolution.Value = (decimal)editingSettings.EncoderResolution; depthRange.Value = (decimal)editingSettings.DepthRange;
                heightCenter.Value = (decimal)editingSettings.HeightCenter; autoHeightCenter.Checked = editingSettings.AutoHeightCenter;
                captureRows.Value = editingSettings.CaptureRows; startOffset.Value = editingSettings.StartOffset;
                imageOffset.Value = editingSettings.ImageOffset; imageRows.Value = editingSettings.ImageRows; imageColumns.Value = editingSettings.ImageColumns;
                setRoi.Checked = editingSettings.SetRoi;
                roiAX.Value = (decimal)editingSettings.RoiAX; roiAZ.Value = (decimal)editingSettings.RoiAZ;
                roiBX.Value = (decimal)editingSettings.RoiBX; roiBZ.Value = (decimal)editingSettings.RoiBZ;
                roiWidth.Value = (decimal)editingSettings.RoiWidth; roiHeight.Value = (decimal)editingSettings.RoiHeight;
                FillMotorSettings();
            }
            finally { editingUi = false; }
            RefreshFeatures();
            RefreshRoiLimits();
        }
        private void ValidateReadControls(LmiSubParam s)
        {
            CheckReadControl(exposure, s.Exposure, "曝光时间");
            CheckReadControl(frequency, s.FrameRate, "连续采集频率");
            CheckReadControl(inputIndex, s.InputIndex, "开始输入索引");
            CheckReadControl(xSpacing, s.XSpacing, "X 输出间距");
            CheckReadControl(ySpacing, s.YSpacing, "Y 采样间距");
            CheckReadControl(encoderResolution, s.EncoderResolution, "编码器分辨率");
            CheckReadControl(captureRows, s.CaptureRows, "采集长度（行）");
            CheckReadControl(roiWidth, s.RoiWidth, "X 视野宽度");
            CheckReadControl(roiHeight, s.RoiHeight, "Z 测量范围");
            CheckReadControl(roiAX, s.RoiAX, "A 头 X 起点");
            CheckReadControl(roiAZ, s.RoiAZ, "A 头 Z 起点");
            if (s.IsTwo)
            {
                CheckReadControl(roiBX, s.RoiBX, "B 头 X 起点");
                CheckReadControl(roiBZ, s.RoiBZ, "B 头 Z 起点");
            }
        }
        private static void CheckReadControl(NumericUpDown control, double value, string name)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < (double)control.Minimum || value > (double)control.Maximum)
                throw new InvalidOperationException(name + "超出当前界面可表示的范围，参数组未覆盖。");
        }
        private void Changed(object sender, EventArgs e)
        {
            if (editingUi || editingSettings == null) return;
            if (sender is RadioButton && !((RadioButton)sender).Checked) return;
            dirty = pendingEdit = true;
            editingConnection.Ip0 = ipA.Text.Trim(); editingConnection.Ip1 = ipB.Text.Trim();
            editingSettings.IsTwo = twoCameras.Checked; editingSettings.OutputGray = outputGray.Checked;
            editingSettings.TriggerMode = triggerMode.SelectedIndex == 0 ? LmiTriggerMode.编码器 : LmiTriggerMode.连续;
            if (encoderBehavior.SelectedIndex >= 0) editingSettings.EncoderTriggerMode = (LmiEncoderTriggerMode)encoderBehavior.SelectedIndex;
            editingSettings.FrameTriggerMode = sequentialStart.Checked ? LmiFrameTriggerMode.顺序 :
                ioStart.Checked ? LmiFrameTriggerMode.IO : LmiFrameTriggerMode.软触发;
            editingSettings.InputIndex = (int)inputIndex.Value;
            editingSettings.FrameRate = (double)frequency.Value; editingSettings.Exposure = (double)exposure.Value; editingSettings.TimeoutMs = (int)timeout.Value;
            editingSettings.XSpacing = (double)xSpacing.Value; editingSettings.YSpacing = (double)ySpacing.Value;
            editingSettings.EncoderResolution = (double)encoderResolution.Value; editingSettings.DepthRange = (double)depthRange.Value;
            editingSettings.HeightCenter = (double)heightCenter.Value; editingSettings.AutoHeightCenter = autoHeightCenter.Checked;
            editingSettings.CaptureRows = (int)captureRows.Value; editingSettings.StartOffset = (int)startOffset.Value;
            editingSettings.ImageOffset = (int)imageOffset.Value; editingSettings.ImageRows = (int)imageRows.Value; editingSettings.ImageColumns = (int)imageColumns.Value;
            editingSettings.SetRoi = setRoi.Checked;
            editingSettings.RoiAX = (double)roiAX.Value; editingSettings.RoiAZ = (double)roiAZ.Value;
            editingSettings.RoiBX = (double)roiBX.Value; editingSettings.RoiBZ = (double)roiBZ.Value;
            editingSettings.RoiWidth = (double)roiWidth.Value; editingSettings.RoiHeight = (double)roiHeight.Value;
            RefreshFeatures();
        }
        private bool Apply()
        {
            // 校验通过后一次替换运行参数，编辑中的值不会被采集线程读取。
            try
            {
                if (pendingEdit) { cam.UpdateSettings(editingConnection, editingSettings); pendingEdit = false; }
                return true;
            }
            catch (Exception ex) { WriteLog(ex.Message); return false; }
        }
        private bool SaveEdits()
        {
            if (!dirty) return true;
            DialogResult choice = MessageBox.Show("参数已修改，是否保存？", "LMI 相机", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (choice == DialogResult.Cancel) return false;
            if (choice == DialogResult.Yes)
            {
                if (!Apply() || !Run(cam.Save, "参数已保存")) return false;
            }
            dirty = false; return true;
        }
        private void SelectProfile(object sender, EventArgs e)
        {
            if (switching || names.SelectedItem == null) return;
            string previous = cam.ParamName;
            if (!SaveEdits()) { switching = true; names.SelectedItem = previous; switching = false; return; }
            cam.ParamName = names.SelectedItem.ToString(); EditProfile(); RefreshPreview();
        }
        private void NewProfile()
        {
            if (cam.IsAcquiring || !SaveEdits()) return;
            using (var form = new FrmGetName { CheckName = cam.GetParamNames() })
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                // ParamName 与 CopyParam 内部均校验路径字符。
                if (!string.IsNullOrEmpty(form.CopyName)) cam.CopyParam(form.CopyName, form.Value);
                cam.ParamName = form.Value; RefreshNames(); EditProfile(); dirty = true;
            }
        }
        private void RefreshFeatures()
        {
            if (editingSettings == null) return;
            bool two = editingSettings.IsTwo;
            labelIpB.Visible = ipB.Visible = two;
            groupPreviewB.Visible = two;
            previewLayout.ColumnStyles[0].Width = two ? 50 : 100;
            previewLayout.ColumnStyles[1].Width = two ? 50 : 0;
            if (two && !previews.TabPages.Contains(pageMerged)) previews.TabPages.Add(pageMerged);
            if (!two && previews.TabPages.Contains(pageMerged)) previews.TabPages.Remove(pageMerged);
            calibration.Visible = two;
            if (roiCameraSelection.Items.Count != (two ? 2 : 1))
            {
                roiCameraSelection.Items.Clear(); roiCameraSelection.Items.Add("相机 A / Main");
                if (two) roiCameraSelection.Items.Add("相机 B / Main");
                roiCameraSelection.SelectedIndex = 0;
            }
            roiCameraSelection.Enabled = two;
            RefreshRoiCameraView();
            foreach (Control control in new Control[] { roiAX, roiAZ, roiBX, roiBZ, roiWidth, roiHeight }) control.Enabled = editingSettings.SetRoi;
            labelFrequency.Visible = frequency.Visible = editingSettings.TriggerMode == LmiTriggerMode.连续;
            labelEncoderBehavior.Visible = encoderBehavior.Visible = editingSettings.TriggerMode == LmiTriggerMode.编码器;
            labelEncoderResolution.Visible = encoderResolution.Visible = editingSettings.TriggerMode == LmiTriggerMode.编码器;
            labelInputIndex.Visible = inputIndex.Visible = editingSettings.FrameTriggerMode == LmiFrameTriggerMode.IO;
            depthScale.Text = (editingSettings.DepthRange / ushort.MaxValue).ToString("F8") + " mm/灰度";
            heightCenter.Enabled = !editingSettings.AutoHeightCenter;
            string selectedCamera = cameraSelection.Text;
            cameraSelection.Items.Clear(); cameraSelection.Items.Add("相机 A");
            if (two) cameraSelection.Items.Add("相机 B");
            cameraSelection.SelectedItem = two && selectedCamera == "相机 B" ? "相机 B" : "相机 A";
            RefreshDisplayModes();
            RefreshReadButton();
        }
        private void RoiCameraChanged(object sender, EventArgs e)
        {
            RefreshRoiCameraView(); RefreshRoiLimits();
        }
        private void RefreshRoiCameraView()
        {
            bool b = editingSettings != null && editingSettings.IsTwo && roiCameraSelection.SelectedIndex == 1;
            roiAX.Visible = roiAZ.Visible = !b;
            roiBX.Visible = roiBZ.Visible = b;
            roiHelp.Text = editingSettings != null && editingSettings.IsTwo
                ? "A/B 共用视野宽度与测量范围，起点分别设置。" : "单位：mm。Min / Max 为设备当前允许范围。";
        }
        private void RefreshRoiLimits()
        {
            LmiRoiLimits limits = null;
            int index = roiCameraSelection.SelectedIndex == 1 ? 1 : 0;
            try
            {
                if (cam.IsConnect)
                    limits = readLimits == null ? cam.ReadRoiLimits(index) : index < readLimits.Length ? readLimits[index] : null;
            }
            catch (Exception ex) { WriteLog("读取 ROI 范围失败：" + ex.Message); }
            roiWidthMin.Text = limits == null ? "—" : limits.WidthMin.ToString("F3");
            roiWidthMax.Text = limits == null ? "—" : limits.WidthMax.ToString("F3");
            roiHeightMin.Text = limits == null ? "—" : limits.HeightMin.ToString("F3");
            roiHeightMax.Text = limits == null ? "—" : limits.HeightMax.ToString("F3");
            roiXMin.Text = limits == null ? "—" : limits.XMin.ToString("F3");
            roiXMax.Text = limits == null ? "—" : limits.XMax.ToString("F3");
            roiZMin.Text = limits == null ? "—" : limits.ZMin.ToString("F3");
            roiZMax.Text = limits == null ? "—" : limits.ZMax.ToString("F3");
        }
        private void RefreshDisplayModes()
        {
            if (editingSettings == null) return;
            string previous = displayMode.SelectedItem as string;
            displayMode.Items.Clear(); displayMode.Items.AddRange(new object[] { "高度彩色", "高度灰度", "16位高度" });
            if (editingSettings.OutputGray && previews.SelectedTab != pageMerged) displayMode.Items.Add("灰度强度");
            displayMode.SelectedItem = displayMode.Items.Contains(previous ?? "") ? previous : "高度彩色";
        }
        private void SetEditing(bool enabled)
        {
            names.Enabled = parameters.Enabled = profileBar.Enabled = enabled;
            SetMotorEditing(enabled);
            foreach (Control control in actions.Controls)
                control.Enabled = enabled || control.Text == "停止";
            RefreshReadButton();
        }
        private void RefreshReadButton() { buttonReadSettings.Enabled = cam.IsConnect && !cam.IsAcquiring; }
        private void Start(bool immediate)
        {
            if (cam.IsAcquiring || !Apply()) return;
            if (Run(() => immediate ? cam.Start(false, editingSettings.StartOffset, editingSettings.ImageOffset) : cam.Start(),
                editingSettings.MotorScan.Enabled ? "电机联动已启动，等待起点到位…" :
                !immediate && editingSettings.FrameTriggerMode == LmiFrameTriggerMode.IO ? "等待 IO 开始和曲面数据…" :
                !immediate && editingSettings.FrameTriggerMode == LmiFrameTriggerMode.顺序 ? "顺序采集已启动，等待一帧曲面数据…" : "等待曲面数据…"))
            { waiting = true; ownCapture = true; SetEditing(false); }
        }
        private void Poll(object sender, EventArgs e)
        {
            if (cam == null) return;
            FlushDiagnosticMessages();
            RefreshReadButton();
            RefreshMotorStatus();
            SetMotorEditing(!cam.IsAcquiring);
            if (!waiting || cam.IsAcquiring) return;
            waiting = false; ownCapture = false; SetEditing(true);
            if (motorDebug) { motorDebug = false; WriteLog(cam.AcquisitionStage); return; }
            if (cam.CamFinish == 1)
            {
                SyncHeightCenter();
                RefreshPreview();
                WriteLog(string.Format("采集完成：{0} × {1}，X={2:F6} mm，Y={3:F6} mm。{4}", cam.ImageWidth, cam.ImageHeight, cam.XInterval, cam.YInterval,
                    cam.ImageFinish < 0 ? "拼接未完成：" + cam.ErrMsg : ""));
                WriteLog(cam.HeightInfo);
            }
            else WriteLog("采集未完成：" + cam.ErrMsg);
        }
        private void SyncHeightCenter()
        {
            if (editingSettings == null || (editingSettings.HeightCenter == cam.SubParam.HeightCenter &&
                editingSettings.AutoHeightCenter == cam.SubParam.AutoHeightCenter)) return;
            editingSettings.HeightCenter = cam.SubParam.HeightCenter;
            editingSettings.AutoHeightCenter = cam.SubParam.AutoHeightCenter;
            editingUi = true;
            heightCenter.Value = (decimal)editingSettings.HeightCenter; autoHeightCenter.Checked = editingSettings.AutoHeightCenter;
            editingUi = false;
            heightCenter.Enabled = !editingSettings.AutoHeightCenter;
            dirty = true;
            WriteLog("已确定固定高度零位，请点击“保存参数”；后续采集将保持该零位和原深度刻度。");
        }
        private int SelectedIndex { get { return previews.SelectedTab == pageMerged ? 2 : cameraSelection.SelectedIndex == 1 ? 1 : 0; } }
        private int[] SelectedData { get { return SelectedIndex == 2 ? cam.GetMergedHeightImage() : cam.GetHeightImage(SelectedIndex); } }
        private HImage DisplayImage(int index)
        {
            if (displayMode.Text == "灰度强度") return index == 2 ? null : cam.GetGrayHImage(index);
            int[] data = index == 2 ? cam.GetMergedHeightImage() : cam.GetHeightImage(index);
            if (data == null) return null;
            if (displayMode.Text == "高度彩色") return cam.GetHeightPreviewImage(index, true);
            if (displayMode.Text == "高度灰度") return cam.GetHeightPreviewImage(index, false);
            return index == 2 ? cam.GetMergeHeightHImage() : cam.GetHeightHImage(index);
        }
        private void RefreshPreview()
        {
            if (cam == null || !IsHandleCreated || previews.SelectedTab == null) return;
            try
            {
                cameraSelection.Enabled = previews.SelectedTab != pageMerged;
                foreach (int index in previews.SelectedTab == pageMerged ? new[] { 2 } : editingSettings != null && editingSettings.IsTwo ? new[] { 0, 1 } : new[] { 0 })
                {
                    HWindow window = windows[index].HalconWindow;
                    window.ClearWindow();
                    using (HImage image = DisplayImage(index))
                    {
                        if (image == null) continue;
                        window.SetPart(0, 0, cam.ImageHeight - 1, cam.ImageWidth - 1); window.DispObj(image);
                    }
                }
            }
            catch (Exception ex) { WriteLog("预览失败：" + ex.Message); }
        }
        private Int32Image CurrentImage()
        {
            int[] data = SelectedData;
            if (data == null) throw new InvalidOperationException("当前页没有完整高度数据。");
            return new Int32Image(cam.ImageWidth, cam.ImageHeight, cam.XInterval, cam.YInterval, cam.DepthKen, data);
        }
        private SaveFileDialog CreateSaveImageDialog()
        {
            string suffix = SelectedIndex == 0 ? "A" : SelectedIndex == 1 ? "B" : "AB";
            // 原算法按 uint2 读取高度，默认导出不能随预览模式变为 byte/RGB。
            return new SaveFileDialog { Filter = "原始高度|*.intZip" + suffix + "|16位高度图（检测用）|*.png|当前显示图（仅预览，不用于检测）|*.png|点云|*.ply|彩色点云|*.ply|点云|*.pcd|彩色点云|*.pcd", FilterIndex = 2 };
        }
        private void SaveImage()
        {
            using (var dialog = CreateSaveImageDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                SaveImageFile(dialog.FileName, dialog.FilterIndex);
                WriteLog((dialog.FilterIndex == 3 ? "预览图已保存（不用于检测）：" : "图像已保存：") + dialog.FileName);
            }
        }
        private void SaveImageFile(string fileName, int format)
        {
            if (format == 2 || format == 3)
            {
                using (HImage image = format == 3 ? DisplayImage(SelectedIndex) : SelectedIndex == 2 ? cam.GetMergeHeightHImage() : cam.GetHeightHImage(SelectedIndex))
                {
                    if (image == null) throw new InvalidOperationException("当前页没有可保存的图像。");
                    if (format == 2)
                    {
                        string type; int width, height;
                        image.GetImagePointer1(out type, out width, out height);
                        if (type != "uint2" || image.CountChannels() != 1)
                            throw new InvalidOperationException("检测用高度图必须为 16 位单通道，当前图像未保存。");
                    }
                    image.WriteImage("png 1", 0, fileName);
                }
            }
            else
            {
                Int32Image image = CurrentImage();
                switch (format)
                {
                    case 1: image.Save(fileName); break;
                    case 4: image.SavePLY(fileName); break;
                    case 5: image.SavePLY_RGB(fileName); break;
                    case 6: image.SavePCD(fileName); break;
                    case 7: image.SavePCD_RGB(fileName); break;
                }
            }
        }
        private void Show3D() { using (var form = new Form3DShow(CurrentImage(), 1, false)) form.ShowDialog(this); }
        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (cam == null) return;
            if (ownCapture && !Run(cam.Stop, "已停止采集")) { e.Cancel = true; return; }
            if ((ownCapture || waiting) && !cam.IsAcquiring) SyncHeightCenter();
            if (!SaveEdits()) { e.Cancel = true; return; }
            if (cam.IsAcquiring) { WriteLog("请先停止采集再关闭设置窗口。"); e.Cancel = true; return; }
            cam.ParamName = restoreName;
        }
    }
}
