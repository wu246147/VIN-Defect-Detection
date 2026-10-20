using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OpcRcw.Da;
using System.Runtime.InteropServices;
using System.IO;
using CommonClass;
using System.Drawing.Drawing2D;

namespace IOSignal
{
    public partial class FormOpcSet : Form
    {
        Opc opc = new Opc();

        bool isAlter = false;//是否修改过参数

        public FormOpcSet()
        {
            InitializeComponent();
        }

        private void FormOpcSet_Load(object sender, EventArgs e)
        {
            try
            {
                if (!opc.Load())
                {
                    //MessageBox.Show("打开设备名称列表失败", "FrmOpcCommunication_Load");
                    return;
                }
                cmbSvrName.Text = opc.opcParam.ServerName;
                //显示信息
                ShowTreeInfo();
                ShowItemParam();
                treeViewOpcItemInfo.ExpandAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ShowItemParam(int selectRow = -1)
        {
            try
            {
                dataGridViewItemInfo.Rows.Clear();
                if (opc.OpcItems.Count == 0) return;

                foreach (var item in opc.OpcItems.Values)
                {
                    int rowIndex = dataGridViewItemInfo.Rows.Add();
                    dataGridViewItemInfo.Rows[rowIndex].Cells[0].Value = item.Name;
                    dataGridViewItemInfo.Rows[rowIndex].Cells[1].Value = item.Value;
                    dataGridViewItemInfo.Rows[rowIndex].Cells[2].Value = item.Time;
                    dataGridViewItemInfo.Rows[rowIndex].Cells[3].Value = item.Quality;
                }

                if (selectRow < 0)
                {
                    dataGridViewItemInfo.ClearSelection();
                    dataGridViewItemInfo.Rows[0].Selected = true;
                }
                else
                {
                    dataGridViewItemInfo.ClearSelection();
                    dataGridViewItemInfo.Rows[selectRow].Selected = true;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void ShowTreeInfo(int index = -1)
        {
            try
            {
                if (index == -1)
                {
                    treeViewOpcItemInfo.Nodes.Clear();
                    TreeNode tree = treeViewOpcItemInfo.Nodes.Add("客户端");
                    if (opc.OpcItems.Count == 0) return;
                    foreach (var item in opc.OpcItems.Values)
                    {
                        TreeNode tree1 = tree.Nodes.Add(item.Name);
                    }
                    //展开树图
                    treeViewOpcItemInfo.ExpandAll();
                    treeViewOpcItemInfo.SelectedNode = treeViewOpcItemInfo.Nodes[0];
                }
                else
                {
                    treeViewOpcItemInfo.Nodes[0].BackColor = Color.White;
                    foreach (TreeNode item in treeViewOpcItemInfo.Nodes[0].Nodes)
                    {
                        item.BackColor = Color.White;
                    }

                    treeViewOpcItemInfo.SelectedNode = treeViewOpcItemInfo.Nodes[0].Nodes[index];
                }
                treeViewOpcItemInfo.SelectedNode.BackColor = Color.Green;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSvrName.Text == "")
                {
                    MessageBox.Show("Server Name is not registed.", "btnConnect_Click");
                    return;
                }
                opc.opcParam.ServerName = cmbSvrName.Text;
                //opc.Version = DEF_OPCDA.VER_30;
                //opc.NodeName = "localhost";

                if (opc.OpcItems.Count == 0)
                {
                    MessageBox.Show("请先添加项！", "btnConnect_Click");
                    return;
                }

                //连接服务器
                if (btnConnect.Text == "Connect")
                {
                    // --- connect OPCServer
                    if (opc.Connect())
                    {
                        MessageBox.Show("Connecting is Succeed.", "btnConnect_Click");
                        opc.ReadSync();
                        ShowItemParam();

                        cmbSvrName.Enabled = false;
                        btnConnect.Text = "Disconnect";
                        groupBox3.Enabled = true;
                        treeViewOpcItemInfo.ContextMenuStrip.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Connecting is failed.", "btnConnect_Click");
                        opc.DisConnect();
                    }
                }
                else
                {
                    // --- disconnect OPCServer
                    opc.DisConnect();
                    cmbSvrName.Enabled = true;
                    groupBox3.Enabled = false;
                    btnConnect.Text = "Connect";
                    chkIsActiveSerial.Checked = false;
                    treeViewOpcItemInfo.ContextMenuStrip.Enabled = true;

                    //				tmMaxAge.Enabled = false;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void cmbSvrName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                List<string> listServerNameList = new List<string>();
                new COPCServer().BrowseServerNameList(opc.opcParam.Version, opc.opcParam.NodeName, ref listServerNameList);

                // Add Server Name List
                cmbSvrName.Items.Clear();
                for (int n = 0; n < listServerNameList.Count; n++)
                    cmbSvrName.Items.Add(listServerNameList[n]);

                listServerNameList.Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void ToolStripMenuItemAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewOpcItemInfo.SelectedNode != null)
                {
                    TreeNode tree = treeViewOpcItemInfo.SelectedNode;
                    int level = tree.Level;
                    if (level == 0)
                    {
                        if (cmbSvrName.Text == "")
                        {
                            MessageBox.Show("Server Name is not registed.", "btnConnect_Click");
                            return;
                        }

                        FrmNewItem fni = new FrmNewItem();
                        fni.DeviceName = opc.opcParam.DeviceName;
                        fni.GroupName = opc.opcParam.GroupName;
                        if (fni.ShowDialog() == DialogResult.OK)
                        {
                            for (int i = 0; i < fni.RegisterNames.Length; i++)
                            {
                                if (!opc.OpcItems.ContainsKey(fni.RegisterNames[i]))
                                {
                                    OpcItem opcItem = new OpcItem(fni.RegisterNames[i]);
                                    opc.OpcItems.Add(fni.RegisterNames[i], opcItem);
                                }
                                tree.Nodes.Add(tree.Nodes.Count.ToString(), fni.RegisterNames[i]);
                            }
                            ShowItemParam(opc.OpcItems.Count - 1);
                            ShowTreeInfo(opc.OpcItems.Count - 1);
                            isAlter = true;
                        }

                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void ToolStripMenuItemDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewOpcItemInfo.SelectedNode != null)
                {
                    TreeNode tree = treeViewOpcItemInfo.SelectedNode;
                    int level = tree.Level;
                    if (level == 0)
                    {
                        opc.OpcItems.Clear();
                        //tree.Nodes.Clear();//后面会清
                        ShowItemParam();
                        ShowTreeInfo();
                    }
                    else if (level == 1)
                    {
                        string itemName = tree.Text;
                        opc.OpcItems.Remove(itemName);

                        ShowItemParam();
                        ShowTreeInfo();
                    }
                    isAlter = true;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void dataGridViewItemInfo_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewItemInfo.CurrentRow != null)
                {
                    int currRowI = dataGridViewItemInfo.CurrentRow.Index;
                    string itemName = (string)dataGridViewItemInfo.Rows[currRowI].Cells[0].Value;
                    if (itemName != null)
                    {
                        FrmAddValue frm = new FrmAddValue();
                        frm.Value = dataGridViewItemInfo.Rows[currRowI].Cells[1].Value.ToString();
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            opc.OpcItems[dataGridViewItemInfo.Rows[currRowI].Cells[0].Value.ToString()].Value = frm.Value;
                            ShowItemParam(currRowI);
                            ShowTreeInfo(currRowI);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void treeViewOpcItemInfo_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                if (treeViewOpcItemInfo.SelectedNode != null)
                {
                    TreeNode tree = treeViewOpcItemInfo.SelectedNode;
                    int level = tree.Level;
                    if (level == 0)
                    {
                        treeViewOpcItemInfo.Nodes[0].BackColor = Color.Green;
                        foreach (TreeNode item in treeViewOpcItemInfo.Nodes[0].Nodes)
                        {
                            item.BackColor = Color.White;
                        }
                    }
                    if (level == 1)
                    {
                        int rowIndex = tree.Index;
                        ShowItemParam(rowIndex);
                        ShowTreeInfo(rowIndex);
                        //tree.Parent.BackColor = Color.Green;
                        //tree.Parent.Expand();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void treeViewOpcItemInfo_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            try
            {
                e.DrawDefault = true;
                return;

                //if ((e.State & TreeNodeStates.Selected) != 0)
                //{
                //    e.Graphics.FillRectangle(Brushes.DarkBlue, e.Node.Bounds);
                //    Font nodeFont = e.Node.NodeFont;
                //    if (nodeFont == null) nodeFont = ((TreeView)sender).Font;
                //    e.Graphics.DrawString(e.Node.Text, nodeFont, Brushes.White, Rectangle.Inflate(e.Bounds, 2, 0));
                //}
                //else
                //{
                //    e.DrawDefault = true;
                //}

                //if ((e.State & TreeNodeStates.Focused) != 0)
                //{
                //    using (Pen focusPen = new Pen(Color.Black))
                //    {
                //        focusPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
                //        Rectangle focusBounds = e.Node.Bounds;
                //        focusBounds.Size = new Size(focusBounds.Width - 1, focusBounds.Height - 1);
                //        e.Graphics.DrawRectangle(focusPen, focusBounds);
                //    }
                //}
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewOpcItemInfo.SelectedNode != null)
                {
                    TreeNode tree = treeViewOpcItemInfo.SelectedNode;
                    int level = tree.Level;
                    int i = 0;
                    treeViewOpcItemInfo.Enabled = false;
                    btnWrite.Enabled = false;
                    while (chkIsActiveSerial.Checked || i == 0)
                    {
                        i++;
                        if (level == 1)//选中项，读取项值
                        {
                            string val;
                            opc.ReadSync(tree.Text, out val);

                            ShowItemParam();
                        }
                        else //未选中项，读取全部项值
                        {
                            opc.ReadSync();
                            ShowItemParam();
                        }

                        System.Threading.Thread.Sleep(100);
                        //处理消息
                        Application.DoEvents();
                    }
                    treeViewOpcItemInfo.Enabled = true;
                    btnWrite.Enabled = true;
                }
                else
                {
                    MessageBox.Show("未选择读取组！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            }
            catch (Exception ex)
            {
                treeViewOpcItemInfo.Enabled = true;
                btnWrite.Enabled = true;
                MessageBox.Show(ex.ToString());
            }

        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewOpcItemInfo.SelectedNode != null)
                {
                    TreeNode tree = treeViewOpcItemInfo.SelectedNode;
                    int level = tree.Level;
                    int i = 0;
                    treeViewOpcItemInfo.Enabled = false;
                    btnRead.Enabled = false;
                    while (chkIsActiveSerial.Checked || i == 0)
                    {
                        i++;

                        if (level == 1)//选中项，写入项值
                        {
                            string itemName = tree.Text;

                            //OpcItem item = opc.Items.Find(n => { return n.Name == itemName; });
                            //WriteSync(item);

                            //int itemIndex = Array.IndexOf(sItemName, itemName);
                            opc.WriteSync(itemName, opc.OpcItems[itemName].Value);

                            //ShowItemParam();
                        }
                        else //未选中项，读取全部项值
                        {
                            opc.WriteSync();
                            //ShowItemParam();
                        }


                        System.Threading.Thread.Sleep(100);
                        Application.DoEvents();

                    }
                    treeViewOpcItemInfo.Enabled = true;
                    btnRead.Enabled = true;
                }
                else
                {
                    MessageBox.Show("未选择读取寄存器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                treeViewOpcItemInfo.Enabled = true;
                btnRead.Enabled = true;
                MessageBox.Show(ex.ToString());
            }

        }

        private void btnAdvise_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (OPCSvr.IsAdvise() == false)
            //    {
            //        OPCSvr.Advise();
            //        btnAdvise.Text = "Unadvise";
            //        btnAsyncRead.Enabled = true;
            //        btnAsyncWrite.Enabled = true;
            //    }
            //    else
            //    {
            //        OPCSvr.Unadvise();
            //        btnAdvise.Text = "Advise";
            //        btnAsyncRead.Enabled = false;
            //        btnAsyncWrite.Enabled = false;
            //    }
            //}
            //catch (Exception ex) { MessageBox.Show(ex.ToString());}
        }

        private void FormOpcSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                chkIsActiveSerial.Checked = false;
                if (isAlter)
                {
                    DialogResult dialogResult = MessageBox.Show("是否保存参数？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        if (!opc.Save())
                        {
                            MessageBox.Show("保存失败！！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                if (btnConnect.Text != "Connect")
                {
                    opc.DisConnect();
                    cmbSvrName.Enabled = true;
                    groupBox3.Enabled = false;
                    btnConnect.Text = "Connect";
                    chkIsActiveSerial.Checked = false;
                    treeViewOpcItemInfo.ContextMenuStrip.Enabled = true;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void FormOpcSet_Paint(object sender, PaintEventArgs e)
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

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!opc.Save())
            {
                MessageBox.Show("保存失败！！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                isAlter = false;
            }
        }

        private void buttonIOSet_Click(object sender, EventArgs e)
        {
            if (isAlter)
            {
                DialogResult dialogResult = MessageBox.Show("参数尚未保存，是否保存？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (!opc.Save())
                    {
                        MessageBox.Show("保存失败！！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        isAlter = false;
                    }
                }
                else if (dialogResult == DialogResult.Cancel)
                {
                    return;
                }
            }
            if (!isAlter)
            {
                opc.ShowIoSetFrom();
            }
        }
    }
}
