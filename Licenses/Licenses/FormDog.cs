using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Licenses
{
    public partial class FormDog : Form
    {
        public FormDog()
        {
            InitializeComponent();
        }

        private void buttonGetInfo_Click(object sender, EventArgs e)
        {
            DogClass.GetInfo(777, out string msg);
            ShowLog(msg);
        }

        private void buttonC2V_Click(object sender, EventArgs e)
        {
            if (DogClass.GetC2V(out string c2v) && c2v.Length != 0)
            {
                //ShowLog(c2v);
                ShowLog("获取成功，选择保存路径");
                // create an "Save As" dialog instance.
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Title = "Save Generated Status Information As";
                saveDialog.Filter = "Customer To Vendor Files (*.c2v)|*.c2v|All Files (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.DefaultExt = "c2v";
                saveDialog.FileName = "Dog_RAIVAS.c2v";

                if (DialogResult.OK != saveDialog.ShowDialog()) return;

                try
                {
                    // save the info in a file
                    using (Stream stream = saveDialog.OpenFile())
                    using (StreamWriter writer = new StreamWriter(stream))
                    {
                        writer.Write(c2v);
                    }
                    ShowLog("保存成功！保存路径："+ saveDialog.FileName);
                }
                catch (Exception ex)
                {
                    ShowLog("保存失败：" + ex.Message);
                }
            }
            else
            {
                ShowLog("获取失败：" + c2v);
            }
        }

        private void buttonV2C_Click(object sender, EventArgs e)
        {
            // create an instance of the "File Open" dialog
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Title = "Open SuperDog Update File";
            openDialog.Filter = "Vendor To Customer Files (*.v2c)|*.v2c|All Files (*.*)|*.*";
            openDialog.FilterIndex = 1;
            openDialog.DefaultExt = "v2c";

            if (DialogResult.OK != openDialog.ShowDialog())
                return;

            string update = string.Empty;
            try
            {
                // open the file and read its contents
                using (Stream stream = openDialog.OpenFile())
                using (StreamReader reader = new StreamReader(stream))
                {
                    char[] chars = new char[stream.Length];
                    reader.Read(chars, 0, chars.Length);
                    update = new string(chars);
                }
            }
            catch (Exception ex)
            {
                ShowLog("加载失败：" + ex.Message);
                return;
            }

            if (DogClass.UpdateV2C(update, out string info))
            {
                ShowLog("升级成功：" + info);
            }
            else
            {
                ShowLog("升级失败：" + info);
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textLog.Clear();
        }

        void ShowLog(string msg)
        {
            textLog.Text += "[" + DateTime.Now.TimeOfDay.ToString() + "]" + msg + "\r\n";
            textLog.SelectionStart = textLog.Text.Length;
        }

        private void FormDog_Paint(object sender, PaintEventArgs e)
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
