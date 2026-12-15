using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace AstroSymbols
{
    /// <summary>
    /// Исходная фотография символа: файл, класс, нормализованный образ и миниатюра для просмотра
    /// </summary>
    public sealed class PhotoEntry
    {
        public string Path;
        public string FileName;
        public int Class = -1;
        public Glyph Glyph;
        public Bitmap Preview;
        public string Note = string.Empty;

        /// <summary>Лист с сеткой, который разбит на части вручную и в выборку не идёт</summary>
        public bool Split;
    }

    /// <summary>
    /// Искажённый вариант фотографии – именно он попадает в обучающую выборку
    /// </summary>
    public sealed class PhotoVariant
    {
        public int Class;
        public Glyph Glyph;
        public string Kind = string.Empty;
    }

    /// <summary>
    /// Набор рукописных фотографий из папки pictures. Файл называется по классу
    /// (sun.jpg, moon.jpg, mercury.jpg, …), поэтому подпись берётся из имени файла.
    /// Оригиналы в обучение не идут: из каждой фотографии генерируются только
    /// искажённые варианты – поворот, отражение, масштаб, сдвиг, толщина штриха, шум.
    /// </summary>
    public sealed class PhotoSet
    {
        /// <summary>Сторона миниатюры исходной фотографии для окна просмотра</summary>
        public const int PreviewSize = 160;

        /// <summary>Рабочая сторона кадра: фотографии телефона слишком велики для обработки целиком</summary>
        private const int WorkingSide = 900;

        /// <summary>
        /// Пометка в имени файла, которым лист уже разбит на части вручную
        /// (sun12.jpg → sun12-chast-1.jpg … sun12-chast-12.jpg)
        /// </summary>
        private const string PartMark = "-chast-";

        private static readonly string[] FileNames =
        {
            "sun", "moon", "mercury", "venus", "mars",
            "jupiter", "saturn", "uranus", "neptune", "pluto"
        };

        private static readonly string[] RussianNames =
        {
            "солнце", "луна", "меркурий", "венера", "марс",
            "юпитер", "сатурн", "уран", "нептун", "плутон"
        };

        public readonly List<PhotoEntry> Entries = new List<PhotoEntry>();

        /// <summary>Сколько листов пропущено: их части уже лежат в pictures отдельными файлами</summary>
        public int SplitCount { get; private set; }

        public string Folder { get; private set; }

        public int Count
        {
            get { return Entries.Count; }
        }

        /// <summary>Сколько фотографий удалось превратить в образ</summary>
        public int FoundCount
        {
            get
            {
                int count = 0;
                foreach (PhotoEntry entry in Entries)
                    if (entry.Glyph != null) ++count;
                return count;
            }
        }

        /// <summary>
        /// Поиск папки pictures: рядом с исполняемым файлом или выше по дереву каталогов
        /// </summary>
        public static string FindFolder()
        {
            string current = AppDomain.CurrentDomain.BaseDirectory;
            for (int level = 0; level < 7 && !string.IsNullOrEmpty(current); level++)
            {
                string candidate = Path.Combine(current, "pictures");
                if (Directory.Exists(candidate)) return candidate;

                DirectoryInfo parent = Directory.GetParent(current);
                if (parent == null) break;
                current = parent.FullName;
            }
            return null;
        }

        /// <summary>
        /// Класс по имени файла: sun.jpg, 03_venus.png, венера.jpg и т.п.
        /// Возвращает -1, если имя не совпало ни с одним классом.
        /// </summary>
        public static int ClassFromFileName(string fileName)
        {
            string name = Path.GetFileNameWithoutExtension(fileName);
            if (string.IsNullOrEmpty(name)) return -1;
            name = name.ToLowerInvariant();

            for (int i = 0; i < Symbols.Count; i++)
            {
                if (!Symbols.IsEnabled(i)) continue;
                if (name.Contains(FileNames[i])) return i;
                if (name.Contains(RussianNames[i])) return i;
            }
            return -1;
        }

        /// <summary>
        /// Есть ли рядом части этого листа: sun12.jpg → sun12-chast-1.jpg и т.д.
        /// Для самих частей всегда false.
        /// </summary>
        private static bool HasParts(List<string> files, string file)
        {
            string name = Path.GetFileNameWithoutExtension(file);
            if (string.IsNullOrEmpty(name)) return false;
            if (name.IndexOf(PartMark, StringComparison.OrdinalIgnoreCase) >= 0) return false;

            string prefix = name + PartMark;
            foreach (string other in files)
            {
                string otherName = Path.GetFileNameWithoutExtension(other);
                if (otherName != null && otherName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Загрузка всех фотографий папки и их предобработка тем же конвейером, что и кадры камеры
        /// </summary>
        public void Load(string folder, ImageProcessor processor, Action<int, int> progress = null)
        {
            if (processor == null) throw new ArgumentNullException(nameof(processor));
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
                throw new DirectoryNotFoundException("Папка с фотографиями не найдена: " + folder);

            Folder = folder;
            Entries.Clear();
            SplitCount = 0;

            var files = new List<string>();
            foreach (string pattern in new[] { "*.jpg", "*.jpeg", "*.png", "*.bmp" })
                files.AddRange(Directory.GetFiles(folder, pattern));
            files.Sort(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < files.Count; i++)
            {
                string file = files[i];
                var entry = new PhotoEntry
                {
                    Path = file,
                    FileName = Path.GetFileName(file),
                    Class = ClassFromFileName(file)
                };

                if (entry.Class < 0)
                {
                    entry.Note = "имя файла не совпало ни с одним включённым классом";
                    Entries.Add(entry);
                    if (progress != null) progress(i + 1, files.Count);
                    continue;
                }

                // Лист с сеткой разбит на части вручную и части лежат рядом отдельными
                // файлами. Целый лист в выборку не идёт: иначе каждая часть попала бы
                // в обучение дважды – сама по себе и внутри листа.
                if (HasParts(files, file))
                {
                    entry.Note = "лист разбит на части вручную – в выборку идут они";
                    entry.Split = true;
                    Entries.Add(entry);
                    ++SplitCount;
                    if (progress != null) progress(i + 1, files.Count);
                    continue;
                }

                try
                {
                    using (var original = new Bitmap(file))
                    using (var working = Downscale(original, WorkingSide))
                    {
                        entry.Preview = Fit(working, PreviewSize);

                        ProcessResult result = processor.Process(working);
                        try
                        {
                            if (result.Found)
                            {
                                entry.Glyph = result.Glyph;
                                entry.Note = result.Note;
                            }
                            else
                            {
                                entry.Note = string.IsNullOrEmpty(result.Note) ? "образ не найден" : result.Note;
                            }
                        }
                        finally
                        {
                            result.Dispose();
                        }
                    }
                }
                catch (Exception exception)
                {
                    entry.Note = "ошибка чтения: " + exception.Message;
                }

                Entries.Add(entry);
                if (progress != null) progress(i + 1, files.Count);
            }
        }

        /// <summary>
        /// Искажённые варианты всех распознанных фотографий. Оригиналы сюда не попадают.
        /// </summary>
        public List<PhotoVariant> BuildVariants(int perPhoto, Random random, Action<int, int> progress = null)
        {
            if (random == null) throw new ArgumentNullException(nameof(random));

            var variants = new List<PhotoVariant>();
            int total = FoundCount;
            int done = 0;

            foreach (PhotoEntry entry in Entries)
            {
                if (entry.Glyph == null) continue;

                List<Glyph> generated = Augmenter.GenerateDistorted(entry.Glyph, perPhoto, random);
                for (int i = 0; i < generated.Count; i++)
                {
                    variants.Add(new PhotoVariant
                    {
                        Class = entry.Class,
                        Glyph = generated[i],
                        Kind = "вариант " + (i + 1)
                    });
                }

                ++done;
                if (progress != null) progress(done, total);
            }

            return variants;
        }

        /// <summary>
        /// Уменьшение фотографии до рабочего размера с сохранением пропорций
        /// </summary>
        private static Bitmap Downscale(Bitmap source, int maxSide)
        {
            double factor = Math.Min(1.0, maxSide / (double)Math.Max(source.Width, source.Height));
            int width = Math.Max(1, (int)Math.Round(source.Width * factor));
            int height = Math.Max(1, (int)Math.Round(source.Height * factor));

            var result = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            using (Graphics graphics = Graphics.FromImage(result))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.DrawImage(source, new Rectangle(0, 0, width, height));
            }
            return result;
        }

        /// <summary>
        /// Вписывание изображения в белый квадрат заданной стороны
        /// </summary>
        public static Bitmap Fit(Bitmap source, int side)
        {
            var result = new Bitmap(side, side, PixelFormat.Format24bppRgb);
            using (Graphics graphics = Graphics.FromImage(result))
            {
                graphics.Clear(Color.White);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                double factor = Math.Min(side / (double)source.Width, side / (double)source.Height);
                int width = Math.Max(1, (int)Math.Round(source.Width * factor));
                int height = Math.Max(1, (int)Math.Round(source.Height * factor));
                graphics.DrawImage(source, new Rectangle((side - width) / 2, (side - height) / 2, width, height));
            }
            return result;
        }
    }
}
