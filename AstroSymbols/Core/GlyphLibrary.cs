using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AstroSymbols
{
    /// <summary>
    /// Векторные эталоны астрологических символов.
    /// Используются только для генерации демонстрационного набора и для пиктограмм в интерфейсе;
    /// распознавание выполняется нейросетью по сенсорам, а не сопоставлением с этими эталонами.
    /// </summary>
    public static class GlyphLibrary
    {
        /// <summary>
        /// Пиктограмма класса для интерфейса
        /// </summary>
        public static Bitmap RenderIcon(int symbol, int size)
        {
            var bitmap = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var box = new RectangleF(size * 0.12f, size * 0.12f, size * 0.76f, size * 0.76f);
                Draw(g, symbol, box, Math.Max(1.2f, size * 0.05f), null, 0.0);
            }
            return bitmap;
        }

        /// <summary>
        /// Отрисовка символа в прямоугольник box. rnd != null – добавляются случайные
        /// искажения (наклон, перекос, дрожание линий), как у разных людей.
        /// </summary>
        public static void Draw(Graphics g, int symbol, RectangleF box, float strokeWidth, Random rnd, double jitter)
        {
            var transform = new Xf(box, rnd);
            using (var pen = new Pen(Color.Black, strokeWidth))
            using (var brush = new SolidBrush(Color.Black))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                DrawGlyph(g, pen, brush, symbol, transform, rnd, jitter);
            }
        }

        /// <summary>
        /// Символ в виде бинарной маски заданного размера
        /// </summary>
        public static Glyph Render(int symbol, int size, Random rnd, double jitter, double strokeScale = 1.0)
        {
            using (var bitmap = new Bitmap(size, size))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    var box = new RectangleF(size * 0.1f, size * 0.1f, size * 0.8f, size * 0.8f);
                    Draw(g, symbol, box, (float)Math.Max(1.5, size * 0.045 * strokeScale), rnd, jitter);
                }
                return Glyph.FromBitmap(bitmap, 128);
            }
        }

        private static void DrawGlyph(Graphics g, Pen pen, Brush brush, int symbol, Xf xf, Random rnd, double jitter)
        {
            switch (symbol)
            {
                case 0: // Солнце – круг с точкой
                    Circle(g, pen, xf, rnd, jitter, 0.5, 0.5, 0.32);
                    Dot(g, brush, xf, 0.5, 0.5, 0.065);
                    break;

                case 1: // Луна – серп, обращённый вправо
                    Arc(g, pen, xf, rnd, jitter, 0.56, 0.5, 0.300, 90, 180);
                    Arc(g, pen, xf, rnd, jitter, 0.70, 0.5, 0.331, 115, 130);
                    break;

                case 2: // Меркурий – рога, круг, крест
                    Arc(g, pen, xf, rnd, jitter, 0.5, 0.30, 0.24, 180, 180);
                    Circle(g, pen, xf, rnd, jitter, 0.5, 0.52, 0.21);
                    Line(g, pen, xf, rnd, jitter, 0.5, 0.73, 0.5, 0.94);
                    Line(g, pen, xf, rnd, jitter, 0.36, 0.85, 0.64, 0.85);
                    break;

                case 3: // Венера – круг и крест снизу
                    Circle(g, pen, xf, rnd, jitter, 0.5, 0.30, 0.24);
                    Line(g, pen, xf, rnd, jitter, 0.5, 0.54, 0.5, 0.94);
                    Line(g, pen, xf, rnd, jitter, 0.33, 0.74, 0.67, 0.74);
                    break;

                case 4: // Марс – круг со стрелкой вправо-вверх
                    Circle(g, pen, xf, rnd, jitter, 0.38, 0.62, 0.25);
                    Line(g, pen, xf, rnd, jitter, 0.55, 0.45, 0.85, 0.15);
                    Line(g, pen, xf, rnd, jitter, 0.85, 0.15, 0.60, 0.15);
                    Line(g, pen, xf, rnd, jitter, 0.85, 0.15, 0.85, 0.40);
                    break;

                case 5: // Юпитер – крючок, перекладина, ножка с засечкой
                    Arc(g, pen, xf, rnd, jitter, 0.34, 0.26, 0.20, 150, 230);
                    Line(g, pen, xf, rnd, jitter, 0.22, 0.42, 0.74, 0.42);
                    Line(g, pen, xf, rnd, jitter, 0.55, 0.42, 0.55, 0.92);
                    Line(g, pen, xf, rnd, jitter, 0.40, 0.72, 0.70, 0.72);
                    break;

                case 6: // Сатурн – крест и петля
                    Line(g, pen, xf, rnd, jitter, 0.42, 0.08, 0.42, 0.92);
                    Line(g, pen, xf, rnd, jitter, 0.24, 0.30, 0.60, 0.30);
                    Arc(g, pen, xf, rnd, jitter, 0.60, 0.62, 0.17, 300, 300);
                    Line(g, pen, xf, rnd, jitter, 0.42, 0.92, 0.74, 0.92);
                    break;

                case 7: // Уран – круг, стрелка вверх, две вертикальные черты
                    Circle(g, pen, xf, rnd, jitter, 0.5, 0.62, 0.19);
                    Line(g, pen, xf, rnd, jitter, 0.5, 0.43, 0.5, 0.08);
                    Line(g, pen, xf, rnd, jitter, 0.5, 0.08, 0.39, 0.21);
                    Line(g, pen, xf, rnd, jitter, 0.5, 0.08, 0.61, 0.21);
                    Line(g, pen, xf, rnd, jitter, 0.20, 0.50, 0.20, 0.80);
                    Line(g, pen, xf, rnd, jitter, 0.80, 0.50, 0.80, 0.80);
                    break;

                case 8: // Нептун – трезубец
                    Line(g, pen, xf, rnd, jitter, 0.5, 0.12, 0.5, 0.92);
                    Line(g, pen, xf, rnd, jitter, 0.22, 0.36, 0.78, 0.36);
                    Line(g, pen, xf, rnd, jitter, 0.24, 0.12, 0.24, 0.36);
                    Line(g, pen, xf, rnd, jitter, 0.76, 0.12, 0.76, 0.36);
                    Line(g, pen, xf, rnd, jitter, 0.5, 0.12, 0.40, 0.24);
                    Line(g, pen, xf, rnd, jitter, 0.5, 0.12, 0.60, 0.24);
                    break;

                case 9: // Плутон – круг, стойка и опора
                    Circle(g, pen, xf, rnd, jitter, 0.38, 0.30, 0.20);
                    Line(g, pen, xf, rnd, jitter, 0.38, 0.50, 0.38, 0.92);
                    Line(g, pen, xf, rnd, jitter, 0.38, 0.92, 0.74, 0.92);
                    break;
            }
        }

        private static double Jitter(Random rnd, double amplitude)
        {
            if (rnd == null || amplitude <= 0) return 0.0;
            return (rnd.NextDouble() * 2.0 - 1.0) * amplitude;
        }

        private static void Line(Graphics g, Pen pen, Xf xf, Random rnd, double jitter,
            double x1, double y1, double x2, double y2)
        {
            g.DrawLine(pen,
                xf.Point(x1 + Jitter(rnd, jitter), y1 + Jitter(rnd, jitter)),
                xf.Point(x2 + Jitter(rnd, jitter), y2 + Jitter(rnd, jitter)));
        }

        private static void Circle(Graphics g, Pen pen, Xf xf, Random rnd, double jitter,
            double cx, double cy, double radius)
        {
            PointF center = xf.Point(cx + Jitter(rnd, jitter), cy + Jitter(rnd, jitter));
            double r = (radius + Jitter(rnd, jitter * 0.4)) * xf.Scale;
            g.DrawEllipse(pen, (float)(center.X - r), (float)(center.Y - r), (float)(2 * r), (float)(2 * r));
        }

        private static void Arc(Graphics g, Pen pen, Xf xf, Random rnd, double jitter,
            double cx, double cy, double radius, float start, float sweep)
        {
            PointF center = xf.Point(cx + Jitter(rnd, jitter), cy + Jitter(rnd, jitter));
            double r = (radius + Jitter(rnd, jitter * 0.4)) * xf.Scale;
            g.DrawArc(pen, (float)(center.X - r), (float)(center.Y - r), (float)(2 * r), (float)(2 * r),
                start + xf.Angle, sweep);
        }

        private static void Dot(Graphics g, Brush brush, Xf xf, double cx, double cy, double radius)
        {
            PointF center = xf.Point(cx, cy);
            double r = radius * xf.Scale;
            g.FillEllipse(brush, (float)(center.X - r), (float)(center.Y - r), (float)(2 * r), (float)(2 * r));
        }

        /// <summary>
        /// Преобразование единичных координат символа (0..1) в пиксели с учётом наклона и перекоса
        /// </summary>
        private struct Xf
        {
            private readonly double centerX;
            private readonly double centerY;
            private readonly double scaleX;
            private readonly double scaleY;
            private readonly double rotation;
            private readonly double shear;
            private readonly double cos;
            private readonly double sin;

            public Xf(RectangleF box, Random rnd)
            {
                centerX = box.Left + box.Width / 2.0;
                centerY = box.Top + box.Height / 2.0;
                scaleX = box.Width;
                scaleY = box.Height;
                rotation = rnd == null ? 0.0 : (rnd.NextDouble() * 2.0 - 1.0) * 0.10;
                shear = rnd == null ? 0.0 : (rnd.NextDouble() * 2.0 - 1.0) * 0.06;
                cos = Math.Cos(rotation);
                sin = Math.Sin(rotation);
            }

            /// <summary>
            /// Средний масштаб – для радиусов окружностей
            /// </summary>
            public double Scale
            {
                get { return (scaleX + scaleY) / 2.0; }
            }

            /// <summary>
            /// Наклон в градусах, который нужно добавить к углам дуг
            /// </summary>
            public float Angle
            {
                get { return (float)(rotation * 180.0 / Math.PI); }
            }

            public PointF Point(double x, double y)
            {
                double px = x - 0.5 + shear * (y - 0.5);
                double py = y - 0.5;
                return new PointF(
                    (float)(centerX + (px * cos - py * sin) * scaleX),
                    (float)(centerY + (px * sin + py * cos) * scaleY));
            }
        }
    }
}
