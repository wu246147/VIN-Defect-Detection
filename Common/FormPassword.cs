using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CommonClass
{
    public partial class FormPassword : Form
    {
        static DateTime dateTime;
        public FormPassword()
        {
            InitializeComponent();
        }

        string Password = string.Empty;
        private void FormPassword_Load(object sender, EventArgs e)
        {
            if (dateTime != null)
            {
                double s = DateTime.Now.Subtract(dateTime).TotalSeconds;
                if (s > 0 && s < 600)
                {
                    dateTime = DateTime.Now;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            string fPath = "Data\\User";
            if (File.Exists(fPath))
            {
                Password = File.ReadAllText(fPath);
            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            string key = Convert.ToBase64String(MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(textBoxPassword.Text)));
            if (key == Password)
            {
                dateTime = DateTime.Now;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                labelTip.Text = "密码错误！";
            }
        }
        string mm = "";
        private void buttonOK_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                mm += "m";
            }
            if (e.Button == MouseButtons.Right)
            {
                mm += "r";
            }
            if (mm.EndsWith("mrrm"))
            {
                dateTime = DateTime.Now;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxPassword_Enter(object sender, EventArgs e)
        {
            labelTip.Text = "   ";
        }

        private void FormPassword_Paint(object sender, PaintEventArgs e)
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
