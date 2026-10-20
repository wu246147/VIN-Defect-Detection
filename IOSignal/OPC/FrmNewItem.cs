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

namespace IOSignal
{
    public partial class FrmNewItem : Form
    {
        public string DeviceName;
        public string GroupName;
        public string[] RegisterNames;
        public FrmNewItem()
        {
            InitializeComponent();
        }

        private void FrmNewItem_Load(object sender, EventArgs e)
        {
            try
            {
                cmbDeviceName.Text = DeviceName;
                cmbGroupName.Text = GroupName;
            }
            catch (Exception ex) { File.AppendAllText("Error.log", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss  ") + ex.ToString() + "\r\n\r\n"); }

        }

        private void cmbDeviceName_DropDown(object sender, EventArgs e)
        {
            cmbDeviceName.Items.Clear();
            int num = 8;
            string[] deviceNames = new string[num];
            for (int i = 0; i < num; i++)
            {
                deviceNames[i] = "Device" + i.ToString();
            }
            cmbDeviceName.Items.AddRange(deviceNames);
        }

        private void cmbRegisterType_DropDown(object sender, EventArgs e)
        {
            cmbRegisterType.Items.Clear();
            cmbRegisterType.Items.AddRange(new string[] { "C", "D", "M", "S", "T", "X", "Y" });
        }
        int startNumber = -1;
        private void cmbRegisterStartNumber_Leave(object sender, EventArgs e)
        {
            string str = cmbRegisterStartNumber.Text;
            if (str == "") return;
            try
            {
                startNumber = Convert.ToInt32(cmbRegisterStartNumber.Text, radioButton8.Checked ? 8 : radioButton16.Checked ? 16 : 10);
                cmbRegisterStartNumber.Text = cmbRegisterStartNumber.Text.ToUpper();
            }
            catch (Exception ex)
            {
                startNumber = -1;
                MessageBox.Show("格式错误，错误信息如下：\n\r" + ex.Message);
                cmbRegisterStartNumber.Text = str;
                cmbRegisterStartNumber.Focus();
            }
        }
        private void numNewItemNumber_ValueChanged(object sender, EventArgs e)
        {
            if (startNumber != -1)
            {
                cmbRegisterEndNumber.Text = Convert.ToString(startNumber + (int)numNewItemNumber.Value - 1, radioButton8.Checked ? 8 : radioButton16.Checked ? 16 : 10).ToUpper();
            }
        }
        int endNumber;
        private void cmbRegisterEndNumber_Leave(object sender, EventArgs e)
        {
            string str = cmbRegisterEndNumber.Text;
            if (str == "") return;
            try
            {
                endNumber = Convert.ToInt32(cmbRegisterEndNumber.Text, radioButton8.Checked ? 8 : radioButton16.Checked ? 16 : 10);
                numNewItemNumber.Value = endNumber - startNumber + 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("格式错误，错误信息如下：\n\r" + ex.Message);
                cmbRegisterEndNumber.Text = str;
                cmbRegisterEndNumber.Focus();
            }
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbDeviceName.Text == "")
            {
                MessageBox.Show("设备名不能为空！");
                cmbDeviceName.Focus();
                return;
            }
            if (cmbGroupName.Text == "")
            {
                MessageBox.Show("组名不能为空！");
                cmbGroupName.Focus();
                return;
            }
            if (cmbRegisterType.Text == "")
            {
                MessageBox.Show("器件种类不能为空！");
                cmbRegisterType.Focus();
                return;
            }
            if (cmbRegisterStartNumber.Text == "")
            {
                MessageBox.Show("起始编号不能为空！");
                cmbRegisterStartNumber.Focus();
                return;
            }
            //if (cmbRegisterEndNumber.Text == "")
            //{
            //    MessageBox.Show("终止编号不能为空！");
            //    cmbRegisterEndNumber.Focus();
            //    return;
            //}
            this.DeviceName = cmbDeviceName.Text;
            this.GroupName = cmbGroupName.Text;
            RegisterNames = new string[(int)numNewItemNumber.Value];
            for (int i = 0; i < numNewItemNumber.Value; i++)
            {
                RegisterNames[i] = DeviceName + "." + cmbRegisterType.Text + Convert.ToString(startNumber + i, radioButton8.Checked ? 8 : radioButton16.Checked ? 16 : 10).ToUpper();
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void FrmNewItem_Paint(object sender, PaintEventArgs e)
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
