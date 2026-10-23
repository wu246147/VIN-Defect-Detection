using CommonClass;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ZipNamespace;

namespace Camera
{
    public partial class FormCalibration : Form
    {
        ICam _cam;
        readonly bool loadParameters;
        readonly HWindow HalconWindow_A;
        readonly HWindow HalconWindow_B;
        readonly HWindow HalconWindow;
        Int32Image imageA;
        Int32Image imageB;
        Int32Image image;
        bool isAlter = false;
        public FormCalibration(ICam cam, bool loadParameters = true)
        {
            this._cam = cam;
            this.loadParameters = loadParameters;
            InitializeComponent();
            HOperatorSet.SetWindowAttr("background_color", "black");
            HalconWindow_A = hWindowControl_A.HalconWindow;
            HalconWindow_B = hWindowControl_B.HalconWindow;
            HalconWindow = hWindowControl.HalconWindow;
        }

        private void FormCalibration_Load(object sender, EventArgs e)
        {
            if (loadParameters) _cam.Load();
            comboBoxParamName.Items.AddRange(_cam.GetParamNames());
            comboBoxParamName.Text = _cam.ParamName;
        }

        private void NumericUpDown_无效补间点数_ValueChanged(object sender, EventArgs e)
        {
            if (_cam.Calib != null)
            {
                _cam.Calib.nullFillCount = (int)numericUpDown_无效补间点数.Value;
                isAlter = true;
            }
        }
        private void RadioButton_bin_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_bin.Checked)
            {
                if (_cam.Calib != null)
                {
                    _cam.Calib.Enable = false;
                    isAlter = true;
                }
            }
            else
            {
                if (_cam.Calib != null)
                {
                    _cam.Calib.Enable = true;
                    isAlter = true;
                }
            }
            numericUpDown_无效补间点数.Enabled = radioButton_lin.Checked;
        }
        void EnabledUpData()
        {
            radioButton_bin.CheckedChanged += RadioButton_bin_CheckedChanged;
            numericUpDown_无效补间点数.ValueChanged += NumericUpDown_无效补间点数_ValueChanged;
        }
        void UnEnabledUpData()
        {
            radioButton_bin.CheckedChanged -= RadioButton_bin_CheckedChanged;
            numericUpDown_无效补间点数.ValueChanged -= NumericUpDown_无效补间点数_ValueChanged;
        }


        private void button_CamA_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                MessageBox.Show("请先选择参数名称！");
                return;
            }
            imageA = new Int32Image(_cam.ImageWidth, _cam.ImageHeight, _cam.XInterval, _cam.YInterval, _cam.DepthKen, _cam.GetHeightImage(0));
            ShowImage(imageA, 0);
        }

        private void button_CamB_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                MessageBox.Show("请先选择参数名称！");
                return;
            }
            imageB = new Int32Image(_cam.ImageWidth, _cam.ImageHeight, _cam.XInterval, _cam.YInterval, _cam.DepthKen, _cam.GetHeightImage(1));
            ShowImage(imageB, 1);
        }

        private void button_LoadImageA_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                MessageBox.Show("请先选择参数名称！");
                return;
            }
            OpenFileDialog sfd = new OpenFileDialog();
            sfd.Filter = "IntA|*.intZipA;*.int32A";
            if (DialogResult.OK == sfd.ShowDialog())
            {
                string format = Path.GetExtension(sfd.FileName);
                switch (format)
                {
                    case ".intZipA":
                        imageA = Int32Image.Load(sfd.FileName);
                        if (imageA == null)
                        {
                            using (FileStream stream = new FileStream(sfd.FileName, FileMode.Open))
                            {
                                byte[] zipBuffer = new byte[stream.Length];
                                stream.Read(zipBuffer, 0, zipBuffer.Length);
                                byte[] buffer = ZipClass.Decompress(zipBuffer);
                                if (buffer.Length == _cam.ImageWidth * _cam.ImageHeight * sizeof(int))
                                {
                                    int[] img = new int[_cam.ImageWidth * _cam.ImageHeight];
                                    Buffer.BlockCopy(buffer, 0, img, 0, buffer.Length);
                                    imageA = new Int32Image(_cam.ImageWidth, _cam.ImageHeight, _cam.XInterval, _cam.YInterval, _cam.DepthKen, img);
                                    ShowImage(imageA, 0);
                                }
                                else
                                {
                                    imageA = null;
                                    ShowImage(imageA, 0);
                                    MessageBox.Show("图片数据与设置的大小不一致", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                        }
                        else
                        {
                            if (imageA.DepthKen <= 0)
                            {
                                imageA = new Int32Image(imageA.Width, imageA.Height, imageA.IntervalX, imageA.IntervalY, _cam.DepthKen, imageA.Data);
                            }
                            ShowImage(imageA, 0);
                        }
                        break;
                    case ".int32A":
                        using (FileStream stream = new FileStream(sfd.FileName, FileMode.Open))
                        {
                            byte[] buffer = new byte[stream.Length];
                            stream.Read(buffer, 0, buffer.Length);
                            if (buffer.Length == _cam.ImageWidth * _cam.ImageHeight * sizeof(int))
                            {
                                int[] img = new int[_cam.ImageWidth * _cam.ImageHeight];
                                Buffer.BlockCopy(buffer, 0, img, 0, buffer.Length);
                                imageA = new Int32Image(_cam.ImageWidth, _cam.ImageHeight, _cam.XInterval, _cam.YInterval, _cam.DepthKen, img);
                                ShowImage(imageA, 0);
                            }
                            else
                            {
                                imageA = null;
                                ShowImage(imageA, 0);
                                MessageBox.Show("图片数据与设置的大小不一致", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        break;
                    default:
                        return;
                }
            }
        }

        private void button_LoadImageB_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                MessageBox.Show("请先选择参数名称！");
                return;
            }
            OpenFileDialog sfd = new OpenFileDialog();
            sfd.Filter = "IntB|*.intZipB;*.int32B";
            if (DialogResult.OK == sfd.ShowDialog())
            {
                string format = Path.GetExtension(sfd.FileName);
                switch (format)
                {
                    case ".intZipB":
                        imageB = Int32Image.Load(sfd.FileName);
                        if (imageB == null)
                        {
                            using (FileStream stream = new FileStream(sfd.FileName, FileMode.Open))
                            {
                                byte[] zipBuffer = new byte[stream.Length];
                                stream.Read(zipBuffer, 0, zipBuffer.Length);
                                byte[] buffer = ZipClass.Decompress(zipBuffer);
                                if (buffer.Length == _cam.ImageWidth * _cam.ImageHeight * sizeof(int))
                                {
                                    int[] img = new int[_cam.ImageWidth * _cam.ImageHeight];
                                    Buffer.BlockCopy(buffer, 0, img, 0, buffer.Length);
                                    imageB = new Int32Image(_cam.ImageWidth, _cam.ImageHeight, _cam.XInterval, _cam.YInterval, _cam.DepthKen, img);
                                    ShowImage(null, 1);
                                    ShowImage(imageB, 1);
                                }
                                else
                                {
                                    imageB = null;
                                    ShowImage(imageB, 1);
                                    MessageBox.Show("图片数据与设置的大小不一致", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                        }
                        else
                        {
                            if (imageB.DepthKen <= 0)
                            {
                                imageB = new Int32Image(imageB.Width, imageB.Height, imageB.IntervalX, imageB.IntervalY, _cam.DepthKen, imageB.Data);
                            }
                            ShowImage(null, 1);
                            ShowImage(imageB, 1);
                        }
                        break;
                    case ".int32B":
                        using (FileStream stream = new FileStream(sfd.FileName, FileMode.Open))
                        {
                            byte[] buffer = new byte[stream.Length];
                            stream.Read(buffer, 0, buffer.Length);
                            if (buffer.Length == _cam.ImageWidth * _cam.ImageHeight * sizeof(int))
                            {
                                int[] img = new int[_cam.ImageWidth * _cam.ImageHeight];
                                Buffer.BlockCopy(buffer, 0, img, 0, buffer.Length);
                                imageB = new Int32Image(_cam.ImageWidth, _cam.ImageHeight, _cam.XInterval, _cam.YInterval, _cam.DepthKen, img);
                                ShowImage(null, 1);
                                ShowImage(imageB, 1);
                            }
                            else
                            {
                                imageB = null;
                                ShowImage(imageB, 1);
                                MessageBox.Show("图片数据与设置的大小不一致", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        break;
                    default:
                        return;
                }
            }
        }

        private void buttonSaveImageA_Click(object sender, EventArgs e)
        {
            if (imageA != null && imageA.Data != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Title = "选择要保存的位置";
                sfd.Filter = "原数据|*.intZipA|16位高度灰度图|*.png|高度彩色示图|*.png|高度灰色示图|*.png|点云图|*.ply|点云彩图|*.ply|点云图|*.pcd|点云彩图|*.pcd";
                if (DialogResult.OK == sfd.ShowDialog())
                {
                    Int32Image int32Image = imageA;
                    string 标识 = "A";

                    保存图片(sfd, int32Image, 标识);
                }
            }
        }

        private static void 保存图片(SaveFileDialog sfd, Int32Image int32Image, string 标识)
        {
            if (sfd.FilterIndex == 1)
            {
                int32Image.Save(sfd.FileName);
                MessageBox.Show($"相机{标识}原数据保存成功！");
            }
            else if (sfd.FilterIndex == 2)
            {
                HImage hImage = ComCamFun.Int32ToHImage(int32Image.Data, int32Image.Width, int32Image.Height, int32Image.DepthScale);
                string pngPath = $"{Path.GetDirectoryName(sfd.FileName)}\\{Path.GetFileNameWithoutExtension(sfd.FileName)}_{标识}({int32Image.IntervalX}X{int32Image.IntervalY},{int32Image.DepthKen}).png";
                hImage.WriteImage("png 1", 0, pngPath);
                hImage.Dispose();
                MessageBox.Show($"相机{标识}16位高度灰度图保存成功！");
            }
            else if (sfd.FilterIndex == 3)
            {
                HImage hImage = ComCamFun.Int32ToColorHImageAutoScale(int32Image.Data, int32Image.Width, int32Image.Height, int32Image.DepthScale, out double max, out double min);
                hImage.WriteImage("png 1", 0, sfd.FileName);
                hImage.Dispose();
                MessageBox.Show($"相机{标识}高度彩色示图保存成功！");
            }
            else if (sfd.FilterIndex == 4)
            {
                HImage hImage = ComCamFun.Int32ToGrayHImageAutoScale(int32Image.Data, int32Image.Width, int32Image.Height, int32Image.DepthScale, out double max, out double min);
                hImage.WriteImage("png 1", 0, sfd.FileName);
                hImage.Dispose();
                MessageBox.Show($"相机{标识}高度灰色示图保存成功！");
            }
            else if (sfd.FilterIndex == 5)
            {
                int32Image.SavePLY(sfd.FileName);
                MessageBox.Show($"相机{标识}三维图保存成功！");
            }
            else if (sfd.FilterIndex == 6)
            {
                int32Image.SavePLY_RGB(sfd.FileName);
                MessageBox.Show($"相机{标识}三维彩图保存成功！");
            }
            else if (sfd.FilterIndex == 7)
            {
                int32Image.SavePCD(sfd.FileName);
                MessageBox.Show($"相机{标识}三维图保存成功！");
            }
            else if (sfd.FilterIndex == 8)
            {
                int32Image.SavePCD_RGB(sfd.FileName);
                MessageBox.Show($"相机{标识}三维彩图保存成功！");
            }
            else
            {
                MessageBox.Show("选择格式未知，无法保存！");
            }
        }

        private void buttonSaveImageB_Click(object sender, EventArgs e)
        {
            if (imageB != null && imageB.Data != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Title = "选择要保存的位置";
                sfd.Filter = "原数据|*.intZipB|16位高度灰度图|*.png|高度彩色示图|*.png|高度灰色示图|*.png|点云图|*.ply|点云彩图|*.ply|点云图|*.pcd|点云彩图|*.pcd";
                if (DialogResult.OK == sfd.ShowDialog())
                {
                    Int32Image int32Image = imageB;
                    string 标识 = "B";

                    保存图片(sfd, int32Image, 标识);
                }
            }
        }

        private void button_Calibration_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                MessageBox.Show("请先选择参数名称！");
                return;
            }
            if (imageA != null && imageA.Data != null && imageB != null && imageB.Data != null)
            {
                if (imageA.Width != imageB.Width)
                {
                    MessageBox.Show($"A:{imageA.Width},B:{imageB.Width},宽度不一致");
                    return;
                }
                if (imageA.Height != imageB.Height)
                {
                    MessageBox.Show($"A:{imageA.Height},B:{imageB.Height},高（长）度不一致");
                    return;
                }
                if (imageA.IntervalX != imageB.IntervalX)
                {
                    MessageBox.Show($"A:{imageA.IntervalX},B:{imageB.IntervalX},X向分辨率(宽度)不一致");
                    return;
                }
                if (imageA.IntervalY != imageB.IntervalY)
                {
                    MessageBox.Show($"A:{imageA.IntervalY},B:{imageB.IntervalY},Y向分辨率(高度)不一致");
                    return;
                }

                if (radioButton_lin.Checked)
                {
                    int rc = ComCamFun.PointAndPointCalibration(imageA.Data, imageB.Data, imageA.Width, imageA.Height, imageA.IntervalX, imageA.IntervalY, imageA.DepthScale, out Calib calib);
                    if (rc == 0)
                    {
                        int rm = ComCamFun.PointAndPointMerge(imageA.Data, imageB.Data, imageA.Width, imageA.Height, imageA.DepthScale, calib, out int[] img);
                        if (rm == 0)
                        {
                            image = new Int32Image(imageA.Width, imageA.Height, imageA.IntervalX, imageA.IntervalY, imageA.DepthKen, img);
                            ShowImage(null, 2);
                            ShowImage(image, 2);
                            calib.Enable = true;
                            _cam.Calib = calib;
                            isAlter = true;
                            MessageBox.Show($"标定合成成功！\r\n平均深度误差(mm)：{calib.avgZErr * imageA.DepthScale}\r\n最大深度误差(mm)：{calib.maxZErr * imageA.DepthScale}" +
                                $"\r\n平均平面误差(mm)：{calib.avgXYErr * (imageA.IntervalX + imageA.IntervalY) / 2}\r\n最大平面误差(mm)：{calib.maxXYErr * (imageA.IntervalX + imageA.IntervalY) / 2}");
                        }
                        else
                        {
                            MessageBox.Show("标定成功,但合成失败:" + ComCamFun.GetMergeErr(rm), "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("标定失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    int rc = _cam.PointAndPointCalibration(imageA.Data, imageB.Data, imageA.Width, imageA.Height, imageA.IntervalX, imageA.IntervalY, out byte[] calibration);
                    if (rc == 0)
                    {
                        int rm = _cam.PointAndPointMerge(imageA.Data, imageB.Data, imageA.Width, imageA.Height, imageA.IntervalX, imageA.IntervalY, calibration, out int[] img);
                        if (rm == 0)
                        {
                            image = new Int32Image(imageA.Width, imageA.Height, imageA.IntervalX, imageA.IntervalY, imageA.DepthKen, img);
                            ShowImage(null, 2);
                            ShowImage(image, 2);
                            _cam.Calibration = calibration;
                            if (_cam.Calib != null)
                            {
                                _cam.Calib.Enable = false;
                            }
                            isAlter = true;
                            MessageBox.Show($"标定合成成功！");
                        }
                        else
                        {
                            MessageBox.Show("标定成功,但合成失败:" + ComCamFun.GetMergeErr(rm), "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("标定失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void button_Merge_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                MessageBox.Show("请先选择参数名称！");
                return;
            }
            if (imageA != null && imageA.Data != null && imageB != null && imageB.Data != null)
            {
                if (imageA.Width != imageB.Width)
                {
                    MessageBox.Show($"A:{imageA.Width},B:{imageB.Width},宽度不一致");
                    return;
                }
                if (imageA.Height != imageB.Height)
                {
                    MessageBox.Show($"A:{imageA.Height},B:{imageB.Height},高（长）度不一致");
                    return;
                }
                if (imageA.IntervalX != imageB.IntervalX)
                {
                    MessageBox.Show($"A:{imageA.IntervalX},B:{imageB.IntervalX},X向分辨率(宽度)不一致");
                    return;
                }
                if (imageA.IntervalY != imageB.IntervalY)
                {
                    MessageBox.Show($"A:{imageA.IntervalY},B:{imageB.IntervalY},Y向分辨率(高度)不一致");
                    return;
                }

                int numA = 0, numB = 0;
                for (int k = 0; k < imageA.Data.Length; k++)
                {
                    if (imageA.Data[k] > -1000000000)
                    {
                        numA++;
                        if (numA > 100000)
                        {
                            break;
                        }
                    }
                }
                for (int k = 0; k < imageB.Data.Length; k++)
                {
                    if (imageB.Data[k] > -1000000000)
                    {
                        numB++;
                        if (numB > 100000)
                        {
                            break;
                        }
                    }
                }
                if (numA <= 100000 || numB <= 100000)
                {

                    MessageBox.Show($"拼接失败" + ComCamFun.GetMergeErr(-4));

                    return;
                }


                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                sw.Restart();
                int[] img;
                int rm;
                if (_cam.Calib != null && _cam.Calib.Enable)
                {
                    rm = _cam.PointAndPointMerge(imageA.Data, imageB.Data, imageA.Width, imageA.Height, imageA.DepthScale, _cam.Calib, out img);
                }
                else
                {
                    rm = _cam.PointAndPointMerge(imageA.Data, imageB.Data, imageA.Width, imageA.Height, imageA.IntervalX, imageA.IntervalY, _cam.Calibration, out img);
                }

                sw.Stop();
                if (rm == 0)
                {
                    image = new Int32Image(imageA.Width, imageA.Height, imageA.IntervalX, imageA.IntervalY, imageA.DepthKen, img);
                    ShowImage(null, 2);
                    ShowImage(image, 2);
                    MessageBox.Show("合成成功！用时" + sw.ElapsedMilliseconds + "ms");
                }
                else
                {
                    MessageBox.Show("合成失败:" + ComCamFun.GetMergeErr(rm), "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void buttonSaveImage_Click(object sender, EventArgs e)
        {
            if (image != null && image.Data != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "原数据|*.intZip|16位高度灰度图|*.png|高度彩色示图|*.png|高度灰色示图|*.png|点云图|*.ply|点云彩图|*.ply|点云图|*.pcd|点云彩图|*.pcd";
                sfd.FilterIndex = 2;
                if (DialogResult.OK == sfd.ShowDialog())
                {
                    Int32Image int32Image = image;
                    string 标识 = "AB";

                    保存图片(sfd, int32Image, 标识);
                }
            }
        }

        private void button_Save_Click(object sender, EventArgs e)
        {
            if (isAlter)
            {
                if (_cam.Save())
                {
                    isAlter = false;
                    MessageBox.Show("保存成功！");
                }
                else
                {
                    MessageBox.Show("保存失败:" + _cam.ErrMsg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("未生成新的标定数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void radioButton_HeightColor_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_HeightColor.Checked)
            {
                重新根据选择显示图片();
            }
        }
        private void radioButton_HeightGray_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_HeightGray.Checked)
            {
                重新根据选择显示图片();
            }
        }
        private void radioButton_自适应_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_自适应.Checked)
            {
                重新根据选择显示图片();
            }
        }
        private void radioButton_拉伸_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_拉伸.Checked)
            {
                重新根据选择显示图片();
            }
        }
        void 重新根据选择显示图片()
        {
            ShowImage(imageA, 0);
            ShowImage(imageB, 1);
            ShowImage(image, 2);
        }

        void ShowImage(Int32Image img, int index)
        {
            if (img == null || img.Data == null)
            {
                ShowHImage(null, index);
            }
            else
            {
                HImage hImage = radioButton_HeightColor.Checked ? ComCamFun.Int32ToColorHImageAutoScale(img.Data, img.Width, img.Height, img.DepthScale, out double max, out double min)
                        : ComCamFun.Int32ToGrayHImageAutoScale(img.Data, img.Width, img.Height, img.DepthScale, out max, out min);
                色带刻度显示(min, max, index);
                ShowHImage(null, index);
                if (hImage != null)
                {
                    HImage rImage = hImage.RotateImage(90.0, "constant");
                    ShowHImage(rImage, index);
                    hImage.Dispose();
                    rImage.Dispose();
                }

                if (index == 0)
                {
                    imageA = img;
                }
                else if (index == 1)
                {
                    imageB = img;
                }
                else
                {
                    image = img;
                }
            }
        }
        void ShowHImage(HImage img, int index)
        {
            HWindow hWindowHandle = index == 0 ? HalconWindow_A : index == 1 ? HalconWindow_B : HalconWindow;
            if (img == null)
            {
                hWindowHandle.ClearWindow();
            }
            else
            {
                int w, h;
                img.GetImageSize(out w, out h);

                if (radioButton_自适应.Checked)
                {
                    int row, column, width, height;
                    hWindowHandle.GetWindowExtents(out row, out column, out width, out height);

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
                    hWindowHandle.SetPart(beginRow, beginCol, endRow, endCol);
                }
                else
                {
                    hWindowHandle.SetPart(0, 0, h - 1, w - 1);
                }
                hWindowHandle.DispObj(img);
            }
        }
        void 色带刻度显示(double min, double max, int index)
        {
            if (index == 0)
            {
                panel色带A.BackgroundImage = radioButton_HeightColor.Checked ? ComCamFun.GetColorBitmapVertical(panel色带A.Width, panel色带A.Height) : ComCamFun.GetGrayBitmapVertical(panel色带A.Width, panel色带A.Height);
                label色带上限值A.Text = max.ToString("0.00");
                label色带下限值A.Text = min.ToString("0.00");
                double 范围 = max - min;
                label色带16A.Text = (范围 * 1.0 / 6.0 + min).ToString("0.00");
                label色带13A.Text = (范围 * 1.0 / 3.0 + min).ToString("0.00");
                label色带12A.Text = (范围 * 1.0 / 2.0 + min).ToString("0.00");
                label色带23A.Text = (范围 * 2.0 / 3.0 + min).ToString("0.00");
                label色带56A.Text = (范围 * 5.0 / 6.0 + min).ToString("0.00");
            }
            else if (index == 1)
            {
                panel色带B.BackgroundImage = radioButton_HeightColor.Checked ? ComCamFun.GetColorBitmapVertical(panel色带B.Width, panel色带B.Height) : ComCamFun.GetGrayBitmapVertical(panel色带B.Width, panel色带B.Height);
                label色带上限值B.Text = max.ToString("0.00");
                label色带下限值B.Text = min.ToString("0.00");
                double 范围 = max - min;
                label色带16B.Text = (范围 * 1.0 / 6.0 + min).ToString("0.00");
                label色带13B.Text = (范围 * 1.0 / 3.0 + min).ToString("0.00");
                label色带12B.Text = (范围 * 1.0 / 2.0 + min).ToString("0.00");
                label色带23B.Text = (范围 * 2.0 / 3.0 + min).ToString("0.00");
                label色带56B.Text = (范围 * 5.0 / 6.0 + min).ToString("0.00");
            }
            else
            {
                panel色带.BackgroundImage = radioButton_HeightColor.Checked ? ComCamFun.GetColorBitmapVertical(panel色带.Width, panel色带.Height) : ComCamFun.GetGrayBitmapVertical(panel色带.Width, panel色带.Height);
                label色带上限值.Text = max.ToString("0.00");
                label色带下限值.Text = min.ToString("0.00");
                double 范围 = max - min;
                label色带16.Text = (范围 * 1.0 / 6.0 + min).ToString("0.00");
                label色带13.Text = (范围 * 1.0 / 3.0 + min).ToString("0.00");
                label色带12.Text = (范围 * 1.0 / 2.0 + min).ToString("0.00");
                label色带23.Text = (范围 * 2.0 / 3.0 + min).ToString("0.00");
                label色带56.Text = (范围 * 5.0 / 6.0 + min).ToString("0.00");
            }
        }

        private void FormCalibration_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Showing3D)
            {
                MessageBox.Show("请先关闭3D显示窗口！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
                return;
            }
            if (isAlter)
            {
                DialogResult dialogResult = MessageBox.Show("标定数据未保存，是否保存？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (!_cam.Save())
                    {
                        MessageBox.Show("保存失败:" + _cam.ErrMsg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        e.Cancel = true;
                        return;
                    }
                    else
                    {
                        isAlter = false;
                    }
                }
                else if (dialogResult == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }
        }

        bool Showing3D = false;
        private void button_3DshowA_Click(object sender, EventArgs e)
        {
            //new Thread(() =>
            //{
                if (!Showing3D)
                {
                    //Showing3D = true;
                    if (imageA != null && imageA.Data != null)
                    {
                        try
                        {
                            Form3DShowParam form3DShowParam = new Form3DShowParam();
                            if (DialogResult.OK == form3DShowParam.ShowDialog())
                            {
                                new Form3DShow(imageA, form3DShowParam.zScale, form3DShowParam.inversion).Show/*Dialog*/();
                            }
                        }
                        catch (Exception ee)
                        {
                            MessageBox.Show(ee.ToString(), "提示", MessageBoxButtons.OK);
                        }
                    }
                    Showing3D = false;
                }
            //}).Start();
        }

        private void button_3DshowB_Click(object sender, EventArgs e)
        {
            //new Thread(() =>
            //{
                if (!Showing3D)
                {
                    //Showing3D = true;
                    if (imageB != null && imageB.Data != null)
                    {
                        try
                        {
                            Form3DShowParam form3DShowParam = new Form3DShowParam();
                            if (DialogResult.OK == form3DShowParam.ShowDialog())
                            {
                                new Form3DShow(imageB, form3DShowParam.zScale, form3DShowParam.inversion).Show/*Dialog*/();
                            }
                        }
                        catch (Exception ee)
                        {
                            MessageBox.Show(ee.ToString(), "提示", MessageBoxButtons.OK);
                        }
                    }
                    Showing3D = false;
                }
            //}).Start();
        }

        private void button_3Dshow_Click(object sender, EventArgs e)
        {
            //new Thread(() =>
            //{
                if (!Showing3D)
                {
                    //Showing3D = true;
                    if (image != null && image.Data != null)
                    {
                        try
                        {
                            Form3DShowParam form3DShowParam = new Form3DShowParam();
                            if (DialogResult.OK == form3DShowParam.ShowDialog())
                            {
                                new Form3DShow(image, form3DShowParam.zScale, form3DShowParam.inversion).Show/*Dialog*/();
                            }
                        }
                        catch (Exception ee)
                        {
                            MessageBox.Show(ee.ToString(), "提示", MessageBoxButtons.OK);
                        }
                    }
                    Showing3D = false;
                }
            //}).Start();
        }

        private void button_EraserA_Click(object sender, EventArgs e)
        {
            if (imageA != null && imageA.Data != null)
            {
                try
                {
                    FormEraserParam formEraserParam = new FormEraserParam(imageA);
                    formEraserParam.ShowImage += new Action<Int32Image>(n => { ShowImage(n, 0); });
                    Thread thread = new Thread(() => { formEraserParam.ShowDialog(); });
                    thread.Start();
                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.ToString(), "提示", MessageBoxButtons.OK);
                }
            }
        }
        private void button_EraserB_Click(object sender, EventArgs e)
        {
            if (imageB != null && imageB.Data != null)
            {
                try
                {
                    FormEraserParam formEraserParam = new FormEraserParam(imageB);
                    formEraserParam.ShowImage += new Action<Int32Image>(n => { ShowImage(n, 1); });
                    Thread thread = new Thread(() => { formEraserParam.ShowDialog(); });
                    thread.Start();
                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.ToString(), "提示", MessageBoxButtons.OK);
                }
            }
        }
        private void button_Eraser_Click(object sender, EventArgs e)
        {
            if (image != null && image.Data != null)
            {
                try
                {
                    FormEraserParam formEraserParam = new FormEraserParam(image);
                    formEraserParam.ShowImage += new Action<Int32Image>(n => { ShowImage(n, 2); });
                    Thread thread = new Thread(() => { formEraserParam.ShowDialog(); });
                    thread.Start();
                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.ToString(), "提示", MessageBoxButtons.OK);
                }
            }
        }

        private void FormCalibration_Paint(object sender, PaintEventArgs e)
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

        private void comboBoxParamName_SelectedIndexChanged(object sender, EventArgs e)
        {
            _cam.ParamName = comboBoxParamName.Text;

            UnEnabledUpData();

            if (_cam.Calib != null)
            {
                radioButton_bin.Checked = !_cam.Calib.Enable;
                radioButton_lin.Checked = _cam.Calib.Enable;
                numericUpDown_无效补间点数.Value = _cam.Calib.nullFillCount;
            }
            else
            {
                if (_cam.Calibration != null)
                {
                    radioButton_bin.Checked = true;
                    radioButton_lin.Checked = false;
                }
            }
            numericUpDown_无效补间点数.Enabled = radioButton_lin.Checked;

            EnabledUpData();
        }


        private void button_save_tmp_Click(object sender, EventArgs e)
        {
            Int32Image.save_tmp_data(imageA.Width, imageA.Height, imageA.IntervalX, imageA.IntervalY,imageA.DepthKen,
                imageB.Width, imageB.Height, imageB.IntervalX, imageB.IntervalY, imageB.DepthKen, 
                imageA.Data, imageB.Data, _cam.Calibration);
        }

        private void button_open_tmp_Click(object sender, EventArgs e)
        {
            // 1. 创建对话框对象
            FolderBrowserDialog folderBrowser = new FolderBrowserDialog();

            // 2. 设置属性（可选）
            folderBrowser.Description = "请选择要打开的文件夹"; // 对话框上的提示文字
            folderBrowser.ShowNewFolderButton = true; 
            folderBrowser.RootFolder = Environment.SpecialFolder.MyComputer;

            // 2. 获取当前软件所在的目录
            // GetExecutingAssembly() 获取当前正在执行的程序集
            // Location 获取完整路径（包含文件名）
            // Path.GetDirectoryName 去掉文件名，只留下目录
            string appPath = Path.GetDirectoryName(Application.ExecutablePath);

            // 如果是在非 WinForms 环境（如控制台），也可以用下面这句获取目录：
            // string appPath = AppDomain.CurrentDomain.BaseDirectory;

            // 3. 关键点：使用 SelectedPath 设置默认路径
            folderBrowser.SelectedPath = appPath;
            // 3. 显示对话框，并判断用户是否点击了“确定”
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                // 4. 获取用户选择的路径
                // 3. 指定基础路径（可替换为任意有效路径）
                string fullPath = folderBrowser.SelectedPath;

                Int32Image.load_tmp_data(fullPath, out int width, out int height, out double intervalX, out double intervalY, out double depthKen,
                     out int width2, out int height2, out double intervalX2, out double intervalY2, out double depthKen2,
                     out int[] imageAData, out int[] imageBData, out byte[] camCalibration);


                imageA = new Int32Image(width, height, intervalX, intervalY, depthKen, imageAData);
                imageB = new Int32Image(width2, height2, intervalX2, intervalY2, depthKen2, imageBData);
                _cam.Calibration = camCalibration;
            }


            

        }
    }
}
