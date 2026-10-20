using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZipNamespace;

namespace Camera
{
    public partial class LJX8FormCamSet : Form
    {
        LJX8Cam _cam;
        readonly HWindow HalconWindow_A;
        readonly HWindow HalconWindow_B;
        bool isAlter = false;


        public LJX8FormCamSet(LJX8Cam cam)
        {
            _cam = cam;
            InitializeComponent();
            HalconWindow_A = hWindowControl_A.HalconWindow;
            HalconWindow_B = hWindowControl_B.HalconWindow;

            _cam.ErrStr += cam_ErrStr;
        }

        private void cam_ErrStr(string errStr)
        {
            ShowLog(errStr);
        }

        private void FormCamSet_Load(object sender, EventArgs e)
        {
            panelParam.Enabled = false;
            _cam.Load();
            comboBoxParamName.Items.AddRange(_cam.GetParamNames());
            comboBoxParamName.Text = _cam.ParamName;
            comboBox_triggerMode.Items.AddRange(Enum.GetNames(typeof(E触发模式)));
            comboBox_xProportion.Items.AddRange(Enum.GetNames(typeof(E测量范围X方向)));
            comboBox_zProportion.Items.AddRange(Enum.GetNames(typeof(E测量范围Z方向)));
            textBox_ip0.Text = _cam.Param.ip0;
            textBox_ip1.Text = _cam.Param.ip1;

            if (_cam.IsConnect)
            {
                button_open.Enabled = false;
                button_close.Enabled = true;
            }
            else
            {
                button_open.Enabled = true;
                button_close.Enabled = false;
            }

            Bitmap bitmap = new Bitmap(panel刻度A.Width, panel刻度A.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            Graphics gx = Graphics.FromImage(bitmap);
            Pen pen = new Pen(Brushes.Black);
            int count = 6;
            float d = (panel刻度A.Height - 1) / (float)count;
            for (int i = 0; i <= count; i++)
            {
                gx.DrawLine(pen, new PointF(i % 3 == 0 ? 0 : panel刻度A.Width / 2, i * d), new PointF(panel刻度A.Width, i * d));
                //gx.DrawString((i - 10).ToString(), new Font("黑体", 8), Brushes.Black, new PointF(base_x - 5 + i * 15, base_y + 10));
            }
            panel刻度A.BackgroundImage = bitmap;
            panel刻度B.BackgroundImage = bitmap;
            panel色带A.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带A.Width, panel色带A.Height);
            panel色带B.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带B.Width, panel色带B.Height);
            gx.Dispose();
            pen.Dispose();
        }
        string[] GetHzRange(string zProportion, bool isOutPutGray)
        {
            List<string> hz = new List<string>();
            int z = (int)(E测量范围Z方向)Enum.Parse(typeof(E测量范围Z方向), zProportion);
            if (z >= (int)E测量范围Z方向.三十二分之一 && !isOutPutGray)
            {
                hz.Add(Hz._16KHz.ToString());
            }
            if (z >= (int)E测量范围Z方向.十六分之一)
            {
                hz.Add(Hz._8KHz.ToString());
            }
            if (z >= (int)E测量范围Z方向.八分之一)
            {
                hz.Add(Hz._4KHz.ToString());
            }
            if (z >= (int)E测量范围Z方向.四分之一)
            {
                hz.Add(Hz._2KHz.ToString());
            }
            if (z >= (int)E测量范围Z方向.二分之一)
            {
                hz.Add(Hz._1KHz.ToString());
            }
            if (z >= (int)E测量范围Z方向.FULL)
            {
                hz.Add(Hz._500Hz.ToString());
                hz.Add(Hz._200Hz.ToString());
                hz.Add(Hz._100Hz.ToString());
                hz.Add(Hz._50Hz.ToString());
                hz.Add(Hz._20Hz.ToString());
                hz.Add(Hz._10Hz.ToString());
            }
            return hz.ToArray();
        }

        void EnabledUpData()
        {
            comboBox_triggerMode.TextChanged += UpData;
            textBox_ip0.TextChanged += UpData;
            textBox_ip1.TextChanged += UpData;
            comboBox_Hz.TextChanged += xProportionUpData;
            //label_camWidth.TextChanged += UpData;
            checkBox_isTwo.CheckedChanged += UpData;
            radioButtonApp.CheckedChanged += UpData;
            numericUpDown_startOffset.ValueChanged += UpData;
            numericUpDown_camLenght.ValueChanged += UpData;
            numericUpDown_imageOffset.ValueChanged += UpData;
            numericUpDown_imageWidth.ValueChanged += UpData;
            numericUpDown_imageHeight.ValueChanged += UpData;

            //NewAdd
            comboBox_xProportion.TextChanged += xProportionUpData;
            numericUpDown_xCentre.ValueChanged += UpData;
            comboBox_zProportion.TextChanged += zProportionUpData;
            numericUpDown_zCentre.ValueChanged += UpData;
            checkBox_isOutPutGray.CheckedChanged += zProportionUpData;
            numericUpDown_encoderScale.ValueChanged += UpData;
            numericUpDown_yInterval.ValueChanged += UpData;
            numericUpDown_xInterval.ValueChanged += UpData;
            numericUpDown_depthKen.ValueChanged += UpData;
            numericUpDown_aOff.ValueChanged += UpData;
            numericUpDown_bOff.ValueChanged += UpData;
        }
        void UnEnabledUpData()
        {
            comboBox_triggerMode.TextChanged -= UpData;
            textBox_ip0.TextChanged -= UpData;
            textBox_ip1.TextChanged -= UpData;
            comboBox_Hz.TextChanged -= xProportionUpData;
            //label_camWidth.TextChanged -= UpData;
            checkBox_isTwo.CheckedChanged -= UpData;
            radioButtonApp.CheckedChanged -= UpData;
            numericUpDown_startOffset.ValueChanged -= UpData;
            numericUpDown_camLenght.ValueChanged -= UpData;
            numericUpDown_imageOffset.ValueChanged -= UpData;
            numericUpDown_imageWidth.ValueChanged -= UpData;
            numericUpDown_imageHeight.ValueChanged -= UpData;

            //NewAdd
            comboBox_xProportion.TextChanged -= xProportionUpData;
            numericUpDown_xCentre.ValueChanged -= UpData;
            comboBox_zProportion.TextChanged -= zProportionUpData;
            numericUpDown_zCentre.ValueChanged -= UpData;
            checkBox_isOutPutGray.CheckedChanged -= zProportionUpData;
            numericUpDown_encoderScale.ValueChanged -= UpData;
            numericUpDown_yInterval.ValueChanged -= UpData;
            numericUpDown_xInterval.ValueChanged -= UpData;
            numericUpDown_depthKen.ValueChanged -= UpData;
            numericUpDown_aOff.ValueChanged -= UpData;
            numericUpDown_bOff.ValueChanged -= UpData;
        }
        void UpData(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                ShowLog("请先选择参数名称！");
                return;
            }

            isAlter = true;
            _cam.Param.ip0 = textBox_ip0.Text;
            _cam.Param.ip1 = textBox_ip1.Text;
            _cam.SubParam.TRIG_MODE = comboBox_triggerMode.Text;

            //_cam.camParam.camWidth = Convert.ToInt32(label_camWidth.Text);
            _cam.SubParam.isTwo = checkBox_isTwo.Checked;
            _cam.SubParam.isIOstart = radioButtonIO.Checked;
            _cam.SubParam.startOffset = (int)numericUpDown_startOffset.Value;
            _cam.SubParam.camLength = (int)numericUpDown_camLenght.Value;
            _cam.SubParam.imageOffset = (int)numericUpDown_imageOffset.Value;
            _cam.SubParam.imageWidth = (int)numericUpDown_imageWidth.Value;
            _cam.SubParam.imageHeight = (int)numericUpDown_imageHeight.Value;

            //NewAdd

            _cam.SubParam.xCentre = (ushort)numericUpDown_xCentre.Value;

            _cam.SubParam.zCentre = (ushort)numericUpDown_zCentre.Value;

            _cam.SubParam.encoderScale = (int)numericUpDown_encoderScale.Value;
            _cam.SubParam.xInterval = (double)numericUpDown_xInterval.Value;
            _cam.SubParam.yInterval = (double)numericUpDown_yInterval.Value;
            _cam.SubParam.aOffX = (int)numericUpDown_aOff.Value;
            _cam.SubParam.bOffX = (int)numericUpDown_bOff.Value;
            _cam.SubParam.depthKen = (double)numericUpDown_depthKen.Value;
            //_cam.camParam.depthScale = _cam.camParam.depthKen / ushort.MaxValue;
            label_depthScale.Text = _cam.SubParam.depthScale.ToString("F12");

            if (numericUpDown_aOff.Value > _cam.SubParam.camWidth - _cam.SubParam.imageWidth)
            {
                ShowLog("图像A偏移超过图像边界，应在0~" + (_cam.SubParam.camWidth - _cam.SubParam.imageWidth) + "范围内");
            }
            if (numericUpDown_bOff.Value > _cam.SubParam.camWidth - _cam.SubParam.imageWidth)
            {
                ShowLog("图像B偏移超过图像边界，应在0~" + (_cam.SubParam.camWidth - _cam.SubParam.imageWidth) + "范围内");
            }
        }
        private void zProportionUpData(object sender, EventArgs e)
        {
            isAlter = true;
            _cam.SubParam.isOutPutGray = checkBox_isOutPutGray.Checked;
            _cam.SubParam.zProportion = comboBox_zProportion.Text;

            string[] _hz = GetHzRange(_cam.SubParam.zProportion, checkBox_isOutPutGray.Checked);
            comboBox_Hz.Items.Clear();
            comboBox_Hz.Items.AddRange(_hz);
            comboBox_Hz.Text = _cam.SubParam.hz = _hz[0];
        }
        private void xProportionUpData(object sender, EventArgs e)
        {
            isAlter = true;
            _cam.SubParam.xProportion = comboBox_xProportion.Text;
            _cam.SubParam.hz = comboBox_Hz.Text;

            switch ((E测量范围X方向)Enum.Parse(typeof(E测量范围X方向), _cam.SubParam.xProportion))
            {
                case E测量范围X方向.FULL:
                    _cam.SubParam.camWidth = 3200;
                    break;
                case E测量范围X方向.四分之三:
                    _cam.SubParam.camWidth = 3200 / 4 * 3;
                    break;
                case E测量范围X方向.二分之一:
                    _cam.SubParam.camWidth = 3200 / 2;
                    break;
                case E测量范围X方向.四分之一:
                    _cam.SubParam.camWidth = 3200 / 4;
                    break;
                default:
                    break;
            }
            if (_cam.SubParam.hz == Hz._16KHz.ToString())
            {
                _cam.SubParam.camWidth /= 2;
            }
            else if (_cam.SubParam.hz == Hz._8KHz.ToString() && _cam.SubParam.isOutPutGray)
            {
                _cam.SubParam.camWidth /= 2;
            }
            label_camWidth.Text = _cam.SubParam.camWidth.ToString();
            if (numericUpDown_imageWidth.Value > _cam.SubParam.camWidth)
            {
                numericUpDown_imageWidth.Value = _cam.SubParam.camWidth;
            }

            if (numericUpDown_aOff.Value > _cam.SubParam.camWidth - _cam.SubParam.imageWidth)
            {
                ShowLog("图像A偏移超过图像边界，应在0~" + (_cam.SubParam.camWidth - _cam.SubParam.imageWidth) + "范围内");
            }
            if (numericUpDown_bOff.Value > _cam.SubParam.camWidth - _cam.SubParam.imageWidth)
            {
                ShowLog("图像B偏移超过图像边界，应在0~" + (_cam.SubParam.camWidth - _cam.SubParam.imageWidth) + "范围内");
            }
        }

        private void button_open_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                ShowLog("请先选择参数名称！");
                return;
            }
            if (_cam.Open())
            {
                button_open.Enabled = false;
                button_close.Enabled = true;
                ShowLog("打开ok");
            }
            else
            {
                ShowLog(_cam.ErrMsg);
            }
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            if (_cam.Close())
            {
                bStop = true;
                button_open.Enabled = true;
                button_close.Enabled = false;
                ShowLog("关闭ok");
            }
            else
            {
                ShowLog(_cam.ErrMsg);
            }
        }

        private void button_start_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                ShowLog("请先选择参数名称！");
                return;
            }
            if (!bStop)
            {
                ShowLog("已经开始ok");
                return;
            }
            if (!_cam.InitSet())
            {
                ShowLog("初始化设置失败:" + _cam.ErrMsg);
                return;
            }

            //更新从控制器获取到的参数（有两个控制器，所有参数都可以写入就没必要）


            if (_cam.Start(_cam.SubParam.isIOstart, _cam.SubParam.startOffset, _cam.SubParam.imageOffset))
            {
                ShowLog("开始ok");
                bStop = false;
                progressBar1.Value = 0;
                ShowImage(null, 0);
                ShowImage(null, 1);

                Thread tmpThread = new Thread(ImageDisplayFunc);
                tmpThread.Start();
            }
            else
            {
                ShowLog(_cam.ErrMsg);
            }
        }

        private void button_stop_Click(object sender, EventArgs e)
        {
            bStop = true;
            if (_cam.Stop())
            {
                ShowLog("停止ok");
            }
            else
            {
                ShowLog(_cam.ErrMsg);
            }
        }
        void ShowLog(string log)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => { ShowLog(log); }));
                return;
            }
            textBox_log.Text = DateTime.Now.ToString("hh:mm:ss") + "  " + log + "\r\n" + textBox_log.Text;
        }
        void ShowImage(HImage img, int index)
        {
            HWindow HalconWindow = index == 0 ? HalconWindow_A : HalconWindow_B;
            if (img == null)
            {
                HalconWindow.ClearWindow();
            }
            else
            {
                int w, h;
                img.GetImageSize(out w, out h);

                if (radioButton_自适应.Checked)
                {
                    int row, column, width, height;
                    HalconWindow.GetWindowExtents(out row, out column, out width, out height);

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
                    HalconWindow.SetPart(beginRow, beginCol, endRow, endCol);
                }
                else
                {
                    HalconWindow.SetPart(0, 0, h - 1, w - 1);
                }
                HalconWindow.DispObj(img);
            }
        }

        bool bStop = true;
        private void ImageDisplayFunc()
        {
            try
            {
                while (!bStop)
                {
                    if (_cam.CamFinish == 1)
                    {
                        progressBar1.BeginInvoke(new Action(() =>
                        {
                            progressBar1.Step = 100 - progressBar1.Value;
                            progressBar1.PerformStep();
                        }));
                        ShowLog("采集完成");

                        根据选择显示图片();

                        bStop = true;
                    }
                    else if (_cam.CamFinish < 0)
                    {
                        bStop = true;
                        ShowLog("采集失败！(错误代码：" + _cam.CamFinish + ")");
                    }
                    else if (_cam.Refresh == true)
                    {
                        _cam.Refresh = false;

                        if (radioButton_HeightColor.Checked)
                        {
                            ShowInt32ColorImage(_cam.GetCamHeightData(0), _cam.CamWidth, _cam.CamLength, _cam.SubParam.depthScale, 0, out double max0, out double min0);
                            Invoke(new Action(() =>
                            {
                                panel色带A.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带A.Width, panel色带A.Height);
                                label色带上限值A.Text = max0.ToString("0.00");
                                label色带下限值A.Text = min0.ToString("0.00");
                                double 范围 = max0 - min0;
                                label色带16A.Text = (范围 * 1 / 6 + min0).ToString("0.00");
                                label色带13A.Text = (范围 * 1 / 3 + min0).ToString("0.00");
                                label色带12A.Text = (范围 * 1 / 2 + min0).ToString("0.00");
                                label色带23A.Text = (范围 * 2 / 3 + min0).ToString("0.00");
                                label色带56A.Text = (范围 * 5 / 6 + min0).ToString("0.00");
                            }));
                            if (_cam.IsTwo)
                            {
                                ShowInt32ColorImage(_cam.GetCamHeightData(1), _cam.CamWidth, _cam.CamLength, _cam.SubParam.depthScale, 1, out double max1, out double min1);
                                Invoke(new Action(() =>
                                {
                                    panel色带B.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带B.Width, panel色带B.Height);
                                    label色带上限值B.Text = max1.ToString("0.00");
                                    label色带下限值B.Text = min1.ToString("0.00");
                                    double 范围 = max1 - min1;
                                    label色带16B.Text = (范围 * 1 / 6 + min1).ToString("0.00");
                                    label色带13B.Text = (范围 * 1 / 3 + min1).ToString("0.00");
                                    label色带12B.Text = (范围 * 1 / 2 + min1).ToString("0.00");
                                    label色带23B.Text = (范围 * 2 / 3 + min1).ToString("0.00");
                                    label色带56B.Text = (范围 * 5 / 6 + min1).ToString("0.00");
                                }));
                            }
                        }
                        else if (radioButton_HeightGray.Checked)
                        {
                            ShowInt32Image(_cam.GetCamHeightData(0), _cam.CamWidth, _cam.CamLength, _cam.SubParam.depthScale, 0, out double max0, out double min0);
                            Invoke(new Action(() =>
                            {
                                panel色带A.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带A.Width, panel色带A.Height);
                                label色带上限值A.Text = max0.ToString("0.00");
                                label色带下限值A.Text = min0.ToString("0.00");
                                double 范围 = max0 - min0;
                                label色带16A.Text = (范围 * 1 / 6 + min0).ToString("0.00");
                                label色带13A.Text = (范围 * 1 / 3 + min0).ToString("0.00");
                                label色带12A.Text = (范围 * 1 / 2 + min0).ToString("0.00");
                                label色带23A.Text = (范围 * 2 / 3 + min0).ToString("0.00");
                                label色带56A.Text = (范围 * 5 / 6 + min0).ToString("0.00");
                            }));
                            if (_cam.IsTwo)
                            {
                                ShowInt32Image(_cam.GetCamHeightData(1), _cam.CamWidth, _cam.CamLength, _cam.SubParam.depthScale, 1, out double max1, out double min1);
                                Invoke(new Action(() =>
                                {
                                    panel色带B.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带B.Width, panel色带B.Height);
                                    label色带上限值B.Text = max1.ToString("0.00");
                                    label色带下限值B.Text = min1.ToString("0.00");
                                    double 范围 = max1 - min1;
                                    label色带16B.Text = (范围 * 1 / 6 + min1).ToString("0.00");
                                    label色带13B.Text = (范围 * 1 / 3 + min1).ToString("0.00");
                                    label色带12B.Text = (范围 * 1 / 2 + min1).ToString("0.00");
                                    label色带23B.Text = (范围 * 2 / 3 + min1).ToString("0.00");
                                    label色带56B.Text = (范围 * 5 / 6 + min1).ToString("0.00");
                                }));
                            }
                        }
                        else
                        {
                            GrayDataShow(_cam.GetCamGrayData(0), _cam.CamWidth, _cam.CamLength, 0);
                            Invoke(new Action(() =>
                            {
                                panel色带A.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带A.Width, panel色带A.Height);
                                label色带上限值A.Text = "255";
                                label色带下限值A.Text = "0";
                                label色带16A.Text = "43";
                                label色带13A.Text = "85";
                                label色带12A.Text = "128";
                                label色带23A.Text = "171";
                                label色带56A.Text = "213";
                            }));
                            if (_cam.IsTwo)
                            {
                                GrayDataShow(_cam.GetCamGrayData(1), _cam.CamWidth, _cam.CamLength, 1);
                                Invoke(new Action(() =>
                                {
                                    panel色带B.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带B.Width, panel色带B.Height);
                                    label色带上限值B.Text = "255";
                                    label色带下限值B.Text = "0";
                                    label色带16B.Text = "43";
                                    label色带13B.Text = "85";
                                    label色带12B.Text = "128";
                                    label色带23B.Text = "171";
                                    label色带56B.Text = "213";
                                }));
                            }
                        }

                        if (_cam.FinishNum * 100 / _cam.CamLength > progressBar1.Value)
                        {
                            progressBar1.BeginInvoke(new Action(() =>
                            {
                                progressBar1.Step = _cam.FinishNum * 100 / _cam.CamLength - progressBar1.Value;
                                progressBar1.PerformStep();
                            }));
                        }
                    }
                    Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                ShowLog("ImageDisplayFunc Err.--" + ex.ToString());
                return;
            }

        }

        private void radioButton_HeightColor_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_HeightColor.Checked)
            {
                根据选择显示图片();
            }
        }
        private void radioButton_HeightGray_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_HeightGray.Checked)
            {
                根据选择显示图片();
            }
        }
        private void radioButton_Gray_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_Gray.Checked)
            {
                根据选择显示图片();
            }
        }
        private void radioButton_自适应_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_自适应.Checked)
            {
                根据选择显示图片();
            }
        }
        private void radioButton_拉伸_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_拉伸.Checked)
            {
                根据选择显示图片();
            }
        }
        private void 根据选择显示图片()
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                //ShowLog("请先选择参数名称！");
                return;
            }

            ShowImage(null, 0);
            ShowImage(null, 1);
            if (radioButton_HeightColor.Checked)
            {
                ShowInt32ColorImage(_cam.GetHeightImage(0), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, 0, out double max0, out double min0);
                Invoke(new Action(() =>
                {
                    panel色带A.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带A.Width, panel色带A.Height);
                    label色带上限值A.Text = max0.ToString("0.00");
                    label色带下限值A.Text = min0.ToString("0.00");
                    double 范围 = max0 - min0;
                    label色带16A.Text = (范围 * 1 / 6 + min0).ToString("0.00");
                    label色带13A.Text = (范围 * 1 / 3 + min0).ToString("0.00");
                    label色带12A.Text = (范围 * 1 / 2 + min0).ToString("0.00");
                    label色带23A.Text = (范围 * 2 / 3 + min0).ToString("0.00");
                    label色带56A.Text = (范围 * 5 / 6 + min0).ToString("0.00");
                }));
                if (_cam.IsTwo)
                {
                    ShowInt32ColorImage(_cam.GetHeightImage(1), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, 1, out double max1, out double min1);
                    Invoke(new Action(() =>
                    {
                        panel色带B.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带B.Width, panel色带B.Height);
                        label色带上限值B.Text = max1.ToString("0.00");
                        label色带下限值B.Text = min1.ToString("0.00");
                        double 范围 = max1 - min1;
                        label色带16B.Text = (范围 * 1 / 6 + min1).ToString("0.00");
                        label色带13B.Text = (范围 * 1 / 3 + min1).ToString("0.00");
                        label色带12B.Text = (范围 * 1 / 2 + min1).ToString("0.00");
                        label色带23B.Text = (范围 * 2 / 3 + min1).ToString("0.00");
                        label色带56B.Text = (范围 * 5 / 6 + min1).ToString("0.00");
                    }));
                }
            }
            else if (radioButton_HeightGray.Checked)
            {
                ShowInt32Image(_cam.GetHeightImage(0), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, 0, out double max0, out double min0);
                Invoke(new Action(() =>
                {
                    panel色带A.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带A.Width, panel色带A.Height);
                    label色带上限值A.Text = max0.ToString("0.00");
                    label色带下限值A.Text = min0.ToString("0.00");
                    double 范围 = max0 - min0;
                    label色带16A.Text = (范围 * 1 / 6 + min0).ToString("0.00");
                    label色带13A.Text = (范围 * 1 / 3 + min0).ToString("0.00");
                    label色带12A.Text = (范围 * 1 / 2 + min0).ToString("0.00");
                    label色带23A.Text = (范围 * 2 / 3 + min0).ToString("0.00");
                    label色带56A.Text = (范围 * 5 / 6 + min0).ToString("0.00");
                }));
                if (_cam.IsTwo)
                {
                    ShowInt32Image(_cam.GetHeightImage(1), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, 1, out double max1, out double min1);
                    Invoke(new Action(() =>
                    {
                        panel色带B.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带B.Width, panel色带B.Height);
                        label色带上限值B.Text = max1.ToString("0.00");
                        label色带下限值B.Text = min1.ToString("0.00");
                        double 范围 = max1 - min1;
                        label色带16B.Text = (范围 * 1 / 6 + min1).ToString("0.00");
                        label色带13B.Text = (范围 * 1 / 3 + min1).ToString("0.00");
                        label色带12B.Text = (范围 * 1 / 2 + min1).ToString("0.00");
                        label色带23B.Text = (范围 * 2 / 3 + min1).ToString("0.00");
                        label色带56B.Text = (范围 * 5 / 6 + min1).ToString("0.00");
                    }));
                }
            }
            else
            {
                GrayDataShow(_cam.GetGrayImage(0), _cam.ImageWidth, _cam.ImageHeight, 0);
                Invoke(new Action(() =>
                {
                    panel色带A.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带A.Width, panel色带A.Height);
                    label色带上限值A.Text = "255";
                    label色带下限值A.Text = "0";
                    label色带16A.Text = "43";
                    label色带13A.Text = "85";
                    label色带12A.Text = "128";
                    label色带23A.Text = "171";
                    label色带56A.Text = "213";
                }));
                if (_cam.IsTwo)
                {
                    GrayDataShow(_cam.GetGrayImage(1), _cam.ImageWidth, _cam.ImageHeight, 1);
                    Invoke(new Action(() =>
                    {
                        panel色带B.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带B.Width, panel色带B.Height);
                        label色带上限值B.Text = "255";
                        label色带下限值B.Text = "0";
                        label色带16B.Text = "43";
                        label色带13B.Text = "85";
                        label色带12B.Text = "128";
                        label色带23B.Text = "171";
                        label色带56B.Text = "213";
                    }));
                }
            }
        }

        void ShowInt32Image(int[] image32Data, int width, int height, double depthScale, int windosIndex, out double max, out double min)
        {
            max = 0; min = 0;
            //ShowImage(null, windosIndex);
            if (image32Data != null)
            {
                HImage image = ComCamFun.Int32ToGrayHImageAutoScale(image32Data, width, height, depthScale, out max, out min);
                if (image != null)
                {
                    HImage rImage = image.RotateImage(90.0, "constant");
                    ShowImage(rImage, windosIndex);
                    image.Dispose();
                    rImage.Dispose();
                }
            }
        }
        void ShowInt32ColorImage(int[] image32Data, int width, int height, double depthScale, int windosIndex, out double max, out double min)
        {
            max = 0; min = 0;
            //ShowImage(null, windosIndex);
            if (image32Data != null)
            {
                HImage image = ComCamFun.Int32ToColorHImageAutoScale(image32Data, width, height, depthScale, out max, out min);
                if (image != null)
                {
                    HImage rImage = image.RotateImage(90.0, "constant");
                    ShowImage(rImage, windosIndex);
                    image.Dispose();
                    rImage.Dispose();
                }
            }
        }

        private void BatchDataShow(int[] _BatchData, int img_w, int img_h, int windosIndex)
        {
            //ShowImage(null, windosIndex);
            if (_BatchData != null)
            {
                //转HImage
                using (PinnedObject pImage = new PinnedObject(_BatchData))
                {
                    HImage heightImage = new HImage("int4", img_w, img_h, pImage.Pointer);
                    HImage cImage = heightImage.ConvertImageType("uint2");
                    HImage rImage = cImage.RotateImage(90.0, "constant");
                    ShowImage(rImage, windosIndex);
                    heightImage.Dispose();
                    cImage.Dispose();
                    rImage.Dispose();
                }
                //GC.Collect();
            }
        }
        private void BatchDataShow(ushort[] _BatchData, int img_w, int img_h, int windosIndex)
        {
            //ShowImage(null, windosIndex);
            if (_BatchData != null)
            {
                //转HImage
                using (PinnedObject pImage = new PinnedObject(_BatchData))
                {
                    HImage hImage = new HImage("uint2", img_w, img_h, pImage.Pointer);
                    HImage rImage = hImage.RotateImage(90.0, "constant");
                    ShowImage(rImage, windosIndex);
                    hImage.Dispose();
                    rImage.Dispose();
                }
                //GC.Collect();
            }
        }

        private void GrayDataShow(byte[] _grayData, int img_w, int img_h, int windosIndex)
        {
            //ShowImage(null, windosIndex);
            if (_grayData != null)
            {
                //转HImage
                using (PinnedObject pImage = new PinnedObject(_grayData))
                {
                    HImage grayImage = new HImage("byte", img_w, img_h, pImage.Pointer);
                    HImage rImage = grayImage.RotateImage(90.0, "constant");
                    ShowImage(rImage, windosIndex);
                    grayImage.Dispose();
                    rImage.Dispose();
                }
                //GC.Collect();
            }
        }


        private void FormCamSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isAlter)
            {
                DialogResult dialogResult = MessageBox.Show("是否保存参数？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (!_cam.Save())
                    {
                        MessageBox.Show("保存失败：" + _cam.ErrMsg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            _cam.Stop();
            //_cam.Close();
            _cam.Load();
        }

        private void button_SaveImageA_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "选择要保存的位置";
            sfd.Filter = "原数据|*.intZipA|16位高度灰度图|*.png|高度彩色示图|*.png|高度灰色示图|*.png|亮度图|*.png";
            if (DialogResult.OK == sfd.ShowDialog())
            {
                if (sfd.FilterIndex == 1)
                {
                    int[] image = _cam.GetHeightImage(0);
                    if (image != null)
                    {
                        new Int32Image(_cam.ImageWidth, _cam.ImageHeight, _cam.XInterval, _cam.YInterval, _cam.DepthKen, image).Save(sfd.FileName);
                        ShowLog("相机A原数据保存成功！");
                    }
                    else
                    {
                        ShowLog("相机A原数据不存在！");
                    }
                }
                else if (sfd.FilterIndex == 2)
                {
                    var image = _cam.GetHeightHImage(0);
                    if (image != null)
                    {
                        image.WriteImage("png 1", 0, sfd.FileName);
                        ShowLog("相机A16位高度灰度图保存成功！");
                    }
                    else
                    {
                        ShowLog("相机A16位高度灰度图不存在！");
                    }
                }
                else if (sfd.FilterIndex == 3)
                {
                    var image = ComCamFun.Int32ToColorHImageAutoScale(_cam.GetHeightImage(0), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, out double max, out double min);
                    if (image != null)
                    {
                        image.WriteImage("png 1", 0, sfd.FileName);
                        ShowLog("相机A高度彩色示图保存成功！");
                    }
                    else
                    {
                        ShowLog("相机A高度彩色示图不存在！");
                    }
                }
                else if (sfd.FilterIndex == 4)
                {
                    var image = ComCamFun.Int32ToGrayHImageAutoScale(_cam.GetHeightImage(0), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, out double max, out double min);
                    if (image != null)
                    {
                        image.WriteImage("png 1", 0, sfd.FileName);
                        ShowLog("相机A高度灰色示图保存成功！");
                    }
                    else
                    {
                        ShowLog("相机A高度灰色示图不存在！");
                    }
                }
                else if (sfd.FilterIndex == 5)
                {
                    var image = _cam.GetGrayHImage(0);
                    if (image != null)
                    {
                        image.WriteImage("png 1", 0, sfd.FileName);
                        ShowLog("相机A亮度图保存成功！");
                    }
                    else
                    {
                        ShowLog("相机A亮度图不存在！");
                    }
                }
                else
                {
                    ShowLog("选择格式未知，无法保存！");
                }
            }
        }

        private void button_SaveImageB_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "选择要保存的位置";
            sfd.Filter = "原数据|*.intZipB|16位高度灰度图|*.png|高度彩色示图|*.png|高度灰色示图|*.png|亮度图|*.png";
            if (DialogResult.OK == sfd.ShowDialog())
            {
                if (sfd.FilterIndex == 1)
                {
                    int[] image = _cam.GetHeightImage(1);
                    if (image != null)
                    {
                        new Int32Image(_cam.ImageWidth, _cam.ImageHeight, _cam.XInterval, _cam.YInterval, _cam.DepthKen, image).Save(sfd.FileName);
                        ShowLog("相机B原数据保存成功！");
                    }
                    else
                    {
                        ShowLog("相机B原数据不存在！");
                    }
                }
                else if (sfd.FilterIndex == 2)
                {
                    var image = _cam.GetHeightHImage(1);
                    if (image != null)
                    {
                        image.WriteImage("png 1", 0, sfd.FileName);
                        ShowLog("相机B16位高度灰度图保存成功！");
                    }
                    else
                    {
                        ShowLog("相机B16位高度灰度图不存在！");
                    }
                }
                else if (sfd.FilterIndex == 3)
                {
                    var image = ComCamFun.Int32ToColorHImageAutoScale(_cam.GetHeightImage(1), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, out double max, out double min);
                    if (image != null)
                    {
                        image.WriteImage("png 1", 0, sfd.FileName);
                        ShowLog("相机B高度彩色示图保存成功！");
                    }
                    else
                    {
                        ShowLog("相机B高度彩色示图不存在！");
                    }
                }
                else if (sfd.FilterIndex == 4)
                {
                    var image = ComCamFun.Int32ToGrayHImageAutoScale(_cam.GetHeightImage(1), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, out double max, out double min);
                    if (image != null)
                    {
                        image.WriteImage("png 1", 0, sfd.FileName);
                        ShowLog("相机B高度灰色示图保存成功！");
                    }
                    else
                    {
                        ShowLog("相机B高度灰色示图不存在！");
                    }
                }
                else if (sfd.FilterIndex == 5)
                {
                    var image = _cam.GetGrayHImage(1);
                    if (image != null)
                    {
                        image.WriteImage("png 1", 0, sfd.FileName);
                        ShowLog("相机B亮度图保存成功！");
                    }
                    else
                    {
                        ShowLog("相机B亮度图不存在！");
                    }
                }
                else
                {
                    ShowLog("选择格式未知，无法保存！");
                }
            }
        }

        private void buttonAppStart_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                ShowLog("请先选择参数名称！");
                return;
            }
            if (!bStop)
            {
                ShowLog("已经开始ok");
                return;
            }
            if (!_cam.InitSet())
            {
                ShowLog("初始化设置失败:" + _cam.ErrMsg);
                return;
            }
            label_camWidth.Text = _cam.SubParam.camWidth.ToString();
            if (_cam.Start(false, 0, 0))
            {
                ShowLog("开始ok");
                bStop = false;
                progressBar1.Value = 0;
                ShowImage(null, 0);
                ShowImage(null, 1);

                Thread tmpThread = new Thread(ImageDisplayFunc);
                tmpThread.Start();
            }
            else
            {
                ShowLog(_cam.ErrMsg);
            }
        }

        private void radioButtonIO_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDown_startOffset.Enabled = !radioButtonIO.Checked;
        }

        private void buttonSaveSet_Click(object sender, EventArgs e)
        {
            if (!_cam.Save())
            {
                MessageBox.Show("保存失败：" + _cam.ErrMsg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                isAlter = false;
                ShowLog("参数保存成功！");
            }
        }

        private void FormSetLJX8_Paint(object sender, PaintEventArgs e)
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
            panelParam.Enabled = comboBoxParamName.SelectedIndex >= 0;
            _cam.ParamName = comboBoxParamName.Text;

            UnEnabledUpData();

            textBox_ip0.Text = _cam.Param.ip0;
            textBox_ip1.Text = _cam.Param.ip1;

            comboBox_triggerMode.Text = _cam.SubParam.TRIG_MODE;
            comboBox_Hz.Text = _cam.SubParam.hz;
            label_camWidth.Text = _cam.SubParam.camWidth.ToString();
            checkBox_isTwo.Checked = _cam.SubParam.isTwo;
            radioButtonApp.Checked = !_cam.SubParam.isIOstart;
            radioButtonIO.Checked = _cam.SubParam.isIOstart;
            numericUpDown_startOffset.Value = _cam.SubParam.startOffset;
            numericUpDown_camLenght.Value = _cam.SubParam.camLength;
            numericUpDown_imageOffset.Value = _cam.SubParam.imageOffset;
            numericUpDown_imageWidth.Value = _cam.SubParam.imageWidth;
            numericUpDown_imageHeight.Value = _cam.SubParam.imageHeight;
            //NewAdd
            comboBox_xProportion.Text = _cam.SubParam.xProportion;
            numericUpDown_xCentre.Value = _cam.SubParam.xCentre;
            comboBox_zProportion.Text = _cam.SubParam.zProportion;
            numericUpDown_zCentre.Value = _cam.SubParam.zCentre;
            checkBox_isOutPutGray.Checked = _cam.SubParam.isOutPutGray;
            numericUpDown_encoderScale.Value = _cam.SubParam.encoderScale;
            numericUpDown_xInterval.Value = (decimal)_cam.SubParam.xInterval;
            numericUpDown_yInterval.Value = (decimal)_cam.SubParam.yInterval;
            numericUpDown_aOff.Value = _cam.SubParam.aOffX;
            numericUpDown_bOff.Value = _cam.SubParam.bOffX;
            numericUpDown_depthKen.Value = (decimal)_cam.SubParam.depthKen;
            label_depthScale.Text = _cam.SubParam.depthScale.ToString("F12");

            string[] _hz = GetHzRange(_cam.SubParam.zProportion, checkBox_isOutPutGray.Checked);
            comboBox_Hz.Items.Clear();
            comboBox_Hz.Items.AddRange(_hz);
            comboBox_Hz.Text = _cam.SubParam.hz = _hz[0];

            EnabledUpData();
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            FrmGetName form = new FrmGetName();
            form.CheckName = _cam.GetParamNames();
            if (DialogResult.OK == form.ShowDialog())
            {
                _cam.CopyParam(form.CopyName, form.Value);
                comboBoxParamName.Items.Add(form.Value);
                comboBoxParamName.Text = form.Value;
                isAlter = true;
            }
        }
    }
}
