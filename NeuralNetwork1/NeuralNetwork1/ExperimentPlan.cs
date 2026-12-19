using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace NeuralNetwork1
{
    /// <summary>
    /// Ошибка в описании плана эксперимента. Текст пригоден для показа пользователю как есть.
    /// </summary>
    public sealed class ExperimentPlanException : Exception
    {
        public ExperimentPlanException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Один прогон: одна сеть, одна структура и один набор настроек обучения.
    /// </summary>
    public sealed class ExperimentCase
    {
        public string NetworkName { get; set; }
        public int[] Structure { get; set; }
        public int ClassesCount { get; set; }
        public int TrainingSize { get; set; }
        public int EpochsCount { get; set; }

        /// <summary>Желаемая точность в процентах (ей соответствует целевая ошибка (100 - точность) / 100).</summary>
        public double TargetAccuracy { get; set; }

        public bool Parallel { get; set; }
        public int Threads { get; set; }
        public int Repeat { get; set; }
        public int Seed { get; set; }
        public int TestSize { get; set; }

        /// <summary>Скорость обучения. Учитывается только сетями с поддержкой настройки.</summary>
        public double LearningRate { get; set; }

        /// <summary>Коэффициент инерции. Учитывается только сетями с поддержкой настройки.</summary>
        public double Momentum { get; set; }

        /// <summary>Размер мини-выборки. Учитывается только сетями с поддержкой настройки.</summary>
        public int BatchSize { get; set; }

        /// <summary>Использует ли эта сеть гиперпараметры (иначе значения в таблице – только запрошенные).</summary>
        public bool TuningApplied { get; set; }

        public double AcceptableError
        {
            get { return Math.Max(0.0, (100.0 - TargetAccuracy) / 100.0); }
        }

        public string StructureText
        {
            get { return Structure == null ? string.Empty : string.Join(";", Structure); }
        }

        /// <summary>
        /// Метка обучающей выборки. Одинакова у всех сетей, обученных на одних и тех же данных,
        /// поэтому по ней легко найти сравнимые строки таблицы.
        /// </summary>
        public string DatasetTag
        {
            get
            {
                return string.Format(CultureInfo.InvariantCulture, "c{0}-n{1}-s{2}",
                    ClassesCount, TrainingSize, Seed);
            }
        }

        /// <summary>Уникальный ключ прогона – используется для отбрасывания повторов.</summary>
        public string Key
        {
            get
            {
                return string.Join("|", new[]
                {
                    NetworkName ?? string.Empty,
                    StructureText,
                    ClassesCount.ToString(CultureInfo.InvariantCulture),
                    TrainingSize.ToString(CultureInfo.InvariantCulture),
                    EpochsCount.ToString(CultureInfo.InvariantCulture),
                    TargetAccuracy.ToString("0.###", CultureInfo.InvariantCulture),
                    Parallel ? "1" : "0",
                    Threads.ToString(CultureInfo.InvariantCulture),
                    Repeat.ToString(CultureInfo.InvariantCulture),
                    Seed.ToString(CultureInfo.InvariantCulture),
                    TestSize.ToString(CultureInfo.InvariantCulture),
                    TuningApplied ? "1" : "0",
                    LearningRate.ToString("0.####", CultureInfo.InvariantCulture),
                    Momentum.ToString("0.####", CultureInfo.InvariantCulture),
                    BatchSize.ToString(CultureInfo.InvariantCulture)
                });
            }
        }

        public override string ToString()
        {
            string tuning = TuningApplied
                ? string.Format(CultureInfo.InvariantCulture,
                    ", скорость обучения {0:0.###}, инерция {1:0.###}, мини-выборка {2}",
                    LearningRate, Momentum, BatchSize)
                : string.Empty;

            return string.Format(CultureInfo.InvariantCulture,
                "{0} [{1}], классов {2}, выборка {3}, эпох {4}, точность {5}%, {6}",
                NetworkName, StructureText, ClassesCount, TrainingSize, EpochsCount,
                TargetAccuracy.ToString("0.##", CultureInfo.InvariantCulture),
                Parallel ? string.Format("параллельно, потоков {0}", Threads) : "последовательно") + tuning;
        }
    }

    /// <summary>
    /// План прогона: перечни значений, из которых строится декартово произведение прогонов.
    /// Разбирается из простого текста вида «ключ = значение» (см. <see cref="DefaultText"/>).
    /// </summary>
    public sealed class ExperimentPlan
    {
        /// <summary>Количество сенсоров, которое всегда выдаёт генератор образов.</summary>
        public const int SensorCount = 400;

        /// <summary>Максимальное число распознаваемых классов (см. GenerateImage.FigureCount).</summary>
        public const int MaxClasses = 4;

        public List<string> Networks { get; set; }
        public List<int[]> Structures { get; set; }
        public List<int> ClassesCounts { get; set; }
        public List<int> TrainingSizes { get; set; }
        public List<int> EpochsCounts { get; set; }
        public List<double> AccuracyPercents { get; set; }
        public List<bool> ParallelModes { get; set; }
        public List<int> ThreadsList { get; set; }

        /// <summary>Скорости обучения (для сетей, поддерживающих настройку).</summary>
        public List<double> LearningRates { get; set; }

        /// <summary>Коэффициенты инерции (для сетей, поддерживающих настройку).</summary>
        public List<double> Moments { get; set; }

        /// <summary>Размеры мини-выборки (для сетей, поддерживающих настройку).</summary>
        public List<int> BatchSizes { get; set; }

        public int Repeats { get; set; }
        public int TestSize { get; set; }
        public int Seed { get; set; }
        public string OutputPath { get; set; }
        public string Delimiter { get; set; }

        /// <summary>Десятичный разделитель в CSV: «.» для программ, «,» для Excel с русской локалью.</summary>
        public string DecimalSeparator { get; set; }

        public ExperimentPlan()
        {
            Networks = new List<string>();
            Structures = new List<int[]> { new[] { SensorCount, 100, MaxClasses } };
            ClassesCounts = new List<int> { MaxClasses };
            TrainingSizes = new List<int> { 200 };
            EpochsCounts = new List<int> { 10 };
            AccuracyPercents = new List<double> { 80 };
            ParallelModes = new List<bool> { false, true };
            ThreadsList = new List<int> { 4 };
            LearningRates = new List<double> { 0.3 };
            Moments = new List<double> { 0.9 };
            BatchSizes = new List<int> { 32 };
            Repeats = 1;
            TestSize = 100;
            Seed = 12345;
            OutputPath = "experiments.csv";
            Delimiter = ";";
            DecimalSeparator = ".";
        }

        /// <summary>Культура, которой форматируются числа в CSV.</summary>
        public CultureInfo NumberCulture
        {
            get
            {
                return DecimalSeparator == ","
                    ? CultureInfo.GetCultureInfo("ru-RU")
                    : CultureInfo.InvariantCulture;
            }
        }

        /// <summary>
        /// План по умолчанию: короткий и быстрый, чтобы первый запуск гарантированно завершился,
        /// и с комментариями по синтаксису.
        /// </summary>
        public static string DefaultText()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# План прогона нейросетей. Формат: «ключ = значение».");
            sb.AppendLine("# Пустые строки и строки, начинающиеся с «#», игнорируются.");
            sb.AppendLine("# Списки значений разделяются «;», варианты структур — «|», слои структуры — «;».");
            sb.AppendLine("# networks = all — прогнать все зарегистрированные сети.");
            sb.AppendLine("# Меняя перечни, можно получить сотни комбинаций: они выполняются подряд,");
            sb.AppendLine("# а результат по каждой дописывается в CSV сразу после её завершения.");
            sb.AppendLine("# decimal = , — десятичная запятая (удобно для Excel с русской локалью).");
            sb.AppendLine("# Сравнивать сети между собой корректно по accuracy_percent: формула ошибки");
            sb.AppendLine("# у каждой реализации своя, поэтому train_error сравним только сам с собой.");
            sb.AppendLine("# epochs_done показывает, на какой эпохе обучение остановилось досрочно.");
            sb.AppendLine("# repeats повторяет прогон на тех же данных, но с новой инициализацией весов.");
            sb.AppendLine("# learning_rate, momentum, batch_size — гиперпараметры обучения; их используют");
            sb.AppendLine("# только сети, поддерживающие настройку (студенческий персептрон).");
            sb.AppendLine();
            sb.Append(new ExperimentPlan().Save());
            return sb.ToString();
        }

        /// <summary>
        /// Разбирает текст плана. Неизвестный ключ – ошибка: молча игнорировать опечатку опаснее,
        /// чем сразу о ней сообщить.
        /// </summary>
        public static ExperimentPlan Parse(string text)
        {
            var plan = new ExperimentPlan();
            if (string.IsNullOrEmpty(text))
                return plan;

            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
                    continue;

                int eq = line.IndexOf('=');
                if (eq < 0)
                    throw new ExperimentPlanException(string.Format(
                        "Строка {0}: ожидалось «ключ = значение», получено «{1}».", i + 1, line));

                string key = NormalizeKey(line.Substring(0, eq));
                string value = line.Substring(eq + 1).Trim();
                if (value.Length == 0)
                    throw new ExperimentPlanException(string.Format(
                        "Строка {0}: у параметра «{1}» пустое значение.", i + 1, key));

                plan.ApplyKey(key, value, i + 1);
            }

            return plan;
        }

        /// <summary>
        /// Текст плана в том же формате, что и разбираемый: так план можно сохранить рядом
        /// с результатами и повторить эксперимент один в один.
        /// </summary>
        public string Save()
        {
            var sb = new StringBuilder();
            sb.AppendLine("networks = " + (Networks == null || Networks.Count == 0
                ? "all"
                : string.Join(";", Networks)));
            sb.AppendLine("structures = " + string.Join(" | ",
                Structures.Select(s => string.Join(";", s))));
            sb.AppendLine("classes = " + JoinInts(ClassesCounts));
            sb.AppendLine("train_sizes = " + JoinInts(TrainingSizes));
            sb.AppendLine("epochs = " + JoinInts(EpochsCounts));
            sb.AppendLine("accuracy = " + string.Join(";", AccuracyPercents.Select(
                a => a.ToString("0.###", CultureInfo.InvariantCulture))));
            sb.AppendLine("parallel = " + string.Join(";",
                ParallelModes.Select(p => p ? "true" : "false")));
            sb.AppendLine("threads = " + JoinInts(ThreadsList));
            sb.AppendLine("learning_rate = " + string.Join(";", LearningRates.Select(
                value => value.ToString("0.####", CultureInfo.InvariantCulture))));
            sb.AppendLine("momentum = " + string.Join(";", Moments.Select(
                value => value.ToString("0.####", CultureInfo.InvariantCulture))));
            sb.AppendLine("batch_size = " + JoinInts(BatchSizes));
            sb.AppendLine("repeats = " + Repeats.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("test_size = " + TestSize.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("seed = " + Seed.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("output = " + OutputPath);
            sb.AppendLine("delimiter = " + (Delimiter == "\t" ? "tab" : Delimiter));
            sb.AppendLine("decimal = " + DecimalSeparator);
            return sb.ToString();
        }

        /// <summary>
        /// Разворачивает перечни в список конкретных прогонов и проверяет их корректность.
        /// Одинаковые комбинации (например, «последовательно» при разном числе потоков)
        /// выполняются один раз.
        /// </summary>
        /// <param name="knownNetworks">Зарегистрированные сети.</param>
        /// <param name="tuningSupport">
        /// Какие сети поддерживают гиперпараметры обучения (скорость, инерцию, мини-выборку).
        /// Для сетей без такой поддержки перечни гиперпараметров сворачиваются в одно значение,
        /// иначе таблица заполнилась бы одинаковыми строками. null – считать, что поддерживают все.
        /// </param>
        public List<ExperimentCase> BuildCases(IEnumerable<string> knownNetworks,
            IDictionary<string, bool> tuningSupport = null)
        {
            var known = knownNetworks == null ? new List<string>() : knownNetworks.ToList();
            ValidateLists();

            var names = ResolveNetworks(known);
            var cases = new List<ExperimentCase>();
            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (string name in names)
            {
                bool tunes = SupportsTuning(name, tuningSupport);
                List<double> rates = tunes ? LearningRates : FirstOnly(LearningRates);
                List<double> moments = tunes ? Moments : FirstOnly(Moments);
                List<int> batches = tunes ? BatchSizes : FirstOnly(BatchSizes);

                foreach (int[] structure in Structures)
                    foreach (int classes in ClassesCounts)
                    {
                        CheckStructure(structure, classes);
                        foreach (int trainingSize in TrainingSizes)
                            foreach (int epochs in EpochsCounts)
                                foreach (double accuracy in AccuracyPercents)
                                    foreach (bool parallel in ParallelModes)
                                        foreach (int rawThreads in ThreadsList)
                                            for (int repeat = 1; repeat <= Repeats; repeat++)
                                                foreach (double rate in rates)
                                                    foreach (double moment in moments)
                                                        foreach (int batch in batches)
                                                        {
                                                            var item = new ExperimentCase
                                                            {
                                                                NetworkName = name,
                                                                Structure = (int[]) structure.Clone(),
                                                                ClassesCount = classes,
                                                                TrainingSize = trainingSize,
                                                                EpochsCount = epochs,
                                                                TargetAccuracy = accuracy,
                                                                Parallel = parallel,
                                                                Threads = parallel ? rawThreads : 1,
                                                                Repeat = repeat,
                                                                Seed = Seed,
                                                                TestSize = TestSize,
                                                                LearningRate = rate,
                                                                Momentum = moment,
                                                                BatchSize = batch,
                                                                TuningApplied = tunes
                                                            };
                                                            if (seen.Add(item.Key))
                                                                cases.Add(item);
                                                        }
                    }
            }

            if (cases.Count == 0)
                throw new ExperimentPlanException("План не содержит ни одного прогона.");

            return cases;
        }

        /// <summary>Краткое описание плана для интерфейса и консоли.</summary>
        public string Describe(IEnumerable<string> knownNetworks,
            IDictionary<string, bool> tuningSupport = null)
        {
            List<ExperimentCase> cases = BuildCases(knownNetworks, tuningSupport);
            string description = string.Format(CultureInfo.InvariantCulture,
                "Запусков: {0} (сетей {1}, структур {2}, классов {3}, размеров выборки {4}, " +
                "эпох {5}, точностей {6}, режимов {7}, повторов {8})",
                cases.Count,
                cases.Select(c => c.NetworkName).Distinct().Count(),
                cases.Select(c => c.StructureText).Distinct().Count(),
                cases.Select(c => c.ClassesCount).Distinct().Count(),
                cases.Select(c => c.TrainingSize).Distinct().Count(),
                cases.Select(c => c.EpochsCount).Distinct().Count(),
                cases.Select(c => c.TargetAccuracy).Distinct().Count(),
                cases.Select(c => c.Parallel).Distinct().Count(),
                Repeats);

            if (cases.Any(c => c.TuningApplied))
                description += string.Format(CultureInfo.InvariantCulture,
                    "; гиперпараметры обучения: скоростей {0}, инерций {1}, размеров мини-выборки {2}",
                    LearningRates.Count, Moments.Count, BatchSizes.Count);

            return description;
        }

        private static bool SupportsTuning(string name, IDictionary<string, bool> tuningSupport)
        {
            if (tuningSupport == null)
                return true;

            bool supported;
            return !tuningSupport.TryGetValue(name, out supported) || supported;
        }

        private static List<T> FirstOnly<T>(List<T> values)
        {
            if (values == null || values.Count == 0)
                throw new ExperimentPlanException("Перечень значений не должен быть пустым.");
            return new List<T> { values[0] };
        }

        private List<string> ResolveNetworks(List<string> known)
        {
            bool all = Networks == null || Networks.Count == 0 ||
                       Networks.Any(n => string.Equals(n, "all", StringComparison.OrdinalIgnoreCase));

            if (!all)
            {
                if (known.Count > 0)
                {
                    foreach (string name in Networks)
                        if (!known.Contains(name))
                            throw new ExperimentPlanException(string.Format(
                                "Сеть «{0}» не зарегистрирована. Доступны: {1}.", name, string.Join(";", known)));
                }
                return Networks.ToList();
            }

            if (known.Count == 0)
                throw new ExperimentPlanException("Не удалось определить список сетей для прогона.");
            return known;
        }

        private void ValidateLists()
        {
            if (Structures == null || Structures.Count == 0)
                throw new ExperimentPlanException("Список структур пуст.");
            if (ClassesCounts == null || ClassesCounts.Count == 0)
                throw new ExperimentPlanException("Список количеств классов пуст.");
            if (TrainingSizes == null || TrainingSizes.Count == 0)
                throw new ExperimentPlanException("Список размеров обучающей выборки пуст.");
            if (EpochsCounts == null || EpochsCounts.Count == 0)
                throw new ExperimentPlanException("Список количеств эпох пуст.");
            if (AccuracyPercents == null || AccuracyPercents.Count == 0)
                throw new ExperimentPlanException("Список требуемых точностей пуст.");
            if (ParallelModes == null || ParallelModes.Count == 0)
                throw new ExperimentPlanException("Список режимов расчёта пуст.");
            if (ThreadsList == null || ThreadsList.Count == 0)
                throw new ExperimentPlanException("Список количеств потоков пуст.");
            if (LearningRates == null || LearningRates.Count == 0)
                throw new ExperimentPlanException("Список скоростей обучения пуст.");
            if (Moments == null || Moments.Count == 0)
                throw new ExperimentPlanException("Список коэффициентов инерции пуст.");
            if (BatchSizes == null || BatchSizes.Count == 0)
                throw new ExperimentPlanException("Список размеров мини-выборки пуст.");

            foreach (int classes in ClassesCounts)
                if (classes < 1 || classes > MaxClasses)
                    throw new ExperimentPlanException(string.Format(
                        "Количество классов должно быть от 1 до {0}, получено {1}.", MaxClasses, classes));

            foreach (int size in TrainingSizes)
                if (size < 1)
                    throw new ExperimentPlanException("Размер обучающей выборки должен быть положительным.");
            foreach (int epochs in EpochsCounts)
                if (epochs < 1)
                    throw new ExperimentPlanException("Количество эпох должно быть положительным.");
            foreach (double accuracy in AccuracyPercents)
                if (accuracy < 0 || accuracy > 100)
                    throw new ExperimentPlanException(string.Format(
                        "Точность задаётся в процентах (0…100), получено {0}.", accuracy));
            foreach (int threads in ThreadsList)
                if (threads < 1)
                    throw new ExperimentPlanException("Количество потоков должно быть положительным.");
            foreach (double rate in LearningRates)
                if (rate <= 0.0 || rate > 10.0)
                    throw new ExperimentPlanException(string.Format(CultureInfo.InvariantCulture,
                        "Скорость обучения должна быть в диапазоне (0; 10], получено {0}.", rate));
            foreach (double moment in Moments)
                if (moment < 0.0 || moment >= 1.0)
                    throw new ExperimentPlanException(string.Format(CultureInfo.InvariantCulture,
                        "Коэффициент инерции должен быть в диапазоне [0; 1), получено {0}.", moment));
            foreach (int batch in BatchSizes)
                if (batch < 1)
                    throw new ExperimentPlanException("Размер мини-выборки должен быть положительным.");
            if (Repeats < 1)
                throw new ExperimentPlanException("Количество повторов должно быть положительным.");
            if (TestSize < 1)
                throw new ExperimentPlanException("Размер тестовой выборки должен быть положительным.");
            if (string.IsNullOrEmpty(OutputPath))
                throw new ExperimentPlanException("Не задан файл для результатов (output).");
            if (string.IsNullOrEmpty(Delimiter))
                throw new ExperimentPlanException("Не задан разделитель столбцов CSV (delimiter).");
        }

        private static void CheckStructure(int[] structure, int classes)
        {
            if (structure == null || structure.Length < 2)
                throw new ExperimentPlanException(string.Format(
                    "Структура «{0}» должна содержать не менее двух слоёв.",
                    structure == null ? "?" : string.Join(";", structure)));

            foreach (int neurons in structure)
                if (neurons <= 0)
                    throw new ExperimentPlanException(string.Format(
                        "В структуре «{0}» есть неположительный слой.", string.Join(";", structure)));

            if (structure[0] != SensorCount)
                throw new ExperimentPlanException(string.Format(
                    "Первый слой структуры «{0}» должен содержать {1} нейронов (сенсоров).",
                    string.Join(";", structure), SensorCount));

            if (structure[structure.Length - 1] != classes)
                throw new ExperimentPlanException(string.Format(
                    "Последний слой структуры «{0}» должен содержать {1} нейронов – по числу классов.",
                    string.Join(";", structure), classes));
        }

        private void ApplyKey(string key, string value, int lineNumber)
        {
            switch (key)
            {
                case "networks":
                case "network":
                    Networks = SplitList(value).ToList();
                    break;
                case "structures":
                case "structure":
                    Structures = SplitList(value, '|').Select(v => ParseStructure(v, lineNumber)).ToList();
                    break;
                case "classes":
                case "class_count":
                case "classes_count":
                    ClassesCounts = ParseIntList(value, lineNumber);
                    break;
                case "train_sizes":
                case "training_sizes":
                case "training_size":
                case "train_size":
                case "sizes":
                    TrainingSizes = ParseIntList(value, lineNumber);
                    break;
                case "epochs":
                case "epochs_count":
                    EpochsCounts = ParseIntList(value, lineNumber);
                    break;
                case "accuracy":
                case "target_accuracy":
                    AccuracyPercents = ParseDoubleList(value, lineNumber);
                    break;
                case "parallel":
                    ParallelModes = ParseBoolList(value, lineNumber);
                    break;
                case "threads":
                case "threads_count":
                    ThreadsList = ParseIntList(value, lineNumber);
                    break;
                case "learning_rate":
                case "learning_rates":
                case "lr":
                    LearningRates = ParseDoubleList(value, lineNumber);
                    break;
                case "momentum":
                case "moments":
                case "mom":
                    Moments = ParseDoubleList(value, lineNumber);
                    break;
                case "batch_size":
                case "batch_sizes":
                case "batch":
                    BatchSizes = ParseIntList(value, lineNumber);
                    break;
                case "repeats":
                case "repeat":
                    Repeats = ParseInt(value, lineNumber);
                    break;
                case "test_size":
                case "test_count":
                    TestSize = ParseInt(value, lineNumber);
                    break;
                case "seed":
                    Seed = ParseInt(value, lineNumber);
                    break;
                case "output":
                case "out":
                case "csv":
                    OutputPath = value;
                    break;
                case "delimiter":
                case "separator":
                case "sep":
                    Delimiter = ParseDelimiter(value, lineNumber);
                    break;
                case "decimal":
                case "decimal_separator":
                    DecimalSeparator = ParseDecimalSeparator(value, lineNumber);
                    break;
                default:
                    throw new ExperimentPlanException(string.Format(
                        "Строка {0}: неизвестный параметр «{1}».", lineNumber, key));
            }
        }

        private static string NormalizeKey(string key)
        {
            return key.Trim().ToLowerInvariant().Replace('-', '_').Replace(' ', '_');
        }

        private static IEnumerable<string> SplitList(string value, char separator = ';')
        {
            return value.Split(separator)
                .Select(part => part.Trim())
                .Where(part => part.Length > 0);
        }

        private static int[] ParseStructure(string value, int lineNumber)
        {
            List<int> layers = SplitList(value).Select(part => ParseInt(part, lineNumber)).ToList();
            if (layers.Count < 2)
                throw new ExperimentPlanException(string.Format(
                    "Строка {0}: структура «{1}» должна содержать не менее двух слоёв.", lineNumber, value));
            return layers.ToArray();
        }

        private static int ParseInt(string value, int lineNumber)
        {
            int result;
            if (!int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
                throw new ExperimentPlanException(string.Format(
                    "Строка {0}: «{1}» не является целым числом.", lineNumber, value));
            return result;
        }

        private static double ParseDouble(string value, int lineNumber)
        {
            string normalized = value.Trim().Replace(',', '.');
            double result;
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
                throw new ExperimentPlanException(string.Format(
                    "Строка {0}: «{1}» не является числом.", lineNumber, value));
            return result;
        }

        private static List<int> ParseIntList(string value, int lineNumber)
        {
            return SplitList(value).Select(part => ParseInt(part, lineNumber)).ToList();
        }

        private static List<double> ParseDoubleList(string value, int lineNumber)
        {
            return SplitList(value).Select(part => ParseDouble(part, lineNumber)).ToList();
        }

        private static List<bool> ParseBoolList(string value, int lineNumber)
        {
            var result = new List<bool>();
            foreach (string part in SplitList(value))
            {
                string token = part.ToLowerInvariant();
                switch (token)
                {
                    case "true":
                    case "1":
                    case "yes":
                    case "да":
                        result.Add(true);
                        break;
                    case "false":
                    case "0":
                    case "no":
                    case "нет":
                        result.Add(false);
                        break;
                    default:
                        throw new ExperimentPlanException(string.Format(
                            "Строка {0}: «{1}» не является логическим значением (true/false).", lineNumber, part));
                }
            }
            return result;
        }

        private static string ParseDelimiter(string value, int lineNumber)
        {
            string token = value.Trim();
            if (string.Equals(token, "tab", StringComparison.OrdinalIgnoreCase) || token == "\\t")
                return "\t";
            if (string.Equals(token, "semicolon", StringComparison.OrdinalIgnoreCase))
                return ";";
            if (string.Equals(token, "comma", StringComparison.OrdinalIgnoreCase))
                return ",";
            if (token.Length != 1)
                throw new ExperimentPlanException(string.Format(
                    "Строка {0}: разделитель должен быть одним символом, «tab» или «comma».", lineNumber));
            return token;
        }

        private static string ParseDecimalSeparator(string value, int lineNumber)
        {
            string token = value.Trim();
            if (token != "." && token != ",")
                throw new ExperimentPlanException(string.Format(
                    "Строка {0}: десятичный разделитель – «.» или «,».", lineNumber));
            return token;
        }

        private static string JoinInts(IEnumerable<int> values)
        {
            return string.Join(";", values.Select(v => v.ToString(CultureInfo.InvariantCulture)));
        }
    }
}
