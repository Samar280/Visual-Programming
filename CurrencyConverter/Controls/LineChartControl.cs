using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;

namespace CurrencyConverter.Controls
{
    /// <summary>
    /// مخطط خطي يرث Control ويعيد تعريف OnPaint للرسم بـ GDI+.
    /// المحور الأفقي: التاريخ، المحور الرأسي: وحدات العملة لكل دولار.
    /// </summary>
    public class LineChartControl : Control
    {
        private const int LeftMargin = 70;
        private const int RightMargin = 30;
        private const int TopMargin = 30;
        private const int BottomMargin = 45;

        private List<RatePoint> _points = new List<RatePoint>();

        public LineChartControl()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        public int PointCount
        {
            get { return _points.Count; }
        }

        public void SetPoints(IEnumerable<RatePoint> points)
        {
            _points = points.OrderBy(p => p.Date).ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle plot = new Rectangle(LeftMargin, TopMargin,
                Width - LeftMargin - RightMargin, Height - TopMargin - BottomMargin);
            if (plot.Width <= 0 || plot.Height <= 0)
                return;

            using (Pen axisPen = new Pen(Color.Gray))
            {
                g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
                g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
            }

            DrawTitles(g, plot);
            if (_points.Count == 0)
                return;

            // مدى المحور الرأسي مع هامش حتى يظهر التغير بوضوح
            decimal minimum = _points.Min(p => p.Rate);
            decimal maximum = _points.Max(p => p.Rate);
            decimal margin = (maximum - minimum) * 0.2m;
            if (margin == 0m)
                margin = maximum * 0.01m;
            minimum -= margin;
            maximum += margin;

            DrawGrid(g, plot, minimum, maximum);
            DrawLine(g, plot, minimum, maximum);
        }

        private void DrawTitles(Graphics g, Rectangle plot)
        {
            using (StringFormat format = new StringFormat(StringFormatFlags.DirectionRightToLeft))
            {
                format.Alignment = StringAlignment.Center;
                g.DrawString("عدد وحدات العملة لكل دولار", Font, Brushes.DimGray, Width / 2f, 6, format);
                g.DrawString("التاريخ", Font, Brushes.DimGray, plot.Left + plot.Width / 2f, Height - 20, format);
            }
        }

        private void DrawGrid(Graphics g, Rectangle plot, decimal minimum, decimal maximum)
        {
            const int steps = 4;
            using (Pen gridPen = new Pen(Color.Gainsboro))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Far;
                format.LineAlignment = StringAlignment.Center;
                for (int i = 0; i <= steps; i++)
                {
                    float y = plot.Bottom - (float)i / steps * plot.Height;
                    decimal value = minimum + (maximum - minimum) * i / steps;
                    if (i > 0)
                        g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    g.DrawString(value.ToString("0.0000", CultureInfo.InvariantCulture),
                        Font, Brushes.DimGray, plot.Left - 6, y, format);
                }
            }
        }

        private void DrawLine(Graphics g, Rectangle plot, decimal minimum, decimal maximum)
        {
            // نقطة لكل يوم متوفر فقط
            PointF[] positions = new PointF[_points.Count];
            float slot = (float)plot.Width / _points.Count;
            for (int i = 0; i < _points.Count; i++)
            {
                float ratio = (float)((_points[i].Rate - minimum) / (maximum - minimum));
                positions[i] = new PointF(plot.Left + slot * i + slot / 2, plot.Bottom - ratio * plot.Height);
            }

            Color color = Color.FromArgb(46, 125, 50);
            using (Pen linePen = new Pen(color, 3))
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                if (positions.Length > 1)
                    g.DrawLines(linePen, positions);

                // عند كثرة الأيام تُعرض بعض التواريخ حتى لا تتداخل
                int labelEvery = Math.Max(1, (int)Math.Ceiling(45f / slot));
                for (int i = 0; i < positions.Length; i++)
                {
                    g.FillEllipse(brush, positions[i].X - 4, positions[i].Y - 4, 8, 8);
                    if (i % labelEvery == 0)
                        g.DrawString(_points[i].Date.ToString("dd-MM", CultureInfo.InvariantCulture),
                            Font, Brushes.DimGray, positions[i].X, plot.Bottom + 5, format);
                }
            }
        }
    }
}
