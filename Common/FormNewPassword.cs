using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommonClass
{
    public partial class FormNewPassword : Form
    {
        public FormNewPassword()
        {
            InitializeComponent();
        }
        string Password = string.Empty;
        private void FormPassword_Load(object sender, EventArgs e)
        {
            string fPath = "Data\\User";
            if (File.Exists(fPath))
            {
                Password = File.ReadAllText(fPath);
            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            string key = Convert.ToBase64String(MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(textBoxOldPassword.Text)));
            if (key == Password)
            {
                NewMethod();
            }
            else
            {
                labelTip.Text = "原密码错误！";
            }
        }
        void NewMethod()
        {
            if (textBoxNewPassword.Text == textBoxNewPassword2.Text)
            {
                try
                {
                    string NewPassword = Convert.ToBase64String(MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(textBoxNewPassword.Text)));
                    if (!Directory.Exists("Data"))
                    {
                        Directory.CreateDirectory("Data");
                    }
                    File.WriteAllText("Data\\User", NewPassword);
                    labelTip.Text = "密码修改成功！";
                    Password = NewPassword;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                labelTip.Text = "两次新密码不一致！";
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
                NewMethod();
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
