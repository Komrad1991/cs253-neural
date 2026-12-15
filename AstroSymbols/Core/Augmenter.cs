using System;
using System.Collections.Generic;

namespace AstroSymbols
{
    /// <summary>
    /// Расширение обучающей выборки искажениями. Рукописных образов всегда мало,
    /// поэтому один и тот же образ подаётся сети несколько раз со случайными
    /// сдвигами, поворотами, изменением размера, толщины штриха и шумом.
    /// </summary>
    public static class Augmenter
    {
        /// <summary>
        /// Случайные варианты образа
        /// </summary>
        /// <param name="source">Исходный нормализованный образ</param>
        /// <param name="count">Сколько вариантов нужно получить</param>
        /// <param name="random">Источник случайности</param>
        /// <param name="rotation">Максимальный угол поворота, градусы</param>
        /// <param name="shift">Максимальный сдвиг, доля стороны образа</param>
        /// <param name="scale">Максимальное изменение размера, доля</param>
        /// <param name="morph">Менять толщину штриха</param>
        /// <param name="noise">Добавлять шум бинаризации</param>
        public static List<Glyph> Generate(Glyph source, int count, Random random,
            double rotation = 8.0, double shift = 0.06, double scale = 0.12,
            bool morph = true, bool noise = true)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            var variants = new List<Glyph>(Math.Max(0, count));
            if (count <= 0) return variants;

            for (int i = 0; i < count; i++)
            {
                double angle = (random.NextDouble() * 2.0 - 1.0) * rotation;
                double factor = 1.0 + (random.NextDouble() * 2.0 - 1.0) * scale;
                double dx = (random.NextDouble() * 2.0 - 1.0) * shift * source.Width;
                double dy = (random.NextDouble() * 2.0 - 1.0) * shift * source.Height;

                Glyph variant = source.Transform(angle, factor, dx, dy);

                if (morph && random.NextDouble() < 0.6)
                    variant = variant.Morph(random.NextDouble() < 0.5);

                if (noise && random.NextDouble() < 0.4)
                    variant = variant.AddNoise(random, 0.002);

                if (!variant.IsEmpty)
                    variants.Add(variant);
            }

            return variants;
        }

        /// <summary>
        /// Искажённые варианты рукописного образа для обучения. В отличие от <see cref="Generate"/>
        /// каждый вариант гарантированно отличается от исходного: поворот не меньше 3°,
        /// половина вариантов отражена, размер и сдвиг меняются всегда. Так выполняется
        /// требование задания – оригинал в выборку не попадает, только его искажения.
        /// </summary>
        /// <param name="source">Исходный нормализованный образ</param>
        /// <param name="count">Сколько вариантов нужно получить</param>
        /// <param name="random">Источник случайности</param>
        /// <param name="rotation">Максимальный угол поворота, градусы</param>
        /// <param name="shift">Максимальный сдвиг, доля стороны образа</param>
        /// <param name="scale">Максимальное изменение размера, доля</param>
        public static List<Glyph> GenerateDistorted(Glyph source, int count, Random random,
            double rotation = 10.0, double shift = 0.06, double scale = 0.12)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            var variants = new List<Glyph>(Math.Max(0, count));
            if (count <= 0) return variants;

            for (int i = 0; i < count; i++)
            {
                Glyph variant = source;

                if (random.NextDouble() < 0.5)
                    variant = variant.Mirror();

                double magnitude = 3.0 + random.NextDouble() * Math.Max(0.0, rotation - 3.0);
                double angle = random.NextDouble() < 0.5 ? -magnitude : magnitude;

                double factor = 1.0 + (random.NextDouble() < 0.5 ? -1.0 : 1.0) *
                                (0.05 + random.NextDouble() * Math.Max(0.0, scale - 0.05));

                double dx = (random.NextDouble() * 2.0 - 1.0) * shift * source.Width;
                double dy = (random.NextDouble() * 2.0 - 1.0) * shift * source.Height;

                variant = variant.Transform(angle, factor, dx, dy);

                if (random.NextDouble() < 0.5)
                    variant = variant.Morph(random.NextDouble() < 0.5);

                if (random.NextDouble() < 0.3)
                    variant = variant.AddNoise(random, 0.002);

                if (!variant.IsEmpty)
                    variants.Add(variant);
            }

            return variants;
        }
    }
}
