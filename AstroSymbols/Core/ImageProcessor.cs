using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace AstroSymbols
{
    /// <summary>
    /// Настройки предобработки кадра: отсечение полей, бинаризация, обрезка до образа
    /// </summary>
    public sealed class ProcessingSettings
    {
        /// <summary>Отступ от края кадра, px</summary>
        public int Border = 12;

        /// <summary>Брать центральный квадрат кадра (камера обычно 4:3).
        /// По умолчанию выключено: обрезка по сторонам отрезает части крупного символа.</summary>
        public bool CropCenterSquare = false;

        /// <summary>Адаптивная (локальная) бинаризация вместо глобального порога</summary>
        public bool AdaptiveThreshold = true;

        /// <summary>Глобальный порог яркости</summary>
        public byte Threshold = 140;

        /// <summary>Предел разницы яркости для адаптивного порога (0..1)</summary>
        public double DifferenceLimit = 0.15;

        /// <summary>Размер медианного фильтра (0 – выключен, 3 или 5)</summary>
        public int Median = 3;

        /// <summary>Отступ вокруг образа при вписывании в квадрат (доля стороны)</summary>
        public double Margin = 0.10;

        /// <summary>Размер стороны нормализованного образа</summary>
        public int CanvasSize = 96;

        /// <summary>Минимальная доля штриха, ниже которой образ считается отсутствующим</summary>
        public double MinInkRatio = 0.008;

        /// <summary>Минимальная площадь связной области, px</summary>
        public int MinComponentArea = 12;

        public ProcessingSettings Clone()
        {
            return (ProcessingSettings)MemberwiseClone();
        }
    }

    /// <summary>
    /// Результат обработки кадра. Битмапы Frame и Binary принадлежат результату –
    /// вызывающая сторона обязана освободить их, когда они больше не нужны.
    /// </summary>
    public sealed class ProcessResult
    {
        /// <summary>Нормализованный образ (то, что «видит» сеть)</summary>
        public Glyph Glyph;

        /// <summary>Кадр после отсечения полей</summary>
        public Bitmap Frame;

        /// <summary>Бинаризованный кадр (штрих чёрный, фон белый)</summary>
        public Bitmap Binary;

        /// <summary>Рамка образа на бинаризованном кадре</summary>
        public Rectangle Bounds;

        /// <summary>Рамка найденного листа бумаги (пусто – лист не выделен, поиск по всему кадру)</summary>
        public Rectangle Paper;

        /// <summary>Найден ли образ на кадре</summary>
        public bool Found;

        /// <summary>Пояснение для интерфейса</summary>
        public string Note = string.Empty;

        /// <summary>Количество связных областей (штрихов), принятых за образ</summary>
        public int Components;

        public void Dispose()
        {
            if (Frame != null) { Frame.Dispose(); Frame = null; }
            if (Binary != null) { Binary.Dispose(); Binary = null; }
        }
    }

    /// <summary>
    /// Предобработка кадра с веб-камеры: кадр → бинарный образ символа.
    /// Порядок: отсечение полей → яркость → медианный фильтр → бинаризация →
    /// отсечение шума и поиск рамки образа → масштабирование в квадрат с сохранением пропорций.
    /// </summary>
    public sealed class ImageProcessor
    {
        public ProcessingSettings Settings { get; } = new ProcessingSettings();

        public ProcessResult Process(Bitmap frame)
        {
            if (frame == null) throw new ArgumentNullException(nameof(frame));

            var result = new ProcessResult();
            Rectangle roi = ComputeRoi(frame.Width, frame.Height);
            if (roi.Width < 16 || roi.Height < 16)
            {
                result.Note = "Кадр слишком мал";
                return result;
            }

            int width = roi.Width;
            int height = roi.Height;

            result.Frame = Crop(frame, roi);
            byte[] gray = ToGray(result.Frame);

            if (Settings.Median >= 3)
                gray = MedianFilter(gray, width, height, Settings.Median);

            byte[] ink = Binarize(gray, width, height);

            // Символ рисуется на листе бумаги, поэтому сначала ищем лист:
            // так из образа гарантированно уходят стол, тень и посторонние предметы
            Rectangle search = FindPaper(gray, width, height);
            result.Paper = search;

            int components;
            Rectangle bounds = FindBounds(ink, width, height, search, out components);
            result.Components = components;
            result.Bounds = bounds;

            if (bounds.IsEmpty)
            {
                result.Binary = ToBitmap(ink, width, height);
                result.Note = "Образ не найден";
                return result;
            }

            Glyph glyph = Normalize(ink, width, height, bounds);
            result.Binary = ToBitmap(ink, width, height);
            result.Glyph = glyph;

            if (glyph.InkRatio < Settings.MinInkRatio)
            {
                result.Note = "Слишком мало штриха – образ не найден";
                return result;
            }

            result.Found = true;
            result.Note = $"Образ: {bounds.Width}×{bounds.Height}, штрихов: {components}, заполнение {glyph.InkRatio:P1}";

            // Подсказка оператору: если «образ» совпал с кадром целиком, в него попал фон
            if (bounds.Width > width * 0.92 && bounds.Height > height * 0.92)
                result.Note += " · образ совпал с кадром, в него попал фон – нужен белый лист";

            return result;
        }

        /// <summary>
        /// Рабочая область кадра: центральный квадрат без отступа либо весь кадр
        /// </summary>
        public Rectangle ComputeRoi(int width, int height)
        {
            int border = Math.Max(0, Settings.Border);
            Rectangle roi;
            if (Settings.CropCenterSquare)
            {
                int side = Math.Min(width, height) - 2 * border;
                if (side <= 0) side = Math.Min(width, height);
                roi = new Rectangle((width - side) / 2, (height - side) / 2, side, side);
            }
            else
            {
                roi = new Rectangle(0, 0, width, height);
                if (border > 0 && width > 4 * border && height > 4 * border)
                    roi = new Rectangle(border, border, width - 2 * border, height - 2 * border);
            }
            return roi;
        }

        private static Bitmap Crop(Bitmap frame, Rectangle roi)
        {
            var bitmap = new Bitmap(roi.Width, roi.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(frame, new Rectangle(0, 0, roi.Width, roi.Height), roi, GraphicsUnit.Pixel);
            }
            return bitmap;
        }

        /// <summary>
        /// Яркость кадра в массив 0..255
        /// </summary>
        private static byte[] ToGray(Bitmap rgb)
        {
            int width = rgb.Width;
            int height = rgb.Height;
            var gray = new byte[width * height];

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
                        int offset = y * width;
                        for (int x = 0; x < width; x++)
                        {
                            int b = pixel[x * 3];
                            int g = pixel[x * 3 + 1];
                            int r = pixel[x * 3 + 2];
                            gray[offset + x] = (byte)((r * 2125 + g * 7154 + b * 722) / 10000);
                        }
                    }
                }
            }
            finally
            {
                rgb.UnlockBits(data);
            }

            return gray;
        }

        private static byte[] MedianFilter(byte[] gray, int width, int height, int size)
        {
            int radius = size / 2;
            var result = new byte[gray.Length];
            var window = new byte[size * size];

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    int count = 0;
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        int sy = y + dy;
                        if (sy < 0) sy = 0;
                        else if (sy >= height) sy = height - 1;
                        for (int dx = -radius; dx <= radius; dx++)
                        {
                            int sx = x + dx;
                            if (sx < 0) sx = 0;
                            else if (sx >= width) sx = width - 1;
                            window[count++] = gray[sy * width + sx];
                        }
                    }

                    // Сортировка вставками – окно маленькое
                    for (int i = 1; i < count; i++)
                    {
                        byte value = window[i];
                        int j = i - 1;
                        while (j >= 0 && window[j] > value)
                        {
                            window[j + 1] = window[j];
                            --j;
                        }
                        window[j + 1] = value;
                    }

                    result[y * width + x] = window[count / 2];
                }

            return result;
        }

        /// <summary>
        /// Бинаризация: адаптивный порог Брэдли либо глобальный порог
        /// </summary>
        private byte[] Binarize(byte[] gray, int width, int height)
        {
            var ink = new byte[gray.Length];

            if (!Settings.AdaptiveThreshold)
            {
                for (int i = 0; i < gray.Length; i++)
                    ink[i] = gray[i] < Settings.Threshold ? (byte)1 : (byte)0;
                return ink;
            }

            int stride = width + 1;
            var integral = new long[stride * (height + 1)];
            for (int y = 0; y < height; y++)
            {
                long rowSum = 0;
                for (int x = 0; x < width; x++)
                {
                    rowSum += gray[y * width + x];
                    integral[(y + 1) * stride + (x + 1)] = integral[y * stride + (x + 1)] + rowSum;
                }
            }

            int radius = Math.Max(4, Math.Min(width, height) / 16);
            double limit = Settings.DifferenceLimit;

            for (int y = 0; y < height; y++)
            {
                int y0 = Math.Max(0, y - radius);
                int y1 = Math.Min(height - 1, y + radius);
                for (int x = 0; x < width; x++)
                {
                    int x0 = Math.Max(0, x - radius);
                    int x1 = Math.Min(width - 1, x + radius);

                    long sum = integral[(y1 + 1) * stride + (x1 + 1)]
                               - integral[y0 * stride + (x1 + 1)]
                               - integral[(y1 + 1) * stride + x0]
                               + integral[y0 * stride + x0];
                    int count = (x1 - x0 + 1) * (y1 - y0 + 1);
                    double mean = sum / (double)count;

                    if (gray[y * width + x] < mean * (1.0 - limit))
                        ink[y * width + x] = 1;
                }
            }

            return ink;
        }

        /// <summary>
        /// Отсечение мелкого шума и поиск рамки символа.
        ///
        /// Просто объединять рамки всех найденных штрихов нельзя: кроме символа в бинарное
        /// изображение попадают стол, тень и край листа, рамка растягивается на весь кадр,
        /// и сеть видит не символ, а «кашу», выдавая один и тот же класс. Поэтому поиск идёт
        /// в два шага: определяется лист бумаги (символ рисуется на нём), а затем внутри листа
        /// выбирается самый крупный по рамке штрих, к которому присоединяются только близкие
        /// штрихи того же символа.
        ///
        /// Опираться на «штрих касается края кадра» нельзя: крупный символ, обрезанный полями
        /// кадра, тоже касается края, и тогда опорной точкой становится случайная мелкая точка
        /// внутри символа – именно так Меркурий превращался в Венеру.
        /// </summary>
        private Rectangle FindBounds(byte[] ink, int width, int height, Rectangle search, out int components)
        {
            components = 0;

            List<InkComponent> found = CollectComponents(ink, width, height, Settings.MinComponentArea);
            if (found.Count == 0) return Rectangle.Empty;

            // Лист мог быть найден неверно (блик, тень, градиент освещения). Тогда внутри
            // него не окажется ни одного штриха, и образ терялся бы целиком. В этом случае
            // поиск повторяется по всему кадру: лучше рискнуть фоном, чем потерять символ.
            Rectangle result = SelectBounds(ink, found, width, height, search, out components);
            if (!result.IsEmpty || search.IsEmpty) return result;

            List<InkComponent> all = CollectComponents(ink, width, height, Settings.MinComponentArea);
            return SelectBounds(ink, all, width, height, Rectangle.Empty, out components);
        }

        /// <summary>
        /// Выбор рамки образа внутри заданной области поиска
        /// </summary>
        private Rectangle SelectBounds(byte[] ink, List<InkComponent> found, int width, int height,
            Rectangle search, out int components)
        {
            components = 0;
            if (found.Count == 0) return Rectangle.Empty;

            if (search.IsEmpty) search = new Rectangle(0, 0, width, height);

            var inside = new List<InkComponent>();
            var candidates = new List<InkComponent>();

            foreach (InkComponent component in found)
            {
                Rectangle bounds = component.Bounds;

                // Фон, тень и край листа всегда растянуты почти на весь кадр – это не символ.
                // Проверять «штрих касается края» нельзя: обрезанный полями кадра символ
                // тоже касается края, и тогда опорным станет случайная точка внутри него.
                if (bounds.Width >= width * 0.9 && bounds.Height >= height * 0.9) continue;

                // Обводка листа повторяет его рамку – её нельзя принимать за символ.
                // Сравнивать нужно с рамкой листа, а не с рамкой поиска: поиск идёт по
                // всему кадру, когда лист не найден, и тогда правило не срабатывало.
                if (TouchesAllSides(bounds, search)) continue;

                // Сплошное пятно почти без просветов – это тень или засветка, а не рисунок:
                // у нарисованного символа штрих тонкий, и внутри рамки много белого.
                if (IsSolidBlob(component)) continue;

                // Штрих целиком внутри листа – обычный случай
                if (search.Contains(bounds))
                {
                    inside.Add(component);
                    candidates.Add(component);
                    continue;
                }

                // Штрих выходит за край листа: посторонний предмет (стол, рука) отсекается,
                // но символ, обрезанный краем листа, должен остаться в образе
                Rectangle clipped = Rectangle.Intersect(bounds, search);
                long clippedArea = (long)clipped.Width * clipped.Height;
                if (clippedArea * 10 >= (long)Extent(component) * 6)
                    inside.Add(component);
            }

            // Внутри листа ничего нет – значит символ выходит за его край, берём всё пересекающееся
            if (candidates.Count == 0) candidates = inside;
            if (candidates.Count == 0) return Rectangle.Empty;

            // Опорный штрих – самый крупный по занимаемой площади участку кадра
            // (учитывается рамка, а не число пикселей: у окружности и кольца штрих
            // тонкий, а сам символ большой)
            InkComponent anchor = candidates[0];
            foreach (InkComponent component in candidates)
                if (Extent(component) > Extent(anchor))
                    anchor = component;

            var used = new List<InkComponent> { anchor };
            Rectangle result = anchor.Bounds;

            // Штрихи одного символа (точка в круге, рожки, перекладины) расположены рядом,
            // поэтому присоединяем всё, что попадает в расширенную рамку уже собранного образа.
            // Зазор фиксированный и считается от кадра, а не от размера образа: иначе
            // на крупном символе он раздувается и «прилипает» к посторонним штрихам по всему кадру.
            int gap = Math.Max(8, (int)(Math.Min(width, height) * 0.07));

            for (int pass = 0; pass < 4; pass++)
            {
                bool grown = false;
                Rectangle expanded = Rectangle.Inflate(result, gap, gap);

                // Присоединяем и штрихи, целиком лежащие на листе, и штрихи, обрезанные
                // его краем: крупный символ часто выходит за отступ листа, и если такие
                // штрихи не присоединять, они стираются и в образе остаётся одна точка.
                foreach (InkComponent component in inside)
                {
                    if (used.Contains(component)) continue;
                    if (!expanded.IntersectsWith(component.Bounds)) continue;

                    used.Add(component);
                    result = Rectangle.Union(result, component.Bounds);
                    grown = true;
                }

                if (!grown) break;
            }

            // Остальное – посторонние штрихи, в образ они не входят
            foreach (InkComponent component in found)
                if (!used.Contains(component))
                    Erase(ink, component);

            components = used.Count;
            return result;
        }

        /// <summary>
        /// Поиск листа бумаги: самая крупная светлая область кадра.
        /// Символ рисуется на листе, поэтому искать штрихи нужно внутри листа –
        /// так из образа гарантированно исключаются стол, тень и посторонние предметы,
        /// а крупный символ не отбрасывается как «фон».
        /// Возвращает рамку листа с небольшим отступом либо Rectangle.Empty,
        /// если светлая область не похожа на лист (слишком мала или не выделяется по яркости).
        /// </summary>
        private static Rectangle FindPaper(byte[] gray, int width, int height)
        {
            int threshold = OtsuThreshold(gray);

            var bright = new byte[gray.Length];
            for (int i = 0; i < gray.Length; i++)
                if (gray[i] > threshold)
                    bright[i] = 1;

            int minArea = Math.Max(1, (int)(width * (long)height * 0.12));
            List<InkComponent> blobs = CollectComponents(bright, width, height, minArea);
            if (blobs.Count == 0) return Rectangle.Empty;

            InkComponent paper = blobs[0];
            foreach (InkComponent blob in blobs)
                if (Extent(blob) > Extent(paper))
                    paper = blob;

            // Штрихи символа делят светлую маску листа на куски, поэтому рамка листа –
            // это объединение всех крупных светлых областей, а не только самой большой.
            // Иначе лист, перечёркнутый длинной линией, определяется наполовину,
            // и символ оказывается «вне листа».
            Rectangle bounds = paper.Bounds;
            foreach (InkComponent blob in blobs)
                bounds = Rectangle.Union(bounds, blob.Bounds);

            // Светлая область должна быть заметно светлее кадра в среднем,
            // иначе это просто светлый стол, а не лист
            long total = 0;
            for (int i = 0; i < gray.Length; i++) total += gray[i];
            double average = total / (double)gray.Length;

            long paperSum = 0;
            foreach (InkComponent blob in blobs)
                foreach (int index in blob.Pixels) paperSum += gray[index];
            long paperArea = 0;
            foreach (InkComponent blob in blobs) paperArea += blob.Area;
            double paperAverage = paperSum / (double)Math.Max(1, paperArea);
            if (paperAverage < average + 8) return Rectangle.Empty;

            // По краю листа идут тень и обрез – берём с отступом
            int inset = Math.Max(2, (int)(Math.Min(bounds.Width, bounds.Height) * 0.03));
            bounds.Inflate(-inset, -inset);

            // Лист – это всё-таки лист: мелкое светлое пятно (блик, чашка) за него не считаем.
            // Случай «лист занимает почти весь кадр» допустим – тогда поиск идёт по всему листу.
            if (bounds.Width < 16 || bounds.Height < 16) return Rectangle.Empty;
            if ((long)bounds.Width * bounds.Height < width * (long)height * 0.10) return Rectangle.Empty;

            return bounds;
        }

        /// <summary>
        /// Порог Оцу по гистограмме яркости
        /// </summary>
        private static int OtsuThreshold(byte[] gray)
        {
            var histogram = new int[256];
            for (int i = 0; i < gray.Length; i++) histogram[gray[i]]++;

            int total = gray.Length;
            long sum = 0;
            for (int i = 0; i < 256; i++) sum += (long)i * histogram[i];

            long sumBack = 0;
            int weightBack = 0;
            double best = -1;
            int threshold = 128;

            for (int i = 0; i < 256; i++)
            {
                weightBack += histogram[i];
                if (weightBack == 0) continue;

                int weightFore = total - weightBack;
                if (weightFore == 0) break;

                sumBack += (long)i * histogram[i];
                double meanBack = sumBack / (double)weightBack;
                double meanFore = (sum - sumBack) / (double)weightFore;
                double between = (double)weightBack * weightFore * (meanBack - meanFore) * (meanBack - meanFore);

                if (between > best)
                {
                    best = between;
                    threshold = i;
                }
            }

            return threshold;
        }

        private static void Erase(byte[] ink, InkComponent component)
        {
            foreach (int index in component.Pixels)
                ink[index] = 0;
        }

        private static int Extent(InkComponent component)
        {
            Rectangle bounds = component.Bounds;
            return bounds.Width * bounds.Height;
        }

        /// <summary>
        /// Штрих примыкает ко всем четырём сторонам рамки – так выглядит обводка листа
        /// или края кадра, но не нарисованный символ.
        /// </summary>
        private static bool TouchesAllSides(Rectangle bounds, Rectangle frame)
        {
            int tolerance = Math.Max(2, (int)(Math.Min(frame.Width, frame.Height) * 0.02));
            return bounds.Left <= frame.Left + tolerance
                && bounds.Top <= frame.Top + tolerance
                && bounds.Right >= frame.Right - tolerance
                && bounds.Bottom >= frame.Bottom - tolerance;
        }

        /// <summary>
        /// Сплошное пятно: штрих занимает почти всю свою рамку. У нарисованного символа
        /// (окружность, треугольник, буква) внутри рамки много белого, а у тени или
        /// засветки – почти нет. Мелкие штрихи (точки, перекладины) не проверяются:
        /// у них заполнение высокое по определению.
        /// </summary>
        private static bool IsSolidBlob(InkComponent component)
        {
            Rectangle bounds = component.Bounds;
            if (Math.Min(bounds.Width, bounds.Height) < 24) return false;
            return component.Area * 10L >= (long)Extent(component) * 6;
        }

        /// <summary>
        /// Разметка связных областей штриха (4-связность). Мелкие области сразу стираются,
        /// поэтому в результат попадают только области не меньше MinComponentArea.
        /// </summary>
        private static List<InkComponent> CollectComponents(byte[] ink, int width, int height, int minArea)
        {
            var result = new List<InkComponent>();
            var visited = new bool[ink.Length];
            var stack = new Stack<int>();
            var pixels = new List<int>();

            for (int start = 0; start < ink.Length; start++)
            {
                if (ink[start] == 0 || visited[start]) continue;

                pixels.Clear();
                int minX = width, minY = height, maxX = -1, maxY = -1;

                stack.Clear();
                stack.Push(start);
                visited[start] = true;

                while (stack.Count > 0)
                {
                    int index = stack.Pop();
                    pixels.Add(index);

                    int x = index % width;
                    int y = index / width;

                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;

                    if (x > 0 && ink[index - 1] != 0 && !visited[index - 1])
                    {
                        visited[index - 1] = true;
                        stack.Push(index - 1);
                    }
                    if (x < width - 1 && ink[index + 1] != 0 && !visited[index + 1])
                    {
                        visited[index + 1] = true;
                        stack.Push(index + 1);
                    }
                    if (y > 0 && ink[index - width] != 0 && !visited[index - width])
                    {
                        visited[index - width] = true;
                        stack.Push(index - width);
                    }
                    if (y < height - 1 && ink[index + width] != 0 && !visited[index + width])
                    {
                        visited[index + width] = true;
                        stack.Push(index + width);
                    }
                }

                // Шум сразу убираем: на кадре с текстурой таких областей тысячи
                if (pixels.Count < minArea)
                {
                    for (int i = 0; i < pixels.Count; i++)
                        ink[pixels[i]] = 0;
                    continue;
                }

                result.Add(new InkComponent
                {
                    Pixels = pixels.ToArray(),
                    MinX = minX,
                    MinY = minY,
                    MaxX = maxX,
                    MaxY = maxY,
                    TouchesBorder = minX == 0 || minY == 0 || maxX == width - 1 || maxY == height - 1
                });
            }

            return result;
        }

        /// <summary>
        /// Связная область штриха: площадь, рамка, список пикселей
        /// </summary>
        private sealed class InkComponent
        {
            public int[] Pixels;
            public int MinX, MinY, MaxX, MaxY;
            public bool TouchesBorder;

            public int Area
            {
                get { return Pixels.Length; }
            }

            public Rectangle Bounds
            {
                get { return new Rectangle(MinX, MinY, MaxX - MinX + 1, MaxY - MinY + 1); }
            }
        }

        /// <summary>
        /// Вписывание образа в квадратный холст с сохранением пропорций.
        /// Уменьшение идёт по покрытию: пиксель холста считается штрихом, если штрихом
        /// занята заметная доля исходных пикселей. Раньше образ рисовался через GDI+ и
        /// пороговался заново, и тонкая линия (ручка, а не маркер) при уменьшении
        /// размывалась в серый и пропадала – символ рассыпался на отдельные точки.
        /// </summary>
        private Glyph Normalize(byte[] ink, int width, int height, Rectangle bounds)
        {
            int size = Math.Max(24, Settings.CanvasSize);
            double margin = Math.Max(0.0, Math.Min(0.4, Settings.Margin));

            double inner = size * (1.0 - 2.0 * margin);
            double scale = Math.Min(inner / bounds.Width, inner / bounds.Height);
            int targetWidth = Math.Max(1, (int)Math.Round(bounds.Width * scale));
            int targetHeight = Math.Max(1, (int)Math.Round(bounds.Height * scale));
            int offsetX = (size - targetWidth) / 2;
            int offsetY = (size - targetHeight) / 2;

            var glyph = new Glyph(size, size);

            for (int ty = 0; ty < targetHeight; ty++)
            {
                int sy0 = bounds.Top + (int)(ty * (double)bounds.Height / targetHeight);
                int sy1 = bounds.Top + (int)((ty + 1) * (double)bounds.Height / targetHeight);
                if (sy1 <= sy0) sy1 = sy0 + 1;
                if (sy0 < 0) sy0 = 0;
                if (sy1 > height) sy1 = height;

                for (int tx = 0; tx < targetWidth; tx++)
                {
                    int sx0 = bounds.Left + (int)(tx * (double)bounds.Width / targetWidth);
                    int sx1 = bounds.Left + (int)((tx + 1) * (double)bounds.Width / targetWidth);
                    if (sx1 <= sx0) sx1 = sx0 + 1;
                    if (sx0 < 0) sx0 = 0;
                    if (sx1 > width) sx1 = width;

                    int hit = 0;
                    int total = 0;
                    for (int sy = sy0; sy < sy1; sy++)
                    {
                        int row = sy * width;
                        for (int sx = sx0; sx < sx1; sx++)
                        {
                            ++total;
                            if (ink[row + sx] != 0) ++hit;
                        }
                    }

                    if (total > 0 && hit * 4 >= total)
                        glyph[offsetX + tx, offsetY + ty] = 1;
                }
            }

            return glyph;
        }

        private static Bitmap ToBitmap(byte[] ink, int width, int height)
        {
            var glyph = new Glyph(width, height);
            Array.Copy(ink, glyph.Ink, ink.Length);
            return glyph.ToBitmap();
        }
    }
}
