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
    public partial class _5UserControlDefect : UserControlBase
    {
        public _5UserControlDefect(Param param)
        {
            _param = param;
            InitializeComponent();
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                listBoxItems.Items.AddRange(_param.vision.sets[_param.NowCarName].Defects.Keys.ToArray());

                string[] colorNames = new string[] { "black", "white", "red", "green", "blue", "cyan", "magenta", "yellow",
                    "dim gray", "gray", "light gray", "medium slate blue", "coral", "slate blue", "spring green", "orange red",
                    "orange", "dark olive green", "pink", "cadet blue" };
                comboBoxColor.Items.AddRange(colorNames);

                LoadUpData();
            }
        }
        void LoadUpData()
        {
            checkBoxEnabled.CheckedChanged += UpData;
            checkBoxEnabledAngle.CheckedChanged += UpData;
            comboBoxColor.TextChanged += UpData;
            numericUpDownGray.ValueChanged += UpData;
            numericUpDownClosing.ValueChanged += UpData;
            numericUpDownOpening.ValueChanged += UpData;
            numericUpDownArea.ValueChanged += UpData;
            checkBoxOtherParam.CheckedChanged += UpData;
            numericUpDownOtherGray.ValueChanged += UpData;
            numericUpDownOtherOpening.ValueChanged += UpData;
            numericUpDownOtherArea.ValueChanged += UpData;
            radioButton固定阈值.CheckedChanged += UpData;
            radioButton动态阈值.CheckedChanged += UpData;
            numericUpDown均值大小.ValueChanged += UpData;
            numericUpDown差异阈值.ValueChanged += UpData;
            numericUpDown填充面积.ValueChanged += UpData;
            checkBoxAloneParam.CheckedChanged += checkBoxAloneParam_CheckedChanged;

        }
        void UnLoadUpData()
        {
            checkBoxEnabled.CheckedChanged -= UpData;
            checkBoxEnabledAngle.CheckedChanged -= UpData;
            comboBoxColor.TextChanged -= UpData;
            numericUpDownGray.ValueChanged -= UpData;
            numericUpDownClosing.ValueChanged -= UpData;
            numericUpDownOpening.ValueChanged -= UpData;
            numericUpDownArea.ValueChanged -= UpData;
            checkBoxOtherParam.CheckedChanged -= UpData;
            numericUpDownOtherGray.ValueChanged -= UpData;
            numericUpDownOtherOpening.ValueChanged -= UpData;
            numericUpDownOtherArea.ValueChanged -= UpData;
            radioButton固定阈值.CheckedChanged -= UpData;
            radioButton动态阈值.CheckedChanged -= UpData;
            numericUpDown均值大小.ValueChanged -= UpData;
            numericUpDown差异阈值.ValueChanged -= UpData;
            numericUpDown填充面积.ValueChanged -= UpData;

            checkBoxAloneParam.CheckedChanged -= checkBoxAloneParam_CheckedChanged;
        }
        void UpData(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedIndex == -1)
            {
                MessageBox.Show("未选择参数项！");
                return;
            }
            _param.isAlter = true;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.enabled = checkBoxEnabled.Checked;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.enabledAngle = checkBoxEnabledAngle.Checked;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.color = comboBoxColor.Text;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.gray = (int)numericUpDownGray.Value;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.closing = (double)numericUpDownClosing.Value;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.opening = (double)numericUpDownOpening.Value;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.area = (double)numericUpDownArea.Value;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.otherParam = checkBoxOtherParam.Checked;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.otherGray = (int)numericUpDownOtherGray.Value;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.otherOpening = (double)numericUpDownOtherOpening.Value;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.otherArea = (double)numericUpDownOtherArea.Value;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.动态阈值 = radioButton动态阈值.Checked;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.均值大小 = (int)numericUpDown均值大小.Value;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.差异阈值 = (int)numericUpDown差异阈值.Value;
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.填充面积 = (int)numericUpDown填充面积.Value;

            if (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneParam)
            {

                int charID = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.ocrKey.IndexOf(comboBoxAloneCharp.Text);

                _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharGray[charID] = (int)numericUpDownGray.Value;
                _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharOpening[charID] = (double)numericUpDownOpening.Value;
                _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharArea[charID] = (double)numericUpDownArea.Value;

                label_Gray.Text = ((_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharGray[charID] - 500) * _param.vision.sets[_param.NowCarName].gSet.depthScale).ToString() + "mm";
                label_Opening.Text = (_param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharOpening[charID] * 2).ToString() + "mm";
                label_Area.Text = (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharArea[charID] * _param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].gSet.xScale).ToString() + "mm²";
            }
            else
            {
                _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.gray = (int)numericUpDownGray.Value;
                _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.opening = (double)numericUpDownOpening.Value;
                _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.area = (double)numericUpDownArea.Value;

            label_Gray.Text = ((_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.gray - 500) * _param.vision.sets[_param.NowCarName].gSet.depthScale).ToString() + "mm";
            label_Opening.Text = (_param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.opening * 2).ToString() + "mm";
            label_Area.Text = (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.area * _param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].gSet.xScale).ToString() + "mm²";
        }
           
        }


        private void listBoxItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedIndex != -1)
            {
                UnLoadUpData();
                checkBoxEnabled.Checked = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.enabled;
                checkBoxEnabledAngle.Checked = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.enabledAngle;
                comboBoxColor.Text = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.color;
                numericUpDownGray.Value = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.gray;
                numericUpDownClosing.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.closing;
                numericUpDownOpening.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.opening;
                numericUpDownArea.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.area;
                checkBoxOtherParam.Checked = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.otherParam;
                numericUpDownOtherGray.Value = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.otherGray;
                numericUpDownOtherOpening.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.otherOpening;
                numericUpDownOtherArea.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.otherArea;
                radioButton固定阈值.Checked = !_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.动态阈值;
                radioButton动态阈值.Checked = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.动态阈值;
                numericUpDown均值大小.Value = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.均值大小;
                numericUpDown差异阈值.Value = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.差异阈值;
                numericUpDown填充面积.Value = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.填充面积;

                checkBoxAloneParam.Checked = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneParam;

                if (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneParam)
                {
                    //添加要设置的字符选项
                    comboBoxAloneCharp.SelectedIndexChanged -= new System.EventHandler(this.comboBoxAloneCharp_SelectedIndexChanged);
                    comboBoxAloneCharp.Items.Clear();

                    foreach (var item in _param.vision.sets[_param.NowCarName].charOCRs.Keys)
                    {
                        comboBoxAloneCharp.Items.Add(item);
                    }
                    comboBoxAloneCharp.SelectedIndexChanged += new System.EventHandler(this.comboBoxAloneCharp_SelectedIndexChanged);

                    comboBoxAloneCharp.SelectedIndex = 0;
                }
                else
                {
                    numericUpDownGray.Value = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.gray;
                    numericUpDownOpening.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.opening;
                    numericUpDownArea.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.area;

                label_Gray.Text = ((_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.gray - 500) * _param.vision.sets[_param.NowCarName].gSet.depthScale).ToString() + "mm";
                label_Opening.Text = (_param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.opening * 2).ToString() + "mm";
                label_Area.Text = (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.area * _param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].gSet.xScale).ToString() + "mm²";
                }
               

                LoadUpData();
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                FrmGetName form = new FrmGetName();
                form.CheckName = _param.vision.sets[_param.NowCarName].Defects.Keys.ToArray();
                if (DialogResult.OK == form.ShowDialog())
                {
                    listBoxItems.Items.Add(form.Value);
                    _param.vision.sets[_param.NowCarName].Defects.Add(form.Value, new Defect());
                    _param.isAlter = true;
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedIndex != -1)
            {
                if (_param.vision.sets.ContainsKey(_param.NowCarName))
                {
                    if (_param.vision.sets[_param.NowCarName].Defects.ContainsKey(listBoxItems.Text))
                    {
                        foreach (var item in _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].Regions.Values)
                        {
                            item?.Dispose();
                        }
                        _param.vision.sets[_param.NowCarName].Defects.Remove(listBoxItems.Text);
                        listBoxItems.Items.RemoveAt(listBoxItems.SelectedIndex);
                        _param.isAlter = true;
                    }
                }
            }
        }

        private void checkBoxAddRegion_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBoxAddRegion.Checked)
                {
                    string results = "";
                    if (_param.vision._modelResults != null)
                    {
                        for (int i = 0; i < _param.vision._modelResults.Length; i++)
                        {
                            results += _param.vision._modelResults[i];
                            if (_param.vision._modelResults[i] == null) results += " ";
                        }
                    }
                    textBoxAddRegion.Text = results;
                    textBoxAddRegion.Enabled = true;
                    textBoxLook.Text = results;
                }
                else
                {
                    textBoxAddRegion.Clear();
                    textBoxAddRegion.Enabled = false;
                    textBoxLook.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void buttonShowBase_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxItems.SelectedIndex == -1)
                {
                    MessageBox.Show("未选择参数项！");
                    return;
                }
                if (_param.vision._rectangles == null)
                {
                    return;
                }
                HRegion[] regionBase = _param.vision.GetAffRegionBases(_param.vision._modelResults, _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].Regions, _param.vision._rows, _param.vision._columns, _param.vision._angles, checkBoxEnabledAngle.Checked);
                _param.HalconWindow.ClearWindow();
                _param.HalconWindow.SetColor(comboBoxColor.Text);
                for (int i = 0; i < regionBase.Length; i++)
                {
                    DispObj(regionBase[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void buttonShow_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxItems.SelectedIndex == -1)
                {
                    MessageBox.Show("未选择参数项！");
                    return;
                }
                //进行ocr 检测
                if (_param.vision._regions == null || _param.vision._rectangles == null)
                {
                    return;
                }
                if (_param.vision._modelResults == null)
                {
                    return;
                }

                var set = _param.vision.sets[_param.NowCarName];
                var generalDefect = set.Defects[listBoxItems.Text].generalDefect;
                HRegion[] region;
                if (radioButton固定阈值.Checked)
                {
                    if (checkBoxAloneParam.Checked)
                    {
                       
                        region = _param.vision.ImageExtractDefectAlone(_param.vision._imageAdjust, _param.vision._rectangles, _param.vision._modelResults, generalDefect.ocrKey, generalDefect.aloneCharGray, set.gSet.max, generalDefect.closing, generalDefect.填充面积);
                    }
                    else
                    {
                    if (checkBoxOtherParam.Checked)
                    {
                        region = _param.vision.ImageExtractDefectOther(_param.vision._imageAdjust, _param.vision._rectangles, generalDefect.gray, generalDefect.otherGray, set.gSet.max, generalDefect.closing, generalDefect.填充面积);
                    }
                    else
                    {
                        region = _param.vision.ImageExtractDefect(_param.vision._imageAdjust, _param.vision._rectangles, generalDefect.gray, set.gSet.max, generalDefect.closing, generalDefect.填充面积);
                    }
                }
                    
                }
                else
                {
                    region = _param.vision.ImageExtractDynDefect(_param.vision._imageAdjust, _param.vision._rectangles, generalDefect.均值大小, generalDefect.差异阈值, generalDefect.closing, generalDefect.填充面积);
                }

                _param.HalconWindow.ClearWindow();
                _param.HalconWindow.SetColor(comboBoxColor.Text);
                for (int i = 0; i < region.Length; i++)
                {
                    DispObj(region[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void buttonRunOne_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxItems.SelectedIndex == -1)
                {
                    MessageBox.Show("未选择参数项！");
                    return;
                }
                if (_param.vision._modelResults == null)
                {
                    return;
                }

                var set = _param.vision.sets[_param.NowCarName];
                var generalDefect = set.Defects[listBoxItems.Text].generalDefect;

                if (checkBoxAddRegion.Checked)
                {
                    HRegion[] region;
                    if (radioButton固定阈值.Checked)
                    {
                        if (checkBoxAloneParam.Checked)
                        {
                            region = _param.vision.ImageExtractDefectAlone(_param.vision._imageAdjust, _param.vision._rectangles, _param.vision._modelResults, generalDefect.ocrKey, generalDefect.aloneCharGray, set.gSet.max, generalDefect.closing, generalDefect.填充面积);
                        }
                        else
                        {
                        if (checkBoxOtherParam.Checked)
                        {
                            region = _param.vision.ImageExtractDefectOther(_param.vision._imageAdjust, _param.vision._rectangles, generalDefect.gray, generalDefect.otherGray, set.gSet.max, generalDefect.closing, generalDefect.填充面积);
                        }
                        else
                        {
                            region = _param.vision.ImageExtractDefect(_param.vision._imageAdjust, _param.vision._rectangles, generalDefect.gray, set.gSet.max, generalDefect.closing, generalDefect.填充面积);
                        }
                    }
                    }
                    else
                    {
                        region = _param.vision.ImageExtractDynDefect(_param.vision._imageAdjust, _param.vision._rectangles, generalDefect.均值大小, generalDefect.差异阈值, generalDefect.closing, generalDefect.填充面积);
                    }
                    string chars = textBoxAddRegion.Text;
                    for (int i = 0; i < chars.Count(); i++)
                    {
                        if (chars[i] != ' ')
                        {
                            int row1, column1, row2, column2;
                            region[i].SmallestRectangle1(out row1, out column1, out row2, out column2);
                            HTuple homMat2D;
                            HOperatorSet.VectorAngleToRigid(_param.vision._rows[i], _param.vision._columns[i], _param.vision._angles[i], (row2 - row1) / 2.0, (column2 - column1) / 2.0, 0, out homMat2D);
                            HHomMat2D hHomMat2D = new HHomMat2D(homMat2D);
                            HRegion regionAff = region[i].AffineTransRegion(hHomMat2D, "constant");
                            string key = chars[i].ToString();
                            if (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].Regions.ContainsKey(key))
                            {
                                if (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].Regions[key] != null)
                                {
                                    _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].Regions[key].Dispose();
                                }
                                _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].Regions[key] = regionAff;
                            }
                            else
                            {
                                _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].Regions.Add(key, regionAff);
                            }
                        }
                    }
                    checkBoxAddRegion.Checked = false;
                    _param.isAlter = true;
                }

                _param.HalconWindow.ClearWindow();
                _param.HalconWindow.SetDraw("fill");
                if (_param.vision._modelResults == null)
                {
                    return;
                }

                //轮廓生成的区域
                //HRegion[] regionBase = _param.vision.GetRegionsFromXLD(_param.vision._modelResults, _param.vision.sets[_param.NowCarName].Models, _param.vision._rows, _param.vision._columns, _param.vision._angles);

                //保存的区域
                HRegion[] regionBase = _param.vision.GetAffRegionBases(_param.vision._modelResults, _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].Regions, _param.vision._rows, _param.vision._columns, _param.vision._angles, generalDefect.enabledAngle);
                bool[] result; HRegion[] regionDefects;
                if (radioButton固定阈值.Checked)
                {
                    if (checkBoxAloneParam.Checked)
                    {
                        HRegion[] regionNow = _param.vision.ImageExtractDefectAlone(_param.vision._imageAdjust, _param.vision._rectangles, _param.vision._modelResults, generalDefect.ocrKey, generalDefect.aloneCharGray, set.gSet.max, generalDefect.closing, generalDefect.填充面积);

                        result = _param.vision.DoDefectAlone(regionNow, regionBase, _param.vision._modelResults, generalDefect.ocrKey, 
                            generalDefect.aloneCharOpening, generalDefect.aloneCharArea, out regionDefects, true);
                    }
                    else
                    {

                    if (checkBoxOtherParam.Checked)
                    {
                        HRegion[] regionNow = _param.vision.ImageExtractDefectOther(_param.vision._imageAdjust, _param.vision._rectangles, generalDefect.gray, generalDefect.otherGray, set.gSet.max, generalDefect.closing, generalDefect.填充面积);
                        result = _param.vision.DoDefectOther(regionNow, regionBase, generalDefect.opening, generalDefect.area, generalDefect.otherOpening, generalDefect.otherArea, out regionDefects, true);
                    }
                    else
                    {
                        HRegion[] regionNow = _param.vision.ImageExtractDefect(_param.vision._imageAdjust, _param.vision._rectangles, generalDefect.gray, set.gSet.max, generalDefect.closing, generalDefect.填充面积);
                        result = _param.vision.DoDefect(regionNow, regionBase, generalDefect.opening, generalDefect.area, out regionDefects, true);
                    }
                }
                }
                else
                {
                    HRegion[] regionNow = _param.vision.ImageExtractDynDefect(_param.vision._imageAdjust, _param.vision._rectangles, generalDefect.均值大小, generalDefect.差异阈值, generalDefect.closing, generalDefect.填充面积);

                    if(checkBoxAloneParam.Checked )
                    {
                        result = _param.vision.DoDefectAlone(regionNow, regionBase, _param.vision._modelResults, generalDefect.ocrKey,
                            generalDefect.aloneCharOpening, generalDefect.aloneCharArea, out regionDefects, true);
                    }
                    else
                    {
                    if (checkBoxOtherParam.Checked)
                    {
                        result = _param.vision.DoDefectOther(regionNow, regionBase, generalDefect.opening, generalDefect.area, generalDefect.otherOpening, generalDefect.otherArea, out regionDefects, true);
                    }
                    else
                    {
                        result = _param.vision.DoDefect(regionNow, regionBase, generalDefect.opening, generalDefect.area, out regionDefects, true);
                    }
                    }
                   
                }


                DispObj(_param.vision._imageAdjust);
                _param.HalconWindow.SetColor(generalDefect.color);
                for (int i = 0; i < result.Length; i++)
                {
                    if (!result[i] && regionDefects[i] != null)
                    {
                        double row, col, rad;
                        regionDefects[i].SmallestCircle(out row, out col, out rad);
                        HRegion circle = new HRegion(row, col, rad);
                        _param.HalconWindow.SetDraw("margin");
                        //DispObj(circle);
                        circle.Dispose();
                        _param.HalconWindow.SetDraw("fill");
                        DispObj(regionDefects[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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

        public override void Run()
        {
            _param.HalconWindow.ClearWindow();
            _param.HalconWindow.SetDraw("fill");
            if (_param.vision._modelResults == null)
            {
                return;
            }

            Dictionary<string, HRegion[]> regionDefects;
            Dictionary<string, bool[]> defectResults;
            _param.vision.DoAllDefects(_param.vision._imageAdjust, _param.vision._rectangles, _param.vision._modelResults, _param.vision._rows, _param.vision._columns, _param.vision._angles, _param.vision.sets[_param.NowCarName], out regionDefects, out defectResults);

            DispObj(null);
            DispObj(_param.vision._imageAdjust);
            foreach (var item in defectResults.Keys)
            {
                _param.HalconWindow.SetColor(_param.vision.sets[_param.NowCarName].Defects[item].generalDefect.color);
                for (int i = 0; i < defectResults[item].Length; i++)
                {
                    if (!defectResults[item][i] && regionDefects[item][i] != null)
                    {
                        _param.HalconWindow.SetDraw("fill");
                        DispObj(regionDefects[item][i]);
                    }
                }
            }
        }

        private void radioButton固定阈值_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDownGray.Enabled = radioButton固定阈值.Checked;
            numericUpDownOtherGray.Enabled = radioButton固定阈值.Checked;
            groupBox动态阈值.Enabled = radioButton动态阈值.Checked;
        }

        private void checkBoxAloneParam_CheckedChanged(object sender, EventArgs e)
        {

            if (listBoxItems.SelectedIndex == -1)
            {
                MessageBox.Show("未选择参数项！");
                return;
            }
            _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneParam = checkBoxAloneParam.Checked;

            if (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneParam)
            {
                label9.Enabled = true;
                comboBoxAloneCharp.Enabled = true;

                //判断是否已经有这些参数
                foreach (var item in _param.vision.sets[_param.NowCarName].charOCRs.Keys)
                {
                    if (!_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.ocrKey.Contains(item))
                    {
                        _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.ocrKey.Add(item);
                        _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharGray.Add(600);
                        _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharOpening.Add(4.5);
                        _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharArea.Add(500);

                    }
                }
                //显示到列表上

                comboBoxAloneCharp.SelectedIndexChanged -= new System.EventHandler(this.comboBoxAloneCharp_SelectedIndexChanged);
                comboBoxAloneCharp.Items.Clear();

                foreach (var item in _param.vision.sets[_param.NowCarName].charOCRs.Keys)
                {
                    comboBoxAloneCharp.Items.Add(item);
                }
                comboBoxAloneCharp.SelectedIndexChanged += new System.EventHandler(this.comboBoxAloneCharp_SelectedIndexChanged);

                comboBoxAloneCharp.SelectedIndex = 0;

            }
            else
            {
                label9.Enabled = false;
                comboBoxAloneCharp.Enabled = false;
                comboBoxAloneCharp.SelectedIndexChanged -= new System.EventHandler(this.comboBoxAloneCharp_SelectedIndexChanged);
                comboBoxAloneCharp.Items.Clear();

                UnLoadUpData();

                //显示统一的参数
                numericUpDownGray.Value = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.gray;
                numericUpDownOpening.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.opening;
                numericUpDownArea.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.area;

                label_Gray.Text = ((_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.gray - 500) * _param.vision.sets[_param.NowCarName].gSet.depthScale).ToString() + "mm";
                label_Opening.Text = (_param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.opening * 2).ToString() + "mm";
                label_Area.Text = (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.area * _param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].gSet.xScale).ToString() + "mm²";

                LoadUpData();

            }
        }

        private void comboBoxAloneCharp_SelectedIndexChanged(object sender, EventArgs e)
        {
            int charID = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.ocrKey.IndexOf(comboBoxAloneCharp.Text);

            UnLoadUpData();

            numericUpDownGray.Value = _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharGray[charID];
            numericUpDownOpening.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharOpening[charID];
            numericUpDownArea.Value = (decimal)_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharArea[charID];

            label_Gray.Text = ((_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharGray[charID] - 500) * _param.vision.sets[_param.NowCarName].gSet.depthScale).ToString() + "mm";
            label_Opening.Text = (_param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharOpening[charID] * 2).ToString() + "mm";
            label_Area.Text = (_param.vision.sets[_param.NowCarName].Defects[listBoxItems.Text].generalDefect.aloneCharArea[charID] * _param.vision.sets[_param.NowCarName].gSet.yScale * _param.vision.sets[_param.NowCarName].gSet.xScale).ToString() + "mm²";

            LoadUpData();
        }

    }
}
