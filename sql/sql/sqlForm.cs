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

namespace sql
{
    public partial class sqlForm : Form
    {
        SqlParam sqlParam = new SqlParam();
        wSql sql = null;
        bool _isAlter = false;


        public sqlForm(bool bSet = false)
        {
            InitializeComponent();
            var now = DateTime.Now;
            textBoxTimingMax.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
            textBoxTimingMin.Text = now.AddHours(-1).ToString("yyyy-MM-dd HH:mm:ss");

            sqlParam.Load();
            textBox_server.Text = sqlParam.server;
            textBox_user_id.Text = sqlParam.user_id;
            textBox_password.Text = sqlParam.password;
            textBox_database.Text = sqlParam.database;
            checkBox_sqlEnable.Checked = sqlParam.sqlEnable;
            checkBox_csvEnable.Checked = sqlParam.csvEnable;

            textBox_server.Enabled = bSet;
            textBox_user_id.Enabled = bSet;
            textBox_password.Enabled = bSet;
            textBox_database.Enabled = bSet;

            if (bSet)
            {
                textBox_server.TextChanged += Updata;
                textBox_user_id.TextChanged += Updata;
                textBox_password.TextChanged += Updata;
                textBox_database.TextChanged += Updata;
                checkBox_sqlEnable.CheckedChanged += Updata;
                checkBox_csvEnable.CheckedChanged += Updata;
            }
        }

        private void Updata(object sender, EventArgs e)
        {
            _isAlter = true;
            sqlParam.server = textBox_server.Text;
            sqlParam.user_id = textBox_user_id.Text;
            sqlParam.password = textBox_password.Text;
            sqlParam.database = textBox_database.Text;
            sqlParam.sqlEnable = checkBox_sqlEnable.Checked;
            sqlParam.csvEnable = checkBox_csvEnable.Checked;
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            try
            {
                if (buttonOpen.Text == "连接")
                {
                    sql?.Dispose();
                    sql = new wSql(sqlParam.server, sqlParam.user_id, sqlParam.password, sqlParam.database);
                    sql.Open();
                    buttonOpen.Text = "断开";
                }
                else
                {
                    sql.Close();

                    buttonOpen.Text = "连接";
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
                if (buttonOpen.Text == "连接")
                {
                    sql?.Dispose();
                    sql = new wSql(sqlParam.server, sqlParam.user_id, sqlParam.password, sqlParam.database);
                    sql.Open();
                    buttonOpen.Text = "断开";
                }
                sql.RunSql(textBox_sqlQuery.Text, out DataTable dataTable);
                //dataGridView1.Rows.Clear();
                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void sqlForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isAlter)
            {
                DialogResult dialogResult = MessageBox.Show("是否保存参数？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (!sqlParam.Save())
                    {
                        MessageBox.Show("保存失败！！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            sql?.Close();
            buttonOpen.Text = "连接";
        }

        private void label4_Click(object sender, EventArgs e)
        {
            //string[] files = Directory.GetFiles("Data\\Result", "*.csv");
            //foreach (string file in files)
            //{
            //    string day = Path.GetFileNameWithoutExtension(file);

            //    if (File.Exists(file))
            //    {
            //        List<string> list = new List<string>();
            //        try
            //        {
            //            using (StreamReader reader = new StreamReader(file))
            //            {
            //                while (!reader.EndOfStream)
            //                {
            //                    string str = reader.ReadLine();
            //                    if (str.Trim() != "")
            //                    {
            //                        list.Add(str);
            //                    }
            //                }
            //            }
            //        }
            //        catch (Exception ex)
            //        {
            //            MessageBox.Show(ex.ToString());
            //        }

            //        for (int index = 0; index < list.Count; index++)
            //        {
            //            string[] strs = list[index].Split(',');
            //            sql.BeginTransaction();
            //            try
            //            {
            //                Dictionary<string, string> vin = new Dictionary<string, string>();
            //                string time = day + " " + strs[0];
            //                vin.Add("timing", time);
            //                vin.Add("carKind", strs[1]);
            //                vin.Add("vin", strs[2]);
            //                vin.Add("result", strs[3] == "True" ? "1" : "0");
            //                int r = sql.InsertRow(sqlParam.database + ".vin", vin);

            //                for (int i = 0; i < 19; i++)
            //                {
            //                    Dictionary<string, string> data = new Dictionary<string, string>();

            //                    data.Add("timing", time);
            //                    data.Add("position", (i + 1).ToString());

            //                    data.Add("vinChar", strs[4 + (i * 7)]);
            //                    data.Add("x", strs[5 + (i * 7)]);
            //                    data.Add("y", strs[6 + (i * 7)]);
            //                    data.Add("angle", strs[7 + (i * 7)]);
            //                    if (i != 0)
            //                    {
            //                        data.Add("intervalY", strs[8 + (i * 7)]);
            //                    }
            //                    data.Add("depth", strs[9 + (i * 7)]);
            //                    data.Add("defect", strs[10 + (i * 7)] == "True" ? "1" : "0");

            //                    r = sql.InsertRow(sqlParam.database + ".cardata", data);
            //                }
            //                sql.Commit();
            //            }
            //            catch (Exception ex)
            //            {
            //                sql.Rollback();
            //                MessageBox.Show(ex.ToString());
            //            }
            //        }
            //    }
            //    Console.WriteLine(file);
            //}
        }


        private void buttonGetvinSQL_Click(object sender, EventArgs e)
        {
            List<string> list = new List<string>();
            if (checkBoxTiming.Checked)
            {
                if (textBoxTimingMin.Text != "")
                {
                    list.Add($"时间>='{textBoxTimingMin.Text}'");
                }
                if (textBoxTimingMax.Text != "")
                {
                    list.Add($"时间<='{textBoxTimingMax.Text}'");
                }
            }
            if (checkBoxCarNum.Checked)
            {
                if (textBoxCarNum.Text != "")
                {
                    list.Add($"连番='{textBoxCarNum.Text}'");
                }
            }
            if (checkBoxVIN.Checked)
            {
                if (textBoxVIN.Text != "")
                {
                    list.Add($"车架号='{textBoxVIN.Text}'");
                }
            }
            if (checkBoxCarKind.Checked)
            {
                if (textBoxCarKind.Text != "")
                {
                    list.Add($"车种='{textBoxCarKind.Text}'");
                }
            }
            if (checkBoxResult.Checked)
            {
                if (textBoxResult.Text != "")
                {
                    list.Add($"整体结果='{textBoxResult.Text}'");
                }
            }

            string 条件 = "";
            if (list.Count > 0)
            {
                string sqlQuery = list[0];
                for (int j = 1; j < list.Count; j++)
                {
                    sqlQuery += $" and {list[j]}";
                }
                条件 = $"where {sqlQuery}";
            }
            textBox_sqlQuery.Text = $"set @i:=0;select (@i:= @i + 1) as '序号',时间,连番,车架号,车种,整体结果,整体上下,整体左右,整体旋转,整体长度,整体水平度 from {textBox_database.Text}.cardata {条件} limit {numericUpDownCount.Value}";
        }

        private void buttonGetdataSQL_Click(object sender, EventArgs e)
        {
            if (checkBoxPosition.Checked && textBoxPosition.Text != "")
            {
                List<string> list = new List<string>();
                if (checkBoxTiming.Checked)
                {
                    if (textBoxTimingMin.Text != "")
                    {
                        list.Add($"时间>='{textBoxTimingMin.Text}'");
                    }
                    if (textBoxTimingMax.Text != "")
                    {
                        list.Add($"时间<='{textBoxTimingMax.Text}'");
                    }
                }
                if (checkBoxVinChar.Checked)
                {
                    if (textBoxVinChar.Text != "")
                    {
                        list.Add($"字符{textBoxPosition.Text}='{textBoxVinChar.Text}'");
                    }
                }
                if (checkBoxDefect.Checked)
                {
                    if (textBoxDefect.Text != "")
                    {
                        list.Add($"缺陷{textBoxPosition.Text}='{textBoxDefect.Text}'");
                    }
                }

                string 条件 = "";
                if (list.Count > 0)
                {
                    string sqlQuery = list[0];
                    for (int j = 1; j < list.Count; j++)
                    {
                        sqlQuery += $" and {list[j]}";
                    }
                    条件 = $"where {sqlQuery}";
                }
                textBox_sqlQuery.Text = $"set @i:=0;select (@i:= @i + 1) as '序号',时间,字符{textBoxPosition.Text},字偏上下{textBoxPosition.Text},字偏左右{textBoxPosition.Text}," +
                    $"字偏旋转{textBoxPosition.Text},高低偏差{textBoxPosition.Text},字符间隔{textBoxPosition.Text},深度{textBoxPosition.Text},槽深最小{textBoxPosition.Text},槽深最大{textBoxPosition.Text}," +
                    $"槽宽最小{textBoxPosition.Text},槽宽最大{textBoxPosition.Text},缺陷{textBoxPosition.Text} from {textBox_database.Text}.cardata {条件} limit {numericUpDownCount.Value}";
            }
            else
            {
                textBox_sqlQuery.Text = "";
                List<string> list = new List<string>();
                if (checkBoxTiming.Checked)
                {
                    if (textBoxTimingMin.Text != "")
                    {
                        list.Add($"时间>='{textBoxTimingMin.Text}'");
                    }
                    if (textBoxTimingMax.Text != "")
                    {
                        list.Add($"时间<='{textBoxTimingMax.Text}'");
                    }
                }
                string 时间条件 = "";
                if (list.Count > 0)
                {
                    string sqlQuery = list[0];
                    for (int j = 1; j < list.Count; j++)
                    {
                        sqlQuery += $" and {list[j]}";
                    }
                    时间条件 = $"where {sqlQuery}";
                }
                string 子表 = $"drop table if exists tempTableName;create table tempTableName select * from {textBox_database.Text}.cardata {时间条件};";
                for (int i = 1; i <= 19; i++)
                {
                    list.Clear();
                    if (checkBoxVinChar.Checked)
                    {
                        if (textBoxVinChar.Text != "")
                        {
                            list.Add($"字符{i}='{textBoxVinChar.Text}'");
                        }
                    }
                    if (checkBoxDefect.Checked)
                    {
                        if (textBoxDefect.Text != "")
                        {
                            list.Add($"缺陷{i}='{textBoxDefect.Text}'");
                        }
                    }

                    string 条件 = "";
                    if (list.Count > 0)
                    {
                        string sqlQuery = list[0];
                        for (int j = 1; j < list.Count; j++)
                        {
                            sqlQuery += $" and {list[j]}";
                        }
                        条件 = $"where {sqlQuery}";
                    }
                    string 连接语句 = i > 1 ? " union all " : 子表;
                    textBox_sqlQuery.Text += $"{连接语句}select 时间,'{i}' as 位置,字符{i} as 字符,字偏上下{i} as 字偏上下,字偏左右{i} as 字偏左右,字偏旋转{i} as 字偏旋转,高低偏差{i} as 高低偏差,字符间隔{i} as 字符间隔," +
                        $"深度{i} as 深度,槽深最小{i} as 槽深最小,槽深最大{i} as 槽深最大,槽宽最小{i} as 槽宽最小,槽宽最大{i} as 槽宽最大,缺陷{i} as 缺陷 from tempTableName {条件}";
                }
                textBox_sqlQuery.Text += $" order by 时间 asc limit {numericUpDownCount.Value}";
            }
        }
        private void buttonGetSQL_Click(object sender, EventArgs e)
        {
            List<string> list = new List<string>();
            if (checkBoxTiming.Checked)
            {
                if (textBoxTimingMin.Text != "")
                {
                    list.Add($"t1.时间>='{textBoxTimingMin.Text}'");
                }
                if (textBoxTimingMax.Text != "")
                {
                    list.Add($"t1.时间<='{textBoxTimingMax.Text}'");
                }
            }
            if (checkBoxCarNum.Checked)
            {
                if (textBoxCarNum.Text != "")
                {
                    list.Add($"t1.连番='{textBoxCarNum.Text}'");
                }
            }
            if (checkBoxVIN.Checked)
            {
                if (textBoxVIN.Text != "")
                {
                    list.Add($"t1.车架号='{textBoxVIN.Text}'");
                }
            }
            if (checkBoxCarKind.Checked)
            {
                if (textBoxCarKind.Text != "")
                {
                    list.Add($"t1.车种='{textBoxCarKind.Text}'");
                }
            }
            if (checkBoxResult.Checked)
            {
                if (textBoxResult.Text != "")
                {
                    list.Add($"t1.整体结果='{textBoxResult.Text}'");
                }
            }

            if (checkBoxPosition.Checked)
            {
                if (textBoxPosition.Text != "")
                {
                    list.Add($"t2.位置='{textBoxPosition.Text}'");
                }
            }
            if (checkBoxVinChar.Checked)
            {
                if (textBoxVinChar.Text != "")
                {
                    list.Add($"t2.字符='{textBoxVinChar.Text}'");
                }
            }
            if (checkBoxDefect.Checked)
            {
                if (textBoxDefect.Text != "")
                {
                    list.Add($"t2.缺陷='{textBoxDefect.Text}'");
                }
            }

            if (list.Count > 0)
            {
                string sqlQuery = list[0];
                for (int i = 1; i < list.Count; i++)
                {
                    sqlQuery += $" and {list[i]}";
                }
                textBox_sqlQuery.Text = $"select * from {textBox_database.Text}.vin as t1,{textBox_database.Text}.cardata as t2 where t1.时间=t2.时间 and {sqlQuery}";
            }
            else
            {
                textBox_sqlQuery.Text = $"select * from {textBox_database.Text}.vin as t1,{textBox_database.Text}.cardata as t2 where t1.时间=t2.时间";
            }
        }

        private void buttonTrendline_Click(object sender, EventArgs e)
        {
            try
            {
                int index = dataGridView1.SelectedCells[0].ColumnIndex;
                if (index >= 0)
                {
                    if (!double.TryParse(dataGridView1.SelectedCells[0].Value.ToString(), out _))
                    {
                        MessageBox.Show("非数值类型！");
                        return;
                    }

                    string[] key = new string[dataGridView1.Rows.Count];
                    double[] xs = new double[dataGridView1.Rows.Count];
                    double[] ys = new double[dataGridView1.Rows.Count];
                    //for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    //{
                    //    key[i] = dataGridView1.Rows[i].Cells["timing"].Value.ToString();
                    //    xs[i] = i;
                    //    ys[i] = Convert.ToDouble(dataGridView1.Rows[i].Cells[index].Value);
                    //}
                    Parallel.For(0, dataGridView1.Rows.Count, i =>
                    {
                        if (dataGridView1.Rows[i].Cells[index].Value != DBNull.Value)
                        {
                            key[i] = dataGridView1.Rows[i].Cells["时间"].Value.ToString();
                            xs[i] = i;
                            ys[i] = Convert.ToDouble(dataGridView1.Rows[i].Cells[index].Value);
                        }
                        else
                        {
                            key[i] = "";
                            xs[i] = -1;
                            ys[i] = double.MaxValue;
                        }
                    });
                    var listkey = key.ToList();
                    listkey.RemoveAll(n => { return n == ""; });
                    key = listkey.ToArray();
                    var listxs = xs.ToList();
                    listxs.RemoveAll(n => { return n == -1; });
                    xs = listxs.ToArray();
                    var listys = ys.ToList();
                    listys.RemoveAll(n => { return n == double.MaxValue; });
                    ys = listys.ToArray();

                    new Thread(() =>
                    {
                        ViewForm viewForm = new ViewForm();
                        viewForm.Title = "变化趋势";
                        viewForm.XLabel = "序号";
                        viewForm.YLabel = "数值";
                        viewForm.xs = xs;
                        viewForm.ys = ys;
                        viewForm.key = key;
                        viewForm.xsFormat = "0";
                        viewForm.ysFormat = "0.0000";
                        if (double.TryParse(textBoxC.Text, out double csl))
                        {
                            viewForm.csl = csl;
                        }
                        if (double.TryParse(textBoxUSL.Text, out double usl))
                        {
                            viewForm.usl = usl;
                        }
                        if (double.TryParse(textBoxLSL.Text, out double lsl))
                        {
                            viewForm.lsl = lsl;
                        }
                        viewForm.ShowDialog();
                        viewForm.Dispose();
                    }).Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void buttonScattergram_Click(object sender, EventArgs e)
        {
            try
            {
                int index = dataGridView1.SelectedCells[0].ColumnIndex;
                if (index >= 0)
                {
                    if (!double.TryParse(dataGridView1.SelectedCells[0].Value.ToString(), out _))
                    {
                        MessageBox.Show("非数值类型！");
                        return;
                    }

                    double[] values;

                    ////System.Diagnostics.Stopwatch stopwatch1 = System.Diagnostics.Stopwatch.StartNew();
                    ////if (dataGridView1.Rows.Count < 10000)
                    //{
                    //    List<double> doubles = new List<double>();
                    //    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    //    {
                    //        if (dataGridView1.Rows[i].Cells[index].Value != DBNull.Value)
                    //        {
                    //            doubles.Add(Convert.ToDouble(dataGridView1.Rows[i].Cells[index].Value));
                    //        }
                    //    }
                    //    values = doubles.ToArray();
                    //}
                    ////else
                    ////{
                    ////    int thNum = 1;
                    ////    int n = dataGridView1.Rows.Count / thNum;
                    ////    List<double>[] doubles = new List<double>[thNum];
                    ////    Task[] tasks = new Task[thNum];
                    ////    for (int th = 0; th < thNum; th++)
                    ////    {
                    ////        int t = th;
                    ////        doubles[t] = new List<double>();
                    ////        tasks[t] = Task.Run(() =>
                    ////        {
                    ////            int s = t * n;
                    ////            int end = t < thNum - 1 ? (t + 1) * n : dataGridView1.Rows.Count;
                    ////            for (int i = s; i < end; i++)
                    ////            {
                    ////                if (dataGridView1.Rows[i].Cells[index].Value != DBNull.Value)
                    ////                {
                    ////                    doubles[t].Add(Convert.ToDouble(dataGridView1.Rows[i].Cells[index].Value));
                    ////                }
                    ////            }
                    ////        });
                    ////    }
                    ////    foreach (var item in tasks)
                    ////    {
                    ////        item.Wait();
                    ////    }
                    ////    List<double> lists = new List<double>();
                    ////    for (int th = 0; th < thNum; th++)
                    ////    {
                    ////        lists = lists.Concat(doubles[th]).ToList();
                    ////    }
                    ////    values = lists.ToArray();
                    //////}
                    ////stopwatch1.Stop();

                    //System.Diagnostics.Stopwatch stopwatch2 = System.Diagnostics.Stopwatch.StartNew();
                    values = new double[dataGridView1.Rows.Count];
                    Parallel.For(0, dataGridView1.Rows.Count, i =>
                    {
                        if (dataGridView1.Rows[i].Cells[index].Value != DBNull.Value)
                        {
                            values[i] = Convert.ToDouble(dataGridView1.Rows[i].Cells[index].Value);
                        }
                        else
                        {
                            values[i] = double.MaxValue;
                        }
                    });
                    var list = values.ToList();
                    list.RemoveAll(n => { return n == double.MaxValue; });
                    values = list.ToArray();
                    //stopwatch2.Stop();


                    double max = values.Max();
                    double min = values.Min();
                    int count = 50;
                    double step = (max - min) / count;
                    double halfStep = step / 2;
                    double[] xs = new double[count];
                    for (int i = 0; i < xs.Length; i++)
                    {
                        xs[i] = min + halfStep + step * i;
                    }
                    double[] ys = new double[count];
                    for (int i = 0; i < values.Length; i++)
                    {
                        for (int j = count - 1; j >= 0; j--)
                        {
                            if (values[i] >= xs[j] - halfStep)
                            {
                                ys[j]++;
                                break;
                            }
                        }
                    }
                    new Thread(() =>
                    {
                        ViewForm viewForm = new ViewForm();
                        viewForm.Title = "数值分布";
                        viewForm.XLabel = "数值";
                        viewForm.YLabel = "个数";
                        viewForm.xs = xs;
                        viewForm.ys = ys;
                        viewForm.xsFormat = "0.0000";
                        viewForm.ysFormat = "0";
                        viewForm.ShowDialog();
                        viewForm.Dispose();
                    }).Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void buttonCPK_Click(object sender, EventArgs e)
        {
            try
            {
                int index = dataGridView1.SelectedCells[0].ColumnIndex;
                if (index >= 0)
                {
                    if (!double.TryParse(dataGridView1.SelectedCells[0].Value.ToString(), out _))
                    {
                        MessageBox.Show("非数值类型！");
                        return;
                    }
                    List<double> list = new List<double>();
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        if (dataGridView1.Rows[i].Cells[index].Value != DBNull.Value)
                            list.Add(Convert.ToDouble(dataGridView1.Rows[i].Cells[index].Value));
                    }
                    if (textBoxC.Text != "" && textBoxUSL.Text != "" && textBoxLSL.Text != "")
                    {
                        double avg = list.Average();
                        double c = Convert.ToDouble(textBoxC.Text);
                        double usl = Convert.ToDouble(textBoxUSL.Text);
                        double lsl = Convert.ToDouble(textBoxLSL.Text);
                        double t = usl - lsl;
                        double stdev = Math.Sqrt(list.Sum(n => { return Math.Pow(n - avg, 2); }) / list.Count);
                        double ca = (avg - c) / (t / 2);
                        double cp = t / (6 * stdev);
                        double cpk = cp * (1 - ca);
                        double Ca = Math.Abs(ca);
                        labelCa.Text = ca.ToString("0.00%") + "(" + (Ca <= 0.125 ? "A" : Ca <= 0.25 ? "B" : Ca <= 0.5 ? "C" : "D") + ")";
                        labelCp.Text = cp.ToString("0.000") + "(" + (cp >= 1.67 ? "A+" : cp >= 1.33 ? "A" : cp >= 1 ? "B" : cp >= 0.67 ? "C" : "D") + ")";
                        labelCpk.Text = cpk.ToString("0.000") + "(" + (cpk >= 1.67 ? "A+" : cpk >= 1.33 ? "A" : cpk >= 1 ? "B" : cpk >= 0.67 ? "C" : "D") + ")";
                    }
                    else if (textBoxC.Text != "" && textBoxUSL.Text != "")
                    {
                        double avg = list.Average();
                        double c = Convert.ToDouble(textBoxC.Text);
                        double usl = Convert.ToDouble(textBoxUSL.Text);
                        double stdev = Math.Sqrt(list.Sum(n => { return Math.Pow(n - avg, 2); }) / list.Count);
                        double cp = (usl - avg) / (3 * stdev);
                        labelCa.Text = "无";
                        labelCp.Text = cp.ToString("0.000") + "(" + (cp >= 1.67 ? "A+" : cp >= 1.33 ? "A" : cp >= 1 ? "B" : cp >= 0.67 ? "C" : "D") + ")";
                        labelCpk.Text = "无";
                    }
                    else if (textBoxC.Text != "" && textBoxLSL.Text != "")
                    {
                        double avg = list.Average();
                        double c = Convert.ToDouble(textBoxC.Text);
                        double lsl = Convert.ToDouble(textBoxLSL.Text);
                        double stdev = Math.Sqrt(list.Sum(n => { return Math.Pow(n - avg, 2); }) / list.Count);
                        double cp = (avg - lsl) / (3 * stdev);
                        labelCa.Text = "无";
                        labelCp.Text = cp.ToString("0.000") + "(" + (cp >= 1.67 ? "A+" : cp >= 1.33 ? "A" : cp >= 1 ? "B" : cp >= 0.67 ? "C" : "D") + ")";
                        labelCpk.Text = "无";
                    }
                    else
                    {
                        MessageBox.Show("请填写标准值与公差！");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void labelDay_Click(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            textBoxTimingMax.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
            textBoxTimingMin.Text = now.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss");
            checkBoxTiming.Checked = true;
        }

        private void label7Day_Click(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            textBoxTimingMax.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
            textBoxTimingMin.Text = now.AddDays(-7).ToString("yyyy-MM-dd HH:mm:ss");
            checkBoxTiming.Checked = true;
        }

        private void label30Day_Click(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            textBoxTimingMax.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
            textBoxTimingMin.Text = now.AddMonths(-1).ToString("yyyy-MM-dd HH:mm:ss");
            checkBoxTiming.Checked = true;
        }

        private void sqlForm_Paint(object sender, PaintEventArgs e)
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
