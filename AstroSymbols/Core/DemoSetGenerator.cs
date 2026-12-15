using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace AstroSymbols
{
    /// <summary>
    /// Генератор демонстрационной выборки: синтетические «кадры камеры» с символом
    /// в случайном месте и случайного размера. Нужен, чтобы проверить и сравнить сети,
    /// когда под рукой нет камеры или ещё не собран рукописный набор.
    /// Образы проходят тот же путь предобработки, что и настоящие кадры.
    /// </summary>
    public static class DemoSetGenerator
    {
        /// <summary>
        /// Синтетический кадр с одним символом
        /// </summary>
        public static Bitmap RenderFrame(int symbol, int width, int height, Random random)
        {
            var frame = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(frame))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Неравномерное освещение бумаги – проверка адаптивной бинаризации
                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    Color.FromArgb(255, 255, 255),
                    Color.FromArgb(206, 208, 212),
                    random.Next(0, 360)))
                    g.FillRectangle(brush, 0, 0, width, height);

                int minSide = (int)(Math.Min(width, height) * 0.34);
                int maxSide = (int)(Math.Min(width, height) * 0.62);
                int size = random.Next(minSide, maxSide + 1);

                int centerX = width / 2 + random.Next(-width / 8, width / 8 + 1);
                int centerY = height / 2 + random.Next(-height / 8, height / 8 + 1);

                // Рукописный образ никогда не повторяет эталон: пропорции, толщина штриха,
                // дрожание линии и небольшой наклон меняются от образца к образцу.
                // Разброс сознательно широкий: именно разнообразие, а не количество образов,
                // определяет устойчивость на реальной камере (см. README, раздел о выборке)
                double aspect = 1.0 + (random.NextDouble() * 0.30 - 0.15);
                double jitter = 0.01 + random.NextDouble() * 0.12;
                float angle = (float)(random.NextDouble() * 20.0 - 10.0);

                var box = new RectangleF(centerX - (float)(size * aspect) / 2f, centerY - size / 2f,
                    (float)(size * aspect), size);

                // Толщина штриха – от тонкой ручки до толстого маркера
                float stroke = random.NextDouble() < 0.25
                    ? 1.5f + (float)random.NextDouble() * 1.5f
                    : (float)Math.Max(3.0, size * (0.03 + random.NextDouble() * 0.05));

                GraphicsState state = g.Save();
                g.TranslateTransform(centerX, centerY);
                g.RotateTransform(angle);
                g.TranslateTransform(-centerX, -centerY);
                GlyphLibrary.Draw(g, symbol, box, stroke, random, jitter);
                g.Restore(state);
            }

            AddNoise(frame, random, 0.02);

            // Бледный штрих: контраст ниже, как на кадре с плохим освещением
            if (random.NextDouble() < 0.25)
                Fade(frame, random.Next(90, 150));

            return frame;
        }

        /// <summary>
        /// Демонстрационная выборка: perClass образов каждого включённого класса
        /// </summary>
        public static Dataset Generate(ImageProcessor processor, int perClass, Random random,
            Action<int> progress = null)
        {
            if (processor == null) throw new ArgumentNullException(nameof(processor));

            var dataset = new Dataset();
            int width = 640;
            int height = 480;

            int[] active = Symbols.ActiveIndices();
            for (int index = 0; index < active.Length; index++)
            {
                int symbol = active[index];
                int added = 0;
                int attempts = 0;
                int limit = perClass * 6 + 20;

                while (added < perClass && attempts < limit)
                {
                    ++attempts;
                    using (Bitmap frame = RenderFrame(symbol, width, height, random))
                    {
                        ProcessResult result = processor.Process(frame);
                        try
                        {
                            if (!result.Found) continue;
                            dataset.Add(new Sample(FeatureExtractor.Extract(result.Glyph), symbol, "демо"));
                            ++added;
                        }
                        finally
                        {
                            result.Dispose();
                        }
                    }
                }

                if (progress != null) progress(index + 1);
            }

            return dataset;
        }

        private static void AddNoise(Bitmap bitmap, Random random, double ratio)
        {
            int width = bitmap.Width;
            int height = bitmap.Height;
            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite,
                PixelFormat.Format24bppRgb);
            try
            {
                unsafe
                {
                    byte* row = (byte*)data.Scan0;
                    int count = (int)(width * height * ratio);
                    for (int i = 0; i < count; i++)
                    {
                        int x = random.Next(width);
                        int y = random.Next(height);
                        byte* pixel = row + y * data.Stride + x * 3;
                        int delta = random.Next(-26, 27);
                        for (int channel = 0; channel < 3; channel++)
                        {
                            int value = pixel[channel] + delta;
                            pixel[channel] = (byte)(value < 0 ? 0 : value > 255 ? 255 : value);
                        }
                    }
                }
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }

        /// <summary>
        /// Снижение контраста кадра: все уровни «подтягиваются» к белому,
        /// как при слабом освещении или бледном маркере
        /// </summary>
        private static void Fade(Bitmap bitmap, int amount)
        {
            int width = bitmap.Width;
            int height = bitmap.Height;
            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite,
                PixelFormat.Format24bppRgb);
            try
            {
                unsafe
                {
                    byte* row = (byte*)data.Scan0;
                    for (int y = 0; y < height; y++)
                    {
                        byte* line = row + y * data.Stride;
                        for (int x = 0; x < width; x++)
                        {
                            byte* pixel = line + x * 3;
                            for (int channel = 0; channel < 3; channel++)
                            {
                                int value = pixel[channel] + amount;
                                pixel[channel] = (byte)(value > 255 ? 255 : value);
                            }
                        }
                    }
                }
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }
    }
}
