using System.Drawing;

namespace WindowsFormsApp1.Core
{
    public class PlotPoint
    {
        public double X { get; set; }
        public double Y { get; set; }
        public bool IsGap { get; set; }

        public PlotPoint(double x, double y, bool gap)
        {
            X = x; Y = y; IsGap = gap;
        }
    }

    public class RenderSettings
    {
        public Color BackgroundColor { get; set; } = Color.White;
        public Color CurveColor { get; set; } = Color.Blue;
        public float CurveWidth { get; set; } = 2;
        public bool ShowGrid { get; set; } = true;
        public bool ShowAxes { get; set; } = true;
        public bool ShowLegend { get; set; } = true;
    }
}