using System;
using System.Drawing;

namespace AstroSymbols
{
    /// <summary>
    /// Сенсорный слой: преобразование нормализованного образа в вектор признаков.
    ///
    /// Конфигурация сенсоров принципиально НЕ является понижением разрешения картинки
    /// (сопоставление с образцом не допускается): используются интегральные характеристики,
    /// которые не позволяют восстановить изображение попиксельно –
    /// проекции штриха на оси, число переходов «чёрное-белое» по строкам и столбцам,
    /// заполнение зон 4×4, радиальное распределение штриха относительно центра масс,
    /// диагональные проекции и число пересечений осевых линий.
    /// </summary>
    public static class FeatureExtractor
    {
        /// <summary>Число интервалов проекций по каждой оси</summary>
        public const int AxisBins = 16;

        /// <summary>Размер сетки зон</summary>
        public const int GridSize = 4;

        /// <summary>Число радиальных секторов</summary>
        public const int RadialBins = 8;

        /// <summary>Число интервалов диагональных проекций</summary>
        public const int DiagonalBins = 8;

        /// <summary>Пересечения осевых линий (2) + заполнение, пропорции, доля штриха (3)</summary>
        public const int ExtraCount = 5;

        /// <summary>
        /// Полное число сенсоров
        /// </summary>
        public const int Count = AxisBins * 4 + GridSize * GridSize + RadialBins + DiagonalBins * 2 + ExtraCount;

        /// <summary>
        /// Число групп сенсоров (для визуализации)
        /// </summary>
        public const int GroupCount = 9;

        private static readonly int[] GroupStarts =
        {
            0,                      // проекции на строки
            AxisBins,               // проекции на столбцы
            AxisBins * 2,           // переходы по строкам
            AxisBins * 3,           // переходы по столбцам
            AxisBins * 4,           // зоны 4x4
            AxisBins * 4 + GridSize * GridSize,                                    // радиальные секторы
            AxisBins * 4 + GridSize * GridSize + RadialBins,                       // диагональ ↘
            AxisBins * 4 + GridSize * GridSize + RadialBins + DiagonalBins,        // диагональ ↙
            AxisBins * 4 + GridSize * GridSize + RadialBins + DiagonalBins * 2     // прочее
        };

        private static readonly string[] GroupNames =
        {
            "Проекция на строки",
            "Проекция на столбцы",
            "Переходы по строкам",
            "Переходы по столбцам",
            "Заполнение зон 4×4",
            "Радиальные секторы",
            "Диагональ ↘",
            "Диагональ ↙",
            "Пересечения и пропорции"
        };

        public static string GroupName(int group)
        {
            if (group < 0 || group >= GroupNames.Length) return string.Empty;
            return GroupNames[group];
        }

        public static int GroupStart(int group)
        {
            if (group < 0) return 0;
            if (group >= GroupStarts.Length) return Count;
            return GroupStarts[group];
        }

        public static int GroupSize(int group)
        {
            return GroupStart(group + 1) - GroupStart(group);
        }

        public static int GroupOf(int index)
        {
            for (int g = GroupStarts.Length - 1; g >= 0; g--)
                if (index >= GroupStarts[g]) return g;
            return 0;
        }

        public static string Describe(int index)
        {
            int group = GroupOf(index);
            int local = index - GroupStart(group);
            return $"{GroupNames[group]} [{local + 1}/{GroupSize(group)}]";
        }

        /// <summary>
        /// Расчёт сенсоров по нормализованному образу
        /// </summary>
        public static float[] Extract(Glyph glyph)
        {
            if (glyph == null) throw new ArgumentNullException(nameof(glyph));

            int width = glyph.Width;
            int height = glyph.Height;
            byte[] ink = glyph.Ink;
            var features = new float[Count];

            var rowInk = new double[height];
            var rowTransitions = new double[height];
            var colInk = new double[width];
            var colTransitions = new double[width];

            for (int y = 0; y < height; y++)
            {
                int offset = y * width;
                int inkCount = 0;
                int transitions = 0;
                for (int x = 0; x < width; x++)
                {
                    int value = ink[offset + x];
                    if (value != 0)
                    {
                        ++inkCount;
                        ++colInk[x];
                    }
                    if (x > 0 && value != ink[offset + x - 1])
                        ++transitions;
                }
                rowInk[y] = inkCount;
                rowTransitions[y] = transitions;
            }

            for (int x = 0; x < width; x++)
            {
                int transitions = 0;
                for (int y = 1; y < height; y++)
                    if (ink[y * width + x] != ink[(y - 1) * width + x])
                        ++transitions;
                colTransitions[x] = transitions;
            }

            // 1. Проекции штриха на оси
            BinAxis(rowInk, AxisBins, width, 1.0, features, GroupStart(0));
            BinAxis(colInk, AxisBins, height, 1.0, features, GroupStart(1));

            // 2. Число переходов «чёрное-белое»: сколько раз строка/столбец пересекает штрих
            BinAxis(rowTransitions, AxisBins, 4.0, 1.0, features, GroupStart(2));
            BinAxis(colTransitions, AxisBins, 4.0, 1.0, features, GroupStart(3));

            // 3. Заполнение зон 4x4
            int gridStart = GroupStart(4);
            var cellInk = new int[GridSize * GridSize];
            for (int y = 0; y < height; y++)
            {
                int gy = Math.Min(GridSize - 1, y * GridSize / height);
                int offset = y * width;
                for (int x = 0; x < width; x++)
                    if (ink[offset + x] != 0)
                    {
                        int gx = Math.Min(GridSize - 1, x * GridSize / width);
                        ++cellInk[gy * GridSize + gx];
                    }
            }

            for (int gy = 0; gy < GridSize; gy++)
                for (int gx = 0; gx < GridSize; gx++)
                {
                    int x0 = gx * width / GridSize;
                    int x1 = (gx + 1) * width / GridSize;
                    int y0 = gy * height / GridSize;
                    int y1 = (gy + 1) * height / GridSize;
                    double area = Math.Max(1, (x1 - x0) * (y1 - y0));
                    features[gridStart + gy * GridSize + gx] = (float)(cellInk[gy * GridSize + gx] / area);
                }

            // 4. Радиальное распределение и диагональные проекции относительно центра масс
            int totalInk = 0;
            double sumX = 0, sumY = 0;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    if (ink[y * width + x] != 0)
                    {
                        ++totalInk;
                        sumX += x;
                        sumY += y;
                    }

            int radialStart = GroupStart(5);
            int diag1Start = GroupStart(6);
            int diag2Start = GroupStart(7);

            if (totalInk > 0)
            {
                double centerX = sumX / totalInk;
                double centerY = sumY / totalInk;
                var radial = new double[RadialBins];
                var diagonal1 = new double[DiagonalBins];
                var diagonal2 = new double[DiagonalBins];
                double diagonalSpan = width + height;

                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        if (ink[y * width + x] == 0) continue;

                        double angle = Math.Atan2(y - centerY, x - centerX);
                        int bin = (int)((angle + Math.PI) / (2 * Math.PI) * RadialBins);
                        if (bin < 0) bin = 0;
                        if (bin >= RadialBins) bin = RadialBins - 1;
                        radial[bin] += 1.0;

                        int d1 = (int)((x + y) / diagonalSpan * DiagonalBins);
                        if (d1 >= DiagonalBins) d1 = DiagonalBins - 1;
                        diagonal1[d1] += 1.0;

                        int d2 = (int)((x - y + height) / diagonalSpan * DiagonalBins);
                        if (d2 < 0) d2 = 0;
                        if (d2 >= DiagonalBins) d2 = DiagonalBins - 1;
                        diagonal2[d2] += 1.0;
                    }

                for (int i = 0; i < RadialBins; i++)
                    features[radialStart + i] = (float)(radial[i] / totalInk);
                for (int i = 0; i < DiagonalBins; i++)
                {
                    features[diag1Start + i] = (float)(diagonal1[i] / totalInk);
                    features[diag2Start + i] = (float)(diagonal2[i] / totalInk);
                }
            }

            // 5. Пересечения осевых линий и пропорции образа
            int extraStart = GroupStart(8);
            features[extraStart] = (float)Math.Min(1.0, CountRuns(ink, width, height, height / 2, true) / 6.0);
            features[extraStart + 1] = (float)Math.Min(1.0, CountRuns(ink, width, height, width / 2, false) / 6.0);

            Rectangle bounds = glyph.InkBounds;
            features[extraStart + 2] = (float)Math.Min(1.0, glyph.InkRatio);
            if (bounds.IsEmpty)
            {
                features[extraStart + 3] = 0f;
                features[extraStart + 4] = 0f;
            }
            else
            {
                features[extraStart + 3] = (float)(bounds.Width / (double)(bounds.Width + bounds.Height));
                features[extraStart + 4] = (float)Math.Min(1.0, totalInk / (double)(bounds.Width * bounds.Height));
            }

            return features;
        }

        /// <summary>
        /// Разбиение поосевых значений на интервалы с нормировкой
        /// </summary>
        private static void BinAxis(double[] values, int bins, double norm, double maxValue, float[] target,
            int offset)
        {
            int length = values.Length;
            var sums = new double[bins];
            var counts = new int[bins];

            for (int i = 0; i < length; i++)
            {
                int bin = Math.Min(bins - 1, i * bins / length);
                sums[bin] += values[i];
                ++counts[bin];
            }

            for (int b = 0; b < bins; b++)
            {
                double denominator = Math.Max(1.0, counts[b] * norm);
                double value = sums[b] / denominator;
                if (value > maxValue) value = maxValue;
                if (value < 0) value = 0;
                target[offset + b] = (float)value;
            }
        }

        /// <summary>
        /// Количество непрерывных участков штриха вдоль линии (пересечения осевой линии)
        /// </summary>
        private static int CountRuns(byte[] ink, int width, int height, int line, bool horizontal)
        {
            int runs = 0;
            bool inside = false;
            int length = horizontal ? width : height;

            for (int i = 0; i < length; i++)
            {
                int index = horizontal ? line * width + i : i * width + line;
                bool current = ink[index] != 0;
                if (current && !inside) ++runs;
                inside = current;
            }

            return runs;
        }
    }
}
