using System.Drawing;

namespace WindowsFormsApp1.Core
{
    public class CoordinateTransformer
    {
        public RectangleF PlotArea { get; set; }
        public double XMin { get; set; } = -10;
        public double XMax { get; set; } = 10;
        public double YMin { get; set; } = -10;
        public double YMax { get; set; } = 10;

        public float ToScreenX(double x)
        {
            return PlotArea.Left +
                (float)((x - XMin) / (XMax - XMin) * PlotArea.Width);
        }

        public float ToScreenY(double y)
        {
            return PlotArea.Top +
                (float)((YMax - y) / (YMax - YMin) * PlotArea.Height);
        }
    }
}