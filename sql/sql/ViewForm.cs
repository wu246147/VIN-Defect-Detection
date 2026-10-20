using ScottPlot;
using ScottPlot.Plottable;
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
using System.Windows.Forms.DataVisualization.Charting;

namespace sql
{
    public partial class ViewForm : Form
    {
        public string Title;
        public string XLabel;
        public string YLabel;
        public string[] key;
        public double[] xs, ys;
        public string xsFormat, ysFormat;
        public double csl = double.MaxValue;
        public double usl = double.MaxValue;
        public double lsl = double.MaxValue;
        List<double> textShow = new List<double>();

        readonly Crosshair Crosshair;
        public ScatterPlot scatterPlot;
        private readonly MarkerPlot HighlightedPoint;
        private int LastHighlightedIndex = -1;
        public ViewForm()
        {
            InitializeComponent();
            formsPlot1.MouseDown += formsPlot1_MouseDown;

            this.Crosshair = this.formsPlot1.Plot.AddCrosshair(0.0, 0.0);
            // you can style both lines at the same time
            Crosshair.LineStyle = LineStyle.Dash;
            Crosshair.Color = System.Drawing.Color.Blue;
            Crosshair.LineWidth = 2;
            // or reach in and style lines individually
            Crosshair.HorizontalLine.PositionLabelFont.Size = 16;
            Crosshair.VerticalLine.PositionLabelFont.Size = 8;
            Crosshair.VerticalLine.LineStyle = LineStyle.Dot;

            HighlightedPoint = formsPlot1.Plot.AddPoint(0, 0);
            HighlightedPoint.Color = Color.Red;
            HighlightedPoint.MarkerSize = 10;
            HighlightedPoint.MarkerShape = ScottPlot.MarkerShape.openCircle;
            HighlightedPoint.IsVisible = true;

            this.formsPlot1.Refresh();
        }
        private void ViewForm_Load(object sender, EventArgs e)
        {
            numericUpDownSize.Enabled = false;
            //textShow.Clear();
            //formsPlot1.Plot.Clear();
            //scatterPlot = formsPlot1.Plot.AddScatterPoints(xs, ys);
            formsPlot1.Plot.Title(Title);
            formsPlot1.Plot.XLabel(XLabel);
            formsPlot1.Plot.YLabel(YLabel);
            //this.formsPlot1.Refresh();

            comboBoxType.Items.AddRange(new string[] { "散点图", "折线图", "柱形图" });
            comboBoxType.SelectedIndexChanged += ComboBoxType_SelectedIndexChanged;
            numericUpDownSize.ValueChanged += ComboBoxType_SelectedIndexChanged;
            comboBoxType.SelectedIndex = 0;
        }

        private void ComboBoxType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxType.SelectedIndex != -1)
            {
                if (comboBoxType.Text == "散点图")
                {
                    numericUpDownSize.Enabled = true;
                    textShow.Clear();
                    formsPlot1.Plot.Clear();
                    scatterPlot = formsPlot1.Plot.AddScatterPoints(xs, ys,null, (float)numericUpDownSize.Value);
                    if (csl != double.MaxValue && xs.Length > 1)
                    {
                        formsPlot1.Plot.AddScatter(new double[] { xs[0], xs[xs.Length - 1]  }, new double[] { csl, csl }, Color.Green,1,0,MarkerShape.filledCircle,LineStyle.Dash);
                    }
                    if (usl != double.MaxValue && xs.Length > 1)
                    {
                        //formsPlot1.Plot.AddLine(xs[0], usl, xs[xs.Length - 1], usl, Color.Red);
                        formsPlot1.Plot.AddScatter(new double[] { xs[0], xs[xs.Length - 1] }, new double[] { usl, usl }, Color.Red, 1, 0, MarkerShape.filledCircle, LineStyle.Dash);
                    }
                    if (lsl != double.MaxValue && xs.Length > 1)
                    {
                        formsPlot1.Plot.AddScatter(new double[] { xs[0], xs[xs.Length - 1] }, new double[] { lsl, lsl }, Color.Red, 1, 0, MarkerShape.filledCircle, LineStyle.Dash);
                    }
                    this.formsPlot1.Refresh();
                }
                else if (comboBoxType.Text == "折线图")
                {
                    numericUpDownSize.Enabled = false;
                    textShow.Clear();
                    formsPlot1.Plot.Clear();
                    scatterPlot = formsPlot1.Plot.AddScatterLines(xs, ys);
                    if (csl != double.MaxValue && xs.Length > 1)
                    {
                        formsPlot1.Plot.AddScatter(new double[] { xs[0], xs[xs.Length - 1] }, new double[] { csl, csl }, Color.Green, 1, 0, MarkerShape.filledCircle, LineStyle.Dash);
                    }
                    if (usl != double.MaxValue && xs.Length > 1)
                    {
                        //formsPlot1.Plot.AddLine(xs[0], usl, xs[xs.Length - 1], usl, Color.Red);
                        formsPlot1.Plot.AddScatter(new double[] { xs[0], xs[xs.Length - 1] }, new double[] { usl, usl }, Color.Red, 1, 0, MarkerShape.filledCircle, LineStyle.Dash);
                    }
                    if (lsl != double.MaxValue && xs.Length > 1)
                    {
                        formsPlot1.Plot.AddScatter(new double[] { xs[0], xs[xs.Length - 1] }, new double[] { lsl, lsl }, Color.Red, 1, 0, MarkerShape.filledCircle, LineStyle.Dash);
                    }
                    this.formsPlot1.Refresh();
                }
                else if (comboBoxType.Text == "柱形图")
                {
                    numericUpDownSize.Enabled = false;
                    textShow.Clear();
                    formsPlot1.Plot.Clear();
                    scatterPlot = formsPlot1.Plot.AddScatterStep(xs, ys);
                    if (csl != double.MaxValue && xs.Length > 1)
                    {
                        formsPlot1.Plot.AddScatter(new double[] { xs[0], xs[xs.Length - 1] }, new double[] { csl, csl }, Color.Green, 1, 0, MarkerShape.filledCircle, LineStyle.Dash);
                    }
                    if (usl != double.MaxValue && xs.Length > 1)
                    {
                        //formsPlot1.Plot.AddLine(xs[0], usl, xs[xs.Length - 1], usl, Color.Red);
                        formsPlot1.Plot.AddScatter(new double[] { xs[0], xs[xs.Length - 1] }, new double[] { usl, usl }, Color.Red, 1, 0, MarkerShape.filledCircle, LineStyle.Dash);
                    }
                    if (lsl != double.MaxValue && xs.Length > 1)
                    {
                        formsPlot1.Plot.AddScatter(new double[] { xs[0], xs[xs.Length - 1] }, new double[] { lsl, lsl }, Color.Red, 1, 0, MarkerShape.filledCircle, LineStyle.Dash);
                    }
                    this.formsPlot1.Refresh();
                }
            }
        }

        bool nobusy = true;

        private void ViewForm_Paint(object sender, PaintEventArgs e)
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

        private void formsPlot1_MouseDown(object sender, MouseEventArgs e)
        {
            if (checkBoxClickShow.Checked && nobusy)
            {
                nobusy = false;

                ValueTuple<double, double> mouseCoordinates = this.formsPlot1.GetMouseCoordinates();
                double coordinateX = mouseCoordinates.Item1;
                double coordinateY = mouseCoordinates.Item2;

                this.Crosshair.X = coordinateX;
                this.Crosshair.Y = coordinateY;

                double xyRatio = formsPlot1.Plot.XAxis.Dims.PxPerUnit / formsPlot1.Plot.YAxis.Dims.PxPerUnit;
                (double pointX, double pointY, int pointIndex) = scatterPlot.GetPointNearest(coordinateX, coordinateY, xyRatio);

                if (!textShow.Contains(pointX))
                {
                    formsPlot1.Plot.AddText($"{key?[pointIndex]}({pointX.ToString(xsFormat)},{pointY.ToString(ysFormat)})", pointX, pointY);
                    textShow.Add(pointX);
                }

                // place the highlight over the point of interest
                HighlightedPoint.X = pointX;
                HighlightedPoint.Y = pointY;
                HighlightedPoint.IsVisible = true;

                // render if the highlighted point chnaged
                if (LastHighlightedIndex != pointIndex)
                {
                    LastHighlightedIndex = pointIndex;
                    formsPlot1.Render();
                }

                this.formsPlot1.Refresh();

                nobusy = true;
            }
        }

        private void ViewForm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }
    }
}
