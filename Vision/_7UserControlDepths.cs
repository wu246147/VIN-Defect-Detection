using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionLin
{
    public partial class _7UserControlDepths : UserControlBase
    {
        HWindow HalconWindow = null;
        public _7UserControlDepths(Param param)
        {
            _param = param;
            InitializeComponent();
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
            HalconWindow = hWindowControl1.HalconWindow;

            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                listBoxChars.Items.AddRange(_param.vision.sets[_param.NowCarName].Depths.Keys.ToArray());

                numericUpDown_depthsMin.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.depthsMin;
                numericUpDown_depthsMax.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.depthsMax;
                numericUpDown_depthsMin.ValueChanged += UpData;
                numericUpDown_depthsMax.ValueChanged += UpData;
                LoadUpData();
            }

            #region Copy
            numericUpDown_step.ContextMenuStrip = new ContextMenuStrip();
            numericUpDown_step.ContextMenuStrip.Opening += (s, e) =>
            {
                构建右键菜单((ContextMenuStrip)s, set =>
                {
                    set.step = (int)numericUpDown_step.Value;
                    _param.isAlter = true;
                });
            };

            numericUpDown_halfLength.ContextMenuStrip = new ContextMenuStrip();
            numericUpDown_halfLength.ContextMenuStrip.Opening += (s, e) =>
            {
                构建右键菜单((ContextMenuStrip)s, set =>
                {
                    set.halfLength = (int)numericUpDown_halfLength.Value;
                    _param.isAlter = true;
                });
            };

            numericUpDown_halfWidth.ContextMenuStrip = new ContextMenuStrip();
            numericUpDown_halfWidth.ContextMenuStrip.Opening += (s, e) =>
            {
                构建右键菜单((ContextMenuStrip)s, set =>
                {
                    set.halfWidth = (int)numericUpDown_halfWidth.Value;
                    _param.isAlter = true;
                });
            };

            numericUpDownPercentH.ContextMenuStrip = new ContextMenuStrip();
            numericUpDownPercentH.ContextMenuStrip.Opening += (s, e) =>
            {
                构建右键菜单((ContextMenuStrip)s, set =>
                {
                    set.percentH = (double)numericUpDownPercentH.Value;
                    _param.isAlter = true;
                });
            };

            numericUpDownPercentL.ContextMenuStrip = new ContextMenuStrip();
            numericUpDownPercentL.ContextMenuStrip.Opening += (s, e) =>
            {
                构建右键菜单((ContextMenuStrip)s, set =>
                {
                    set.percentL = (double)numericUpDownPercentL.Value;
                    _param.isAlter = true;
                });
            };

            numericUpDown_k.ContextMenuStrip = new ContextMenuStrip();
            numericUpDown_k.ContextMenuStrip.Opening += (s, e) =>
            {
                构建右键菜单((ContextMenuStrip)s, set =>
                {
                    set.k = (double)numericUpDown_k.Value;
                    _param.isAlter = true;
                });
            };

            numericUpDown_b.ContextMenuStrip = new ContextMenuStrip();
            numericUpDown_b.ContextMenuStrip.Opening += (s, e) =>
            {
                构建右键菜单((ContextMenuStrip)s, set =>
                {
                    set.b = (double)numericUpDown_b.Value;
                    _param.isAlter = true;
                });
            };

            numericUpDown_SkipMinCount.ContextMenuStrip = new ContextMenuStrip();
            numericUpDown_SkipMinCount.ContextMenuStrip.Opening += (s, e) =>
            {
                构建右键菜单((ContextMenuStrip)s, set =>
                {
                    set.skip.skipMinCount = (int)numericUpDown_SkipMinCount.Value;
                    _param.isAlter = true;
                });
            };

            numericUpDown_SkipMaxCount.ContextMenuStrip = new ContextMenuStrip();
            numericUpDown_SkipMaxCount.ContextMenuStrip.Opening += (s, e) =>
            {
                构建右键菜单((ContextMenuStrip)s, set =>
                {
                    set.skip.skipMaxCount = (int)numericUpDown_SkipMaxCount.Value;
                    _param.isAlter = true;
                });
            };
            #endregion
        }
        private void 构建右键菜单(ContextMenuStrip contextMenuStrip, Action<GeneralDepth> action)
        {
            var 车型参数 = _param.vision.sets[_param.NowCarName];
            if (contextMenuStrip.Items.Count > 0)
            {
                contextMenuStrip.Items.Clear();
            }
            ToolStripMenuItem tool0 = new ToolStripMenuItem();
            tool0.Text = "复制至全部字符";
            tool0.Click += (s0, e0) =>
            {
                foreach (var carSet in 车型参数.Depths.Values)
                {
                    foreach (var set in carSet.generalDepth.Values)
                    {
                        action.Invoke(set);
                    }
                }
                contextMenuStrip.Close();
            };
            foreach (var charKey in 车型参数.Depths.Keys)
            {
                ToolStripMenuItem tool1 = new ToolStripMenuItem();
                tool1.Text = charKey;
                tool1.Click += (s1, e1) =>
                {
                    ToolStripMenuItem tool = (ToolStripMenuItem)s1;
                    foreach (var set in 车型参数.Depths[charKey].generalDepth.Values)
                    {
                        action.Invoke(set);
                    }
                    contextMenuStrip.Close();
                };
                foreach (var set in 车型参数.Depths[charKey].generalDepth.Values)
                {
                    ToolStripMenuItem tool2 = new ToolStripMenuItem();
                    tool2.Text = set.key.ToString();
                    tool2.Click += (s2, e2) =>
                    {
                        ToolStripMenuItem tool = (ToolStripMenuItem)s2;
                        action.Invoke(set);
                        contextMenuStrip.Close();
                    };
                    tool1.DropDownItems.Add(tool2);
                }
                tool0.DropDownItems.Add(tool1);
            }
            contextMenuStrip.Items.Add(tool0);
        }
        private void 构建右键菜单(ContextMenuStrip contextMenuStrip, Action<Depth> action)
        {
            var 车型参数 = _param.vision.sets[_param.NowCarName];
            if (contextMenuStrip.Items.Count > 0)
            {
                contextMenuStrip.Items.Clear();
            }
            ToolStripMenuItem tool0 = new ToolStripMenuItem();
            tool0.Text = "复制至全部字符";
            tool0.Click += (s0, e0) =>
            {
                foreach (var carSet in 车型参数.Depths.Values)
                {
                    action.Invoke(carSet);
                }
                contextMenuStrip.Close();
            };
            foreach (var charKey in 车型参数.Depths.Keys)
            {
                ToolStripMenuItem tool1 = new ToolStripMenuItem();
                tool1.Text = charKey;
                tool1.Click += (s1, e1) =>
                {
                    ToolStripMenuItem tool = (ToolStripMenuItem)s1;
                    action.Invoke(车型参数.Depths[charKey]);
                    contextMenuStrip.Close();
                };
                tool0.DropDownItems.Add(tool1);
            }
            contextMenuStrip.Items.Add(tool0);
        }

        void LoadUpData()
        {
            numericUpDown_step.ValueChanged += UpData;
            numericUpDown_halfLength.ValueChanged += UpData;
            numericUpDown_halfWidth.ValueChanged += UpData;
            numericUpDownPercentH.ValueChanged += UpData;
            numericUpDownPercentL.ValueChanged += UpData;
            numericUpDown_k.ValueChanged += UpData;
            numericUpDown_b.ValueChanged += UpData;

            numericUpDown_SkipMinCount.ValueChanged += UpData;
            numericUpDown_SkipMaxCount.ValueChanged += UpData;
        }
        void UnLoadUpData()
        {
            numericUpDown_step.ValueChanged -= UpData;
            numericUpDown_halfLength.ValueChanged -= UpData;
            numericUpDown_halfWidth.ValueChanged -= UpData;
            numericUpDownPercentH.ValueChanged -= UpData;
            numericUpDownPercentL.ValueChanged -= UpData;
            numericUpDown_k.ValueChanged -= UpData;
            numericUpDown_b.ValueChanged -= UpData;

            numericUpDown_SkipMinCount.ValueChanged -= UpData;
            numericUpDown_SkipMaxCount.ValueChanged -= UpData;
        }
        void UpData(object sender, EventArgs e)
        {
            _param.isAlter = true;
            _param.vision.sets[_param.NowCarName].gSet.depthsMin = (double)numericUpDown_depthsMin.Value;
            _param.vision.sets[_param.NowCarName].gSet.depthsMax = (double)numericUpDown_depthsMax.Value;
            if (listBoxChars.SelectedIndex != -1)
            {
                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].skip.skipMinCount = (int)numericUpDown_SkipMinCount.Value;
                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].skip.skipMaxCount = (int)numericUpDown_SkipMaxCount.Value;
                if (listBoxXLDs.SelectedIndex != -1)
                {
                    _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].step = (int)numericUpDown_step.Value;
                    _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].halfLength = (int)numericUpDown_halfLength.Value;
                    _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].halfWidth = (int)numericUpDown_halfWidth.Value;
                    _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].percentH = (double)numericUpDownPercentH.Value;
                    _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].percentL = (double)numericUpDownPercentL.Value;
                    _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].k = (double)numericUpDown_k.Value;
                    _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].b = (double)numericUpDown_b.Value;
                }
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
            if (_param.vision._modelResults == null || _param.vision._modelResults.Length == 0)
            {
                return;
            }
            dataGridViewResult.Columns.Clear();
            if (!_param.vision.sets[_param.NowCarName].gSet.enabledDepthsCheck)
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

            int h = 18;
            int k = dataGridViewResult.Rows.Add();
            dataGridViewResult.Rows[k].HeaderCell.Value = "字符";
            dataGridViewResult.Rows[k].Height = h;
            int j = dataGridViewResult.Rows.Add();
            dataGridViewResult.Rows[j].HeaderCell.Value = "最小";
            dataGridViewResult.Rows[j].Height = h;
            int l = dataGridViewResult.Rows.Add();
            dataGridViewResult.Rows[l].HeaderCell.Value = "最大";
            dataGridViewResult.Rows[l].Height = h;

            HImage hImage = _param.vision._imageAdjust;
            DispObj(hImage);

            var set = _param.vision.sets[_param.NowCarName];
            double[] depthAvgs = _param.vision.GetDepths(hImage, _param.vision._modelResults, _param.vision._rows, _param.vision._columns, _param.vision._angles, set.Depths, set.Depths固定位置补偿, set.gSet.depthScale, set.gSet.depthsMin, set.gSet.depthsMax, out DepthInform[] informs, out double[] depthMins, out double[] depthMaxs);


            for (int i = 0; i < depthAvgs.Length; i++)
            {
                //显示最大最小数值
                dataGridViewResult.Rows[k].Cells[i].Value = _param.vision._modelResults[i];
                dataGridViewResult.Rows[j].Cells[i].Value = depthMins[i];
                dataGridViewResult.Rows[l].Cells[i].Value = depthMaxs[i];
                bool r = true;
                if (depthMins[i] < set.gSet.depthsMin)
                {
                    r = false;
                    dataGridViewResult.Rows[j].Cells[i].Style.BackColor = Color.Red;
                }
                if (depthMaxs[i] > set.gSet.depthsMax)
                {
                    r = false;
                    dataGridViewResult.Rows[l].Cells[i].Style.BackColor = Color.Red;
                }
                if (!r)
                {
                    _param.vision.ShowDepthInforms(_param.HalconWindow, informs[i], set.gSet.depthsMin, set.gSet.depthsMax);
                }
            }
            dataGridViewResult.CurrentCell = null;
        }


        void ShowObj(HObject hObject, HRegion hRegionSetPart = null)
        {
            if (hObject == null)
            {
                HalconWindow.ClearWindow();
                return;
            }
            if (hRegionSetPart != null)
            {
                //固定横纵比
                HalconWindow.GetWindowExtents(out int row, out int column, out int depth, out int height);
                hRegionSetPart.SmallestRectangle1(out int row1, out int column1, out int row2, out int column2);
                int w = column2 - column1, h = row2 - row1;

                double wndRatio = (double)depth / (double)height;
                double imgRatio = (double)w / (double)h;
                int beginRow, beginCol, endRow, endCol;
                if (wndRatio > imgRatio)
                {
                    beginRow = row1;
                    endRow = row2;
                    beginCol = column1 - (int)((h * wndRatio - w) / 2d);
                    endCol = column2 + (int)((h * wndRatio - w) / 2d);
                }
                else
                {
                    beginRow = row1 - (int)((w / wndRatio - h) / 2d);
                    endRow = row2 + (int)((w / wndRatio - h) / 2d);
                    beginCol = column1;
                    endCol = column2;
                }
                HalconWindow.SetPart(beginRow, beginCol, endRow, endCol);
            }
            HalconWindow.DispObj(hObject);
        }

        private void listBoxChars_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (listBoxChars.SelectedIndex != -1)
                {
                    numericUpDown_step.Enabled = false;
                    numericUpDown_halfLength.Enabled = false;
                    numericUpDown_halfWidth.Enabled = false;
                    numericUpDownPercentH.Enabled = false;
                    numericUpDownPercentL.Enabled = false;
                    numericUpDown_k.Enabled = false;
                    numericUpDown_b.Enabled = false;
                    listBoxXLDs.Items.Clear();
                    listBoxXLDs.Items.AddRange(_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.Keys.ToArray());
                    UnLoadUpData();
                    numericUpDown_SkipMinCount.Value = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].skip.skipMinCount;
                    numericUpDown_SkipMaxCount.Value = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].skip.skipMaxCount;
                    LoadUpData();
                    numericUpDown_SkipMinCount.Enabled = true;
                    numericUpDown_SkipMaxCount.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void buttonAddChar_Click(object sender, EventArgs e)
        {
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                FrmGetName form = new FrmGetName();
                form.Value = comboBoxImage.Text;
                form.CheckName = _param.vision.sets[_param.NowCarName].Depths.Keys.ToArray();
                if (DialogResult.OK == form.ShowDialog())
                {
                    _param.vision.sets[_param.NowCarName].Depths.Add(form.Value, new Depth());
                    listBoxChars.SelectedIndex = listBoxChars.Items.Add(form.Value);
                    _param.isAlter = true;
                }
            }
        }
        private void buttonDeleteChar_Click(object sender, EventArgs e)
        {
            if (listBoxChars.SelectedIndex != -1)
            {
                if (_param.vision.sets.ContainsKey(_param.NowCarName))
                {
                    if (_param.vision.sets[_param.NowCarName].Depths.ContainsKey(listBoxChars.Text))
                    {
                        foreach (var item in _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.Values)
                        {
                            item?.Dispose();
                        }
                        _param.vision.sets[_param.NowCarName].Depths.Remove(listBoxChars.Text);
                        listBoxXLDs.Items.Clear();
                        listBoxChars.Items.RemoveAt(listBoxChars.SelectedIndex);
                        _param.isAlter = true;
                    }
                }
            }
        }

        private void listBoxXLDs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxChars.SelectedIndex != -1)
            {
                if (listBoxXLDs.SelectedIndex != -1)
                {
                    if (_param.vision.sets.ContainsKey(_param.NowCarName))
                    {
                        if (_param.vision.sets[_param.NowCarName].Depths.ContainsKey(listBoxChars.Text))
                        {
                            if (_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.ContainsKey(listBoxXLDs.Text))
                            {
                                try
                                {
                                    numericUpDown_SkipMinCount.Enabled = false;
                                    numericUpDown_SkipMaxCount.Enabled = false;
                                    UnLoadUpData();
                                    numericUpDown_step.Value = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].step;
                                    numericUpDown_halfLength.Value = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].halfLength;
                                    numericUpDown_halfWidth.Value = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].halfWidth;
                                    numericUpDownPercentH.Value = (decimal)_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].percentH;
                                    numericUpDownPercentL.Value = (decimal)_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].percentL;
                                    numericUpDown_k.Value = (decimal)_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].k;
                                    numericUpDown_b.Value = (decimal)_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].b;
                                    LoadUpData();
                                    numericUpDown_step.Enabled = true;
                                    numericUpDown_halfLength.Enabled = true;
                                    numericUpDown_halfWidth.Enabled = true;
                                    numericUpDownPercentH.Enabled = true;
                                    numericUpDownPercentL.Enabled = true;
                                    numericUpDown_k.Enabled = true;
                                    numericUpDown_b.Enabled = true;
                                    if (comboBoxImage.SelectedIndex != -1)
                                    {
                                        //移至目标位
                                        HXLDCont hXLDCont = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts[listBoxXLDs.Text];
                                        HHomMat2D hHomMat2D = new HHomMat2D();
                                        hHomMat2D.VectorAngleToRigid(0, 0, 0, _param.vision._rows[comboBoxImage.SelectedIndex], _param.vision._columns[comboBoxImage.SelectedIndex], _param.vision._angles[comboBoxImage.SelectedIndex]);
                                        HXLDCont affXLDCont = hXLDCont.AffineTransContourXld(hHomMat2D);
                                        HalconWindow.SetColor("red");
                                        ShowObj(affXLDCont);
                                        affXLDCont.Dispose();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.ToString());
                                }
                            }
                        }
                    }
                }
            }
        }
        private void buttonAddXLD_Click(object sender, EventArgs e)
        {
            if (listBoxChars.SelectedIndex == -1)
            {
                MessageBox.Show("请先选择要添加检测线的字符！");
                return;
            }
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                if (_param.vision.sets[_param.NowCarName].Depths.ContainsKey(listBoxChars.Text))
                {
                    try
                    {
                        if (comboBoxImage.SelectedIndex == -1)
                        {
                            MessageBox.Show("请选择要添加检测线的字符图片！");
                            return;
                        }
                        if (listBoxChars.Text != comboBoxImage.Text)
                        {
                            MessageBox.Show("字符与图片不匹配，请选择正确的字符！");
                            return;
                        }
                        FrmGetName form = new FrmGetName();
                        form.CheckName = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.Keys.ToArray();
                        for (int i = 1; true; i++)
                        {
                            string Value = "line" + i;
                            if (!form.CheckName.Contains(Value))
                            {
                                form.Value = Value;
                                break;
                            }
                        }
                        if (DialogResult.OK == form.ShowDialog())
                        {
                            //提示
                            HalconWindow.GetPart(out int row1, out int column1, out int row2, out int column2);
                            HalconWindow.SetColor("red");
                            HalconWindow.SetTposition(row1 + 1, column1 + 10);
                            HalconWindow.WriteString("左键:添加点 Shift:切换模式");
                            HalconWindow.SetTposition(row1 + 32, column1 + 10);
                            HalconWindow.WriteString("Ctrl:删除点 右键:完成绘制");

                            //画线
                            HalconWindow.SetColor("red");
                            HXLDCont hXLDCont = HalconWindow.DrawNurbsInterp("true", "true", "true", "true", 3, out HTuple controlRows, out HTuple controlCols, out HTuple knots, out HTuple rows, out HTuple cols, out HTuple tangents);
                            ShowObj(null);
                            ShowObj(_param.vision._imageAdjust, _param.vision._rectangles[comboBoxImage.SelectedIndex]);
                            if (rows.Length < 2)
                            {
                                return;
                            }

                            //移至原位
                            HHomMat2D hHomMat2D = new HHomMat2D();
                            hHomMat2D.VectorAngleToRigid(_param.vision._rows[comboBoxImage.SelectedIndex], _param.vision._columns[comboBoxImage.SelectedIndex], _param.vision._angles[comboBoxImage.SelectedIndex], 0, 0, 0);
                            HXLDCont affXLDCont = hXLDCont.AffineTransContourXld(hHomMat2D);
                            hXLDCont.Dispose();
                            hHomMat2D.AffineTransPixel(rows, cols, out HTuple rowTrans, out HTuple colTrans);

                            if (_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth.ContainsKey(form.Value))
                            {
                                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[form.Value].rows = rowTrans;
                                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[form.Value].cols = colTrans;
                                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[form.Value].tangents = tangents;
                            }
                            else
                            {
                                GeneralDepth generalDepth = new GeneralDepth { key = form.Value, rows = rowTrans, cols = colTrans, tangents = tangents };
                                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth.Add(form.Value, generalDepth);
                            }
                            if (_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.ContainsKey(form.Value))
                            {
                                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts[form.Value]?.Dispose();
                                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts[form.Value] = affXLDCont;
                            }
                            else
                            {
                                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.Add(form.Value, affXLDCont);
                            }
                            listBoxXLDs.SelectedIndex = listBoxXLDs.Items.Add(form.Value);
                            _param.isAlter = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
        }

        private void buttonDeleteXLD_Click(object sender, EventArgs e)
        {
            if (listBoxChars.SelectedIndex != -1)
            {
                if (listBoxXLDs.SelectedIndex != -1)
                {
                    if (_param.vision.sets.ContainsKey(_param.NowCarName))
                    {
                        if (_param.vision.sets[_param.NowCarName].Depths.ContainsKey(listBoxChars.Text))
                        {
                            if (_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.ContainsKey(listBoxXLDs.Text))
                            {
                                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts[listBoxXLDs.Text]?.Dispose();
                                _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.Remove(listBoxXLDs.Text);
                                listBoxXLDs.Items.RemoveAt(listBoxXLDs.SelectedIndex);
                                _param.isAlter = true;
                            }
                        }
                    }
                }
            }
        }

        private void listBoxXLDs_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxChars.SelectedIndex != -1)
            {
                if (listBoxXLDs.SelectedIndex != -1)
                {
                    if (comboBoxImage.SelectedIndex != -1)
                    {
                        if (_param.vision.sets.ContainsKey(_param.NowCarName))
                        {
                            if (_param.vision.sets[_param.NowCarName].Depths.ContainsKey(listBoxChars.Text))
                            {
                                if (_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth.ContainsKey(listBoxXLDs.Text))
                                {
                                    try
                                    {
                                        ShowObj(_param.vision._imageAdjust, _param.vision._rectangles[comboBoxImage.SelectedIndex]);

                                        //移至目标位
                                        GeneralDepth generalDepth = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text];
                                        HHomMat2D hHomMat2D = new HHomMat2D();
                                        hHomMat2D.VectorAngleToRigid(0, 0, 0, _param.vision._rows[comboBoxImage.SelectedIndex], _param.vision._columns[comboBoxImage.SelectedIndex], _param.vision._angles[comboBoxImage.SelectedIndex]);
                                        hHomMat2D.AffineTransPixel(generalDepth.rows, generalDepth.cols, out HTuple rowTrans, out HTuple colTrans);
                                        HalconWindow.SetColor("red");

                                        HXLDCont hXLDCont = HalconWindow.DrawNurbsInterpMod("true", "true", "true", "true", "true", 3, rowTrans, colTrans, generalDepth.tangents, out HTuple controlRows, out HTuple controlCols, out HTuple knots, out HTuple rows, out HTuple cols, out HTuple tangents);

                                        //移至原位
                                        HHomMat2D hHomMat2D2 = new HHomMat2D();
                                        hHomMat2D2.VectorAngleToRigid(_param.vision._rows[comboBoxImage.SelectedIndex], _param.vision._columns[comboBoxImage.SelectedIndex], _param.vision._angles[comboBoxImage.SelectedIndex], 0, 0, 0);
                                        HXLDCont affXLDCont = hXLDCont.AffineTransContourXld(hHomMat2D2);
                                        hXLDCont.Dispose();
                                        hHomMat2D2.AffineTransPixel(rows, cols, out HTuple rowTrans2, out HTuple colTrans2);

                                        if (_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth.ContainsKey(listBoxXLDs.Text))
                                        {
                                            _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].rows = rowTrans2;
                                            _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].cols = colTrans2;
                                            _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text].tangents = tangents;
                                        }
                                        else
                                        {
                                            GeneralDepth generalDepth2 = new GeneralDepth { key = listBoxXLDs.Text, rows = rowTrans2, cols = colTrans2, tangents = tangents };
                                            _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth.Add(listBoxXLDs.Text, generalDepth2);
                                        }
                                        if (_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.ContainsKey(listBoxXLDs.Text))
                                        {
                                            _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts[listBoxXLDs.Text]?.Dispose();
                                            _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts[listBoxXLDs.Text] = affXLDCont;
                                        }
                                        else
                                        {
                                            _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.Add(listBoxXLDs.Text, affXLDCont);
                                        }
                                        _param.isAlter = true;
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show(ex.ToString());
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void comboBoxImage_DropDown(object sender, EventArgs e)
        {
            comboBoxImage.Items.Clear();
            comboBoxImage.Items.AddRange(_param.vision._modelResults);
        }

        private void comboBoxImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxImage.SelectedIndex != -1)
                {
                    HImage hImage = _param.vision._imageAdjust;
                    ShowObj(hImage, _param.vision._rectangles[comboBoxImage.SelectedIndex]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void buttonXLDRun_Click(object sender, EventArgs e)
        {
            if (listBoxChars.SelectedIndex == -1)
            {
                MessageBox.Show("请选择要检测的字符！");
                return;
            }
            if (listBoxXLDs.SelectedIndex == -1)
            {
                MessageBox.Show("请选择要运行的检测线！");
                return;
            }
            if (comboBoxImage.SelectedIndex == -1)
            {
                MessageBox.Show("请选择要检测的字符图片！");
                return;
            }
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                ShowObj(_param.vision._imageAdjust, _param.vision._rectangles[comboBoxImage.SelectedIndex]);
                if (_param.vision.sets[_param.NowCarName].Depths.ContainsKey(listBoxChars.Text))
                {
                    if (_param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts.ContainsKey(listBoxXLDs.Text))
                    {
                        try
                        {
                            #region MyRegion1
                            //var DepthImage = _param.vision._imageAdjust;
                            //ShowObj(DepthImage, _param.vision._rectangles[comboBoxImage.SelectedIndex]);
                            ////移至目标位
                            //HXLDCont hXLDCont = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts[listBoxXLDs.Text];
                            //HHomMat2D hHomMat2D = new HHomMat2D();
                            //hHomMat2D.VectorAngleToRigid(0, 0, 0, _param.vision._rows[comboBoxImage.SelectedIndex], _param.vision._columns[comboBoxImage.SelectedIndex], _param.vision._angles[comboBoxImage.SelectedIndex]);
                            //HXLDCont affXLDCont = hXLDCont.AffineTransContourXld(hHomMat2D);

                            //HalconWindow.SetColor("red");
                            //ShowObj(affXLDCont);

                            //affXLDCont.GetContourXld(out HTuple rows, out HTuple columns);
                            //HTuple angles = new HTuple();
                            //if (rows.Length >= 5)
                            //{
                            //    angles = affXLDCont.GetContourAngleXld("abs", "range", 1);
                            //}
                            //else if (rows.Length >= 2)
                            //{
                            //    //自己求角度
                            //    double[] phi = new double[rows.Length];
                            //    HOperatorSet.LineOrientation(rows[0], columns[0], rows[1], columns[1], out HTuple angle0);
                            //    phi[0] = angle0.D;
                            //    for (int i = 1; i < phi.Length - 1; i++)
                            //    {
                            //        HXLDCont XLDCont = new HXLDCont(new HTuple(rows[i - 1].D, rows[i].D, rows[i + 1].D), new HTuple(columns[i - 1].D, columns[i].D, columns[i + 1].D));
                            //        XLDCont.FitLineContourXld("regression", -1, 0, 2, 2, out double rowBegin, out double colBegin, out double rowEnd, out double colEnd, out double nr, out double nc, out double dist);
                            //        XLDCont.Dispose();
                            //        HOperatorSet.LineOrientation(rowBegin, colBegin, rowEnd, colEnd, out HTuple angle);
                            //        phi[i] = angle.D;
                            //    }
                            //    HOperatorSet.LineOrientation(rows[phi.Length - 2], columns[phi.Length - 2], rows[phi.Length - 1], columns[phi.Length - 1], out HTuple angle9);
                            //    phi[phi.Length - 1] = angle9.D;
                            //    angles = new HTuple(phi);
                            //}

                            //int step = (int)numericUpDown_step.Value;
                            //int halfLength = (int)numericUpDown_halfLength.Value;
                            //int halfWidth = (int)numericUpDown_halfWidth.Value;
                            //int count = angles.Length;
                            //DepthImage.GetImageSize(out int imageDepth, out int imageHeight);
                            //int num = (count + step - 1) / step;
                            //for (int i = 0; i < num; i++)
                            //{
                            //    int index = i * step + (count + step - 1) % step / 2;

                            //    HRegion hRegion = new HRegion();
                            //    hRegion.GenRectangle2(rows[index], columns[index], angles[index].D - 1.57, halfLength, halfWidth);
                            //    hRegion.MinMaxGray(DepthImage, 0, out double min, out double max, out double range);


                            //    double d = (max - min) * _param.vision.sets[_param.NowCarName].gSet.depthScale;

                            //    //显示
                            //    HalconWindow.SetColor("blue");
                            //    HOperatorSet.GenRectangle2ContourXld(out HObject rectangle, rows[index], columns[index], angles[index].D - 1.57, halfLength, halfWidth);
                            //    ShowObj(rectangle);
                            //    rectangle.Dispose();
                            //    if (d != -1)
                            //    {
                            //        if (d >= _param.vision.sets[_param.NowCarName].gSet.depthMin && d <= _param.vision.sets[_param.NowCarName].gSet.depthMax)
                            //        {
                            //            HalconWindow.SetColor("green");
                            //            HalconWindow.SetTposition((int)rows[index].D, (int)columns[index].D);
                            //            HalconWindow.WriteString(d.ToString("0.00"));
                            //        }
                            //        else
                            //        {
                            //            HalconWindow.SetColor("red");
                            //            HalconWindow.SetTposition((int)rows[index].D, (int)columns[index].D);
                            //            HalconWindow.WriteString(d.ToString("0.00"));
                            //        }
                            //    }
                            //}
                            //affXLDCont.Dispose();
                            #endregion

                            #region MyRegion2
                            HXLDCont hXLDCont = _param.vision.AffineTransContourXld(_param.vision._rows[comboBoxImage.SelectedIndex], _param.vision._columns[comboBoxImage.SelectedIndex], _param.vision._angles[comboBoxImage.SelectedIndex], _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts[listBoxXLDs.Text]);
                            GeneralSet generalSet = _param.vision.sets[_param.NowCarName].gSet;
                            KB kb = _param.vision.sets[_param.NowCarName].Depths固定位置补偿.ContainsKey(comboBoxImage.SelectedIndex) ? _param.vision.sets[_param.NowCarName].Depths固定位置补偿[comboBoxImage.SelectedIndex] : new KB(comboBoxImage.SelectedIndex);

                            GeneralDepth generalDepth = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[listBoxXLDs.Text];
                            _param.vision.RunXLD(_param.vision._imageAdjust, hXLDCont, generalDepth.step, generalDepth.halfLength, generalDepth.halfWidth, generalDepth.percentH, generalDepth.percentL, generalDepth.k, generalDepth.b, kb, generalSet.depthScale, out DepthInform inform);
                            ShowInform(inform, generalSet.depthsMin, generalSet.depthsMax);

                            #endregion
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                }
            }
        }

        private void buttonCharRun_Click(object sender, EventArgs e)
        {
            if (listBoxChars.SelectedIndex == -1)
            {
                MessageBox.Show("请选择要检测的字符！");
                return;
            }
            if (comboBoxImage.SelectedIndex == -1)
            {
                MessageBox.Show("请选择要检测的字符图片！");
                return;
            }
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                try
                {
                    ShowObj(_param.vision._imageAdjust, _param.vision._rectangles[comboBoxImage.SelectedIndex]);
                    if (_param.vision.sets[_param.NowCarName].Depths.ContainsKey(listBoxChars.Text))
                    {
                        Dictionary<string, HXLDCont> hXLDConts = _param.vision.AffineTransContourXld(_param.vision._rows[comboBoxImage.SelectedIndex], _param.vision._columns[comboBoxImage.SelectedIndex], _param.vision._angles[comboBoxImage.SelectedIndex], _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].HXLDConts);
                        GeneralSet generalSet = _param.vision.sets[_param.NowCarName].gSet;
                        KB kb = _param.vision.sets[_param.NowCarName].Depths固定位置补偿.ContainsKey(comboBoxImage.SelectedIndex) ? _param.vision.sets[_param.NowCarName].Depths固定位置补偿[comboBoxImage.SelectedIndex] : new KB(comboBoxImage.SelectedIndex);
                        foreach (var item in hXLDConts.Keys)
                        {
                            GeneralDepth generalDepth = _param.vision.sets[_param.NowCarName].Depths[listBoxChars.Text].generalDepth[item];
                            _param.vision.RunXLD(_param.vision._imageAdjust, hXLDConts[item], generalDepth.step, generalDepth.halfLength, generalDepth.halfWidth, generalDepth.percentH, generalDepth.percentL, generalDepth.k, generalDepth.b, kb, generalSet.depthScale, out DepthInform inform);
                            ShowInform(inform, generalSet.depthsMin, generalSet.depthsMax);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
        void ShowInform(DepthInform inform, double depthsMin, double depthsMax)
        {
            for (int i = 0; i < inform.Length; i++)
            {
                //显示
                HalconWindow.SetColor("blue");
                HOperatorSet.GenRectangle2ContourXld(out HObject rectangle, inform.row[i], inform.column[i], inform.angle[i], inform.halfLength[i], inform.halfWidth[i]);
                ShowObj(rectangle);
                rectangle.Dispose();
                if (inform.depth[i] != -1)
                {
                    HalconWindow.SetColor("yellow");

                    if (inform.depth[i] >= depthsMin && inform.depth[i] <= depthsMax)
                    {
                        HalconWindow.SetColor("green");
                        HalconWindow.SetTposition((int)inform.row[i], (int)inform.column[i]);
                        HalconWindow.WriteString(inform.depth[i].ToString("0.00"));
                    }
                    else
                    {
                        HalconWindow.SetColor("red");
                        HalconWindow.SetTposition((int)inform.row[i], (int)inform.column[i]);
                        HalconWindow.WriteString(inform.depth[i].ToString("0.00"));
                    }
                }
            }
        }


        private void label_index_Click(object sender, EventArgs e)
        {
            if (comboBoxImage.SelectedIndex == -1)
            {
                comboBoxImage.Items.Clear();
                comboBoxImage.Items.AddRange(_param.vision._modelResults);
                comboBoxImage.SelectedIndex = 0;
            }
            for (int i = 0; i < listBoxChars.Items.Count; i++)
            {
                if (listBoxChars.Items[i].ToString() == comboBoxImage.Text)
                {
                    listBoxChars.SelectedIndex = i;
                    break;
                }
            }
            buttonCharRun_Click(null, null);
        }

        private void label_up_Click(object sender, EventArgs e)
        {
            if (comboBoxImage.SelectedIndex == -1)
            {
                comboBoxImage.Items.Clear();
                comboBoxImage.Items.AddRange(_param.vision._modelResults);
                comboBoxImage.SelectedIndex = comboBoxImage.Items.Count - 1;
            }
            else if (comboBoxImage.SelectedIndex > 0)
            {
                comboBoxImage.SelectedIndex -= 1;
            }
            else
            {
                comboBoxImage.SelectedIndex = comboBoxImage.Items.Count - 1;
            }
            for (int i = 0; i < listBoxChars.Items.Count; i++)
            {
                if (listBoxChars.Items[i].ToString() == comboBoxImage.Text)
                {
                    listBoxChars.SelectedIndex = i;
                    break;
                }
            }
            buttonCharRun_Click(null, null);
        }

        private void label_down_Click(object sender, EventArgs e)
        {
            if (comboBoxImage.SelectedIndex == -1)
            {
                comboBoxImage.Items.Clear();
                comboBoxImage.Items.AddRange(_param.vision._modelResults);
                comboBoxImage.SelectedIndex = 0;
            }
            else if (comboBoxImage.SelectedIndex < comboBoxImage.Items.Count - 1)
            {
                comboBoxImage.SelectedIndex += 1;
            }
            else
            {
                comboBoxImage.SelectedIndex = 0;
            }
            for (int i = 0; i < listBoxChars.Items.Count; i++)
            {
                if (listBoxChars.Items[i].ToString() == comboBoxImage.Text)
                {
                    listBoxChars.SelectedIndex = i;
                    break;
                }
            }
            buttonCharRun_Click(null, null);
        }
    }
}
