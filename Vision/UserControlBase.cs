using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionLin
{
    public class UserControlBase : UserControl
    {
        public Param _param;

        public void DispObj(HObject hObject)
        {
            if (hObject == null)
            {
                _param.HalconWindow.ClearWindow();              
                return;
            }
            if (hObject is HImage)
            {
                HImage img = (HImage)hObject;
                int w, h;
                img.GetImageSize(out w, out h);
                int row, column, width, height;
                _param.HalconWindow.GetWindowExtents(out row, out column, out width, out height);

                double wndRatio = (double)width / (double)height;
                double imgRatio = (double)w / (double)h;
                int beginRow, beginCol, endRow, endCol;
                if (wndRatio > imgRatio)
                {
                    beginRow = 0;
                    endRow = h;
                    beginCol = (int)((w - h * wndRatio) / 2d);
                    endCol = (int)(w - (w - h * wndRatio) / 2d);
                }
                else
                {
                    beginRow = (int)(-(w / wndRatio - h) / 2d);
                    endRow = (int)(h + (w / wndRatio - h) / 2d);
                    beginCol = 0;
                    endCol = w;
                }

                _param.HalconWindow.SetPart(beginRow, beginCol, endRow, endCol);
            }
            _param.HalconWindow.DispObj(hObject);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // UserControlBase
            // 
            this.Name = "UserControlBase";
            this.ResumeLayout(false);

        }

        public virtual void Run() { MessageBox.Show("虚方法不应执行！"); }
    }
}
