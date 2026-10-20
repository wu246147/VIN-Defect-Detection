using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QueryResults
{
    public partial class FormQuery : Form
    {
        public FormQuery()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateDataGridViewTextBox();
        }
        private void CreateDataGridViewTextBox()
        {
            for (int i = 1; i <= 19; i++)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.HeaderText = i.ToString();
                column.Width = 41;
                column.DefaultCellStyle.Font = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
                column.CellTemplate.Style.ForeColor = Color.Black;
                column.CellTemplate.Style.BackColor = Color.White;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridViewResult.Columns.Add(column);
            }

            string[] titles = new string[] { "字符内容:", "字偏(上下):", "字偏(左右):", "字偏(旋转):", "字符间隔:", "字符深度:", "字符缺陷:", "整体(上下)", "整体(左右)" };
            for (int i = 0; i < titles.Length; i++)
            {
                int j = dataGridViewResult.Rows.Add();
                dataGridViewResult.Rows[j].HeaderCell.Value = titles[i];
                dataGridViewResult.Rows[j].HeaderCell.Style.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
                dataGridViewResult.Rows[j].Height = 21;
            }
        }
        List<string> list = new List<string>();
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            list.Clear();
            listBox1.Items.Clear();
            string day = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string path = "Data\\Result\\" + day + ".csv";
            if (File.Exists(path))
            {
                try
                {
                    using (StreamReader reader = new StreamReader(path))
                    {
                        while (!reader.EndOfStream)
                        {
                            string str = reader.ReadLine();
                            if (str.Trim() != "")
                            {
                                list.Add(str);
                            }
                        }
                    }
                    for (int i = 0; i < list.Count; i++)
                    {
                        string str = "";
                        try
                        {
                            string[] strs = list[i].Split(',');
                            str = strs[0];
                            str += " " + strs[1];
                            str += " " + strs[2];
                            str += " " + strs[3];
                        }
                        catch { }
                        listBox1.Items.Add(str);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                int index = listBox1.SelectedIndex;
                string[] strs = list[index].Split(',');

                try
                {
                    for (int i = 0; i < 19; i++)
                    {
                        dataGridViewResult.Rows[0].Cells[i].Value = strs[4 + (i * 7)];//内容
                        //dataGridViewResult.Rows[0].Cells[i].Style.BackColor = Color.Red;

                        dataGridViewResult.Rows[1].Cells[i].Value = strs[5 + (i * 7)];//上下
                        //if (!result.X[i]) dataGridViewResult.Rows[1].Cells[i].Style.BackColor = Color.Red;

                        dataGridViewResult.Rows[2].Cells[i].Value = strs[6 + (i * 7)];//左右
                        //if (!result.Y[i]) dataGridViewResult.Rows[2].Cells[i].Style.BackColor = Color.Red;

                        dataGridViewResult.Rows[3].Cells[i].Value = strs[7 + (i * 7)];//角度
                        //if (!result.Angle[i]) dataGridViewResult.Rows[3].Cells[i].Style.BackColor = Color.Red;

                        dataGridViewResult.Rows[4].Cells[i].Value = strs[8 + (i * 7)];//间距

                        dataGridViewResult.Rows[5].Cells[i].Value = strs[9 + (i * 7)];//深度
                        //if (!result.Depth[i]) dataGridViewResult.Rows[5].Cells[i].Style.BackColor = Color.Red;

                        dataGridViewResult.Rows[6].Cells[i].Value = strs[10 + (i * 7)] == "True" ? "OK" : "NG";//缺陷
                        //if (!result.DefectResult[i]) dataGridViewResult.Rows[6].Cells[i].Style.BackColor = Color.Red;
                    }
                    if (strs.Length >= 139)
                    {
                        dataGridViewResult.Rows[7].Cells[0].Value = strs[137];//整体上下
                        dataGridViewResult.Rows[8].Cells[0].Value = strs[138];//整体左右
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                dataGridViewResult.CurrentCell = null;
            }
        }
    }
}
