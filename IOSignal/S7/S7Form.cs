using S7.Net;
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

namespace IOSignal
{
    public partial class S7Form : Form
    {
        S7plc s7;

        List<Label> diLabels = new List<Label>();
        List<Label> doLabels = new List<Label>();

        List<Control> diControls = new List<Control>();
        List<Control> doControls = new List<Control>();
        public S7Form(S7plc s7plc)
        {
            s7 = s7plc;
            InitializeComponent();
            string[] diNames = Enum.GetNames(typeof(DI));
            for (int i = 0; i < diNames.Length; i++)
            {
                Label lbl = new Label();
                lbl.Text = diNames[i];
                lbl.Tag = i;
                lbl.Location = new Point(labelInName.Location.X, (int)(labelInName.Location.Y + (labelInName.Size.Height * 2 * i)));
                lbl.BackColor = Color.Transparent;
                lbl.DoubleClick += LblIn_DoubleClick;
                diLabels.Add(lbl);
                this.Controls.Add(lbl);

                TextBox textBox = new TextBox();
                textBox.ReadOnly = true;
                textBox.Tag = i;
                textBox.Size = new Size(80, 21);
                textBox.Location = new Point(labelInName.Location.X + 100, (int)(labelInName.Location.Y - 5 + (labelInName.Size.Height * 2 * i)));
                this.Controls.Add(textBox);
                diControls.Add(textBox);
            }
            string[] doNames = Enum.GetNames(typeof(DO));
            for (int i = 0; i < doNames.Length; i++)
            {
                Label lbl = new Label();
                lbl.Text = doNames[i];
                lbl.Tag = i;
                lbl.Location = new Point(labelOutName.Location.X, (int)(labelOutName.Location.Y + (labelOutName.Size.Height * 2 * i)));
                lbl.BackColor = Color.Transparent;
                lbl.DoubleClick += LblOut_DoubleClick;
                doLabels.Add(lbl);
                this.Controls.Add(lbl);

                if (s7.IOparam[doNames[i]].VarType == VarType.Bit)
                {
                    CheckBox checkBox = new CheckBox();
                    checkBox.Tag = i;
                    checkBox.Location = new Point(labelOutName.Location.X + 100, (int)(labelOutName.Location.Y - 5 + (labelOutName.Size.Height * 2 * i)));
                    checkBox.BackColor = Color.Transparent;
                    this.Controls.Add(checkBox);
                    doControls.Add(checkBox);
                }
                else
                {
                    TextBox textBox = new TextBox();
                    textBox.Tag = i;
                    textBox.Size = new Size(80, 21);
                    textBox.Location = new Point(labelOutName.Location.X + 100, (int)(labelOutName.Location.Y + (labelOutName.Size.Height * 2 * i)));
                    this.Controls.Add(textBox);
                    doControls.Add(textBox);
                }

            }
            comboBoxCpuType.Items.AddRange(Enum.GetNames(typeof(CpuType)));

            if (s7.Load())
            {
                comboBoxCpuType.Text = Enum.GetName(typeof(CpuType), s7.plcParam.cpu);
                textBoxIP.Text = s7.plcParam.ip;
                numericUpDownRack.Value = s7.plcParam.rack;
                numericUpDownSlot.Value = s7.plcParam.slot;
                numericUpDownInDB.Value = s7.plcParam.InDB;
                numericUpDownOutDB.Value = s7.plcParam.OutDB;
            }
            comboBoxCpuType.TextChanged += Updata;
            textBoxIP.TextChanged += Updata;
            numericUpDownRack.ValueChanged += Updata;
            numericUpDownSlot.ValueChanged += Updata;
            numericUpDownInDB.ValueChanged += Updata;
            numericUpDownOutDB.ValueChanged += Updata;


            if (s7.IsOpen)
            {
                buttonOpen.Enabled = false;
                buttonClose.Enabled = true;
            }
            else
            {
                buttonClose.Enabled = false;
                buttonOpen.Enabled = true;
            }
        }
        bool _isChanged = false;
        private void Updata(object sender, EventArgs e)
        {
            _isChanged = true;
            s7.plcParam.cpu = (CpuType)Enum.Parse(typeof(CpuType), comboBoxCpuType.Text);
            s7.plcParam.ip = textBoxIP.Text;
            s7.plcParam.rack = (short)numericUpDownRack.Value;
            s7.plcParam.slot = (short)numericUpDownSlot.Value;
            s7.plcParam.InDB = (int)numericUpDownInDB.Value;
            s7.plcParam.OutDB = (int)numericUpDownOutDB.Value;
        }

        private void LblIn_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (!s7.IsOpen)
                {
                    return;
                }
                Label label = (Label)sender;
                DI di = (DI)Enum.Parse(typeof(DI), label.Text);
                diControls[(int)label.Tag].Text = s7.Read(di).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void LblOut_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (!s7.IsOpen)
                {
                    return;
                }
                Label label = (Label)sender;
                DO dO = (DO)Enum.Parse(typeof(DO), label.Text);
                if (s7.IOparam[label.Text].VarType == VarType.Bit)
                {
                    s7.Write(dO, ((CheckBox)doControls[(int)label.Tag]).Checked);
                }
                else if (s7.IOparam[label.Text].VarType == VarType.Byte)
                {
                    s7.Write(dO, byte.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                }
                else if (s7.IOparam[label.Text].VarType == VarType.Word)
                {
                    s7.Write(dO, ushort.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                }
                else if (s7.IOparam[label.Text].VarType == VarType.Int)
                {
                    s7.Write(dO, short.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                }
                else if (s7.IOparam[label.Text].VarType == VarType.DWord)
                {
                    s7.Write(dO, uint.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                }
                else if (s7.IOparam[label.Text].VarType == VarType.DInt)
                {
                    s7.Write(dO, int.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                }
                else
                {
                    s7.Write(dO, ((TextBox)doControls[(int)label.Tag]).Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            if (!s7.IsOpen)
            {
                try
                {
                    s7.Open((CpuType)Enum.Parse(typeof(CpuType), comboBoxCpuType.Text), textBoxIP.Text, (short)numericUpDownRack.Value, (short)numericUpDownSlot.Value);
                    if (s7.IsOpen)
                    {
                        buttonOpen.Enabled = false;
                        buttonClose.Enabled = true;
                    }
                    else
                    {
                        buttonClose.Enabled = false;
                        buttonOpen.Enabled = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }

        }
        private void buttonClose_Click(object sender, EventArgs e)
        {
            s7.Close();
            if (s7.IsOpen)
            {
                buttonOpen.Enabled = false;
                buttonClose.Enabled = true;
            }
            else
            {
                buttonClose.Enabled = false;
                buttonOpen.Enabled = true;
            }
        }
        private void buttonRead_Click(object sender, EventArgs e)
        {
            try
            {
                if (!s7.IsOpen)
                {
                    return;
                }
                foreach (var label in diLabels)
                {
                    DI di = (DI)Enum.Parse(typeof(DI), label.Text);
                    diControls[(int)label.Tag].Text = s7.Read(di).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void buttonWrite_Click(object sender, EventArgs e)
        {
            try
            {
                if (!s7.IsOpen)
                {
                    return;
                }
                foreach (var label in doLabels)
                {
                    DO dO = (DO)Enum.Parse(typeof(DO), label.Text);
                    if (s7.IOparam[label.Text].VarType == VarType.Bit)
                    {
                        s7.Write(dO, ((CheckBox)doControls[(int)label.Tag]).Checked);
                    }
                    else if (s7.IOparam[label.Text].VarType == VarType.Byte)
                    {
                        s7.Write(dO, byte.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                    }
                    else if (s7.IOparam[label.Text].VarType == VarType.Word)
                    {
                        s7.Write(dO, ushort.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                    }
                    else if (s7.IOparam[label.Text].VarType == VarType.Int)
                    {
                        s7.Write(dO, short.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                    }
                    else if (s7.IOparam[label.Text].VarType == VarType.DWord)
                    {
                        s7.Write(dO, uint.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                    }
                    else if (s7.IOparam[label.Text].VarType == VarType.DInt)
                    {
                        s7.Write(dO, int.Parse(((TextBox)doControls[(int)label.Tag]).Text));
                    }
                    else
                    {
                        s7.Write(dO, ((TextBox)doControls[(int)label.Tag]).Text);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void PlcForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isChanged)
            {
                DialogResult dialogResult = MessageBox.Show("是否保存？", "提示", MessageBoxButtons.YesNoCancel);
                if (DialogResult.Yes == dialogResult)
                {
                    if (!s7.Save())
                    {
                        MessageBox.Show("保存失败！");
                        e.Cancel = true;
                    }
                }
                else if (dialogResult == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }

        private void S7Form_Paint(object sender, PaintEventArgs e)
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
