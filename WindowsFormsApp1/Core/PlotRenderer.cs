using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace WindowsFormsApp1.Core
{
    public class PlotRenderer
    {
        public void Render(Graphics g, List<PlotPoint> points,
            CoordinateTransformer t, RenderSettings s)
        {
            g.Clear(s.BackgroundColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (s.ShowGrid) DrawGrid(g, t);
            if (s.ShowAxes) DrawAxes(g, t);
            DrawCurve(g, points, t, s);
            if (s.ShowLegend) DrawLegend(g, s);
        }

        private void DrawGrid(Graphics g, CoordinateTransformer t)
        {
            using (var pen = new Pen(Color.LightGray, 1) { DashStyle = DashStyle.Dot })
            {
                for (double x = System.Math.Ceiling(t.XMin); x <= t.XMax; x += 1)
                {
                    float sx = t.ToScreenX(x);
                    g.DrawLine(pen, sx, t.PlotArea.Top, sx, t.PlotArea.Bottom);
                }
                for (double y = System.Math.Ceiling(t.YMin); y <= t.YMax; y += 1)
                {
                    float sy = t.ToScreenY(y);
                    g.DrawLine(pen, t.PlotArea.Left, sy, t.PlotArea.Right, sy);
                }
            }
        }

        private void DrawAxes(Graphics g, CoordinateTransformer t)
        {
            using (var pen = new Pen(Color.Black, 1.5f))
            {
                if (t.YMin <= 0 && t.YMax >= 0)
                {
                    float y0 = t.ToScreenY(0);
                    g.DrawLine(pen, t.PlotArea.Left, y0, t.PlotArea.Right, y0);
                }
                if (t.XMin <= 0 && t.XMax >= 0)
                {
                    float x0 = t.ToScreenX(0);
                    g.DrawLine(pen, x0, t.PlotArea.Top, x0, t.PlotArea.Bottom);
                }
            }
        }

        private void DrawCurve(Graphics g, List<PlotPoint> points,
            CoordinateTransformer t, RenderSettings s)
        {
            using (var pen = new Pen(s.CurveColor, s.CurveWidth))
            {
                for (int i = 1; i < points.Count; i++)
                {
                    if (points[i].IsGap || points[i - 1].IsGap) continue;
                    g.DrawLine(pen,
                        t.ToScreenX(points[i - 1].X), t.ToScreenY(points[i - 1].Y),
                        t.ToScreenX(points[i].X), t.ToScreenY(points[i].Y));
                }
            }
        }

        private void DrawLegend(Graphics g, RenderSettings s)
        {
            using (var font = new Font("Arial", 10))
            {
                g.DrawString("График функции", font, Brushes.Black, 10, 10);
            }
        }
    }
}