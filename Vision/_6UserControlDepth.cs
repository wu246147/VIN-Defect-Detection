using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;

namespace VisionLin
{
    public partial class _6UserControlDepth : UserControlBase
    {
        public _6UserControlDepth(Param param)
        {
            _param = param;
            InitializeComponent();
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                textBox_depthScale.Text = _param.vision.sets[_param.NowCarName].gSet.depthScale.ToString();
                radioButton_depth.Checked = !_param.vision.sets[_param.NowCarName].gSet.enabledDepthsCheck;
                radioButton_depths.Checked = _param.vision.sets[_param.NowCarName].gSet.enabledDepthsCheck;
                numericUpDown_depthMin.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.depthMin;
                numericUpDown_depthMax.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.depthMax;
                numericUpDownDilationIn.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.dilationIn;
                numericUpDownDilationOut.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.dilationOut;
                numericUpDownErosion.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.erosion;
                numericUpDownPercentH.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.percentH;
                numericUpDownPercentL.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.percentL;
                numericUpDown_iterations.Value = _param.vision.sets[_param.NowCarName].gSet.iterations;
                numericUpDownTargetDepth.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.targetDepth;
                if (_param.vision.sets[_param.NowCarName].gSet.areaSelect == "Match")
                {
                    radioButtonMatch.Checked = true;
                }
                else//Gray
                {
                    radioButtonGray.Checked = true;
                }
                if (_param.vision.sets[_param.NowCarName].gSet.algorithmSelect == "TwoMean")
                {
                    radioButtonTwoMean.Checked = true;
                }
                else if (_param.vision.sets[_param.NowCarName].gSet.algorithmSelect == "OnePercent")
                {
                    radioButtonOnePercent.Checked = true;
                }
                else if (_param.vision.sets[_param.NowCarName].gSet.algorithmSelect == "TwoPercent")
                {
                    radioButtonTwoPercent.Checked = true;
                }
                else//"OneMean"
                {
                    radioButtonOneMean.Checked = true;
                }

                textBox_depthScale.Leave += UpDataText;
                radioButton_depths.CheckedChanged += UpData;
                numericUpDown_depthMin.ValueChanged += UpData;
                numericUpDown_depthMax.ValueChanged += UpData;
                numericUpDownDilationIn.ValueChanged += UpData;
                numericUpDownDilationOut.ValueChanged += UpData;
                numericUpDownErosion.ValueChanged += UpData;
                numericUpDownPercentH.ValueChanged += UpData;
                numericUpDownPercentL.ValueChanged += UpData;
                radioButtonMatch.CheckedChanged += UpData;
                radioButtonGray.CheckedChanged += UpData;
                radioButtonOneMean.CheckedChanged += UpData;
                radioButtonTwoMean.CheckedChanged += UpData;
                radioButtonOnePercent.CheckedChanged += UpData;
                radioButtonTwoPercent.CheckedChanged += UpData;
                numericUpDown_iterations.ValueChanged += UpData;
                numericUpDownTargetDepth.ValueChanged += UpData;
            }
        }

        void UpData(object sender, EventArgs e)
        {
            _param.isAlter = true;
            _param.vision.sets[_param.NowCarName].gSet.enabledDepthsCheck = radioButton_depths.Checked;
            _param.vision.sets[_param.NowCarName].gSet.depthMin = (double)numericUpDown_depthMin.Value;
            _param.vision.sets[_param.NowCarName].gSet.depthMax = (double)numericUpDown_depthMax.Value;
            _param.vision.sets[_param.NowCarName].gSet.dilationIn = (double)numericUpDownDilationIn.Value;
            _param.vision.sets[_param.NowCarName].gSet.dilationOut = (double)numericUpDownDilationOut.Value;
            _param.vision.sets[_param.NowCarName].gSet.erosion = (double)numericUpDownErosion.Value;
            _param.vision.sets[_param.NowCarName].gSet.percentH = (double)numericUpDownPercentH.Value;
            _param.vision.sets[_param.NowCarName].gSet.percentL = (double)numericUpDownPercentL.Value;
            _param.vision.sets[_param.NowCarName].gSet.areaSelect = radioButtonMatch.Checked ? "Match" : "Gray";
            _param.vision.sets[_param.NowCarName].gSet.algorithmSelect = radioButtonOneMean.Checked ? "OneMean" : radioButtonTwoMean.Checked ? "TwoMean" : radioButtonOnePercent.Checked ? "OnePercent" : "TwoPercent";
            _param.vision.sets[_param.NowCarName].gSet.iterations = (int)numericUpDown_iterations.Value;
            _param.vision.sets[_param.NowCarName].gSet.targetDepth = (double)numericUpDownTargetDepth.Value;
        }
        void UpDataText(object sender, EventArgs e)
        {
            if (double.TryParse(textBox_depthScale.Text, out double depthScale))
            {
                _param.isAlter = true;
                _param.vision.sets[_param.NowCarName].gSet.depthScale = depthScale;
            }
            else
            {
                MessageBox.Show("格式错误，请重新输入！");
                textBox_depthScale.Select();
                textBox_depthScale.SelectAll();
            }
        }
        private void buttonGetDepthScale_Click(object sender, EventArgs e)
        {
            textBox_depthScale.Text = (numericUpDownDepthKen.Value / ushort.MaxValue).ToString();
            UpDataText(null, null);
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

        public override void Run()
        {
            if (_param.vision._regions == null || _param.vision._regions.Length == 0)
            {
                return;
            }
            dataGridViewResult.Columns.Clear();
            if (radioButton_depths.Checked)
            {
                return;
            }
            for (int i = 1; i <= _param.vision._regions.Length; i++)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.HeaderText = i.ToString();
                column.Width = 40;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridViewResult.Columns.Add(column);
            }
            int k = dataGridViewResult.Rows.Add();
            dataGridViewResult.Rows[k].HeaderCell.Value = "字符";
            int j = dataGridViewResult.Rows.Add();
            dataGridViewResult.Rows[j].HeaderCell.Value = "深度";

            _param.HalconWindow.ClearWindow();
            DispObj(_param.vision._imageAdjust);
            _param.HalconWindow.SetDraw("margin");
            double dilation1 = (double)numericUpDownDilationIn.Value;
            double dilation2 = (double)numericUpDownDilationOut.Value;
            double erosion = (double)numericUpDownErosion.Value;

            if (_param.vision._modelResults == null)
            {
                return;
            }

            var set = _param.vision.sets[_param.NowCarName];

            //获取区域
            HRegion[] regionBases;
            if (radioButtonMatch.Checked)
            {
                //获取基础区域
                regionBases = _param.vision.GetRegionsFromXLD(_param.vision._modelResults, set.Models, _param.vision._rows, _param.vision._columns, _param.vision._angles);
                //regionBases = _param.vision.GetAffRegionBases(_param.vision._modelResults, set.Regions, _param.vision._rows, _param.vision._columns, _param.vision._angles);
            }
            else
            {
                regionBases = _param.vision._regions;
            }

            //计算深度
            double[] depths;
            if (radioButtonOneMean.Checked)
            {
                depths = _param.vision.GetDepths_OneMean(_param.vision._imageAdjust, regionBases, set.gSet.erosion, set.gSet.zeroPlane, set.gSet.depthScale, set.gSet.iterations, set.gSet.targetDepth);
            }
            else if (radioButtonTwoMean.Checked)
            {
                depths = _param.vision.GetDepths_TwoMean(_param.vision._imageAdjust, regionBases, set.gSet.dilationIn, set.gSet.dilationOut, set.gSet.erosion, set.gSet.zeroPlane, set.gSet.depthScale, set.gSet.iterations, set.gSet.targetDepth);
            }
            else if (radioButtonOnePercent.Checked)
            {
                depths = _param.vision.GetDepths_OnePercent(_param.vision._imageAdjust, regionBases, set.gSet.erosion, set.gSet.percentL, set.gSet.zeroPlane);
            }
            else
            {
                depths = _param.vision.GetDepths_TwoPercent(_param.vision._imageAdjust, regionBases, set.gSet.dilationIn, set.gSet.dilationOut, set.gSet.percentH, set.gSet.erosion, set.gSet.percentL, set.gSet.zeroPlane);
            }

            //显示
            for (int i = 0; i < regionBases.Length; i++)
            {
                if (regionBases[i] != null)
                {
                    //膨胀区域
                    HRegion dilationRegion1 = dilation1 < 0.5 ? regionBases[i].Clone() : regionBases[i].DilationCircle(dilation1);
                    HRegion dilationRegion2 = dilation2 < 0.5 ? regionBases[i].Clone() : regionBases[i].DilationCircle(dilation2);
                    HRegion diffRegion = dilationRegion2.Difference(dilationRegion1);
                    dilationRegion1.Dispose();
                    dilationRegion2.Dispose();
                    _param.HalconWindow.SetColor("green");
                    DispObj(diffRegion);
                    diffRegion.Dispose();

                    //腐蚀区域
                    HRegion erosionRegion = erosion < 0.5 ? regionBases[i].Clone() : regionBases[i].ErosionCircle(erosion);
                    _param.HalconWindow.SetColor("red");
                    DispObj(erosionRegion);
                    erosionRegion.Dispose();

                    //显示数值
                    dataGridViewResult.Rows[k].Cells[i].Value = _param.vision._modelResults[i];
                    dataGridViewResult.Rows[j].Cells[i].Value = Math.Round(depths[i] * _param.vision.sets[_param.NowCarName].gSet.depthScale, 2);
                    if (Math.Round(depths[i] * _param.vision.sets[_param.NowCarName].gSet.depthScale, 2) < _param.vision.sets[_param.NowCarName].gSet.depthMin
                       || Math.Round(depths[i] * _param.vision.sets[_param.NowCarName].gSet.depthScale, 2) > _param.vision.sets[_param.NowCarName].gSet.depthMax)
                    {
                        dataGridViewResult.Rows[j].Cells[i].Style.BackColor = Color.Red;
                    }
                }
            }
            dataGridViewResult.CurrentCell = null;
        }

        private void radioButton_depths_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Enabled = radioButton_depth.Checked;
        }

        private void radioButton算法选择_CheckedChanged(object sender, EventArgs e)
        {
            groupBox均值.Enabled = radioButtonOneMean.Checked || radioButtonTwoMean.Checked;
            groupBox位值.Enabled = radioButtonOnePercent.Checked || radioButtonTwoPercent.Checked;
            numericUpDownDilationIn.Enabled = numericUpDownDilationOut.Enabled = radioButtonTwoMean.Checked || radioButtonTwoPercent.Checked;
        }
    }
}
