using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AstroSymbols
{
    /// <summary>
    /// Один образ обучающей выборки: сенсоры + номер класса
    /// </summary>
    public sealed class Sample
    {
        public readonly float[] Input;
        public readonly int Class;

        /// <summary>
        /// Источник образа: «камера», «демо», «искажение» – для статистики в интерфейсе
        /// </summary>
        public readonly string Source;

        public Sample(float[] input, int symbolClass, string source = "камера")
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (symbolClass < 0 || symbolClass >= Symbols.Count)
                throw new ArgumentOutOfRangeException(nameof(symbolClass));
            Input = input;
            Class = symbolClass;
            Source = source ?? string.Empty;
        }

        /// <summary>
        /// Номер выхода сети для этого класса; -1, если класс выключен в наборе
        /// </summary>
        public int Output
        {
            get { return Symbols.OutputOf(Class); }
        }

        /// <summary>
        /// Эталонный вектор выходов (1 – свой класс, 0 – остальные).
        /// Позиция единицы – номер выхода сети, а не номер символа.
        /// </summary>
        public double[] Target(int outputsCount)
        {
            var target = new double[outputsCount];
            int output = Output;
            if (output >= 0 && output < outputsCount)
                target[output] = 1.0;
            return target;
        }
    }

    /// <summary>
    /// Матрица ошибок: строка – истинный класс, столбец – ответ сети
    /// </summary>
    public sealed class Confusion
    {
        /// <summary>
        /// Размер матрицы равен числу включённых классов (номер выхода сети)
        /// </summary>
        public readonly int[,] Counts;
        public int Total;
        public int Correct;

        public Confusion()
        {
            int classes = Math.Max(1, Symbols.ActiveCount);
            Counts = new int[classes, classes];
        }

        public double Accuracy
        {
            get { return Total == 0 ? 0.0 : Correct / (double)Total; }
        }

        public void Clear()
        {
            Array.Clear(Counts, 0, Counts.Length);
            Total = 0;
            Correct = 0;
        }

        public void Add(int actual, int predicted)
        {
            ++Total;
            if (actual == predicted) ++Correct;
            int size = Counts.GetLength(0);
            if (actual >= 0 && actual < size && predicted >= 0 && predicted < size)
                ++Counts[actual, predicted];
        }

        /// <summary>
        /// Полнота по классу (сколько образов класса распознано верно)
        /// </summary>
        public double Recall(int output)
        {
            int size = Counts.GetLength(0);
            if (output < 0 || output >= size) return 0.0;
            int total = 0;
            int correct = Counts[output, output];
            for (int i = 0; i < size; i++)
                total += Counts[output, i];
            return total == 0 ? 0.0 : correct / (double)total;
        }

        /// <summary>
        /// Точность по классу (доля верных среди отнесённых к классу)
        /// </summary>
        public double Precision(int output)
        {
            int size = Counts.GetLength(0);
            if (output < 0 || output >= size) return 0.0;
            int total = 0;
            int correct = Counts[output, output];
            for (int i = 0; i < size; i++)
                total += Counts[i, output];
            return total == 0 ? 0.0 : correct / (double)total;
        }

        public string ToText()
        {
            int size = Counts.GetLength(0);
            var text = new StringBuilder();
            text.AppendLine("Матрица ошибок (строка – истинный класс, столбец – ответ сети):");
            text.Append("            ");
            for (int i = 0; i < size; i++)
                text.Append($"{i,5}");
            text.AppendLine();
            for (int i = 0; i < size; i++)
            {
                text.Append($"{i} {Symbols.ActiveName(i),-10}");
                for (int j = 0; j < size; j++)
                    text.Append($"{Counts[i, j],5}");
                text.AppendLine($"   полнота {Recall(i):P0}");
            }
            text.AppendLine($"Точность: {Accuracy:P2} ({Correct} из {Total})");
            return text.ToString();
        }
    }

    /// <summary>
    /// Набор образов с сохранением на диск (сбор рукописной выборки занимает время,
    /// поэтому её нужно уметь переиспользовать между запусками)
    /// </summary>
    public sealed class Dataset
    {
        private const int FileVersion = 1;

        private readonly List<Sample> items = new List<Sample>();

        public IList<Sample> Items
        {
            get { return items; }
        }

        public int Count
        {
            get { return items.Count; }
        }

        public void Add(Sample sample)
        {
            if (sample == null) throw new ArgumentNullException(nameof(sample));
            items.Add(sample);
        }

        public void AddRange(IEnumerable<Sample> samples)
        {
            if (samples == null) throw new ArgumentNullException(nameof(samples));
            items.AddRange(samples);
        }

        public void Clear()
        {
            items.Clear();
        }

        /// <summary>
        /// Количество образов по классам (индекс – номер символа, не выхода сети)
        /// </summary>
        public int[] Histogram()
        {
            var histogram = new int[Symbols.Count];
            for (int i = 0; i < items.Count; i++)
                ++histogram[items[i].Class];
            return histogram;
        }

        /// <summary>
        /// Копия только тех образов, чьи классы включены в набор
        /// </summary>
        public Dataset FilterActive()
        {
            var result = new Dataset();
            for (int i = 0; i < items.Count; i++)
                if (Symbols.IsEnabled(items[i].Class)) result.Add(items[i]);
            return result;
        }

        public void Shuffle(Random random)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                Sample temp = items[i];
                items[i] = items[j];
                items[j] = temp;
            }
        }

        /// <summary>
        /// Разделение на обучающую и контрольную части с сохранением пропорций по классам
        /// </summary>
        public void Split(Random random, double trainPart, out Dataset train, out Dataset test)
        {
            if (trainPart < 0.1) trainPart = 0.1;
            if (trainPart > 0.95) trainPart = 0.95;

            train = new Dataset();
            test = new Dataset();

            var byClass = new List<Sample>[Symbols.Count];
            for (int i = 0; i < Symbols.Count; i++)
                byClass[i] = new List<Sample>();
            for (int i = 0; i < items.Count; i++)
                byClass[items[i].Class].Add(items[i]);

            for (int c = 0; c < Symbols.Count; c++)
            {
                // Выключенные классы в обучение не попадают
                if (!Symbols.IsEnabled(c)) continue;

                List<Sample> list = byClass[c];
                for (int i = list.Count - 1; i > 0; i--)
                {
                    int j = random.Next(i + 1);
                    Sample temp = list[i];
                    list[i] = list[j];
                    list[j] = temp;
                }

                int trainCount = (int)Math.Round(list.Count * trainPart);
                if (list.Count > 1 && trainCount == 0) trainCount = 1;
                if (trainCount > list.Count) trainCount = list.Count;

                for (int i = 0; i < list.Count; i++)
                {
                    if (i < trainCount) train.Add(list[i]);
                    else test.Add(list[i]);
                }
            }
        }

        /// <summary>
        /// Проверка сети на наборе: матрица ошибок и время работы
        /// </summary>
        public Confusion Test(NetworkBase network, out double milliseconds)
        {
            var confusion = new Confusion();
            if (network == null || items.Count == 0)
            {
                milliseconds = 0;
                return confusion;
            }

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < items.Count; i++)
            {
                Sample sample = items[i];
                int actual = sample.Output;
                if (actual < 0) continue;
                confusion.Add(actual, network.Predict(sample.Input));
            }
            stopwatch.Stop();
            milliseconds = stopwatch.Elapsed.TotalMilliseconds;
            return confusion;
        }

        public void Save(string path)
        {
            using (var stream = File.Create(path))
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(FileVersion);
                writer.Write(Symbols.Count);
                writer.Write(items.Count == 0 ? 0 : items[0].Input.Length);
                writer.Write(items.Count);
                for (int i = 0; i < items.Count; i++)
                {
                    Sample sample = items[i];
                    writer.Write((byte)sample.Class);
                    writer.Write(sample.Source ?? string.Empty);
                    for (int j = 0; j < sample.Input.Length; j++)
                        writer.Write(sample.Input[j]);
                }
            }
        }

        public static Dataset Load(string path)
        {
            var dataset = new Dataset();
            using (var stream = File.OpenRead(path))
            using (var reader = new BinaryReader(stream))
            {
                int version = reader.ReadInt32();
                if (version != FileVersion)
                    throw new InvalidDataException($"Неизвестная версия файла выборки: {version}");
                int classes = reader.ReadInt32();
                if (classes != Symbols.Count)
                    throw new InvalidDataException(
                        $"Файл выборки содержит {classes} классов, ожидалось {Symbols.Count}");
                // В файле всегда хранятся номера символов (0…9), поэтому выборка,
                // собранная при другом наборе включённых классов, загружается как есть
                int features = reader.ReadInt32();
                if (features != FeatureExtractor.Count)
                    throw new InvalidDataException(
                        $"Файл выборки содержит {features} сенсоров, ожидалось {FeatureExtractor.Count}");

                int count = reader.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    int symbolClass = reader.ReadByte();
                    string source = reader.ReadString();
                    var input = new float[features];
                    for (int j = 0; j < features; j++)
                        input[j] = reader.ReadSingle();
                    dataset.Add(new Sample(input, symbolClass, source));
                }
            }
            return dataset;
        }
    }
}
