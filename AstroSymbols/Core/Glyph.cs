using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace AstroSymbols
{
    /// <summary>
    /// Бинарный образ символа: маска, где 1 – штрих (чернила), 0 – фон.
    /// Все дальнейшие операции (нормализация, искажения, сенсоры) выполняются над этой маской,
    /// а не над пикселями кадра.
    /// </summary>
    public sealed class Glyph
    {
        public readonly int Width;
        public readonly int Height;

        /// <summary>
        /// Маска: 1 – штрих, 0 – фон
        /// </summary>
        public readonly byte[] Ink;

        public Glyph(int width, int height)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
            Width = width;
            Height = height;
            Ink = new byte[width * height];
        }

        private Glyph(int width, int height, byte[] ink)
        {
            Width = width;
            Height = height;
            Ink = ink;
        }

        public byte this[int x, int y]
        {
            get { return Ink[y * Width + x]; }
            set { Ink[y * Width + x] = value; }
        }

        public int InkCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Ink.Length; i++)
                    count += Ink[i];
                return count;
            }
        }

        public double InkRatio
        {
            get { return InkCount / (double)(Width * Height); }
        }

        public bool IsEmpty
        {
            get { return InkCount == 0; }
        }

        /// <summary>
        /// Рамка, в которую вписан образ (без пустых полей)
        /// </summary>
        public Rectangle InkBounds
        {
            get
            {
                int minX = Width, minY = Height, maxX = -1, maxY = -1;
                for (int y = 0; y < Height; y++)
                    for (int x = 0; x < Width; x++)
                    {
                        if (Ink[y * Width + x] == 0) continue;
                        if (x < minX) minX = x;
                        if (y < minY) minY = y;
                        if (x > maxX) maxX = x;
                        if (y > maxY) maxY = y;
                    }

                if (maxX < 0) return Rectangle.Empty;
                return new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
            }
        }

        public Glyph Clone()
        {
            return new Glyph(Width, Height, (byte[])Ink.Clone());
        }

        /// <summary>
        /// Преобразование образа к другому размеру (ближайший сосед)
        /// </summary>
        public Glyph Resize(int width, int height)
        {
            var result = new Glyph(width, height);
            for (int y = 0; y < height; y++)
            {
                int sy = y * Height / height;
                for (int x = 0; x < width; x++)
                {
                    int sx = x * Width / width;
                    result.Ink[y * width + x] = Ink[sy * Width + sx];
                }
            }
            return result;
        }

        /// <summary>
        /// Аффинное преобразование маски: поворот вокруг центра, масштаб и сдвиг.
        /// Обратное отображение координат с билинейной интерполяцией – штрихи не «рвутся».
        /// </summary>
        public Glyph Transform(double angleDeg, double scale, double shiftX, double shiftY)
        {
            if (scale <= 0.05) scale = 0.05;

            double rad = angleDeg * Math.PI / 180.0;
            double cos = Math.Cos(rad);
            double sin = Math.Sin(rad);

            var result = new Glyph(Width, Height);
            double cx = Width / 2.0;
            double cy = Height / 2.0;

            for (int y = 0; y < Height; y++)
            {
                double py = y + 0.5 - cy - shiftY;
                for (int x = 0; x < Width; x++)
                {
                    double px = x + 0.5 - cx - shiftX;

                    double rx = (px * cos + py * sin) / scale + cx;
                    double ry = (-px * sin + py * cos) / scale + cy;

                    if (Sample(rx, ry) >= 0.5)
                        result.Ink[y * Width + x] = 1;
                }
            }

            return result;
        }

        /// <summary>
        /// Зеркальное отражение образа по горизонтали.
        /// Задание прямо разрешает отзеркаливать рукописные образы при расширении выборки.
        /// </summary>
        public Glyph Mirror()
        {
            var result = new Glyph(Width, Height);
            for (int y = 0; y < Height; y++)
            {
                int row = y * Width;
                for (int x = 0; x < Width; x++)
                    result.Ink[row + (Width - 1 - x)] = Ink[row + x];
            }
            return result;
        }

        /// <summary>
        /// Билинейная выборка маски в точке (x, y); вне образа – 0
        /// </summary>
        private double Sample(double x, double y)
        {
            int x0 = (int)Math.Floor(x - 0.5);
            int y0 = (int)Math.Floor(y - 0.5);
            double fx = x - 0.5 - x0;
            double fy = y - 0.5 - y0;

            double v00 = At(x0, y0);
            double v10 = At(x0 + 1, y0);
            double v01 = At(x0, y0 + 1);
            double v11 = At(x0 + 1, y0 + 1);

            return v00 * (1 - fx) * (1 - fy) + v10 * fx * (1 - fy) + v01 * (1 - fx) * fy + v11 * fx * fy;
        }

        private double At(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return 0;
            return Ink[y * Width + x];
        }

        /// <summary>
        /// Утолщение (dilate) или утоньшение (erode) штриха крестообразным элементом 3x3.
        /// Имитирует разную толщину ручки у разных людей.
        /// </summary>
        public Glyph Morph(bool dilate)
        {
            var result = new Glyph(Width, Height);
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                {
                    byte value = Ink[y * Width + x];
                    if (dilate)
                    {
                        if (value == 0 &&
                            (At(x - 1, y) > 0 || At(x + 1, y) > 0 || At(x, y - 1) > 0 || At(x, y + 1) > 0))
                            value = 1;
                    }
                    else if (value > 0 &&
                             (At(x - 1, y) == 0 || At(x + 1, y) == 0 || At(x, y - 1) == 0 || At(x, y + 1) == 0))
                        value = 0;

                    result.Ink[y * Width + x] = value;
                }
            return result;
        }

        /// <summary>
        /// Замена случайных пикселей – имитация шума бинаризации
        /// </summary>
        public Glyph AddNoise(Random random, double ratio)
        {
            var result = Clone();
            int count = (int)(Ink.Length * ratio);
            for (int i = 0; i < count; i++)
            {
                int index = random.Next(Ink.Length);
                result.Ink[index] = (byte)(1 - result.Ink[index]);
            }
            return result;
        }

        /// <summary>
        /// Представление маски для отображения: штрих – чёрный, фон – белый
        /// </summary>
        public Bitmap ToBitmap()
        {
            var bitmap = new Bitmap(Width, Height, PixelFormat.Format24bppRgb);
            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb);
            try
            {
                unsafe
                {
                    byte* row = (byte*)data.Scan0;
                    for (int y = 0; y < Height; y++)
                    {
                        byte* pixel = row + y * data.Stride;
                        for (int x = 0; x < Width; x++)
                        {
                            byte value = Ink[y * Width + x] != 0 ? (byte)0 : (byte)255;
                            pixel[x * 3] = value;
                            pixel[x * 3 + 1] = value;
                            pixel[x * 3 + 2] = value;
                        }
                    }
                }
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
            return bitmap;
        }

        /// <summary>
        /// Построение маски по готовому изображению: штрихом считается пиксель темнее порога
        /// </summary>
        public static Glyph FromBitmap(Bitmap bitmap, byte threshold = 128)
        {
            int width = bitmap.Width;
            int height = bitmap.Height;
            var result = new Glyph(width, height);

            using (var rgb = new Bitmap(width, height, PixelFormat.Format24bppRgb))
            {
                using (Graphics g = Graphics.FromImage(rgb))
                    g.DrawImage(bitmap, new Rectangle(0, 0, width, height));

                BitmapData data = rgb.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly,
                    PixelFormat.Format24bppRgb);
                try
                {
                    unsafe
                    {
                        byte* row = (byte*)data.Scan0;
                        for (int y = 0; y < height; y++)
                        {
                            byte* pixel = row + y * data.Stride;
                            for (int x = 0; x < width; x++)
                            {
                                int b = pixel[x * 3];
                                int g = pixel[x * 3 + 1];
                                int r = pixel[x * 3 + 2];
                                int luminance = (r * 2125 + g * 7154 + b * 722) / 10000;
                                if (luminance < threshold)
                                    result.Ink[y * width + x] = 1;
                            }
                        }
                    }
                }
                finally
                {
                    rgb.UnlockBits(data);
                }
            }

            return result;
        }
    }
}
