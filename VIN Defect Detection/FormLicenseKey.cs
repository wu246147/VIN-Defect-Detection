using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace VIN_Defect_Detection
{
    public partial class FormLicenseKey : Form
    {
        LicenseKey lk = new LicenseKey();
        public FormLicenseKey()
        {
            InitializeComponent();
        }

        private void buttonIn_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == lk.GetID(textBox1.Text))
            {
                try
                {
                    lk.SaveLicenseKey(textBox2.Text);
                    //Reg.WTRegedit("OnlyOne", null);
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("注册失败，请用管理员身份运行软件后重试！");
                }
            }
            else
            {
                //lk.SaveLicenseKey(lk.GetID(textBox1.Text));
                MessageBox.Show("注册码错误！");
            }
        }

        private void buttonOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormLicenense_Load(object sender, EventArgs e)
        {
            textBox1.Text = lk.GetSN();
        }

        private void FormLicenseKey_Paint(object sender, PaintEventArgs e)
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

    public class LicenseKey
    {
        public bool IsTrue()
        {
            if (Reg.IsRegeditExit("License")) 
            {
                string saveID = Reg.GetRegistData("License");
                string ID = GetID(GetSN());

                if (!string.IsNullOrEmpty(saveID) && saveID == ID)
                {
                    return true;
                }
            }

            FormLicenseKey fk = new FormLicenseKey();
            if (fk.ShowDialog() == DialogResult.OK)
            {
                return true;
            }
            return false;
        }

        public void SaveLicenseKey(string id)
        {
            Reg.WTRegedit("License", id);
        }
        public string GetID(string sn)
        {
            return StrToMD5(sn + "linjiongnan");
        }

        public string GetSN()
        {
            string str = GetCpuid() + GetSystemDiskSerialNumber()  + GetSystemDiskVolumeNumber();
            return StrToMD5(str);
        }

        string StrToMD5(string str)
        {
            MD5 md5 = MD5.Create();
            byte[] buffer = Encoding.Default.GetBytes(str);
            //开始加密 返回加密好的字节数组
            byte[] bufferMd5 = md5.ComputeHash(buffer);
            md5.Dispose();
            ////转成字符串
            //string result = Convert.ToBase64String(bufferMd5);//Encoding.Default.GetString(bufferMd5);
            //return result;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bufferMd5.Length; i++)
            {
                sb.Append(bufferMd5[i].ToString("x2"));//x:表示将十进制转换为16进制
            }
            return sb.ToString();
        }

        /// <summary>
        /// 获得CPU编号"BFEBFBFF000306A9"
        /// </summary>
        /// <returns></returns>
        string GetCpuid()
        {
            var cpuid = string.Empty;
            var mc = new ManagementClass("Win32_Processor");
            var moc = mc.GetInstances();
            foreach (var o in moc)
            {
                var mo = (ManagementObject)o;
                cpuid = mo.Properties["ProcessorId"].Value.ToString();
            }
            return cpuid;
        }
        //获取系统所在盘符的序列号
        public static string GetSystemDiskVolumeNumber()
        {
            ManagementClass mc = new ManagementClass("Win32_OperatingSystem");
            ManagementObjectCollection moc = mc.GetInstances();
            string pan = string.Empty;
            foreach (var mo in moc)
            {
                pan = mo.Properties["SystemDrive"].Value?.ToString();
            }
            string VSN = string.Empty;
            if (!string.IsNullOrEmpty(pan))
            {
                ManagementObject disk = new ManagementObject("win32_logicaldisk.deviceid=\"" + pan + "\"");
                disk.Get();
                VSN = disk.GetPropertyValue("VolumeSerialNumber").ToString();
            }
            return VSN;
        }
        //获取系统所在硬盘的序列号
        public static string GetSystemDiskSerialNumber()
        {
            ManagementClass cimObject = new ManagementClass("Win32_PhysicalMedia");
            ManagementObjectCollection moc = cimObject.GetInstances();
            Dictionary<string, string> dict = new Dictionary<string, string>();
            foreach (ManagementObject mo in moc)
            {
                string tag = mo.Properties["Tag"].Value.ToString().ToLower().Trim();
                string hdId = (string)mo.Properties["SerialNumber"].Value ?? string.Empty;
                hdId = hdId.Trim();
                dict.Add(tag, hdId);
            }
            cimObject = new ManagementClass("Win32_OperatingSystem");
            moc = cimObject.GetInstances();
            string currentSysRunDisk = string.Empty;
            foreach (ManagementObject mo in moc)
            {
                currentSysRunDisk = System.Text.RegularExpressions.Regex.Match(mo.Properties["Name"].Value.ToString().ToLower(), @"harddisk\d+").Value;
            }
            var results = dict.Where(x => System.Text.RegularExpressions.Regex.IsMatch(x.Key, @"physicaldrive" + System.Text.RegularExpressions.Regex.Match(currentSysRunDisk, @"\d+$").Value));
            if (results.Any()) return results.ElementAt(0).Value;
            return "";
        }
    }
}
