using IOSignal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VIN_Defect_Detection
{
    public partial class FormSet : Form
    {
        public FormSet()
        {
            InitializeComponent();
        }

        private void FormSet_Load(object sender, EventArgs e)
        {
            #region 3D相机选择
            if (Reg.IsRegeditExit("CamName"))
            {
                string camName = Reg.GetRegistData("CamName");
                if (camName == "SSZN")
                {
                    radioButton_RAIVAS.Checked = true;
                }
                else if (camName == "KEYENCE")
                {
                    radioButton_KEYENCE.Checked = true;
                }
                else if (camName == "SICK")
                {
                    radioButton_SICK.Checked = true;
                }
                else if (camName == "HIK")
                {
                    radioButton_HIK.Checked = true;
                }
                else if (camName == "LMI")
                {
                    radioButton_LMI.Checked = true;
                }
                else
                {
                    radioButton_RAIVAS.Checked = true;
                }
            }
            else
            {
                radioButton_RAIVAS.Checked = true;
            }
            #endregion

            #region 通信接口选择
            if (Reg.IsRegeditExit("IOName"))
            {
                string IOName = Reg.GetRegistData("IOName");
                if (IOName == IONameEnum.OPC.ToString())
                {
                    radioButton_OPC.Checked = true;
                }
                else if (IOName == IONameEnum.S7.ToString())
                {
                    radioButton_S7.Checked = true;
                }
                else if (IOName == IONameEnum.TCP.ToString())
                {
                    radioButton_TCP.Checked = true;
                }
                else if (IOName == IONameEnum.SharedMemory.ToString())
                {
                    radioButton_SharedMemory.Checked = true;
                }
                else if (IOName == IONameEnum.OmronPlc.ToString())
                {
                    radioButton_OmronPlc.Checked = true;
                }
                else if (IOName == IONameEnum.MelsecPlc.ToString())
                {
                    radioButton_MelsecPlc.Checked = true;
                }
                else
                {
                    //radioButton_OPC.Checked = true;
                    radioButton_SharedMemory.Checked = true;
                }
            }
            else
            {
                //radioButton_OPC.Checked = true;
                radioButton_SharedMemory.Checked = true;
            }
            #endregion

            #region VIN补全
            if (Reg.IsRegeditExit("Enabled_VIN_Prdfix"))
            {
                checkBoxVIN前缀.Checked = Reg.GetRegistData("Enabled_VIN_Prdfix") == "1";
            }
            if (Reg.IsRegeditExit("VIN_Prdfix"))
            {
                textBoxVIN前缀.Text = Reg.GetRegistData("VIN_Prdfix");
            }
            if (Reg.IsRegeditExit("Enabled_VIN_postfix"))
            {
                checkBoxVIN后缀.Checked = Reg.GetRegistData("Enabled_VIN_postfix") == "1";
            }
            if (Reg.IsRegeditExit("VIN_postfix"))
            {
                textBoxVIN后缀.Text = Reg.GetRegistData("VIN_postfix");
            }
            if (Reg.IsRegeditExit("VIN_length"))
            {
                if (int.TryParse(Reg.GetRegistData("VIN_length"), out int length))
                {
                    numericUpDownVIN长度.Value = length;
                }
            }
            #endregion

            #region 其他配置
            if (Reg.IsRegeditExit("AllowMultiple"))
            {
                checkBox_AllowMultiple.Checked = Reg.GetRegistData("AllowMultiple") == "1";
            }
            if (Reg.GetStartUp(out bool isStartUp))
            {
                checkBox_StartUp.Checked = isStartUp;
            }
            if (Reg.IsRegeditExit("AutoRun"))
            {
                checkBox_AutoRun.Checked = Reg.GetRegistData("AutoRun") == "1";
            }
            else
            {
                checkBox_AutoRun.Checked = true;
            }
            if (Reg.IsRegeditExit("Enabled2DCam"))
            {
                checkBox_Enabled2DCam.Checked = Reg.GetRegistData("Enabled2DCam") == "1";
            }
            if (Reg.IsRegeditExit("EnabledWidthCheck"))
            {
                checkBox_EnabledWidthCheck.Checked = Reg.GetRegistData("EnabledWidthCheck") == "1";
            }
            if (Reg.IsRegeditExit("EnabledDepthCheck"))
            {
                checkBox_EnabledDepthCheck.Checked = Reg.GetRegistData("EnabledDepthCheck") == "1";
            }
            if (Reg.IsRegeditExit("LDP"))
            {
                checkBox_LDP.Checked = Reg.GetRegistData("LDP") == "1";
            }
            #endregion
        }

        private void FormSet_Paint(object sender, PaintEventArgs e)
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

        public string CamName = "RAIVAS";
        public IONameEnum IOName = IONameEnum.OPC;
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                //可能需要管理员权限

                #region 3D相机选择
                if (radioButton_RAIVAS.Checked)
                {
                    CamName = "RAIVAS";
                }
                else if (radioButton_KEYENCE.Checked)
                {
                    CamName = "KEYENCE";
                }
                else if (radioButton_SICK.Checked)
                {
                    CamName = "SICK";
                }
                else if (radioButton_HIK.Checked)
                {
                    CamName = "HIK";
                }
                else if (radioButton_LMI.Checked)
                {
                    CamName = "LMI";
                }
                else
                {
                    CamName = "RAIVAS";
                }
                Reg.WTRegedit("CamName", CamName);
                #endregion

                #region 通信接口选择
                if (radioButton_OPC.Checked)
                {
                    IOName = IONameEnum.OPC;
                }
                else if (radioButton_S7.Checked)
                {
                    IOName = IONameEnum.S7;
                }
                else if (radioButton_TCP.Checked)
                {
                    IOName = IONameEnum.TCP;
                }
                else if (radioButton_SharedMemory.Checked)
                {
                    IOName = IONameEnum.SharedMemory;
                }
                else if (radioButton_OmronPlc.Checked)
                {
                    IOName = IONameEnum.OmronPlc;
                }
                else if (radioButton_ToyotaPlc.Checked)
                {
                    IOName = IONameEnum.ToyotaPlc;
                }
                else if (radioButton_MelsecPlc.Checked)
                {
                    IOName = IONameEnum.MelsecPlc;
                }
                else
                {
                    IOName = IONameEnum.OPC;
                }
                Reg.WTRegedit("IOName", IOName.ToString());
                #endregion

                #region VIN补全
                Reg.WTRegedit("Enabled_VIN_Prdfix", checkBoxVIN前缀.Checked ? "1" : "0");
                Reg.WTRegedit("VIN_Prdfix", textBoxVIN前缀.Text);
                Reg.WTRegedit("Enabled_VIN_postfix", checkBoxVIN后缀.Checked ? "1" : "0");
                Reg.WTRegedit("VIN_postfix", textBoxVIN后缀.Text);
                Reg.WTRegedit("VIN_length", numericUpDownVIN长度.Value.ToString());
                #endregion

                #region 其他配置
                Reg.WTRegedit("AllowMultiple", checkBox_AllowMultiple.Checked ? "1" : "0");
                if (!Reg.SetStartUp(checkBox_StartUp.Checked))
                {
                    MessageBox.Show("软件开机自启写入失败，请用管理员身份运行软件后重试！");
                    return;
                }
                Reg.WTRegedit("AutoRun", checkBox_AutoRun.Checked ? "1" : "0");
                Reg.WTRegedit("Enabled2DCam", checkBox_Enabled2DCam.Checked ? "1" : "0");
                Reg.WTRegedit("EnabledWidthCheck", checkBox_EnabledWidthCheck.Checked ? "1" : "0");
                Reg.WTRegedit("EnabledDepthCheck", checkBox_EnabledDepthCheck.Checked ? "1" : "0");
                Reg.WTRegedit("LDP", checkBox_LDP.Checked ? "1" : "0");
                #endregion

                MessageBox.Show("写入成功！");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("写入失败，请用管理员身份运行软件后重试！");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
