using HalconDotNet;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

namespace Camera
{
    partial class SR7FormCamSet : Form
    {
        private SR7Cam _cam;

        readonly HWindow HalconWindow_A;
        readonly HWindow HalconWindow_B;

        private bool isAlter = false;

        private bool bStop = true;

        public SR7FormCamSet(SR7Cam cam)
        {
            this._cam = cam;
            InitializeComponent();
            HOperatorSet.SetWindowAttr("background_color", "light blue");
            HalconWindow_A = hWindowControl_A.HalconWindow;
            HalconWindow_B = hWindowControl_B.HalconWindow;
        }

        private void FormCamSet_Load(object sender, EventArgs e)
        {
            panelParam.Enabled = false;
            _cam.Load();
            comboBoxParamName.Items.AddRange(_cam.GetParamNames());
            comboBoxParamName.Text = _cam.ParamName;
            comboBox_triggerMode.Items.AddRange(Enum.GetNames(typeof(SR7IF_TRIG_MODE)));
            textBox_ip.Text = _cam.Param.ip;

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

        void EnabledUpData()
        {
            comboBox_triggerMode.TextChanged += UpData;
            textBox_ip.TextChanged += UpData;
            numericUpDown_Hz.ValueChanged += UpData;
            label_camWidth.TextChanged += UpData;
            checkBox_isTwo.CheckedChanged += UpData;
            checkBox_isOutPutGray.CheckedChanged += UpData;
            numericUpDown_depthKen.ValueChanged += UpData;
            radioButtonApp.CheckedChanged += UpData;
            numericUpDown_startOffset.ValueChanged += UpData;
            numericUpDown_camLenght.ValueChanged += UpData;
            numericUpDown_imageOffset.ValueChanged += UpData;
            numericUpDown_imageWidth.ValueChanged += UpData;
            numericUpDown_imageHeight.ValueChanged += UpData;
            numericUpDown_encoderScale.ValueChanged += UpData;
            numericUpDown_xInterval.ValueChanged += UpData;
            numericUpDown_yInterval.ValueChanged += UpData;
            numericUpDown_aOff.ValueChanged += UpData;
            numericUpDown_bOff.ValueChanged += UpData;
            numericUpDownProgramNum.ValueChanged += UpData;
        }
        void UnEnabledUpData()
        {
            comboBox_triggerMode.TextChanged -= UpData;
            textBox_ip.TextChanged -= UpData;
            numericUpDown_Hz.ValueChanged -= UpData;
            label_camWidth.TextChanged -= UpData;
            checkBox_isTwo.CheckedChanged -= UpData;
            checkBox_isOutPutGray.CheckedChanged -= UpData;
            numericUpDown_depthKen.ValueChanged -= UpData;
            radioButtonApp.CheckedChanged -= UpData;
            numericUpDown_startOffset.ValueChanged -= UpData;
            numericUpDown_camLenght.ValueChanged -= UpData;
            numericUpDown_imageOffset.ValueChanged -= UpData;
            numericUpDown_imageWidth.ValueChanged -= UpData;
            numericUpDown_imageHeight.ValueChanged -= UpData;
            numericUpDown_encoderScale.ValueChanged -= UpData;
            numericUpDown_xInterval.ValueChanged -= UpData;
            numericUpDown_yInterval.ValueChanged -= UpData;
            numericUpDown_aOff.ValueChanged -= UpData;
            numericUpDown_bOff.ValueChanged -= UpData;
            numericUpDownProgramNum.ValueChanged -= UpData;
        }

        private void UpData(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                ShowLog("请先选择参数名称！");
                return;
            }

            isAlter = true;
            _cam.Param.ip = textBox_ip.Text;

            _cam.SubParam.TRIG_MODE = comboBox_triggerMode.Text;
            _cam.SubParam.hz = (int)numericUpDown_Hz.Value;
            _cam.SubParam.isTwo = checkBox_isTwo.Checked;
            _cam.SubParam.isOutPutGray = checkBox_isOutPutGray.Checked;
            _cam.SubParam.depthKen = (double)numericUpDown_depthKen.Value;
            _cam.SubParam.isIOstart = radioButtonIO.Checked;
            _cam.SubParam.startOffset = (int)numericUpDown_startOffset.Value;
            _cam.SubParam.camLength = (int)numericUpDown_camLenght.Value;
            _cam.SubParam.imageOffset = (int)numericUpDown_imageOffset.Value;
            _cam.SubParam.imageWidth = (int)numericUpDown_imageWidth.Value;
            _cam.SubParam.imageHeight = (int)numericUpDown_imageHeight.Value;
            _cam.SubParam.encoderScale = (int)numericUpDown_encoderScale.Value;
            _cam.SubParam.xInterval = (double)numericUpDown_xInterval.Value;
            _cam.SubParam.yInterval = (double)numericUpDown_yInterval.Value;
            _cam.SubParam.aOffX = (int)numericUpDown_aOff.Value;
            _cam.SubParam.bOffX = (int)numericUpDown_bOff.Value;
            _cam.SubParam.ProgramNum = (int)numericUpDownProgramNum.Value;
            label_depthScale.Text = _cam.SubParam.depthScale.ToString("F12");
            if (numericUpDown_aOff.Value > (decimal)(_cam.SubParam.camWidth - _cam.SubParam.imageWidth))
            {
                ShowLog("图像A偏移超过图像边界，应在0~" + (_cam.SubParam.camWidth - _cam.SubParam.imageWidth).ToString() + "范围内");
            }
            if (numericUpDown_bOff.Value > (decimal)(_cam.SubParam.camWidth - _cam.SubParam.imageWidth))
            {
                ShowLog("图像B偏移超过图像边界，应在0~" + (_cam.SubParam.camWidth - _cam.SubParam.imageWidth).ToString() + "范围内");
            }
        }

        private void button_open_Click(object sender, EventArgs e)
        {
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

            if (_cam.SubParam.isTwo && !_cam.IsOnlineCameraB())
            {
                ShowLog("相机B不在线！");
                return;
            }

            _cam.SubParam.camWidth = _cam.GetCamWidth();
            label_camWidth.Text = _cam.SubParam.camWidth.ToString();
            //if (!_cam.InitSet())
            //{
            //    ShowLog("初始化设置失败：" + _cam.ErrMsg);
            //    return;
            //}

            if (_cam.SubParam.imageWidth > _cam.SubParam.camWidth)
            {
                ShowLog("图像宽度不能大于采集宽度");
            }
            else if (_cam.Start())
            {
                ShowLog("开始ok");
                bStop = false;
                progressBar1.Value = 0;
                ShowImage(null, 0);
                ShowImage(null, 1);
                Thread thread = new Thread(ImageDisplayFunc);
                thread.Start();
            }
            else
            {
                ShowLog(_cam.ErrMsg);
            }
        }

        private void buttonAppStart_Click(object sender, EventArgs e)
        {
            if (comboBoxParamName.SelectedIndex < 0)
            {
                ShowLog("请先选择参数名称！");
                return;
            }

            if (_cam.SubParam.isTwo && !_cam.IsOnlineCameraB())
            {
                ShowLog("相机B不在线！");
                return;
            }

            _cam.SubParam.camWidth = _cam.GetCamWidth();
            label_camWidth.Text = _cam.SubParam.camWidth.ToString();
            //if (!_cam.InitSet())
            //{
            //    ShowLog("初始化设置失败：" + _cam.ErrMsg);
            //    return;
            //}
            //label_camWidth.Text = _cam.SubParam.camWidth.ToString();
            if (_cam.SubParam.imageWidth > _cam.SubParam.camWidth)
            {
                ShowLog("图像宽度不能大于采集宽度");
            }
            else if (_cam.Start(trigger: false, 0, 0))
            {
                ShowLog("开始ok");
                bStop = false;
                progressBar1.Value = 0;
                ShowImage(null, 0);
                ShowImage(null, 1);
                Thread thread = new Thread(ImageDisplayFunc);
                thread.Start();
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

        private void ShowLog(string log)
        {
            if (base.InvokeRequired)
            {
                BeginInvoke((Action)delegate
                {
                    ShowLog(log);
                });
            }
            else
            {
                textBox_log.Text = DateTime.Now.ToString("hh:mm:ss") + "  " + log + "\r\n" + textBox_log.Text;
            }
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

        private void ImageDisplayFunc()
        {
            try
            {
                while (!bStop)
                {
                    if (_cam.CamFinish == 1)
                    {
                        progressBar1.BeginInvoke((Action)delegate
                        {
                            progressBar1.Step = 100 - progressBar1.Value;
                            progressBar1.PerformStep();
                        });
                        ShowLog("采集完成");
                        根据选择显示图片();
                        bStop = true;
                    }
                    else if (_cam.CamFinish < 0)
                    {
                        bStop = true;
                        ShowLog("采集失败！" + _cam.ErrMsg);
                    }
                    else if (_cam.Refresh)
                    {
                        _cam.Refresh = false;
                        if (radioButton_HeightColor.Checked)
                        {
                            ShowInt32ColorImage(_cam.CamHeightData[0], _cam.CamWidth, _cam.CamLength, _cam.SubParam.depthScale, 0, out double max0, out double min0);
                            Invoke((Action)delegate
                            {
                                panel色带A.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带A.Width, panel色带A.Height);
                                label色带上限值A.Text = max0.ToString("0.00");
                                label色带下限值A.Text = min0.ToString("0.00");
                                double 范围 = max0 - min0;
                                label色带16A.Text = (范围 * 1.0 / 6.0 + min0).ToString("0.00");
                                label色带13A.Text = (范围 * 1.0 / 3.0 + min0).ToString("0.00");
                                label色带12A.Text = (范围 * 1.0 / 2.0 + min0).ToString("0.00");
                                label色带23A.Text = (范围 * 2.0 / 3.0 + min0).ToString("0.00");
                                label色带56A.Text = (范围 * 5.0 / 6.0 + min0).ToString("0.00");
                            });
                            if (_cam.IsTwo)
                            {
                                ShowInt32ColorImage(_cam.CamHeightData[1], _cam.CamWidth, _cam.CamLength, _cam.SubParam.depthScale, 1, out double max, out double min);
                                Invoke((Action)delegate
                                {
                                    panel色带B.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带B.Width, panel色带B.Height);
                                    label色带上限值B.Text = max.ToString("0.00");
                                    label色带下限值B.Text = min.ToString("0.00");
                                    double 范围 = max - min;
                                    label色带16B.Text = (范围 * 1.0 / 6.0 + min).ToString("0.00");
                                    label色带13B.Text = (范围 * 1.0 / 3.0 + min).ToString("0.00");
                                    label色带12B.Text = (范围 * 1.0 / 2.0 + min).ToString("0.00");
                                    label色带23B.Text = (范围 * 2.0 / 3.0 + min).ToString("0.00");
                                    label色带56B.Text = (范围 * 5.0 / 6.0 + min).ToString("0.00");
                                });
                            }
                        }
                        else if (radioButton_HeightGray.Checked)
                        {
                            ShowInt32Image(_cam.CamHeightData[0], _cam.CamWidth, _cam.CamLength, _cam.SubParam.depthScale, 0, out double max2, out double min2);
                            Invoke((Action)delegate
                            {
                                panel色带A.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带A.Width, panel色带A.Height);
                                label色带上限值A.Text = max2.ToString("0.00");
                                label色带下限值A.Text = min2.ToString("0.00");
                                double 范围 = max2 - min2;
                                label色带16A.Text = (范围 * 1.0 / 6.0 + min2).ToString("0.00");
                                label色带13A.Text = (范围 * 1.0 / 3.0 + min2).ToString("0.00");
                                label色带12A.Text = (范围 * 1.0 / 2.0 + min2).ToString("0.00");
                                label色带23A.Text = (范围 * 2.0 / 3.0 + min2).ToString("0.00");
                                label色带56A.Text = (范围 * 5.0 / 6.0 + min2).ToString("0.00");
                            });
                            if (_cam.IsTwo)
                            {
                                ShowInt32Image(_cam.CamHeightData[1], _cam.CamWidth, _cam.CamLength, _cam.SubParam.depthScale, 1, out double max3, out double min3);
                                Invoke((Action)delegate
                                {
                                    panel色带B.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带B.Width, panel色带B.Height);
                                    label色带上限值B.Text = max3.ToString("0.00");
                                    label色带下限值B.Text = min3.ToString("0.00");
                                    double 范围 = max3 - min3;
                                    label色带16B.Text = (范围 * 1.0 / 6.0 + min3).ToString("0.00");
                                    label色带13B.Text = (范围 * 1.0 / 3.0 + min3).ToString("0.00");
                                    label色带12B.Text = (范围 * 1.0 / 2.0 + min3).ToString("0.00");
                                    label色带23B.Text = (范围 * 2.0 / 3.0 + min3).ToString("0.00");
                                    label色带56B.Text = (范围 * 5.0 / 6.0 + min3).ToString("0.00");
                                });
                            }
                        }
                        else
                        {
                            GrayDataShow(_cam.CamGrayData[0], _cam.CamWidth, _cam.CamLength, 0);
                            Invoke((Action)delegate
                            {
                                panel色带A.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带A.Width, panel色带A.Height);
                                label色带上限值A.Text = "255";
                                label色带下限值A.Text = "0";
                                label色带16A.Text = "43";
                                label色带13A.Text = "85";
                                label色带12A.Text = "128";
                                label色带23A.Text = "171";
                                label色带56A.Text = "213";
                            });
                            if (_cam.IsTwo)
                            {
                                GrayDataShow(_cam.CamGrayData[1], _cam.CamWidth, _cam.CamLength, 1);
                                Invoke((Action)delegate
                                {
                                    panel色带B.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带B.Width, panel色带B.Height);
                                    label色带上限值B.Text = "255";
                                    label色带下限值B.Text = "0";
                                    label色带16B.Text = "43";
                                    label色带13B.Text = "85";
                                    label色带12B.Text = "128";
                                    label色带23B.Text = "171";
                                    label色带56B.Text = "213";
                                });
                            }
                        }
                        if (_cam.FinishNum * 100 / _cam.CamLength > progressBar1.Value)
                        {
                            progressBar1.BeginInvoke((Action)delegate
                            {
                                progressBar1.Step = _cam.FinishNum * 100 / _cam.CamLength - progressBar1.Value;
                                progressBar1.PerformStep();
                            });
                        }
                    }
                    Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                ShowLog("ImageDisplayFunc Err.--" + ex.ToString());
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
                Invoke((Action)delegate
                {
                    panel色带A.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带A.Width, panel色带A.Height);
                    label色带上限值A.Text = max0.ToString("0.00");
                    label色带下限值A.Text = min0.ToString("0.00");
                    double 范围 = max0 - min0;
                    label色带16A.Text = (范围 * 1.0 / 6.0 + min0).ToString("0.00");
                    label色带13A.Text = (范围 * 1.0 / 3.0 + min0).ToString("0.00");
                    label色带12A.Text = (范围 * 1.0 / 2.0 + min0).ToString("0.00");
                    label色带23A.Text = (范围 * 2.0 / 3.0 + min0).ToString("0.00");
                    label色带56A.Text = (范围 * 5.0 / 6.0 + min0).ToString("0.00");
                });
                if (_cam.IsTwo)
                {
                    ShowInt32ColorImage(_cam.GetHeightImage(1), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, 1, out double max, out double min);
                    Invoke((Action)delegate
                    {
                        panel色带B.BackgroundImage = ComCamFun.GetColorBitmapVertical(panel色带B.Width, panel色带B.Height);
                        label色带上限值B.Text = max.ToString("0.00");
                        label色带下限值B.Text = min.ToString("0.00");
                        double 范围 = max - min;
                        label色带16B.Text = (范围 * 1.0 / 6.0 + min).ToString("0.00");
                        label色带13B.Text = (范围 * 1.0 / 3.0 + min).ToString("0.00");
                        label色带12B.Text = (范围 * 1.0 / 2.0 + min).ToString("0.00");
                        label色带23B.Text = (范围 * 2.0 / 3.0 + min).ToString("0.00");
                        label色带56B.Text = (范围 * 5.0 / 6.0 + min).ToString("0.00");
                    });
                }
            }
            else if (radioButton_HeightGray.Checked)
            {
                ShowInt32Image(_cam.GetHeightImage(0), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, 0, out double max2, out double min2);
                Invoke((Action)delegate
                {
                    panel色带A.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带A.Width, panel色带A.Height);
                    label色带上限值A.Text = max2.ToString("0.00");
                    label色带下限值A.Text = min2.ToString("0.00");
                    double 范围 = max2 - min2;
                    label色带16A.Text = (范围 * 1.0 / 6.0 + min2).ToString("0.00");
                    label色带13A.Text = (范围 * 1.0 / 3.0 + min2).ToString("0.00");
                    label色带12A.Text = (范围 * 1.0 / 2.0 + min2).ToString("0.00");
                    label色带23A.Text = (范围 * 2.0 / 3.0 + min2).ToString("0.00");
                    label色带56A.Text = (范围 * 5.0 / 6.0 + min2).ToString("0.00");
                });
                if (_cam.IsTwo)
                {
                    ShowInt32Image(_cam.GetHeightImage(1), _cam.ImageWidth, _cam.ImageHeight, _cam.SubParam.depthScale, 1, out double max3, out double min3);
                    Invoke((Action)delegate
                    {
                        panel色带B.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带B.Width, panel色带B.Height);
                        label色带上限值B.Text = max3.ToString("0.00");
                        label色带下限值B.Text = min3.ToString("0.00");
                        double 范围 = max3 - min3;
                        label色带16B.Text = (范围 * 1.0 / 6.0 + min3).ToString("0.00");
                        label色带13B.Text = (范围 * 1.0 / 3.0 + min3).ToString("0.00");
                        label色带12B.Text = (范围 * 1.0 / 2.0 + min3).ToString("0.00");
                        label色带23B.Text = (范围 * 2.0 / 3.0 + min3).ToString("0.00");
                        label色带56B.Text = (范围 * 5.0 / 6.0 + min3).ToString("0.00");
                    });
                }
            }
            else
            {
                GrayDataShow(_cam.GetGrayImage(0), _cam.ImageWidth, _cam.ImageHeight, 0);
                Invoke((Action)delegate
                {
                    panel色带A.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带A.Width, panel色带A.Height);
                    label色带上限值A.Text = "255";
                    label色带下限值A.Text = "0";
                    label色带16A.Text = "43";
                    label色带13A.Text = "85";
                    label色带12A.Text = "128";
                    label色带23A.Text = "171";
                    label色带56A.Text = "213";
                });
                if (_cam.IsTwo)
                {
                    GrayDataShow(_cam.GetGrayImage(1), _cam.ImageWidth, _cam.ImageHeight, 1);
                    Invoke((Action)delegate
                    {
                        panel色带B.BackgroundImage = ComCamFun.GetGrayBitmapVertical(panel色带B.Width, panel色带B.Height);
                        label色带上限值B.Text = "255";
                        label色带下限值B.Text = "0";
                        label色带16B.Text = "43";
                        label色带13B.Text = "85";
                        label色带12B.Text = "128";
                        label色带23B.Text = "171";
                        label色带56B.Text = "213";
                    });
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

        private int TransImg(ref int[] dataInt, ref byte[] dataByte, int InMin, int InMax, byte OutMin, byte OutMax, int img_w, int img_h)
        {
            try
            {
                double num = (double)(OutMax - OutMin) / (double)(InMax - InMin);
                int num2 = img_w * img_h;
                for (int i = 0; i < num2; i++)
                {
                    if (dataInt[i] < InMin)
                    {
                        dataByte[i] = OutMin;
                    }
                    else if (dataInt[i] > InMax)
                    {
                        dataByte[i] = OutMax;
                    }
                    else
                    {
                        dataByte[i] = Convert.ToByte((double)(dataInt[i] - InMin) * num + (double)(int)OutMin);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowLog(ex.ToString());
                return -1;
            }
            return 0;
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

        private void SR7FormCamSet_Paint(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            GraphicsPath graphicsPath = new GraphicsPath();
            if (control.ClientRectangle.Width > 0 && control.ClientRectangle.Height > 0)
            {
                graphicsPath.AddRectangle(control.ClientRectangle);
                LinearGradientBrush brush = new LinearGradientBrush(control.ClientRectangle, Color.FromArgb(100, 212, 225), Color.FromArgb(100, 162, 225), LinearGradientMode.BackwardDiagonal);
                graphics.FillPath(brush, graphicsPath);
            }
        }

        //private string ParamName = "";
        private void comboBoxParamName_SelectedIndexChanged(object sender, EventArgs e)
        {
            panelParam.Enabled = comboBoxParamName.SelectedIndex >= 0;
            _cam.ParamName = comboBoxParamName.Text;

            UnEnabledUpData();

            textBox_ip.Text = _cam.Param.ip;
            comboBox_triggerMode.Text = _cam.SubParam.TRIG_MODE;
            numericUpDown_Hz.Value = _cam.SubParam.hz;
            label_camWidth.Text = _cam.SubParam.camWidth.ToString();
            checkBox_isTwo.Checked = _cam.SubParam.isTwo;
            checkBox_isOutPutGray.Checked = _cam.SubParam.isOutPutGray;
            numericUpDown_depthKen.Value = (decimal)_cam.SubParam.depthKen;
            radioButtonApp.Checked = !_cam.SubParam.isIOstart;
            radioButtonIO.Checked = _cam.SubParam.isIOstart;
            numericUpDown_startOffset.Value = _cam.SubParam.startOffset;
            numericUpDown_camLenght.Value = _cam.SubParam.camLength;
            numericUpDown_imageOffset.Value = _cam.SubParam.imageOffset;
            numericUpDown_imageWidth.Value = _cam.SubParam.imageWidth;
            numericUpDown_imageHeight.Value = _cam.SubParam.imageHeight;
            numericUpDown_encoderScale.Value = _cam.SubParam.encoderScale;
            numericUpDown_xInterval.Value = (decimal)_cam.SubParam.xInterval;
            numericUpDown_yInterval.Value = (decimal)_cam.SubParam.yInterval;
            numericUpDown_aOff.Value = _cam.SubParam.aOffX;
            numericUpDown_bOff.Value = _cam.SubParam.bOffX;
            numericUpDownProgramNum.Value = _cam.SubParam.ProgramNum;
            label_depthScale.Text = _cam.SubParam.depthScale.ToString("F12");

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
