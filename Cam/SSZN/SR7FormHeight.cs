using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Camera
{
    public partial class SR7FormHeight : Form
    {
        SR7Cam cam;
        public SR7FormHeight(SR7Cam cam)
        {
            this.cam = cam;
            InitializeComponent();
            cam.Load();
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            if (cam.Open())
            {
                buttonClose.Enabled = true;
                buttonOpen.Enabled = false;
            }
            else
            {
                MessageBox.Show(cam.ErrMsg);
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            if (cam.Close())
            {
                buttonOpen.Enabled = true;
                buttonClose.Enabled = false;
            }
            else
            {
                MessageBox.Show(cam.ErrMsg);
            }
        }

        private void buttonChange_Click(object sender, EventArgs e)
        {
            if (!cam.ChangeProgram((int)numericUpDownNo.Value))
            {
                MessageBox.Show("切换失败" + cam.ErrMsg);
            }
        }

        private void buttonGetOnce_Click(object sender, EventArgs e)
        {
            chart1.Series[0].Points.Clear();

            if (!cam.ChangeProgram((int)numericUpDownNo.Value))
            {
                MessageBox.Show("切换失败" + cam.ErrMsg);
                return;
            }
            Thread.Sleep((int)numericUpDownTime.Value);
            if (!cam.GetSingleProfile(out int[] CamHeightData))
            {
                MessageBox.Show("轮廓获取失败:" + cam.ErrMsg);
            }
            else
            {
                double[] doubles = new double[CamHeightData.Length];
                for (int i = 0; i < doubles.Length; i++)
                {
                    doubles[i] = CamHeightData[i] > -21 ? CamHeightData[i] : -21;
                    //numericUpDownTime.Invoke(new Action(() =>
                    //{
                    chart1.Series[0].Points.AddXY(i, doubles[i]);
                    //}));
                }
                if (cam.GetHeight(CamHeightData, (double)numericUpDownLeft.Value, (double)numericUpDownRight.Value, out double Height))
                {
                    labelHeight.Text = Height.ToString("0.000");
                }
                else
                {
                    MessageBox.Show("轮廓计算失败:" + cam.ErrMsg);
                    labelHeight.Text = "--";
                }
            }
        }
    }
}
