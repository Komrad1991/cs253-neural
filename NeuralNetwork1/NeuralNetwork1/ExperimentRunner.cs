using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace NeuralNetwork1
{
    /// <summary>
    /// Текущее состояние прогона: прогресс, фаза и (для завершённого прогона) готовая строка отчёта.
    /// </summary>
    public sealed class ExperimentProgress
    {
        /// <summary>Номер прогона, начиная с единицы.</summary>
        public int RunIndex { get; set; }
        public int TotalRuns { get; set; }
        public int CompletedRuns { get; set; }
        public ExperimentCase Case { get; set; }

        /// <summary>Фаза: train, test, done, error, cancelled.</summary>
        public string Phase { get; set; }

        public string Message { get; set; }

        /// <summary>Доля выполненного в текущем прогоне (0…1).</summary>
        public double RunFraction { get; set; }

        /// <summary>Заполнено только для завершённого прогона (done/error/cancelled).</summary>
        public ExperimentRow Row { get; set; }

        /// <summary>Общий прогресс по всем прогонам (0…1).</summary>
        public double OverallFraction
        {
            get
            {
                if (TotalRuns <= 0)
                    return 0.0;
                double fraction = Math.Max(0.0, Math.Min(1.0, RunFraction));
                return Math.Max(0.0, Math.Min(1.0, (CompletedRuns + fraction) / TotalRuns));
            }
        }
    }

    /// <summary>
    /// Одна строка итоговой таблицы: все настройки прогона и полученные результаты.
    /// </summary>
    public sealed class ExperimentRow
    {
        public int Run { get; set; }
        public DateTime StartedAt { get; set; }
        public string Network { get; set; }
        public string Structure { get; set; }
        public int Layers { get; set; }
        public int Classes { get; set; }
        public int TrainSize { get; set; }
        public int EpochsLimit { get; set; }
        public double TargetAccuracy { get; set; }
        public double TargetError { get; set; }
        public bool Parallel { get; set; }
        public int Threads { get; set; }
        public bool TuningApplied { get; set; }
        public double LearningRate { get; set; }
        public double Momentum { get; set; }
        public int BatchSize { get; set; }
        public int Repeat { get; set; }
        public int Seed { get; set; }
        public string Dataset { get; set; }
        public int EpochsDone { get; set; }
        public double TrainError { get; set; }
        public double TrainSeconds { get; set; }
        public int TestSize { get; set; }
        public int Correct { get; set; }
        public int Total { get; set; }
        public double AccuracyPercent { get; set; }
        public double[] AccuracyByClass { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }

        public static string[] Header()
        {
            return new[]
            {
                "run", "started_at", "network", "structure", "layers", "classes", "train_size",
                "epochs_limit", "target_accuracy_percent", "target_error", "parallel", "threads",
                "tuning_applied", "learning_rate", "momentum", "batch_size",
                "repeat", "seed", "dataset", "epochs_done", "train_error", "train_seconds",
                "test_size", "correct", "total", "accuracy_percent",
                "accuracy_class0_percent", "accuracy_class1_percent", "accuracy_class2_percent",
                "accuracy_class3_percent", "status", "message"
            };
        }

        public string[] ToFields(ExperimentPlan plan)
        {
            CultureInfo culture = plan.NumberCulture;
            var fields = new List<string>
            {
                Run.ToString(CultureInfo.InvariantCulture),
                StartedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                Network,
                Structure,
                Layers.ToString(CultureInfo.InvariantCulture),
                Classes.ToString(CultureInfo.InvariantCulture),
                TrainSize.ToString(CultureInfo.InvariantCulture),
                EpochsLimit.ToString(CultureInfo.InvariantCulture),
                TargetAccuracy.ToString("0.###", culture),
                TargetError.ToString("0.######", culture),
                Parallel ? "true" : "false",
                Threads.ToString(CultureInfo.InvariantCulture),
                TuningApplied ? "true" : "false",
                LearningRate.ToString("0.####", culture),
                Momentum.ToString("0.####", culture),
                BatchSize.ToString(CultureInfo.InvariantCulture),
                Repeat.ToString(CultureInfo.InvariantCulture),
                Seed.ToString(CultureInfo.InvariantCulture),
                Dataset,
                EpochsDone.ToString(CultureInfo.InvariantCulture),
                TrainError.ToString("0.######", culture),
                TrainSeconds.ToString("0.###", culture),
                TestSize.ToString(CultureInfo.InvariantCulture),
                Correct.ToString(CultureInfo.InvariantCulture),
                Total.ToString(CultureInfo.InvariantCulture),
                AccuracyPercent.ToString("0.00", culture)
            };

            for (int i = 0; i < ExperimentPlan.MaxClasses; i++)
                fields.Add(AccuracyByClass != null && i < AccuracyByClass.Length
                    ? AccuracyByClass[i].ToString("0.00", culture)
                    : string.Empty);

            fields.Add(Status);
            fields.Add(Message ?? string.Empty);
            return fields.ToArray();
        }

        /// <summary>Краткая строка для консоли и журнала интерфейса.</summary>
        public string ToLogLine()
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            if (Status != "ok")
                return string.Format("[{0}] {1} – {2}: {3}", Run, Network, Status, Message);

            return string.Format(culture,
                "[{0}] {1} [{2}] выборка {3}: ошибка {4:0.#####}, время {5:0.###} с, " +
                "точность {6:0.00}% ({7}/{8})",
                Run, Network, Structure, TrainSize, TrainError, TrainSeconds,
                AccuracyPercent, Correct, Total);
        }
    }

    /// <summary>
    /// Итог прогона всего плана.
    /// </summary>
    public sealed class ExperimentSummary
    {
        public int Total { get; set; }
        public int Completed { get; set; }
        public int Failed { get; set; }
        public bool Cancelled { get; set; }
        public double ElapsedSeconds { get; set; }
        public string OutputPath { get; set; }
        public string SummaryPath { get; set; }
        public string PlanPath { get; set; }
        public List<ExperimentRow> Rows { get; } = new List<ExperimentRow>();

        public string ToLogLine()
        {
            return string.Format(CultureInfo.InvariantCulture,
                "Готово: прогонов {0}, успешно {1}, с ошибкой {2}, время {3:0.###} с",
                Total, Completed, Failed, ElapsedSeconds) + (Cancelled ? " (остановлено пользователем)" : "");
        }
    }

    /// <summary>
    /// Прогоняет обе (или сколько угодно) нейросети по всем комбинациям настроек из плана
    /// и пишет результат каждого прогона в CSV сразу по завершении.
    ///
    /// Важно для честного сравнения: обучающая и тестовая выборки для одинаковых
    /// (число классов, размер, зерно) генерируются один раз и переиспользуются всеми сетями.
    /// </summary>
    public sealed class ExperimentRunner
    {
        /// <summary>Сдвиг зерна для тестовой выборки, чтобы она не совпадала с обучающей.</summary>
        private const int TestSeedOffset = 1000003;

        /// <summary>Доля прогона, отведённая обучению (остаток – тестирование).</summary>
        private const double TrainShare = 0.85;

        private readonly Dictionary<string, Func<int[], BaseNetwork>> networksFabric;
        private readonly Dictionary<string, bool> tuningSupport;

        public ExperimentRunner(Dictionary<string, Func<int[], BaseNetwork>> networksFabric)
        {
            if (networksFabric == null)
                throw new ArgumentNullException(nameof(networksFabric));
            this.networksFabric = networksFabric;
            tuningSupport = NetworkCapabilities.Probe(networksFabric.Keys, networksFabric);
        }

        public ExperimentSummary Run(ExperimentPlan plan, Action<ExperimentProgress> onProgress,
            CancellationToken cancellation)
        {
            if (plan == null)
                throw new ArgumentNullException(nameof(plan));

            List<ExperimentCase> cases = plan.BuildCases(networksFabric.Keys, tuningSupport);
            var summary = new ExperimentSummary
            {
                Total = cases.Count,
                OutputPath = Path.GetFullPath(plan.OutputPath)
            };

            string directory = Path.GetDirectoryName(summary.OutputPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            // Сохраняем сам план рядом с результатами: эксперимент можно повторить один в один.
            summary.PlanPath = Path.ChangeExtension(summary.OutputPath, null) + ".plan.ini";
            File.WriteAllText(summary.PlanPath, plan.Save(), new UTF8Encoding(true));

            var trainSets = new Dictionary<string, SamplesSet>(StringComparer.Ordinal);
            var testSets = new Dictionary<string, SamplesSet>(StringComparer.Ordinal);
            var totalWatch = Stopwatch.StartNew();

            // BOM в начале файла – чтобы Excel не превратил русские заголовки в кракозябры.
            using (var writer = new StreamWriter(summary.OutputPath, false, new UTF8Encoding(true)))
            {
                writer.WriteLine(JoinCsv(ExperimentRow.Header(), plan));

                for (int index = 0; index < cases.Count; index++)
                {
                    ExperimentCase item = cases[index];
                    if (cancellation.IsCancellationRequested)
                    {
                        summary.Cancelled = true;
                        break;
                    }

                    var row = new ExperimentRow
                    {
                        Run = index + 1,
                        StartedAt = DateTime.Now,
                        Network = item.NetworkName,
                        Structure = item.StructureText,
                        Layers = item.Structure.Length,
                        Classes = item.ClassesCount,
                        TrainSize = item.TrainingSize,
                        EpochsLimit = item.EpochsCount,
                        TargetAccuracy = item.TargetAccuracy,
                        TargetError = item.AcceptableError,
                        Parallel = item.Parallel,
                        Threads = item.Threads,
                        TuningApplied = item.TuningApplied,
                        LearningRate = item.LearningRate,
                        Momentum = item.Momentum,
                        BatchSize = item.BatchSize,
                        Repeat = item.Repeat,
                        Seed = item.Seed,
                        Dataset = item.DatasetTag,
                        TestSize = item.TestSize,
                        Status = "ok"
                    };

                    try
                    {
                        RunSingle(item, row, trainSets, testSets, index, cases.Count, onProgress,
                            cancellation);
                        summary.Completed++;
                    }
                    catch (OperationCanceledException)
                    {
                        row.Status = "cancelled";
                        row.Message = "прогон остановлен пользователем";
                        summary.Cancelled = true;
                    }
                    catch (Exception exception)
                    {
                        row.Status = "error";
                        row.Message = exception.Message;
                        summary.Failed++;
                    }

                    writer.WriteLine(JoinCsv(row.ToFields(plan), plan));
                    writer.Flush();
                    summary.Rows.Add(row);

                    Report(onProgress, new ExperimentProgress
                    {
                        RunIndex = index + 1,
                        TotalRuns = cases.Count,
                        CompletedRuns = summary.Completed + summary.Failed,
                        Case = item,
                        Phase = row.Status,
                        Message = row.Message,
                        RunFraction = 1.0,
                        Row = row
                    });

                    if (summary.Cancelled)
                        break;
                }
            }

            totalWatch.Stop();
            summary.ElapsedSeconds = totalWatch.Elapsed.TotalSeconds;
            WriteSummaryTable(summary, plan);
            return summary;
        }

        private void RunSingle(ExperimentCase item, ExperimentRow row,
            Dictionary<string, SamplesSet> trainSets, Dictionary<string, SamplesSet> testSets,
            int index, int total, Action<ExperimentProgress> onProgress, CancellationToken cancellation)
        {
            SamplesSet trainSet = GetSampleSet(trainSets, item.ClassesCount, item.TrainingSize, item.Seed);
            SamplesSet testSet = GetSampleSet(testSets, item.ClassesCount, item.TestSize,
                item.Seed + TestSeedOffset);

            BaseNetwork network = networksFabric[item.NetworkName](item.Structure);
            network.MaxParallelThreads = item.Threads;

            // Гиперпараметры применяются только там, где сеть их действительно использует.
            var tuning = network as INetworkTuning;
            if (tuning != null && item.TuningApplied)
            {
                tuning.LearningRate = item.LearningRate;
                tuning.Momentum = item.Momentum;
                tuning.BatchSize = item.BatchSize;
            }

            Report(onProgress, new ExperimentProgress
            {
                RunIndex = index + 1,
                TotalRuns = total,
                CompletedRuns = index,
                Case = item,
                Phase = "train",
                Message = "обучение",
                RunFraction = 0.0
            });

            var epochCounter = new EpochCounter();
            TrainProgressHandler handler = delegate(double progress, double error, TimeSpan time)
            {
                cancellation.ThrowIfCancellationRequested();
                epochCounter.Register(progress);
                Report(onProgress, new ExperimentProgress
                {
                    RunIndex = index + 1,
                    TotalRuns = total,
                    CompletedRuns = index,
                    Case = item,
                    Phase = "train",
                    Message = string.Format(CultureInfo.InvariantCulture,
                        "обучение: {0:0}% эпох, ошибка {1:0.#####}", progress * 100.0, error),
                    RunFraction = TrainShare * Math.Max(0.0, Math.Min(1.0, progress))
                });
            };

            network.TrainProgress += handler;
            var watch = Stopwatch.StartNew();
            try
            {
                row.TrainError = network.TrainOnDataSet(trainSet, item.EpochsCount,
                    item.AcceptableError, item.Parallel);
            }
            finally
            {
                watch.Stop();
                network.TrainProgress -= handler;
            }

            row.TrainSeconds = watch.Elapsed.TotalSeconds;
            row.EpochsDone = epochCounter.EpochsDone(item.EpochsCount);

            // Тест на отдельной выборке, одинаковой для всех сетей с тем же зерном.
            int classes = item.ClassesCount;
            var correctByClass = new int[classes];
            var totalByClass = new int[classes];
            int correct = 0;
            int processed = 0;

            foreach (Sample sample in testSet)
            {
                cancellation.ThrowIfCancellationRequested();
                FigureType predicted = network.Predict(sample);
                int actual = (int) sample.actualClass;
                if (actual >= 0 && actual < classes)
                {
                    totalByClass[actual]++;
                    if (predicted == sample.actualClass)
                    {
                        correct++;
                        correctByClass[actual]++;
                    }
                }

                processed++;
                if ((processed & 15) == 0)
                {
                    Report(onProgress, new ExperimentProgress
                    {
                        RunIndex = index + 1,
                        TotalRuns = total,
                        CompletedRuns = index,
                        Case = item,
                        Phase = "test",
                        Message = string.Format(CultureInfo.InvariantCulture,
                            "тест: {0}/{1}", processed, testSet.Count),
                        RunFraction = TrainShare + (1.0 - TrainShare) * processed / testSet.Count
                    });
                }
            }

            var byClass = new double[classes];
            for (int i = 0; i < classes; i++)
                byClass[i] = totalByClass[i] == 0 ? 0.0 : 100.0 * correctByClass[i] / totalByClass[i];

            row.Correct = correct;
            row.Total = testSet.Count;
            row.AccuracyPercent = testSet.Count == 0 ? 0.0 : 100.0 * correct / testSet.Count;
            row.AccuracyByClass = byClass;
        }

        private static SamplesSet GetSampleSet(Dictionary<string, SamplesSet> cache, int classes,
            int size, int seed)
        {
            string key = string.Format(CultureInfo.InvariantCulture, "{0}-{1}-{2}", classes, size, seed);
            SamplesSet set;
            if (cache.TryGetValue(key, out set))
                return set;

            var generator = new GenerateImage(seed);
            generator.FigureCount = classes;
            set = new SamplesSet();
            for (int i = 0; i < size; i++)
                set.AddSample(generator.GenerateFigure());

            cache[key] = set;
            return set;
        }

        private static string JoinCsv(IEnumerable<string> fields, ExperimentPlan plan)
        {
            return string.Join(plan.Delimiter,
                fields.Select(field => Escape(field, plan.Delimiter)).ToArray());
        }

        private static string Escape(string value, string delimiter)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            bool needQuotes = value.IndexOf('"') >= 0 || value.IndexOf('\n') >= 0 ||
                              value.IndexOf('\r') >= 0 ||
                              (delimiter.Length > 0 &&
                               value.IndexOf(delimiter, StringComparison.Ordinal) >= 0);
            if (!needQuotes)
                return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private static void Report(Action<ExperimentProgress> onProgress, ExperimentProgress progress)
        {
            if (onProgress != null)
                onProgress(progress);
        }

        /// <summary>
        /// Сводная таблица: средние показатели по каждой комбинации настроек.
        /// Пишется рядом с основным CSV и сразу годится для отчёта.
        /// </summary>
        private void WriteSummaryTable(ExperimentSummary summary, ExperimentPlan plan)
        {
            string path = Path.ChangeExtension(summary.OutputPath, null) + ".summary.csv";
            summary.SummaryPath = path;

            var groups = summary.Rows
                .Where(r => r.Status == "ok")
                .GroupBy(r => new
                {
                    r.Network,
                    r.Structure,
                    r.Classes,
                    r.TrainSize,
                    r.EpochsLimit,
                    r.TargetAccuracy,
                    r.Parallel,
                    r.Threads,
                    r.TuningApplied,
                    r.LearningRate,
                    r.Momentum,
                    r.BatchSize
                })
                .OrderBy(g => g.Key.Network)
                .ThenBy(g => g.Key.Structure)
                .ThenBy(g => g.Key.TrainSize)
                .ThenBy(g => g.Key.EpochsLimit)
                .ThenBy(g => g.Key.Threads)
                .ToList();

            CultureInfo culture = plan.NumberCulture;
            using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine(JoinCsv(new[]
                {
                    "network", "structure", "classes", "train_size", "epochs_limit",
                    "target_accuracy_percent", "parallel", "threads", "tuning_applied",
                    "learning_rate", "momentum", "batch_size", "runs",
                    "mean_train_error", "mean_train_seconds", "mean_accuracy_percent",
                    "min_accuracy_percent", "max_accuracy_percent"
                }, plan));

                foreach (var group in groups)
                {
                    writer.WriteLine(JoinCsv(new[]
                    {
                        group.Key.Network,
                        group.Key.Structure,
                        group.Key.Classes.ToString(CultureInfo.InvariantCulture),
                        group.Key.TrainSize.ToString(CultureInfo.InvariantCulture),
                        group.Key.EpochsLimit.ToString(CultureInfo.InvariantCulture),
                        group.Key.TargetAccuracy.ToString("0.###", culture),
                        group.Key.Parallel ? "true" : "false",
                        group.Key.Threads.ToString(CultureInfo.InvariantCulture),
                        group.Key.TuningApplied ? "true" : "false",
                        group.Key.LearningRate.ToString("0.####", culture),
                        group.Key.Momentum.ToString("0.####", culture),
                        group.Key.BatchSize.ToString(CultureInfo.InvariantCulture),
                        group.Count().ToString(CultureInfo.InvariantCulture),
                        group.Average(r => r.TrainError).ToString("0.######", culture),
                        group.Average(r => r.TrainSeconds).ToString("0.###", culture),
                        group.Average(r => r.AccuracyPercent).ToString("0.00", culture),
                        group.Min(r => r.AccuracyPercent).ToString("0.00", culture),
                        group.Max(r => r.AccuracyPercent).ToString("0.00", culture)
                    }, plan));
                }
            }
        }

        /// <summary>
        /// Считает, сколько эпох реально отработала сеть. Обе реализации вызывают событие
        /// прогресса один раз перед циклом (progress = 0) и по разу на эпоху, а после цикла –
        /// ещё раз с progress = 1. Поэтому «лишнее» завершающее событие отбрасывается.
        /// </summary>
        private sealed class EpochCounter
        {
            private int positiveEvents;

            public void Register(double progress)
            {
                if (progress > 0.0)
                    positiveEvents++;
            }

            public int EpochsDone(int limit)
            {
                int done = Math.Max(0, positiveEvents - 1);
                return Math.Min(done, limit);
            }
        }
    }
}
