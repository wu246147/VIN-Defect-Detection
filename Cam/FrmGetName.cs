using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Camera
{
    public partial class FrmGetName : Form
    {
        public string Value;
        public string[] CheckName;
        public string CopyName = string.Empty;
        public FrmGetName()
        {
            InitializeComponent();
        }

        private void FrmAddValue_Load(object sender, EventArgs e)
        {
            txtItemValue.Text = this.Value;
            if (CheckName != null && CheckName.Length > 0)
            {
                comboBoxParamName.Items.AddRange(CheckName);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtItemValue.Text.Trim() == string.Empty)
            {
                MessageBox.Show("名称为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (CheckName != null)
            {
                foreach (var item in CheckName)
                {
                    if (txtItemValue.Text.Trim() == item)
                    {
                        MessageBox.Show("名称重复！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            //int index = txtItemValue.Text.IndexOfAny(Path.GetInvalidFileNameChars());
            //if (index != -1)
            //{
            //    MessageBox.Show("名称不合法！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            if (checkBoxCopy.Checked)
            {
                CopyName = comboBoxParamName.Text;
            }
            this.Value = txtItemValue.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void FrmGetName_Paint(object sender, PaintEventArgs e)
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
