using CommonClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace IOSignal
{
    public partial class FormIoSet : Form
    {
        Opc opc = new Opc();
        public FormIoSet()
        {
            InitializeComponent();
        }

        private void FrmIO_Load(object sender, EventArgs e)
        {
            try
            {
                List<string> plc = new List<string>();
                if (opc.Load())
                {
                    plc.AddRange(opc.OpcItems.Keys.ToArray());
                }
                this.ColumnDIaddress.Items.Clear();
                this.ColumnDIaddress.Items.AddRange(plc.ToArray());
                this.ColumnDOaddress.Items.Clear();
                this.ColumnDOaddress.Items.AddRange(plc.ToArray());

                string[] diNames = Enum.GetNames(new DI().GetType());
                dataGridViewDI.Rows.Clear();
                dataGridViewDI.Rows.Add(diNames.Length);
                for (int i = 0; i < diNames.Length; i++)
                {
                    string ioName = ((DI)i).ToString();
                    dataGridViewDI.Rows[i].Cells[0].Value = ioName;
                    if (opc.IoItems.ContainsKey(ioName))
                    {
                        dataGridViewDI.Rows[i].Cells[1].Value = opc.IoItems[ioName].IO;
                    }
                }

                string[] doNames = Enum.GetNames(new DO().GetType());
                dataGridViewDO.Rows.Clear();
                dataGridViewDO.Rows.Add(doNames.Length);
                for (int i = 0; i < doNames.Length; i++)
                {
                    string ioName = ((DO)i).ToString();
                    dataGridViewDO.Rows[i].Cells[0].Value = ioName;
                    if (opc.IoItems.ContainsKey(ioName))
                    {
                        dataGridViewDO.Rows[i].Cells[1].Value = opc.IoItems[ioName].IO;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                opc.IoItems.Clear();
                for (int i = 0; i < dataGridViewDI.RowCount; i++)
                {
                    if (dataGridViewDI.Rows[i].Cells[1].Value != null)
                    {
                        string key = dataGridViewDI.Rows[i].Cells[0].Value.ToString();
                        opc.IoItems.Add(key, new IoItem(key, dataGridViewDI.Rows[i].Cells[1].Value.ToString()));
                    }
                }
                for (int i = 0; i < dataGridViewDO.RowCount; i++)
                {
                    if (dataGridViewDO.Rows[i].Cells[1].Value != null)
                    {
                        string key = dataGridViewDO.Rows[i].Cells[0].Value.ToString();
                        opc.IoItems.Add(key, new IoItem(key, dataGridViewDO.Rows[i].Cells[1].Value.ToString()));
                    }
                }
                if (opc.IoItems.Count < dataGridViewDI.RowCount + dataGridViewDO.RowCount)
                {
                    if (DialogResult.Yes != MessageBox.Show("存在信号未分配，是否保存？", "提示", MessageBoxButtons.YesNo))
                    {
                        return;
                    }
                }

                //FormPassword formPassword = new FormPassword();
                //DialogResult password = formPassword.ShowDialog();
                //if (password != DialogResult.OK)
                //{
                //    return; ;//没有输入正确密码，跳走
                //}

                if (!opc.Save())
                {
                    MessageBox.Show("保存失败！");
                    return;
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void dataGridViewDI_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridView dataGridView = (DataGridView)sender;
                if (dataGridView.Rows[e.RowIndex].Cells[1].Value == null)
                {
                    return;
                }
                string name = dataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
                for (int i = 0; i < dataGridViewDI.RowCount; i++)
                {
                    if (dataGridViewDI.Rows[i].Cells[1].Value != null && dataGridViewDI.Rows[i].Cells[1].Value.ToString() == name && e.RowIndex != i)
                    {
                        MessageBox.Show("此项已分配，请选择其它项或清除此项已有分配！");
                        dataGridView.Rows[e.RowIndex].Cells[1].Value = null;
                    }
                }
                for (int i = 0; i < dataGridViewDO.RowCount; i++)
                {
                    if (dataGridViewDO.Rows[i].Cells[1].Value != null && dataGridViewDO.Rows[i].Cells[1].Value.ToString() == name)
                    {
                        MessageBox.Show("此项已分配，请选择其它项或清除此项已有分配！");
                        dataGridView.Rows[e.RowIndex].Cells[1].Value = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridViewDO_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridView dataGridView = (DataGridView)sender;
                if (dataGridView.Rows[e.RowIndex].Cells[1].Value == null)
                {
                    return;
                }
                string name = dataGridView.Rows[e.RowIndex].Cells[1].Value.ToString();
                for (int i = 0; i < dataGridViewDI.RowCount; i++)
                {
                    if (dataGridViewDI.Rows[i].Cells[1].Value != null && dataGridViewDI.Rows[i].Cells[1].Value.ToString() == name)
                    {
                        MessageBox.Show("此项已分配，请选择其它项或清除此项已有分配！");
                        dataGridView.Rows[e.RowIndex].Cells[1].Value = null;
                    }
                }
                for (int i = 0; i < dataGridViewDO.RowCount; i++)
                {
                    if (dataGridViewDO.Rows[i].Cells[1].Value != null && dataGridViewDO.Rows[i].Cells[1].Value.ToString() == name && e.RowIndex != i)
                    {
                        MessageBox.Show("此项已分配，请选择其它项或清除此项已有分配！");
                        dataGridView.Rows[e.RowIndex].Cells[1].Value = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void FormIoSet_Paint(object sender, PaintEventArgs e)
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
