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

            string[] diNames = Enum.GetNames(typeof(DI));
            for (int i = 0; i < diNames.Length; i++)
            {
                TextBox textBox = new TextBox();
                textBox.ReadOnly = true;
                textBox.Tag = i;
                textBox.Size = new Size(80, 21);
                textBox.Location = new Point(labelInName.Location.X + 70, (int)(labelInName.Location.Y - 5 + (labelInName.Size.Height * 2.5 * i)));
                this.Controls.Add(textBox);
                diTextBoxs.Add(textBox);

                Label lbl = new Label();
                lbl.Text = diNames[i];
                lbl.Tag = i;
                lbl.Location = new Point(labelInName.Location.X, (int)(labelInName.Location.Y + (labelInName.Size.Height * 2.5 * i)));
                lbl.BackColor = Color.Transparent;
                lbl.DoubleClick += LblIn_DoubleClick;
                diLabels.Add(lbl);
                this.Controls.Add(lbl);


            }
            string[] doNames = Enum.GetNames(typeof(DO));
            for (int i = 0; i < doNames.Length; i++)
            {


                TextBox textBox = new TextBox();
                textBox.Tag = i;
                textBox.Size = new Size(80, 21);
                textBox.Location = new Point(labelOutName.Location.X + 70, (int)(labelOutName.Location.Y + (labelOutName.Size.Height * 2.5 * i)));
                this.Controls.Add(textBox);
                doTextBoxs.Add(textBox);

                Label lbl = new Label();
                lbl.Text = doNames[i];
                lbl.Tag = i;
                lbl.Location = new Point(labelOutName.Location.X, (int)(labelOutName.Location.Y + (labelOutName.Size.Height * 2.5 * i)));
                lbl.BackColor = Color.Transparent;
                lbl.DoubleClick += LblOut_DoubleClick;
                doLabels.Add(lbl);
                this.Controls.Add(lbl);

            }
        }


        private void TcpForm_Load(object sender, EventArgs e)
        {
            tcp.Load();
            if (tcp.param.type == "Server")
            {
                radioButton1.Checked = true;
            }
            else
            {
                radioButton2.Checked = true;
            }
            comboBoxIP.Text = tcp.param.ip;
            numericUpDownCom.Value = tcp.param.com;

            radioButton2.CheckedChanged += UpData;
            comboBoxIP.TextChanged += UpData;
            numericUpDownCom.ValueChanged += UpData;
        }
        bool isAlter = false;
        private void UpData(object sender, EventArgs e)
        {
            isAlter = true;

            tcp.param.type = radioButton1.Checked ? "Server" : "Client";
            tcp.param.ip = comboBoxIP.Text;
            tcp.param.com = (int)numericUpDownCom.Value;
        }

        private void LblIn_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (!tcp.IsOpen)
                {
                    return;
                }
                Label label = (Label)sender;
                if (tcp.Read((DI)Enum.Parse(typeof(DI), label.Text), out string value))
                {
                    diTextBoxs[(int)label.Tag].Text = value.ToString();
                }
                else
                {
                    ShowText(tcp.ErrMsg);
                }
            }
            catch (Exception ex)
            {
                ShowText(ex.ToString());
            }
        }
        private void LblOut_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (!tcp.IsOpen)
                {
                    return;
                }
                Label label = (Label)sender;
                if (!tcp.Write((DO)Enum.Parse(typeof(DO), label.Text), (doTextBoxs[(int)label.Tag]).Text))
                {
                    ShowText(tcp.ErrMsg);
                }
            }
            catch (Exception ex)
            {
                ShowText(ex.ToString());
            }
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
            if (!tcp.IsOpen)
            {
                if (tcp.Open())
                {
                    ShowText("连接成功");
                }
                else
                {
                    ShowText("连接失败:" + tcp.ErrMsg);
                }
            }
            else
            {
                ShowText("已连接");
            }
        }

        private void button_TcpClose_Click(object sender, EventArgs e)
        {
            if (tcp.IsOpen)
            {
                tcp.Close();
            }
            ShowText("已断开");
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxSend.Clear();
        }

        void ShowText(string msg)
        {
            textBoxLog.Text += DateTime.Now.ToString() + msg + "\r\n";
        }
    }
}
