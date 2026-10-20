using HalconDotNet;
using Kitware.VTK;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Camera
{
    public partial class Form3DShow : Form
    {
        private Kitware.VTK.RenderWindowControl renderWindowControl1;
        Int32Image _image;
        bool _inversion;
        double _zScale;
        public Form3DShow(Int32Image image, double zScale, bool inversion)
        {
            InitializeComponent();

            this.renderWindowControl1 = new Kitware.VTK.RenderWindowControl();
            this.renderWindowControl1.Dock = DockStyle.Fill;
            panel1.Controls.Add(this.renderWindowControl1);
            _image = image;
            _zScale = zScale;
            _inversion = inversion;
        }
        private void Form3DShow_Load(object sender, EventArgs e)
        {
            if (_image != null)
            {
                if (ToShowClass(_image, out vtkPoints points, out vtkUnsignedCharArray colors_rgb))
                {
                    show_cloud(points, colors_rgb);
                }
            }
        }
        public void show_cloud(vtkPoints points, vtkUnsignedCharArray colors_rgb, double r = 1.0, double g = 1.0, double b = 1.0, float size = 4f)
        {
            vtkPolyData polydata = vtkPolyData.New();
            polydata.SetPoints(points);


            //设置点云的渲染标量
            polydata.GetPointData().SetScalars(colors_rgb);

            vtkVertexGlyphFilter glyphFilter = vtkVertexGlyphFilter.New();
            glyphFilter.SetInputConnection(polydata.GetProducerPort());

            vtkPolyDataMapper mapper = vtkPolyDataMapper.New();
            mapper.SetInputConnection(glyphFilter.GetOutputPort());


            // 开启颜色渲染
            mapper.ScalarVisibilityOn();

            // 设置渲染范围
            //mapper.SetScalarRange(0, 500);
            //mapper.UseLookupTableScalarRangeOn();

            vtkActor actor = vtkActor.New();
            actor.SetMapper(mapper);
            //actor.GetProperty().SetPointSize(size);
            //actor.GetProperty().SetColor(r, g, b);

            //vtkScalarBarActor scalarBar = vtkScalarBarActor.New();
            //scalarBar.SetLookupTable(mapper.GetLookupTable());
            //scalarBar.SetTitle("Point Cloud");
            //scalarBar.SetHeight(0.9);
            //scalarBar.SetWidth(0.1);
            //scalarBar.SetNumberOfLabels(11);
            //scalarBar.GetLabelTextProperty().SetFontSize(4);
            vtkRenderer render = renderWindowControl1.RenderWindow.GetRenderers().GetFirstRenderer();

            //清空点云
            for (int i = 0; i < render.GetActors().GetNumberOfItems(); i++)
            {
                var item = render.GetActors().GetItemAsObject(i);
                render.RemoveActor((vtkActor)item);
                item.Dispose();
            }

            render.AddActor(actor);
            //render.AddActor(scalarBar);
            render.SetViewport(0.0, 0.0, 1, 1);
            render.ResetCamera();
            this.Refresh();
        }

        public bool ToShowClass(Int32Image image, out vtkPoints points, out vtkUnsignedCharArray colors_rgb)
        {
            points = new vtkPoints();
            colors_rgb = vtkUnsignedCharArray.New();
            colors_rgb.SetNumberOfComponents(3);

            var array = image.Data.ToList();
            array.RemoveAll(n => n == -1000000000);
            if (array.Count > 0)
            {
                var min = array.Min();
                var max = array.Max();
                double 间距 = max - min;

                double intervalX = image.IntervalX;
                double intervalY = image.IntervalY;
                if (_inversion)
                {
                    for (int h = 0; h < image.Height; h++)
                    {
                        for (int w = 0; w < image.Width; w++)
                        {
                            int index = image.Width * h + w;
                            if (image.Data[index] != -1000000000)//不是无效数据
                            {
                                points.InsertNextPoint(intervalX * w, intervalY * h, image.Data[index] / 100000d * _zScale);
                                ComCamFun.GetRGB((image.Data[index] - min) / 间距, out byte r, out byte g, out byte b);
                                colors_rgb.InsertNextTuple3(r, g, b);
                            }
                        }
                    }
                }
                else
                {
                    for (int h = 0; h < image.Height; h++)
                    {
                        for (int w = 0; w < image.Width; w++)
                        {
                            int index = image.Width * h + w;
                            if (image.Data[index] != -1000000000)//不是无效数据
                            {
                                //points.InsertPoint(index, intervalX * w, intervalY * h, Data[index] / 100000d);
                                //points.InsertNextPoint(intervalX * w, intervalY * h, image.Data[index] / 100000d);
                                points.InsertNextPoint(intervalY * h, intervalX * w, image.Data[index] / 100000d * _zScale);

                                ComCamFun.GetRGB((image.Data[index] - min) / 间距, out byte r, out byte g, out byte b);
                                //colors_rgb.InsertTuple3(index, r, g, b);
                                colors_rgb.InsertNextTuple3(r, g, b);
                            }
                        }
                    }
                }
                return true;
            }
            return false;
        }
    }
}
