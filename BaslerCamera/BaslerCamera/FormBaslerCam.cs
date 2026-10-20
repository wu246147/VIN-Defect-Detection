using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Basler.Pylon;
using System.IO;
using System.Diagnostics;
using System.Threading;
using HalconDotNet;
using System.Drawing.Drawing2D;

namespace BaslerCamera
{
    public partial class FormBaslerCam : Form
    {
        BaslerCam cam = new BaslerCam();

        HTuple hv_WindowHandle = null;
        bool _isAlter = false;

        Stopwatch stopWatch = new Stopwatch();
        public FormBaslerCam()
        {
            InitializeComponent();
            ButtonsEnable(false);

            comboBox_ImageFormat.Items.AddRange(new string[] { ".png", ".bmp", ".tif", ".jpg" });

            HalconDotNet.HWindowControl hWindowControl1 = new HalconDotNet.HWindowControl();
            //hWindowControl1.BackColor = System.Drawing.Color.Black;
            //hWindowControl1.BorderColor = System.Drawing.Color.Black;
            //hWindowControl1.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            hWindowControl1.Location = new System.Drawing.Point(0, 0);
            //hWindowControl1.Name = "hWindowControl1";
            hWindowControl1.Size = panelWindow.Size;
            //hWindowControl1.TabIndex = 0;
            hWindowControl1.WindowSize = panelWindow.Size;
            panelWindow.Controls.Add(hWindowControl1);
            HOperatorSet.SetWindowAttr("background_color", "black");
            HOperatorSet.OpenWindow(-1, -1, hWindowControl1.Width - 4, hWindowControl1.Height - 4, hWindowControl1.HalconWindow, "", "", out hv_WindowHandle);
        }

        private void btn_FindCam_Click(object sender, EventArgs e)
        {
            // Ask the camera finder for a list of camera devices.
            List<ICameraInfo> allCameras = CameraFinder.Enumerate();
            comboBox_CamID.Items.Clear();
            ShowMessage("找到" + allCameras.Count + "个相机");
            foreach (ICameraInfo item in allCameras)
            {
                string id = item[CameraInfoKey.UserDefinedName];
                comboBox_CamID.Items.Add(id);
            }
        }

        private void btn_OpenCam_Click(object sender, EventArgs e)
        {
            if ("" == comboBox_CamID.Text ? cam.Open() : cam.Open(comboBox_CamID.Text))
            {
                ButtonsEnable(true);
                ShowMessage(cam.Name + "相机打开成功");

            }
            else
            {
                ShowMessage(comboBox_CamID.Text + "相机打开失败:" + cam.ErrMsg, Color.Red);
            }
        }

        private void button_OneShotByGray_Click(object sender, EventArgs e)
        {
            double left = (double)numericUpDown_left.Value;
            double top = (double)numericUpDown_top.Value;
            double right = (double)numericUpDown_right.Value;
            double down = (double)numericUpDown_down.Value;
            byte grayMin = (byte)numericUpDown_grayMin.Value;
            byte grayMax = (byte)numericUpDown_grayMax.Value;

            Stopwatch sw = Stopwatch.StartNew();
            HImage hImage = cam.OneShotByGray(left, top, right, down, grayMin, grayMax, out double outGray);
            sw.Stop();
            if (hImage != null)
            {
                ShowImage(hImage);
                ShowMessage("自动曝光采集时间：" + sw.ElapsedMilliseconds + "ms, 区域灰度均值：" + outGray);
            }
            else
            {
                ShowMessage(cam.ErrMsg, Color.Red);
            }
        }
        private void btn_OneShot_Click(object sender, EventArgs e)
        {
            double left = (double)numericUpDown_left.Value;
            double top = (double)numericUpDown_top.Value;
            double right = (double)numericUpDown_right.Value;
            double down = (double)numericUpDown_down.Value;

            Stopwatch sw = Stopwatch.StartNew();
            HImage hImage = cam.OneShot(left, top, right, down, out double outGray);
            sw.Stop();
            if (hImage != null)
            {
                ShowImage(hImage);
                ShowMessage("单帧采集时间：" + sw.ElapsedMilliseconds + "ms, 区域灰度均值：" + outGray);
            }
            else
            {
                ShowMessage(cam.ErrMsg, Color.Red);
            }
        }

        private void btn_KeepShot_Click(object sender, EventArgs e)
        {
            stopWatch.Reset();
            stopWatch.Start();
            cam.KeepShot(ShowImage);
            ShowMessage("连续采集开始");
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            cam.Stop();
            stopWatch.Stop();
            ShowMessage("相机采集停止,采集时间：" + stopWatch.ElapsedMilliseconds);
        }

        private void btn_CloseCam_Click(object sender, EventArgs e)
        {
            string name = cam.Name;
            cam.Stop();
            cam.Close();
            ButtonsEnable(false);
            ShowMessage(name + "相机关闭");
        }

        private void btn_SetCamExposure_Click(object sender, EventArgs e)
        {
            if (cam.SetExposure((double)numericUpDown_time.Value))
            {
                ShowMessage("设置曝光：" + numericUpDown_time.Value);
            }
            else
            {
                ShowMessage("曝光设置失败:" + cam.ErrMsg, Color.Red);
            }
        }

        private void btn_GetCamExposure_Click(object sender, EventArgs e)
        {
            if (cam.GetExposure(out double exposure))
            {
                ShowMessage("曝光时间：" + exposure);
                numericUpDown_time.Value = (decimal)exposure;
            }
            else
            {
                ShowMessage("曝光时间获取失败：" + cam.ErrMsg, Color.Red);
            }
        }

        private void btn_GetSize_Click(object sender, EventArgs e)
        {
            if (cam.GetSize(out Size size))
            {
                ShowMessage("相机尺寸：" + size);
                numericUpDown_SizeWidth.Value = size.Width;
                numericUpDown_SizeHeight.Value = size.Height;
            }
            else
            {
                ShowMessage("相机尺寸获取失败：" + cam.ErrMsg, Color.Red);
            }
        }

        private void btn_SetSize_Click(object sender, EventArgs e)
        {
            if (cam.SetSize((long)numericUpDown_SizeWidth.Value, (long)numericUpDown_SizeHeight.Value))
            {
                ShowMessage("设置尺寸成功");
            }
            else
            {
                ShowMessage("设置尺寸失败:" + cam.ErrMsg, Color.Red);
            }
        }

        private void button_GetOffset_Click(object sender, EventArgs e)
        {
            if (cam.GetOffset(out Point point))
            {
                ShowMessage("相机偏移：" + point);
                numericUpDown_offsetX.Value = point.X;
                numericUpDown_offsetY.Value = point.Y;
            }
            else
            {
                ShowMessage("相机偏移获取失败：" + cam.ErrMsg, Color.Red);
            }
        }

        private void button_SetOffset_Click(object sender, EventArgs e)
        {
            if (cam.SetOffset((long)numericUpDown_offsetX.Value, (long)numericUpDown_offsetY.Value))
            {
                ShowMessage("设置偏移成功");
            }
            else
            {
                ShowMessage("设置偏移失败：" + cam.ErrMsg, Color.Red);
            }
        }

        private void btn_SaveNowImage_Click(object sender, EventArgs e)
        {
            if (img != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Title = "选择要保存的位置";
                sfd.Filter = "PNG(*.png)|*.png|Bitmap(*.bmp)|*.bmp|Tiff(*.tif)|*.tif|JPEG(*.jpg)|*.jpg|所有文件(*.*)|*.*";
                if (DialogResult.OK == sfd.ShowDialog())
                {
                    string path = sfd.FileName;
                    string format = Path.GetExtension(path);
                    switch (format)
                    {
                        case ".png":
                            img.WriteImage("png", 0, path);//=png 6
                            break;
                        case ".bmp":
                            img.WriteImage("bmp", 0, path);
                            break;
                        case ".tif":
                            img.WriteImage("tiff", 0, path);
                            break;
                        case ".jpg":
                            img.WriteImage("jpeg", 0, path);//=jpeg 50~60
                            break;
                        default:
                            return;
                    }
                    ShowMessage("图片保存成功");
                }
                sfd.Dispose();
            }
        }

        void ShowMessage(string text)
        {
            ShowMessage(text, Color.Transparent);
        }

        void ShowMessage(string text, Color color)
        {
            if (listView1.Items.Count > 15)
            {
                listView1.Items.RemoveAt(15);
            }
            ListViewItem it = new ListViewItem(DateTime.Now.ToString());
            it.SubItems.Add(text);
            it.BackColor = color;
            listView1.Items.Add(it);
        }

        HImage img = null;
        void ShowImage(HObject hObject)
        {
            if (hObject == null)
            {
                HOperatorSet.ClearWindow(hv_WindowHandle);
                return;
            }
            if (hObject is HImage)
            {
                img?.Dispose();
                img = (HImage)hObject;
                int w, h;
                img.GetImageSize(out w, out h);
                HTuple row, column, width, height;
                HOperatorSet.GetWindowExtents(hv_WindowHandle, out row, out column, out width, out height);

                double wndRatio = (double)width / (double)height;
                double imgRatio = (double)w / (double)h;
                int beginRow, beginCol, endRow, endCol;
                if (wndRatio > imgRatio)
                {
                    beginRow = 0;
                    endRow = h;
                    beginCol = (int)((w - h * wndRatio) / 2d);
                    endCol = (int)(w - (w - h * wndRatio) / 2d);
                }
                else
                {
                    beginRow = (int)(-(w / wndRatio - h) / 2d);
                    endRow = (int)(h + (w / wndRatio - h) / 2d);
                    beginCol = 0;
                    endCol = w;
                }

                HOperatorSet.SetPart(hv_WindowHandle, beginRow, beginCol, endRow, endCol);
            }
            HOperatorSet.DispObj(hObject, hv_WindowHandle);
        }
        void ShowImage(HImage hImage)
        {
            if (hImage != null)
            {
                HOperatorSet.ClearWindow(hv_WindowHandle);
                img?.Dispose();
                img = hImage;
                int w, h;
                img.GetImageSize(out w, out h);
                HTuple row, column, width, height;
                HOperatorSet.GetWindowExtents(hv_WindowHandle, out row, out column, out width, out height);

                double wndRatio = (double)width / (double)height;
                double imgRatio = (double)w / (double)h;
                int beginRow, beginCol, endRow, endCol;
                if (wndRatio > imgRatio)
                {
                    beginRow = 0;
                    endRow = h;
                    beginCol = (int)((w - h * wndRatio) / 2d);
                    endCol = (int)(w - (w - h * wndRatio) / 2d);
                }
                else
                {
                    beginRow = (int)(-(w / wndRatio - h) / 2d);
                    endRow = (int)(h + (w / wndRatio - h) / 2d);
                    beginCol = 0;
                    endCol = w;
                }

                HOperatorSet.SetPart(hv_WindowHandle, beginRow, beginCol, endRow, endCol);
            }
            HOperatorSet.DispImage(hImage, hv_WindowHandle);
        }
        private void button_ShowRegion_Click(object sender, EventArgs e)
        {
            if (img == null)
            {
                return;
            }
            double left = (double)numericUpDown_left.Value;
            double top = (double)numericUpDown_top.Value;
            double right = (double)numericUpDown_right.Value;
            double down = (double)numericUpDown_down.Value;
            img.GetImageSize(out int Width, out int Height);
            double col1 = Width * left;
            double col2 = Width * right;
            double row1 = Height * top;
            double row2 = Height * down;

            HOperatorSet.SetDraw(hv_WindowHandle, "margin");
            HOperatorSet.SetColor(hv_WindowHandle, "red");
            HRegion hRegion = new HRegion(row1, col1, row2, col2);
            HOperatorSet.DispObj(hRegion, hv_WindowHandle);
            hRegion.Dispose();
        }
        void ButtonsEnable(bool flag)
        {
            btn_CloseCam.Enabled = flag;
            btn_GetCamExposure.Enabled = flag;
            btn_KeepShot.Enabled = flag;
            btn_OneShot.Enabled = flag;
            btn_OneShotByGray.Enabled = flag;
            btn_SetCamExposure.Enabled = flag;
            btn_SetSize.Enabled = flag;
            btn_Stop.Enabled = flag;
            btn_GetSize.Enabled = flag;
            button_SetOffset.Enabled = flag;
            button_GetOffset.Enabled = flag;

            comboBox_CamID.Enabled = !flag;
            btn_OpenCam.Enabled = !flag;
        }

        private void comboBox_CamID_TextChanged(object sender, EventArgs e)
        {

        }

        private void mainForm_Load(object sender, EventArgs e)
        {
            if (!cam.Param.Load())
            {
                ShowMessage("参数加载失败：" + cam.Param.ErrMsg, Color.Red);
            }
            checkBoxEnable.Checked = cam.Param.Enable;
            numericUpDown_time.Value = cam.Param.Exposure;
            numericUpDown_SizeWidth.Value = cam.Param.SizeWidth;
            numericUpDown_SizeHeight.Value = cam.Param.SizeHeight;
            numericUpDown_offsetX.Value = cam.Param.OffsetX;
            numericUpDown_offsetY.Value = cam.Param.OffsetY;
            numericUpDown_left.Value = (decimal)cam.Param.LeftX;
            numericUpDown_top.Value = (decimal)cam.Param.TopY;
            numericUpDown_right.Value = (decimal)cam.Param.RightX;
            numericUpDown_down.Value = (decimal)cam.Param.DownY;
            numericUpDown_grayMin.Value = cam.Param.GrayMin;
            numericUpDown_grayMax.Value = cam.Param.GrayMax;
            comboBox_ImageFormat.Text = cam.Param.ImageFormat;

            checkBoxEnable.CheckedChanged += Updata;
            numericUpDown_time.ValueChanged += Updata;
            numericUpDown_SizeWidth.ValueChanged += Updata;
            numericUpDown_SizeHeight.ValueChanged += Updata;
            numericUpDown_offsetX.ValueChanged += Updata;
            numericUpDown_offsetY.ValueChanged += Updata;
            numericUpDown_left.ValueChanged += Updata;
            numericUpDown_top.ValueChanged += Updata;
            numericUpDown_right.ValueChanged += Updata;
            numericUpDown_down.ValueChanged += Updata;
            numericUpDown_grayMin.ValueChanged += Updata;
            numericUpDown_grayMax.ValueChanged += Updata;
            comboBox_ImageFormat.TextChanged += Updata;
        }

        private void buttonSaveSet_Click(object sender, EventArgs e)
        {
            if (cam.Param.Save())
            {
                _isAlter = false;
                ShowMessage("参数保存成功");
            }
            else
            {
                ShowMessage("参数保存失败：" + cam.Param.ErrMsg, Color.Red);
            }
        }
        private void Updata(object sender, EventArgs e)
        {
            _isAlter = true;
            cam.Param.Enable = checkBoxEnable.Checked;
            cam.Param.Exposure = (int)numericUpDown_time.Value;
            cam.Param.SizeWidth = (int)numericUpDown_SizeWidth.Value;
            cam.Param.SizeHeight = (int)numericUpDown_SizeHeight.Value;
            cam.Param.OffsetX = (int)numericUpDown_offsetX.Value;
            cam.Param.OffsetY = (int)numericUpDown_offsetY.Value;
            cam.Param.LeftX = (double)numericUpDown_left.Value;
            cam.Param.TopY = (double)numericUpDown_top.Value;
            cam.Param.RightX = (double)numericUpDown_right.Value;
            cam.Param.DownY = (double)numericUpDown_down.Value;
            cam.Param.GrayMin = (byte)numericUpDown_grayMin.Value;
            cam.Param.GrayMax = (byte)numericUpDown_grayMax.Value;
            cam.Param.ImageFormat = comboBox_ImageFormat.Text;
        }
        private void mainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isAlter)
            {
                DialogResult dialogResult = MessageBox.Show("是否保存参数？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (!cam.Param.Save())
                    {
                        MessageBox.Show("保存失败：" + cam.Param.ErrMsg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        e.Cancel = true;
                        return;
                    }
                    else
                    {
                        _isAlter = false;
                    }
                }
                else if (dialogResult == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }
            try
            {
                img?.Dispose();
                cam.Stop();
                cam.Close();
                ShowMessage("关闭相机");
            }
            catch { }
        }

        private void FormBaslerCam_Paint(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;//抗锯齿

            GraphicsPath graphicsPath = new GraphicsPath();
            if (control.ClientRectangle.Width > 0 && control.ClientRectangle.Height > 0)
            {
                graphicsPath.AddRectangle(control.ClientRectangle);
                LinearGradientBrush brush = new LinearGradientBrush(control.ClientRectangle, Color.FromArgb(100, 212, 225), Color.FromArgb(100, 162, 225), LinearGradientMode.BackwardDiagonal);
                g.FillPath(brush, graphicsPath);
            }
        }
    }
}
