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
using System.Windows.Forms;

namespace VisionLin
{
    public partial class FormResults : Form
    {
        string[] filePaths;
        Setting Setting;

        string[] _outFilePaths;
        public string[] outFilePaths => _outFilePaths;

        public FormResults(string[] filePaths, Setting Setting)
        {
            InitializeComponent();
            this.filePaths = filePaths;
            this.Setting = Setting;
            labelAllNum.Text = filePaths.Length.ToString();
            dt.Columns.Add("路径");
            dt.Columns.Add("车架号");
            dt.Columns.Add("位置");
            dt.Columns.Add("深度");
            dt.Columns.Add("槽宽");
            dt.Columns.Add("缺陷");
            dt.Columns.Add("结果");
        }
        System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
        int num = 0;
        int okNum = 0;
        int ngNum = 0;
        DataTable dt = new DataTable("name");

        public void Add(string[] values)
        {
            dt.Rows.Add(values);

            dataGridView1.BeginInvoke(new Action(() =>
            {
                //int index = dataGridView1.Rows.Add(values);
                //dataGridView1.Rows[index].HeaderCell.Value = (index + 1).ToString();
                num++;
                if (values[values.Length - 1] == "NG")
                {
                    //dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.Red;
                    ngNum++;
                }
                else
                {
                    okNum++;
                }
                //dataGridView1.FirstDisplayedScrollingRowIndex = index;

                labelRunNum.Text = num.ToString();
                labelOKNum.Text = okNum.ToString();
                labelNGNum.Text = ngNum.ToString();
                labelRunTime.Text = sw.Elapsed.ToString();
                long time = sw.ElapsedTicks / num * (filePaths.Length - num);
                labelFinishTime.Text = new TimeSpan(time).ToString();
            }));
        }
        public bool IsClosing = false;
        private void FormResults_FormClosing(object sender, FormClosingEventArgs e)
        {
            IsClosing = true;
            if (thread != null)
            {
                if (thread.ThreadState == ThreadState.Suspended)
                {
                    thread.Resume();
                }
                thread.Abort();
                thread.Join();
            }
            vision.ClearHImageMemory();
        }

        private void button_xuan_Click(object sender, EventArgs e)
        {
            DataView dv = new DataView(dt);
            dv.RowFilter = textBox_xuan.Text;
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = dv;

            string[] paths = new string[dataGridView1.Rows.Count];
            //int j = dataGridView1.Columns.Count - 1;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                paths[i] = dataGridView1.Rows[i].Cells[0].Value.ToString();
                dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
                //if (dataGridView1.Rows[i].Cells[j].Value.ToString() == "NG")
                //{
                //    dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                //}
            }
            _outFilePaths = paths;
        }
        private void buttonAllXuan_Click(object sender, EventArgs e)
        {
            DataView dv = new DataView(dt);
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = dv;

            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                if (i == 0)
                {
                    dataGridView1.Columns[0].Width = 310;
                }
                else if (i == 1)
                {
                    dataGridView1.Columns[1].Width = 121;
                }
                else
                {
                    dataGridView1.Columns[i].Width = 25;
                }
            }

            string[] paths = new string[dataGridView1.Rows.Count];
            int j = dataGridView1.Columns.Count - 1;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                paths[i] = dataGridView1.Rows[i].Cells[0].Value.ToString();
                dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
                if (dataGridView1.Rows[i].Cells[j].Value.ToString() == "NG")
                {
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                }
            }
            _outFilePaths = paths;
        }


        Thread thread = null;
        Vision vision = new Vision();
        /// <summary>处理批量检测的开始、暂停和继续操作，逐图汇总位置、深宽、缺陷和总判定；位置项包含字符高度。</summary>
        /// <param name="sender">触发操作的批量检测按钮。</param>
        /// <param name="e">按钮单击事件参数，本方法根据按钮当前状态选择操作。</param>
        /// <remarks>在 UI 线程处理按钮操作，图像检测在工作线程执行；关闭窗体时由关闭状态通知工作线程停止。</remarks>
        private void buttonWait_Click(object sender, EventArgs e)
        {
            try
            {
                if (buttonWait.Text == "开始")
                {
                    thread = new Thread(() =>
                    {
                        try
                        {
                            for (int i = 0; i < filePaths.Length; i++)
                            {
                                vision.LoadFileImage(filePaths[i]);
                                if (IsClosing)
                                {
                                    return;
                                }
                                if (vision._image != null)
                                {
                                    Data data = vision.RunAll(vision._image, Setting, out HImage imageAdjust, out Dictionary<string, HRegion[]> regionDefects, out DepthInform[] depthInforms, out WidthInform[] widthInforms);
                                    bResult result = vision.GetResult(data, Setting.gSet);

                                    if (IsClosing)
                                    {
                                        return;
                                    }

                                    bool rOffset = true;
                                    bool rDepth = true;
                                    bool rWidth = true;
                                    bool rDefectResult = true;
                                    for (int j = 0; j < result.Value.Length; j++)
                                    {
                                        if (j >= 1)
                                        {
                                            if (rOffset && (!result.Value[j] || !result.X[j] || !result.Y[j] || !result.Angle[j] || !result.IntervalX[j - 1] || !result.IntervalY[j - 1]))
                                            {
                                                rOffset = false;
                                            }
                                        }
                                        else
                                        {
                                            if (rOffset && (!result.Value[j] || !result.X[j] || !result.Y[j] || !result.Angle[j]) || !result.xAll || !result.yAll || !result.angleAll || !result.lengthAll || !result.levelness)
                                            {
                                                rOffset = false;
                                            }
                                        }
                                        rOffset &= result.CharacterHeight[j];
                                        if (rDepth && (!result.Depth[j] || !result.DepthMax[j] || !result.DepthMax[j]))
                                        {
                                            rDepth = false;
                                        }
                                        if (rWidth && (!result.WidthMin[j] || !result.WidthMax[j]))
                                        {
                                            rWidth = false;
                                        }
                                        if (rDefectResult && (!result.DefectResult[j]))
                                        {
                                            rDefectResult = false;
                                        }
                                    }
                                    string chars = "";
                                    for (int k = 0; k < data.Value.Length; k++)
                                    {
                                        if (data.Value[k] != null && data.Value[k] != "")
                                        {
                                            chars += data.Value[k];
                                        }
                                        else
                                        {
                                            chars += " ";
                                        }
                                    }
                                    if (IsClosing)
                                    {
                                        return;
                                    }
                                    string[] values = new string[] { filePaths[i], chars, rOffset ? "OK" : "NG", rDepth ? "OK" : "NG", rWidth ? "OK" : "NG", rDefectResult ? "OK" : "NG", rOffset && rDepth && rWidth && rDefectResult ? "OK" : "NG" };
                                    Add(values);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                            buttonWait.BeginInvoke(new Action(() =>
                            {
                                Close();
                            }));
                            return;
                        }
                        buttonWait.Invoke(new Action(() =>
                        {
                            buttonWait.Text = "完成";
                        }));
                    });
                    thread.Start();
                    sw.Start();
                    buttonWait.Text = "暂停";
                }
                else if (buttonWait.Text == "暂停")
                {
                    thread.Suspend();
                    sw.Stop();
                    buttonWait.Text = "继续";
                }
                else if (buttonWait.Text == "继续")
                {
                    thread.Resume();
                    sw.Start();
                    buttonWait.Text = "暂停";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void FormResults_Paint(object sender, PaintEventArgs e)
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
