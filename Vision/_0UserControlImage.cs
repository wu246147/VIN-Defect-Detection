using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;

namespace VisionLin
{
    public partial class _0UserControlImage : UserControlBase
    {
        public _0UserControlImage(Param param)
        {
            _param = param;
            InitializeComponent();
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                checkBoxRotation.Checked = _param.vision.sets[_param.NowCarName].gSet.isRotate;
                double rotate = _param.vision.sets[_param.NowCarName].gSet.rotate;
                if (rotate == 90.0)
                {
                    radioButton90.Checked = true;
                }
                else if (rotate == 180.0)
                {
                    radioButton180.Checked = true;
                }
                else
                {
                    radioButton270.Checked = true;
                }
                checkBoxRolling_over.Checked = _param.vision.sets[_param.NowCarName].gSet.isMirror;
                if (_param.vision.sets[_param.NowCarName].gSet.mirror == "row")
                {
                    radioButtonHorizontal.Checked = true;
                }
                else
                {
                    radioButtonVertical.Checked = true;
                }

                checkBoxRotation.CheckedChanged += UpData;
                radioButton90.CheckedChanged += UpData;
                radioButton180.CheckedChanged += UpData;
                radioButton270.CheckedChanged += UpData;
                checkBoxRolling_over.CheckedChanged += UpData;
                radioButtonHorizontal.CheckedChanged += UpData;
                radioButtonVertical.CheckedChanged += UpData;
            }
        }
        void UpData(object sender, EventArgs e)
        {
            _param.isAlter = true;
            _param.vision.sets[_param.NowCarName].gSet.isRotate = checkBoxRotation.Checked;
            _param.vision.sets[_param.NowCarName].gSet.rotate = radioButton90.Checked ? 90.0 : radioButton180.Checked ? 180.0 : 270.0;
            _param.vision.sets[_param.NowCarName].gSet.isMirror = checkBoxRolling_over.Checked;
            _param.vision.sets[_param.NowCarName].gSet.mirror = radioButtonHorizontal.Checked ? "row" : "column";
        }

        private void buttonCamImage_Click(object sender, EventArgs e)
        {
            DispObj(_param.vision.GetCamImage());
        }

        private void buttonLoadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "PNG|*.png|Tiff|*.tif|Bitmp|*.bmp|所有文件|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    HImage image = _param.vision.LoadFileImage(ofd.FileName);
                    DispObj(null);
                    DispObj(image);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            try
            {
                Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public override void Run()
        {
            if (_param.vision._image != null)
            {
                bool isRotate = checkBoxRotation.Checked;
                double rotate = radioButton90.Checked ? 90.0 : radioButton180.Checked ? 180.0 : 270.0;
                bool isMirror = checkBoxRolling_over.Checked;
                string mirror = radioButtonHorizontal.Checked ? "row" : "column";
                DispObj(null);
                DispObj(_param.vision.ImageRun(_param.vision._image, isRotate, rotate, isMirror, mirror));
            }
        }
    }
}
