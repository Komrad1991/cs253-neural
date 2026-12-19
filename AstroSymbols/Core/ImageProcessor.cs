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

        /// <summary>
        /// Доля штриха, которая должна приходиться на самую крупную связную область.
        /// У целого рисунка почти весь штрих связан, у шума и рассыпавшейся линии
        /// он разбит на десятки мелких пятен.
        /// </summary>
        public double MinLargestComponentShare = 0.55;

        /// <summary>
        /// Минимальная средняя толщина штриха в пикселях нормализованного образа.
        /// Линия тоньше пикселя при уменьшении кадра рвётся на точки.
        /// </summary>
        public double MinStrokeThickness = 1.6;

        /// <summary>
        /// Делитель порога покрытия при уменьшении образа: пиксель холста считается
        /// штрихом, если штрихом занята 1/CoverageDivisor часть исходных пикселей.
        /// Чем больше делитель, тем тоньше сохраняемые линии.
        /// </summary>
        public int CoverageDivisor = 16;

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

            // Символ рисуется на листе бумаги, поэтому сначала ищем лист: так из образа
            // гарантированно уходят стол, тень и посторонние предметы
            byte[] paperMask;
            Rectangle search = FindPaper(gray, width, height, out paperMask);

            // Всё за пределами листа стирается до поиска штрихов. Без этого текстура стола,
            // тень от руки и обводка листа дают сотни «штрихов» вокруг листа: они шумят
            // на бинарном изображении и попадают в рамку образа.
            if (!search.IsEmpty)
                MaskOutside(ink, width, height, search, paperMask);

            int components;
            Rectangle bounds = FindBounds(ink, width, height, search, out components);

            // Лист мог быть найден неверно (блик, тень, градиент освещения). Тогда внутри
            // него не окажется ни одного штриха, и образ терялся бы целиком. В этом случае
            // поиск повторяется по всему кадру: лучше рискнуть фоном, чем потерять символ.
            if (bounds.IsEmpty && !search.IsEmpty)
            {
                search = Rectangle.Empty;
                ink = Binarize(gray, width, height);
                bounds = FindBounds(ink, width, height, search, out components);
            }

            result.Paper = search;
            result.Components = components;
            result.Bounds = bounds;

            if (bounds.IsEmpty)
            {
                result.Binary = ToBitmap(ink, width, height);
                DrawOverlay(result.Binary, search, Rectangle.Empty);
                result.Note = search.IsEmpty
                    ? "Лист не найден, образ не найден"
                    : "На листе не найдено ни одного штриха";
                return result;
            }

            Glyph glyph = Normalize(ink, width, height, bounds);
            result.Binary = ToBitmap(ink, width, height);
            DrawOverlay(result.Binary, search, bounds);
            result.Glyph = glyph;

            if (glyph.InkRatio < Settings.MinInkRatio)
            {
                result.Note = "Слишком мало штриха – образ не найден";
                return result;
            }

            // Рамка во весь кадр означает, что листа в кадре нет и в образ попал фон:
            // на столе без бумаги шум даёт сотни «штрихов» по всему полю зрения.
            // Такой кадр нельзя отдавать на распознавание – сеть получит случайный набор
            // сенсоров и всё равно ответит одним из классов.
            if (bounds.Width > width * 0.92 && bounds.Height > height * 0.92)
            {
                result.Note = "Образ совпал с кадром, в него попал фон – нужен белый лист";
                return result;
            }

            // Штрих на кадре может быть целым, но при уменьшении до холста тонкая линия
            // рвётся на отдельные точки. Такой образ нельзя отдавать в выборку: сеть
            // выучит шум, а искажения размножат его в десятки копий.
            string quality = CheckGlyphQuality(glyph);
            if (quality != null)
            {
                result.Note = quality;
                return result;
            }

            result.Found = true;
            string paperNote = search.IsEmpty ? "лист не найден" : $"лист {search.Width}×{search.Height}";
            result.Note = $"{paperNote} · образ {bounds.Width}×{bounds.Height} · штрихов {components} · " +
                          $"заполнение {glyph.InkRatio:P1}";

            return result;
        }

        /// <summary>
        /// Проверка, что нормализованный образ похож на рисунок, а не на шум.
        /// Возвращает причину отказа либо null, если образ годен.
        /// </summary>
        private string CheckGlyphQuality(Glyph glyph)
        {
            int total = glyph.InkCount;
            if (total == 0) return "Образ пуст";

            int width = glyph.Width;
            int height = glyph.Height;
            var visited = new bool[glyph.Ink.Length];
            var stack = new Stack<int>();
            int largest = 0;
            int components = 0;

            for (int start = 0; start < glyph.Ink.Length; start++)
            {
                if (glyph.Ink[start] == 0 || visited[start]) continue;

                ++components;
                int area = 0;
                stack.Clear();
                stack.Push(start);
                visited[start] = true;

                while (stack.Count > 0)
                {
                    int index = stack.Pop();
                    ++area;
                    int x = index % width;
                    int y = index / width;

                    if (x > 0 && glyph.Ink[index - 1] != 0 && !visited[index - 1])
                    {
                        visited[index - 1] = true;
                        stack.Push(index - 1);
                    }
                    if (x < width - 1 && glyph.Ink[index + 1] != 0 && !visited[index + 1])
                    {
                        visited[index + 1] = true;
                        stack.Push(index + 1);
                    }
                    if (y > 0 && glyph.Ink[index - width] != 0 && !visited[index - width])
                    {
                        visited[index - width] = true;
                        stack.Push(index - width);
                    }
                    if (y < height - 1 && glyph.Ink[index + width] != 0 && !visited[index + width])
                    {
                        visited[index + width] = true;
                        stack.Push(index + width);
                    }
                }

                if (area > largest) largest = area;
            }

            double share = largest / (double)total;
            if (share < Settings.MinLargestComponentShare)
                return $"Штрих рассыпался на {components} частей (крупнейшая {share:P0}) – нужен более жирный штрих";

            // Средняя толщина штриха: площадь, делённая на длину скелета, оценивается
            // через периметр – у линии толщиной в пиксель периметр почти равен площади
            double thickness = 2.0 * total / Math.Max(1.0, Perimeter(glyph));
            if (thickness < Settings.MinStrokeThickness)
                return $"Штрих слишком тонкий ({thickness:F1} px) – обведите символ толще";

            return null;
        }

        /// <summary>
        /// Периметр штриха: число пикселей штриха, у которых есть соседний фоновый пиксель
        /// </summary>
        private static int Perimeter(Glyph glyph)
        {
            int width = glyph.Width;
            int height = glyph.Height;
            int perimeter = 0;

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    if (glyph.Ink[y * width + x] == 0) continue;
                    if (x == 0 || y == 0 || x == width - 1 || y == height - 1 ||
                        glyph.Ink[y * width + x - 1] == 0 || glyph.Ink[y * width + x + 1] == 0 ||
                        glyph.Ink[(y - 1) * width + x] == 0 || glyph.Ink[(y + 1) * width + x] == 0)
                        ++perimeter;
                }

            return perimeter;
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
        /// Отсечение мелкого шума и поиск рамки образа.
        ///
        /// Символ рисуется на листе бумаги, поэтому сначала определяется лист (FindPaper),
        /// а затем внутри листа берутся ВСЕ штрихи: и сам символ, и его отдельные части
        /// (точка в круге, рожки, перекладины). Раньше за образ принимался только самый
        /// крупный штрих с «прилипшими» соседями в пределах зазора, и символ, нарисованный
        /// из нескольких разнесённых частей, распознавался неверно.
        ///
        /// Отбрасываются только заведомо посторонние области: фон и тень (почти весь кадр),
        /// обводка листа (касается всех его сторон) и сплошные пятна без просветов.
        /// Опираться на «штрих касается края кадра» нельзя: крупный символ, обрезанный полями
        /// кадра, тоже касается края.
        /// </summary>
        private Rectangle FindBounds(byte[] ink, int width, int height, Rectangle search, out int components)
        {
            components = 0;

            List<InkComponent> found = CollectComponents(ink, width, height, Settings.MinComponentArea);
            if (found.Count == 0) return Rectangle.Empty;

            return SelectBounds(ink, found, width, height, search, out components);
        }

        /// <summary>
        /// Выбор рамки образа внутри заданной области поиска: объединяются рамки всех
        /// штрихов, лежащих на листе. Посторонние области стираются из бинарного кадра,
        /// чтобы на экране и в образе остался только рисунок.
        /// </summary>
        private Rectangle SelectBounds(byte[] ink, List<InkComponent> found, int width, int height,
            Rectangle search, out int components)
        {
            components = 0;
            if (found.Count == 0) return Rectangle.Empty;

            if (search.IsEmpty) search = new Rectangle(0, 0, width, height);

            var candidates = new List<InkComponent>();

            foreach (InkComponent component in found)
            {
                Rectangle bounds = component.Bounds;

                // Фон, тень и край листа всегда растянуты почти на весь кадр – это не символ.
                // Проверять «штрих касается края» нельзя: обрезанный полями кадра символ
                // тоже касается края.
                if (bounds.Width >= width * 0.9 && bounds.Height >= height * 0.9) continue;

                // Стол за краем листа или тёмная полоса обреза – это фон, а не рисунок:
                // такая область тянется через весь кадр. Обрезанный символ тоже касается
                // края, но занимает в длину лишь часть кадра, поэтому проверка идёт по
                // противоположным краям сразу, а не по одному.
                if (SpansFrame(bounds, width, height)) continue;

                // Обводка листа повторяет его рамку – её нельзя принимать за символ.
                if (TouchesAllSides(bounds, search)) continue;

                // Сплошное пятно почти без просветов – это тень или засветка, а не рисунок:
                // у нарисованного символа штрих тонкий, и внутри рамки много белого.
                if (IsSolidBlob(component)) continue;

                // За пределами листа штрихи уже стёрты (MaskOutside), поэтому всё,
                // что осталось, нарисовано на бумаге
                candidates.Add(component);
            }

            if (candidates.Count == 0) return Rectangle.Empty;

            // Главный штрих – самый крупный. Остальные принимаются, если лежат рядом с ним
            // (точка в круге, рожки, перекладины) или сами по себе крупные. Далёкая мелкая
            // крупинка – это шум камеры или край тени, а не часть рисунка: она расширяет
            // рамку образа, и символ при масштабировании становится мельче.
            InkComponent main = candidates[0];
            foreach (InkComponent component in candidates)
                if (component.Area > main.Area)
                    main = component;

            int gap = Math.Max(12, (int)(Math.Min(search.Width, search.Height) * 0.12));
            Rectangle near = main.Bounds;
            near.Inflate(gap, gap);

            var used = new List<InkComponent>();
            Rectangle result = Rectangle.Empty;

            foreach (InkComponent component in candidates)
            {
                bool close = near.IntersectsWith(component.Bounds);
                bool big = component.Area * 5L >= main.Area;
                if (!close && !big) continue;

                used.Add(component);
                result = result.IsEmpty ? component.Bounds : Rectangle.Union(result, component.Bounds);
            }

            if (used.Count == 0) return Rectangle.Empty;

            // Остальное – посторонние штрихи, в образ они не входят
            foreach (InkComponent component in found)
                if (!used.Contains(component))
                    Erase(ink, component);

            components = used.Count;
            return result;
        }

        /// <summary>
        /// Поиск листа бумаги: самая крупная светлая область кадра.
        /// Символ рисуется на листе, поэтому искать штрихи нужно внутри листа – так из образа
        /// гарантированно исключаются стол, тень и посторонние предметы, а крупный символ
        /// не отбрасывается как «фон».
        ///
        /// Маска листа строится по порогу Оцу и предварительно сглаживается: без сглаживания
        /// штрихи и шум разрывают светлую область на куски, и лист определяется наполовину.
        /// Затем в маске заполняются внутренние отверстия: нарисованный символ – это дырка
        /// в светлой области, но она со всех сторон окружена бумагой, а рука или предмет,
        /// лежащий на краю листа, соединены с внешним фоном и остаются за пределами маски.
        ///
        /// Возвращает рамку листа с небольшим отступом либо Rectangle.Empty, если светлая
        /// область не похожа на лист (слишком мала или не выделяется по яркости).
        /// </summary>
        private static Rectangle FindPaper(byte[] gray, int width, int height, out byte[] mask)
        {
            mask = null;

            int threshold = OtsuThreshold(gray);

            var bright = new byte[gray.Length];
            for (int i = 0; i < gray.Length; i++)
                if (gray[i] > threshold)
                    bright[i] = 1;

            // Закрытие (расширение → сжатие) склеивает светлые куски листа, разделённые
            // штрихом, тенью от руки или шумом камеры
            int radius = Math.Max(2, Math.Min(width, height) / 60);
            bright = Morph(bright, width, height, radius, true);
            bright = Morph(bright, width, height, radius, false);

            // Штрихи символа – отверстия в светлой области. Заполняем их, иначе маска листа
            // окажется «в дырках» и нарисованное на бумаге будет стёрто вместе с фоном.
            FillHoles(bright, width, height);

            int minArea = Math.Max(1, (int)(width * (long)height * 0.12));
            List<InkComponent> blobs = CollectComponents(bright, width, height, minArea);
            if (blobs.Count == 0) return Rectangle.Empty;

            InkComponent paper = blobs[0];
            foreach (InkComponent blob in blobs)
                if (Extent(blob) > Extent(paper))
                    paper = blob;

            // Штрихи символа делят светлую маску листа на куски, поэтому рамка листа –
            // это объединение всех крупных светлых областей, а не только самой большой.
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

            mask = bright;
            return bounds;
        }

        /// <summary>
        /// Стирание штрихов за пределами листа: остаётся только то, что нарисовано на бумаге.
        /// Стол, тень от руки, обводка листа и посторонние предметы в образ не попадают.
        /// Проверяется не только рамка листа, но и его маска: рука или предмет, лежащий
        /// на краю листа, попадает внутрь рамки, но бумагой не является.
        /// </summary>
        private static void MaskOutside(byte[] ink, int width, int height, Rectangle paper, byte[] mask)
        {
            for (int y = 0; y < height; y++)
            {
                int row = y * width;
                bool insideRow = y >= paper.Top && y < paper.Bottom;

                for (int x = 0; x < width; x++)
                {
                    if (insideRow && x >= paper.Left && x < paper.Right
                        && (mask == null || mask[row + x] != 0))
                        continue;

                    ink[row + x] = 0;
                }
            }
        }

        /// <summary>
        /// Заполнение внутренних отверстий маски: всё, что не связано с краем кадра,
        /// считается частью листа. Так в маску попадают штрихи символа (они окружены
        /// бумагой), но не попадают рука и предметы, лежащие на краю листа.
        /// Заливка построчная: стек хранит по одному пикселю на строку, а не на область.
        /// </summary>
        private static void FillHoles(byte[] mask, int width, int height)
        {
            var outside = new bool[mask.Length];
            var stack = new Stack<int>();

            for (int x = 0; x < width; x++)
            {
                Seed(mask, outside, stack, x, 0, width);
                Seed(mask, outside, stack, x, height - 1, width);
            }
            for (int y = 0; y < height; y++)
            {
                Seed(mask, outside, stack, 0, y, width);
                Seed(mask, outside, stack, width - 1, y, width);
            }

            while (stack.Count > 0)
            {
                int index = stack.Pop();
                int y = index / width;
                int rowStart = y * width;
                int rowEnd = rowStart + width - 1;

                int left = index;
                while (left > rowStart && mask[left - 1] == 0 && !outside[left - 1]) --left;

                int right = index;
                while (right < rowEnd && mask[right + 1] == 0 && !outside[right + 1]) ++right;

                for (int i = left; i <= right; i++) outside[i] = true;

                int first = left - rowStart;
                int last = right - rowStart;

                if (y > 0)
                    for (int x = first; x <= last; x++)
                        Seed(mask, outside, stack, x, y - 1, width);
                if (y < height - 1)
                    for (int x = first; x <= last; x++)
                        Seed(mask, outside, stack, x, y + 1, width);
            }

            for (int i = 0; i < mask.Length; i++)
                if (mask[i] == 0 && !outside[i]) mask[i] = 1;
        }

        private static void Seed(byte[] mask, bool[] outside, Stack<int> stack, int x, int y, int width)
        {
            int index = y * width + x;
            if (mask[index] != 0 || outside[index]) return;
            outside[index] = true;
            stack.Push(index);
        }

        /// <summary>
        /// Морфология бинарной маски: расширение (dilate) или сжатие (erode) квадратом
        /// радиуса radius. Используется для склейки светлой маски листа.
        /// Считается по интегральному изображению маски: окно 83×83 на кадре 4400×2500
        /// при прямом переборе даёт десятки миллиардов операций, здесь – один проход.
        /// </summary>
        private static byte[] Morph(byte[] mask, int width, int height, int radius, bool dilate)
        {
            int stride = width + 1;
            var integral = new int[stride * (height + 1)];
            for (int y = 0; y < height; y++)
            {
                int sum = 0;
                int row = y * width;
                int previous = y * stride;
                int current = (y + 1) * stride;
                for (int x = 0; x < width; x++)
                {
                    if (mask[row + x] != 0) sum++;
                    integral[current + x + 1] = integral[previous + x + 1] + sum;
                }
            }

            var result = new byte[mask.Length];
            for (int y = 0; y < height; y++)
            {
                int y0 = Math.Max(0, y - radius);
                int y1 = Math.Min(height - 1, y + radius);
                int top = y0 * stride;
                int bottom = (y1 + 1) * stride;
                for (int x = 0; x < width; x++)
                {
                    int x0 = Math.Max(0, x - radius);
                    int x1 = Math.Min(width - 1, x + radius);

                    int count = integral[bottom + x1 + 1] - integral[top + x1 + 1]
                              - integral[bottom + x0] + integral[top + x0];
                    int area = (x1 - x0 + 1) * (y1 - y0 + 1);

                    // Расширение: в окне есть светлый пиксель. Сжатие: светлые все
                    bool value = dilate ? count > 0 : count == area;
                    result[y * width + x] = value ? (byte)1 : (byte)0;
                }
            }

            return result;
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
        /// Область тянется от одного края кадра до противоположного: так выглядит стол за
        /// краем листа, тень от края и полоса обреза. Символ так не выглядит даже обрезанный.
        /// </summary>
        private static bool SpansFrame(Rectangle bounds, int width, int height)
        {
            bool acrossWidth = bounds.Left <= 1 && bounds.Right >= width - 1;
            bool acrossHeight = bounds.Top <= 1 && bounds.Bottom >= height - 1;
            return acrossWidth || acrossHeight;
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

                    if (total > 0 && hit * Settings.CoverageDivisor >= total)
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

        /// <summary>
        /// Подсветка на бинарном кадре: рамка листа (синяя) и рамка образа (зелёная).
        /// Нужна оператору, чтобы видеть, за что «зацепился» алгоритм.
        /// </summary>
        private static void DrawOverlay(Bitmap bitmap, Rectangle paper, Rectangle bounds)
        {
            if (bitmap == null) return;

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.None;

                if (!paper.IsEmpty)
                    using (var pen = new Pen(Color.FromArgb(70, 130, 190), 2))
                        graphics.DrawRectangle(pen, Clamp(paper, bitmap.Width, bitmap.Height));

                if (!bounds.IsEmpty)
                    using (var pen = new Pen(Color.FromArgb(0, 150, 70), 2))
                        graphics.DrawRectangle(pen, Clamp(bounds, bitmap.Width, bitmap.Height));
            }
        }

        private static Rectangle Clamp(Rectangle rectangle, int width, int height)
        {
            int left = Math.Max(0, Math.Min(rectangle.Left, width - 1));
            int top = Math.Max(0, Math.Min(rectangle.Top, height - 1));
            int right = Math.Max(left + 1, Math.Min(rectangle.Right, width));
            int bottom = Math.Max(top + 1, Math.Min(rectangle.Bottom, height));
            return new Rectangle(left, top, right - left, bottom - top);
        }
    }
}
