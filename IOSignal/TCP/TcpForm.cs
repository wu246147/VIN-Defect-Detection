using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IOSignal
{
    public partial class TcpForm : Form
    {
        List<Label> diLabels = new List<Label>();
        List<Label> doLabels = new List<Label>();

        List<TextBox> diTextBoxs = new List<TextBox>();
        List<TextBox> doTextBoxs = new List<TextBox>();

        readonly Tcp tcp = null;

        public TcpForm(Tcp tcp)
        {
            this.tcp = tcp;

            InitializeComponent();
        }


        private void TcpForm_Load(object sender, EventArgs e)
        {
            // 打开设置窗口时，正在使用的连接参数优先，避免覆盖运行中的模式和地址。
            if (!tcp.IsOpen && !tcp.IsListening)
            {
                tcp.Load();
            }
            if (string.Equals(tcp.param.type, "Server", StringComparison.OrdinalIgnoreCase))
            {
                radioButton1.Checked = true;
            }
            else
            {
                radioButton2.Checked = true;
            }
            comboBoxIP.Text = tcp.param.ip;
            numericUpDownCom.Value = tcp.param.com;

            UpdateModeText();
            radioButton1.CheckedChanged += ModeChanged;
            radioButton2.CheckedChanged += ModeChanged;
            comboBoxIP.TextChanged += UpData;
            numericUpDownCom.ValueChanged += UpData;
        }

        private void ModeChanged(object sender, EventArgs e)
        {
            // 两个单选按钮会先后触发事件，只处理新选中的模式。
            if (((RadioButton)sender).Checked)
            {
                UpData(sender, e);
            }
        }

        /// <summary>
        /// 服务器填写本机监听地址，客户端填写远端地址，并显示对应的开关操作。
        /// </summary>
        private void UpdateModeText()
        {
            bool isServer = radioButton1.Checked;
            button_TcpOpen.Text = isServer ? "开始监听" : "连接";
            button_TcpClose.Text = isServer ? "停止监听" : "断开";
            label1.Text = isServer ? "本机:" : "远端:";
            label2.Text = "端口:";
        }

        bool isAlter = false;
        private void UpData(object sender, EventArgs e)
        {
            isAlter = true;

            // 模式或地址变更后关闭原连接，下次打开时按新参数建立连接。
            if (tcp.IsOpen || tcp.IsListening)
            {
                tcp.Close();
                ShowText("通讯参数已修改，原连接和监听已关闭，请重新连接或开始监听");
            }
            tcp.param.type = radioButton1.Checked ? "Server" : "Client";
            tcp.param.ip = comboBoxIP.Text;
            tcp.param.com = (int)numericUpDownCom.Value;
            UpdateModeText();
        }


        private void TcpForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isAlter)
            {
                DialogResult dialogResult = MessageBox.Show("是否保存参数？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (!tcp.Save())
                    {
                        MessageBox.Show("保存失败:" + tcp.ErrMsg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        e.Cancel = true;
                        return;
                    }
                    else
                    {
                        isAlter = false;
                    }
                }
                else if (dialogResult == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }
        }

        private void button_TcpOpen_Click(object sender, EventArgs e)
        {
            // 无客户端接入时IsOpen为false，但已经启动的服务器无需重复监听。
            if (!tcp.IsOpen && !tcp.IsListening)
            {
                if (tcp.Open())
                {
                    tcp.reserveInfoSignal += ShowText;
                    tcp.sendInfoSignal += ShowText;
                    ShowText(radioButton1.Checked ? "已开始监听，等待客户端连接" : "连接成功");
                }
                else
                {
                    ShowText((radioButton1.Checked ? "监听失败:" : "连接失败:") + tcp.ErrMsg);
                }
            }
            else
            {
                ShowText(tcp.IsOpen ? "已连接" : "正在监听，等待客户端连接");
            }
        }

        private void button_TcpClose_Click(object sender, EventArgs e)
        {
            tcp.Close();
            tcp.reserveInfoSignal -= ShowText;
            tcp.sendInfoSignal -= ShowText;

            ShowText(radioButton1.Checked ? "已停止监听并断开客户端" : "已断开");
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxSend.Clear();
        }

        void ShowText(string msg)
        {
            if (textBoxLog.InvokeRequired)
            {
                textBoxLog.Invoke(new Action(() =>
                {
                    textBoxLog.Text += DateTime.Now.ToString() + "  :" + msg + "\r\n";
                }));
            }
            else
            {
                textBoxLog.Text += DateTime.Now.ToString() + "  :" + msg + "\r\n";
            }

        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (!tcp.IsOpen)
                {
                    return;
                }
                if (!tcp.SendMsg(textBoxSend.Text.ToString()))
                {
                    ShowText(tcp.ErrMsg);
                }
            }
            catch (Exception ex)
            {
                ShowText(ex.ToString());
            }
        }
    }
}
