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

namespace Camera
{
    public partial class FormEraserParam : Form
    {
        public Action<Int32Image> ShowImage;

        List<Int32Image> imageList = new List<Int32Image>();
        int index = -1;

        public FormEraserParam(Int32Image image)
        {
            InitializeComponent();
            imageList.Clear();
            imageList.Add(image);
            index = 0;
        }

        private void button_EraserInsideXY_Click(object sender, EventArgs e)
        {
            Int32Image int32Image = imageList[index].EraserInside((int)numericUpDown_X1.Value, (int)numericUpDown_Y1.Value, (int)numericUpDown_X2.Value, (int)numericUpDown_Y2.Value);
            index++;
            label_index.Text = index.ToString();
            if (index < imageList.Count)
            {
                imageList[index] = int32Image;
            }
            else
            {
                imageList.Add(int32Image);
            }
            if (ShowImage != null)
            {
                ShowImage(imageList[index]);
            }
        }

        private void button_EraserOutsideXY_Click(object sender, EventArgs e)
        {
            Int32Image int32Image = imageList[index].EraserOutside((int)numericUpDown_X1.Value, (int)numericUpDown_Y1.Value, (int)numericUpDown_X2.Value, (int)numericUpDown_Y2.Value);
            index++;
            label_index.Text = index.ToString();
            if (index < imageList.Count)
            {
                imageList[index] = int32Image;
            }
            else
            {
                imageList.Add(int32Image);
            }
            if (ShowImage != null)
            {
                ShowImage(imageList[index]);
            }
        }

        private void button_EraserInsideZ_Click(object sender, EventArgs e)
        {
            Int32Image int32Image = imageList[index].EraserInside((double)numericUpDown_Zmin.Value, (double)numericUpDown_Zmax.Value);
            index++;
            label_index.Text = index.ToString();
            if (index < imageList.Count)
            {
                imageList[index] = int32Image;
            }
            else
            {
                imageList.Add(int32Image);
            }
            if (ShowImage != null)
            {
                ShowImage(imageList[index]);
            }
        }

        private void button_EraserOutsideZ_Click(object sender, EventArgs e)
        {
            Int32Image int32Image = imageList[index].EraserOutside((double)numericUpDown_Zmin.Value, (double)numericUpDown_Zmax.Value);
            index++;
            label_index.Text = index.ToString();
            if (index < imageList.Count)
            {
                imageList[index] = int32Image;
            }
            else
            {
                imageList.Add(int32Image);
            }
            if (ShowImage != null)
            {
                ShowImage(imageList[index]);
            }
        }

        private void button_Back_Click(object sender, EventArgs e)
        {
            if (index>0)
            {
                index--;
                label_index.Text = index.ToString();
                if (ShowImage != null)
                {
                    ShowImage(imageList[index]);
                }
            }
        }

        private void button_Go_Click(object sender, EventArgs e)
        {
            if (index< imageList.Count-1)
            {
                index++;
                label_index.Text = index.ToString();
                if (ShowImage != null)
                {
                    ShowImage(imageList[index]);
                }
            }
        }

        private void FormEraserParam_Paint(object sender, PaintEventArgs e)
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
