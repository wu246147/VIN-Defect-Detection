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
    public partial class FrmAddValue : Form
    {
        public string Value;
        public FrmAddValue()
        {
            InitializeComponent();
        }

        private void FrmAddValue_Load(object sender, EventArgs e)
        {
            txtItemValue.Text = this.Value;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if(txtItemValue.Text == string.Empty)
            {
                MessageBox.Show("未添加项值！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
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

        private void FrmAddValue_Paint(object sender, PaintEventArgs e)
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
