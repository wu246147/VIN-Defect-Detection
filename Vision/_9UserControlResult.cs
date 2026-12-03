using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using System.IO;

namespace VisionLin
{
    public partial class _9UserControlResult : UserControlBase
    {
        public _9UserControlResult(Param param)
        {
            _param = param;
            InitializeComponent();
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                checkBox_saveOKimageData.Checked = _param.vision.sets[_param.NowCarName].gSet.saveOKimageData;
                checkBox_saveNGimageData.Checked = _param.vision.sets[_param.NowCarName].gSet.saveNGimageData;
                checkBox_SaveOKImage.Checked = _param.vision.sets[_param.NowCarName].gSet.saveOKimage;
                checkBox_SaveNGImage.Checked = _param.vision.sets[_param.NowCarName].gSet.saveNGimage;
                textBox_ImagePath.Text = _param.vision.sets[_param.NowCarName].gSet.imagePath;
                numericUpDown_saveLimitTime.Value = _param.vision.sets[_param.NowCarName].gSet.saveLimitTime;

                checkBox_saveOKimageData.CheckedChanged += UpData;
                checkBox_saveNGimageData.CheckedChanged += UpData;
                checkBox_SaveOKImage.CheckedChanged += UpData;
                checkBox_SaveNGImage.CheckedChanged += UpData;
                textBox_ImagePath.TextChanged += UpData;
                numericUpDown_saveLimitTime.ValueChanged += UpData;
            }
        }


        void UpData(object sender, EventArgs e)
        {
            _param.isAlter = true;
            _param.vision.sets[_param.NowCarName].gSet.saveOKimageData = checkBox_saveOKimageData.Checked;
            _param.vision.sets[_param.NowCarName].gSet.saveNGimageData = checkBox_saveNGimageData.Checked;
            _param.vision.sets[_param.NowCarName].gSet.saveOKimage = checkBox_SaveOKImage.Checked;
            _param.vision.sets[_param.NowCarName].gSet.saveNGimage = checkBox_SaveNGImage.Checked;
            _param.vision.sets[_param.NowCarName].gSet.imagePath = textBox_ImagePath.Text;
            _param.vision.sets[_param.NowCarName].gSet.saveLimitTime = (int)numericUpDown_saveLimitTime.Value;

        }
        private void button_folder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folder = new FolderBrowserDialog();
            if (folder.ShowDialog() == DialogResult.OK)
            {
                textBox_ImagePath.Text = folder.SelectedPath;
            }
        }
        private void buttonRun_Click(object sender, EventArgs e)
        {
            try
            {
                Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        /// <summary>
        /// 执行当前图像的完整检测并显示逐字符及整体结果。字符高度显示为毫米，按检测结果标红，缺少测量值时显示“未提取”。
        /// 独立框模式的逐字符左右字偏显示为“未检测”。
        /// </summary>
        /// <remarks>
        /// 必须在 UI 线程调用；使用当前车型参数并更新视觉实例缓存，图像及缺陷区域沿用视觉实例的资源生命周期。
        /// 检测异常向调用方传播；整体左右偏移及其他检测项继续显示测量数值和判定颜色。
        /// </remarks>
        public override void Run()
        {
            if (_param.vision._image != null && _param.vision.sets.ContainsKey(_param.NowCarName))
            {
                Data data = _param.vision.RunAll(_param.vision._image, _param.vision.sets[_param.NowCarName], out HImage imageAdjust, out Dictionary<string, HRegion[]> regionDefects, out DepthInform[] depthInforms, out WidthInform[] widthInforms);
                bResult result = _param.vision.GetResult(data, _param.vision.sets[_param.NowCarName].gSet);
                //显示图像
                DispObj(null);
                DispObj(imageAdjust);
                foreach (var item in data.DefectResults.Keys)
                {
                    _param.HalconWindow.SetColor(_param.vision.sets[_param.NowCarName].Defects[item].generalDefect.color);
                    for (int i = 0; i < data.DefectResults[item].Length; i++)
                    {
                        if (!data.DefectResults[item][i] && regionDefects[item][i] != null)
                        {
                            double row, col, rad;
                            regionDefects[item][i].SmallestCircle(out row, out col, out rad);
                            HRegion circle = new HRegion(row, col, rad);
                            _param.HalconWindow.SetDraw("margin");
                            //DispObj(circle);
                            circle.Dispose();
                            _param.HalconWindow.SetDraw("fill");
                            DispObj(regionDefects[item][i]);
                        }
                    }
                }
                for (int i = 0; i < result.DepthMin.Length; i++)
                {
                    if (!result.DepthMin[i] || !result.DepthMax[i])
                    {
                        _param.vision.ShowDepthInforms(_param.HalconWindow, depthInforms[i], _param.vision.sets[_param.NowCarName].gSet.depthsMin, _param.vision.sets[_param.NowCarName].gSet.depthsMax);
                    }
                }
                for (int i = 0; i < result.WidthMin.Length; i++)
                {
                    if (!result.WidthMin[i] || !result.WidthMax[i])
                    {
                        _param.vision.ShowWidthInforms(_param.HalconWindow, widthInforms[i], _param.vision.sets[_param.NowCarName].gSet.widthMin, _param.vision.sets[_param.NowCarName].gSet.widthMax);
                    }
                }

                //显示总结果
                if (result.Result)
                {
                    label_Result.Text = "OK";
                    label_Result.BackColor = Color.Green;
                }
                else
                {
                    label_Result.Text = "NG";
                    label_Result.BackColor = Color.Red;
                }
                //显示数据
                dataGridViewResult.Rows.Clear();
                for (int i = 0; i < data.Value.Length; i++)
                {
                    int j = dataGridViewResult.Rows.Add();
                    dataGridViewResult.Rows[j].Height = 19;

                    dataGridViewResult.Rows[j].Cells[0].Value = (i + 1).ToString();

                    dataGridViewResult.Rows[j].Cells[1].Value = data.Value[i];
                    if (!result.Value[i]) dataGridViewResult.Rows[j].Cells[1].Style.BackColor = Color.Red;

                    dataGridViewResult.Rows[j].Cells[2].Value = Math.Round(data.X[i] * _param.vision.sets[_param.NowCarName].gSet.xScale, 2);
                    if (!result.X[i]) dataGridViewResult.Rows[j].Cells[2].Style.BackColor = Color.Red;

                    bool independent = _param.vision.sets[_param.NowCarName].gSet.independentRectangles;
                    dataGridViewResult.Rows[j].Cells[3].Value = independent
                        ? (object)"未检测" : Math.Round(data.Y[i] * _param.vision.sets[_param.NowCarName].gSet.yScale, 2);
                    if (!independent && !result.Y[i]) dataGridViewResult.Rows[j].Cells[3].Style.BackColor = Color.Red;

                    dataGridViewResult.Rows[j].Cells[4].Value = Math.Round(data.Angle[i] * 180 / Math.PI, 2);
                    if (!result.Angle[i]) dataGridViewResult.Rows[j].Cells[4].Style.BackColor = Color.Red;

                    if (i >= 1)
                    {
                        dataGridViewResult.Rows[j].Cells[5].Value = Math.Round(data.IntervalX[i - 1] * _param.vision.sets[_param.NowCarName].gSet.xScale, 2);
                        if (!result.IntervalX[i - 1]) dataGridViewResult.Rows[j].Cells[5].Style.BackColor = Color.Red;

                        dataGridViewResult.Rows[j].Cells[6].Value = Math.Round(data.IntervalY[i - 1] * _param.vision.sets[_param.NowCarName].gSet.yScale, 2);
                        if (!result.IntervalY[i - 1]) dataGridViewResult.Rows[j].Cells[6].Style.BackColor = Color.Red;
                    }

                    double height = data.CharacterHeights[i];
                    DataGridViewCell heightCell = dataGridViewResult.Rows[j].Cells[ColumnCharacterHeight.Index];
                    heightCell.Value = double.IsNaN(height) ? (object)"未提取" : height;
                    if (!result.CharacterHeight[i]) heightCell.Style.BackColor = Color.Red;

                    dataGridViewResult.Rows[j].Cells[Column3.Index].Value = Math.Round(data.Depth[i] * _param.vision.sets[_param.NowCarName].gSet.depthScale, 2);
                    if (!result.Depth[i]) dataGridViewResult.Rows[j].Cells[Column3.Index].Style.BackColor = Color.Red;

                    dataGridViewResult.Rows[j].Cells[Column11.Index].Value = Math.Round(data.DepthMin[i], 2);
                    if (!result.DepthMin[i]) dataGridViewResult.Rows[j].Cells[Column11.Index].Style.BackColor = Color.Red;

                    dataGridViewResult.Rows[j].Cells[Column12.Index].Value = Math.Round(data.DepthMax[i], 2);
                    if (!result.DepthMax[i]) dataGridViewResult.Rows[j].Cells[Column12.Index].Style.BackColor = Color.Red;

                    dataGridViewResult.Rows[j].Cells[Column5.Index].Value = Math.Round(data.WidthMin[i], 2);
                    if (!result.WidthMin[i]) dataGridViewResult.Rows[j].Cells[Column5.Index].Style.BackColor = Color.Red;

                    dataGridViewResult.Rows[j].Cells[Column6.Index].Value = Math.Round(data.WidthMax[i], 2);
                    if (!result.WidthMax[i]) dataGridViewResult.Rows[j].Cells[Column6.Index].Style.BackColor = Color.Red;

                    dataGridViewResult.Rows[j].Cells[Column2.Index].Value = result.DefectResult[i] ? "无" : "有";
                    if (!result.DefectResult[i]) dataGridViewResult.Rows[j].Cells[Column2.Index].Style.BackColor = Color.Red;
                }

                //整体上下
                label_xAll.Text = Math.Round(data.xAll * _param.vision.sets[_param.NowCarName].gSet.xScale, 2).ToString("0.00");
                label_xAll.BackColor = result.xAll ? Color.Transparent : Color.Red;
                //整体左右
                label_yAll.Text = Math.Round(data.yAll * _param.vision.sets[_param.NowCarName].gSet.yScale, 2).ToString("0.00");
                label_yAll.BackColor = result.yAll ? Color.Transparent : Color.Red;
                //整体旋转
                label_angleAll.Text = Math.Round(data.angleAll * 180 / Math.PI, 2).ToString("0.00");
                label_angleAll.BackColor = result.angleAll ? Color.Transparent : Color.Red;
                //整体长度
                label_lengthAll.Text = Math.Round(data.lengthAll * _param.vision.sets[_param.NowCarName].gSet.yScale, 2).ToString("0.00");
                label_lengthAll.BackColor = result.lengthAll ? Color.Transparent : Color.Red;
                //整体水平度
                label_levelness.Text = Math.Round(data.levelness * _param.vision.sets[_param.NowCarName].gSet.xScale, 2).ToString("0.00");
                label_levelness.BackColor = result.levelness ? Color.Transparent : Color.Red;
            }
            dataGridViewResult.CurrentCell = null;
        }

    }
}
