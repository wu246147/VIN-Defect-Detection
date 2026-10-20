using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace VisionLin
{
    public partial class FormCarSet : Form
    {
        Dictionary<Guid, Car> Cars = new Dictionary<Guid, Car>();
        public Dictionary<Guid, Car> NewCars = new Dictionary<Guid, Car>();
        bool isAlter = false;//是否修改过参数
        public FormCarSet(Dictionary<Guid, Car> cars, string[] CamParamNames)
        {
            InitializeComponent();
            comboBoxCamParamName.Items.AddRange(CamParamNames);
            this.Cars = cars;
            foreach (var item in this.Cars.Keys)
            {
                this.NewCars.Add(item, new Car(this.Cars[item].Name, this.Cars[item].IDs, this.Cars[item].CamParamName));
            }

        }
        private void FormCarSet_Load(object sender, EventArgs e)
        {
            ShowCurrItem(-1);
        }
        private void btnAddProductItem_Click(object sender, EventArgs e)
        {
            try
            {
                //检验格式
                string productName = txtProductName.Text;
                if (productName == string.Empty)
                {
                    MessageBox.Show("产品名称不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (-1 != productName.IndexOfAny(new char[] { '\\', '/', ':', '*', '?', '"', '<', '>', '|' }))
                {
                    MessageBox.Show("产品名称不能包含字符\\/:*?\"<>|", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtProductId.Text == string.Empty)
                {
                    MessageBox.Show("产品ID不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                List<int> productIds = new List<int>();
                string[] strings = txtProductId.Text.Split(';', ',', '.');
                for (int i = 0; i < strings.Length; i++)
                {
                    if (!int.TryParse(strings[i], out int productId))
                    {
                        MessageBox.Show("产品ID格式不正确！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        productIds.Add(productId);
                    }
                }
                if (productIds.Count == 0)
                {
                    MessageBox.Show("产品ID不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //检验是否重复
                foreach (var item in NewCars.Values)
                {
                    if (item.Name == productName)
                    {
                        MessageBox.Show("产品名称已存在，不能重复添加！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    foreach (var productId in productIds)
                    {
                        if (item.IDs.Contains(productId))
                        {
                            MessageBox.Show($"产品ID{productId}已存在，不能重复添加！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                //添加
                NewCars.Add(Guid.NewGuid(), new Car(productName, productIds, comboBoxCamParamName.Text));
                isAlter = true;
                int currRow = NewCars.Count;
                ShowCurrItem(currRow - 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnModifyProductItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProductItemIfo.CurrentRow == null)
                {
                    MessageBox.Show("未选择修改项！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //检验格式
                string newName = txtProductName.Text;
                if (newName == string.Empty)
                {
                    MessageBox.Show("产品名称不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (-1 != newName.IndexOfAny(new char[] { '\\', '/', ':', '*', '?', '"', '<', '>', '|' }))
                {
                    MessageBox.Show("产品名称不能包含字符\\/:*?\"<>|", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtProductId.Text == string.Empty)
                {
                    MessageBox.Show("产品ID不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                List<int> newIds = new List<int>();
                string[] strings = txtProductId.Text.Split(';', ',', '.');
                for (int i = 0; i < strings.Length; i++)
                {
                    if (!int.TryParse(strings[i], out int productId))
                    {
                        MessageBox.Show("产品ID格式不正确！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        newIds.Add(productId);
                    }
                }
                if (newIds.Count == 0)
                {
                    MessageBox.Show("产品ID不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //修改前的信息
                int currRow = dgvProductItemIfo.CurrentRow.Index;
                string oldName = (string)dgvProductItemIfo.Rows[currRow].Cells[1].Value;

                //找到要修改的对象的Guid
                Guid key = new Guid();
                foreach (var item in NewCars.Keys)
                {
                    if (NewCars[item].Name == oldName)
                    {
                        key = item;
                        break;
                    }
                }

                //检验是否重复
                foreach (var item in NewCars.Keys)
                {
                    if (item == key)
                    {
                        continue;
                    }
                    if (NewCars[item].Name == newName)
                    {
                        MessageBox.Show("产品名称已存在，请重新填写！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    foreach (var productId in newIds)
                    {
                        if (NewCars[item].IDs != null && NewCars[item].IDs.Contains(productId))
                        {
                            MessageBox.Show($"产品ID{productId}已存在，不能重复，请重新填写！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                //修改
                NewCars[key].Name = newName;
                NewCars[key].IDs = newIds;
                NewCars[key].CamParamName = comboBoxCamParamName.Text;
                isAlter = true;

                ShowCurrItem(currRow);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnDeleteProductItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProductItemIfo.CurrentRow == null)
                {
                    MessageBox.Show("未选择删除项！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int currRow = dgvProductItemIfo.CurrentRow.Index;
                string productName = (string)dgvProductItemIfo.Rows[currRow].Cells[1].Value;

                //找到要删除的对象
                Guid key = new Guid();
                foreach (var item in NewCars.Keys)
                {
                    if (NewCars[item].Name == productName)
                    {
                        key = item;
                        break;
                    }
                }

                //移除
                NewCars.Remove(key);
                isAlter = true;

                ShowCurrItem(currRow - 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private void dgvProductItemIfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvProductItemIfo.CurrentRow != null)
                {
                    int currRow = dgvProductItemIfo.CurrentRow.Index;
                    txtProductName.Text = (string)dgvProductItemIfo.Rows[currRow].Cells[1].Value;
                    txtProductId.Text = (string)dgvProductItemIfo.Rows[currRow].Cells[2].Value;
                    comboBoxCamParamName.Text = (string)dgvProductItemIfo.Rows[currRow].Cells[3].Value;
                }

            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }
        private void ShowCurrItem(int currRowIndex)
        {
            try
            {
                dgvProductItemIfo.Rows.Clear();
                if (NewCars.Count == 0) return;
                foreach (var item in NewCars.Values)
                {
                    if (item != null)
                    {
                        int currRow = dgvProductItemIfo.Rows.Add();
                        dgvProductItemIfo.Rows[currRow].Cells[0].Value = currRow + 1;
                        dgvProductItemIfo.Rows[currRow].Cells[1].Value = item.Name;
                        if (item.IDs != null && item.IDs.Count > 0)
                        {
                            string productId = item.IDs[0].ToString();
                            for (int i = 1; i < item.IDs.Count; i++)
                            {
                                productId += "," + item.IDs[i];
                            }
                            dgvProductItemIfo.Rows[currRow].Cells[2].Value = productId;
                        }
                        dgvProductItemIfo.Rows[currRow].Cells[3].Value = item.CamParamName;
                    }
                }
                if (currRowIndex < NewCars.Count)
                {
                    dgvProductItemIfo.ClearSelection();
                    if (currRowIndex < 0)
                    {
                        dgvProductItemIfo.Rows[0].Selected = true;
                        dgvProductItemIfo.CurrentCell = dgvProductItemIfo.Rows[0].Cells[0];
                    }
                    else
                    {
                        dgvProductItemIfo.Rows[currRowIndex].Selected = true;
                        dgvProductItemIfo.CurrentCell = dgvProductItemIfo.Rows[currRowIndex].Cells[0];

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void FormCarSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isAlter)
            {
                this.DialogResult = MessageBox.Show("是否保存参数？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (this.DialogResult == DialogResult.Cancel) e.Cancel = true;

            }
        }

    }
}
