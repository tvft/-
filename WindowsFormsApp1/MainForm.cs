using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Core;

namespace WindowsFormsApp1
{
    public partial class MainForm : Form
    {
        private readonly FunctionParser _parser = new FunctionParser();
        private readonly PlotRenderer _renderer = new PlotRenderer();

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnPlot_Click(object sender, EventArgs e)
        {
            BuildPlot();
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void BuildPlot()
        {
            if (pictureBoxPlot.Width < 10 || pictureBoxPlot.Height < 10) return;

            _parser.SetExpression(txtExpression.Text);

            int n = 2000;
            double xMin = -10, xMax = 10, yMin = -10, yMax = 10;
            var points = new List<PlotPoint>();
            for (int i = 0; i < n; i++)
            {
                double x = xMin + i * (xMax - xMin) / (n - 1);
                double y = _parser.Evaluate(x);
                bool gap = double.IsNaN(y) || Math.Abs(y) > 1e6;
                points.Add(new PlotPoint(x, y, gap));
            }

            var transformer = new CoordinateTransformer
            {
                PlotArea = new RectangleF(50, 20,
                    pictureBoxPlot.Width - 70, pictureBoxPlot.Height - 40),
                XMin = xMin,
                XMax = xMax,
                YMin = yMin,
                YMax = yMax
            };

            var settings = new RenderSettings
            {
                BackgroundColor = Color.White,
                CurveColor = Color.Blue,
                CurveWidth = 2,
                ShowGrid = chkGrid.Checked,
                ShowAxes = chkAxes.Checked
            };

            var bmp = new Bitmap(pictureBoxPlot.Width, pictureBoxPlot.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                _renderer.Render(g, points, transformer, settings);
            }
            pictureBoxPlot.Image?.Dispose();
            pictureBoxPlot.Image = bmp;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (pictureBoxPlot.Image == null) return;
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG|*.png|JPEG|*.jpg";
                if (sfd.ShowDialog() == DialogResult.OK)
                    pictureBoxPlot.Image.Save(sfd.FileName);
            }
        }
    }
}