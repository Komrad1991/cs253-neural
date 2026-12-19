using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace NeuralNetwork1
{
    /// <summary>
    /// Подключение к консоли родительского процесса. Приложение собрано как WinExe,
    /// поэтому своего окна консоли у него нет, но при запуске из cmd/PowerShell
    /// вывод должен быть виден.
    /// </summary>
    internal static class ConsoleHelper
    {
        private const int AttachParentProcess = -1;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        public static void Attach()
        {
            try
            {
                // Если запущено из консоли – подключаемся к ней. Если окна консоли нет
                // (двойной щелчок по exe), просто никуда не пишем: результат всё равно в CSV.
                if (AttachConsole(AttachParentProcess))
                    Redirect();
            }
            catch (Exception)
            {
                // Консоль недоступна – это не ошибка сценария.
            }
        }

        public static void Write(string text)
        {
            try
            {
                Console.Write(text);
            }
            catch (Exception)
            {
            }
        }

        public static void WriteLine(string text)
        {
            Write((text ?? string.Empty) + Environment.NewLine);
        }

        private static void Redirect()
        {
            try
            {
                var output = new StreamWriter(Console.OpenStandardOutput(), Encoding.UTF8)
                {
                    AutoFlush = true
                };
                Console.SetOut(output);

                var error = new StreamWriter(Console.OpenStandardError(), Encoding.UTF8)
                {
                    AutoFlush = true
                };
                Console.SetError(error);
            }
            catch (IOException)
            {
            }
        }
    }

    /// <summary>
    /// Консольный режим: NeuralNetwork1.exe --plan plan.ini --out results.csv
    /// Прогоняет обе нейросети по сетке настроек без участия пользователя и пишет CSV.
    /// </summary>
    internal static class ExperimentConsole
    {
        private static readonly Dictionary<string, string> OptionKeys =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "--plan", null },
                { "--out", "output" },
                { "--output", "output" },
                { "--delimiter", "delimiter" },
                { "--decimal", "decimal" },
                { "--networks", "networks" },
                { "--structures", "structures" },
                { "--classes", "classes" },
                { "--sizes", "train_sizes" },
                { "--train-sizes", "train_sizes" },
                { "--epochs", "epochs" },
                { "--accuracy", "accuracy" },
                { "--parallel", "parallel" },
                { "--threads", "threads" },
                { "--repeats", "repeats" },
                { "--test-size", "test_size" },
                { "--seed", "seed" }
            };

        public static int Run(string[] args, Dictionary<string, Func<int[], BaseNetwork>> fabric)
        {
            ConsoleHelper.Attach();

            try
            {
                return RunCore(args, fabric);
            }
            catch (ExperimentPlanException exception)
            {
                ConsoleHelper.WriteLine("Ошибка плана: " + exception.Message);
                return 2;
            }
            catch (Exception exception)
            {
                ConsoleHelper.WriteLine("Непредвиденная ошибка: " + exception);
                return 3;
            }
        }

        private static int RunCore(string[] args, Dictionary<string, Func<int[], BaseNetwork>> fabric)
        {
            var overrides = new List<string>();
            string planPath = null;
            bool quiet = false;

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                if (string.Equals(arg, "--experiments", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (string.Equals(arg, "--quiet", StringComparison.OrdinalIgnoreCase))
                {
                    quiet = true;
                    continue;
                }
                if (string.Equals(arg, "--help", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(arg, "-h", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(arg, "/?", StringComparison.OrdinalIgnoreCase))
                {
                    PrintHelp();
                    return 0;
                }

                string key;
                if (!OptionKeys.TryGetValue(arg, out key))
                {
                    ConsoleHelper.WriteLine("Неизвестный параметр «" + arg + "». Запустите с --help.");
                    return 2;
                }

                if (i + 1 >= args.Length)
                {
                    ConsoleHelper.WriteLine("У параметра «" + arg + "» нет значения.");
                    return 2;
                }

                string value = args[++i];
                if (key == null)
                    planPath = value;
                else
                    overrides.Add(key + " = " + value);
            }

            string text = planPath == null
                ? ExperimentPlan.DefaultText()
                : File.ReadAllText(planPath, Encoding.UTF8);

            // Параметры командной строки дописываются в конец плана и потому перекрывают файл.
            if (overrides.Count > 0)
                text = text + Environment.NewLine + string.Join(Environment.NewLine, overrides);

            ExperimentPlan plan = ExperimentPlan.Parse(text);
            Dictionary<string, bool> tuningSupport = NetworkCapabilities.Probe(fabric.Keys, fabric);
            List<ExperimentCase> cases = plan.BuildCases(fabric.Keys, tuningSupport);

            if (!quiet)
            {
                ConsoleHelper.WriteLine("Нейросети: " + string.Join(", ", fabric.Keys));
                ConsoleHelper.WriteLine(plan.Describe(fabric.Keys, tuningSupport));
                ConsoleHelper.WriteLine("Файл результатов: " + Path.GetFullPath(plan.OutputPath));
                ConsoleHelper.WriteLine(new string('-', 72));
            }

            var cancellation = new CancellationTokenSource();
            var logState = new RunLogState();
            var runner = new ExperimentRunner(fabric);

            ConsoleCancelEventHandler cancelHandler = delegate(object sender, ConsoleCancelEventArgs eventArgs)
            {
                eventArgs.Cancel = true;
                cancellation.Cancel();
                ConsoleHelper.WriteLine("Получена команда остановки, завершаю текущий прогон…");
            };
            Console.CancelKeyPress += cancelHandler;

            ExperimentSummary summary;
            try
            {
                summary = runner.Run(plan, progress => Report(progress, logState, quiet),
                    cancellation.Token);
            }
            finally
            {
                Console.CancelKeyPress -= cancelHandler;
            }

            if (!quiet)
            {
                ConsoleHelper.WriteLine(new string('-', 72));
                ConsoleHelper.WriteLine(summary.ToLogLine());
                ConsoleHelper.WriteLine("Таблица: " + summary.OutputPath);
                ConsoleHelper.WriteLine("Сводка:  " + summary.SummaryPath);
                ConsoleHelper.WriteLine("План:    " + summary.PlanPath);
            }

            return summary.Failed > 0 ? 1 : 0;
        }

        private static void Report(ExperimentProgress progress, RunLogState state, bool quiet)
        {
            if (progress.Row != null)
            {
                if (!quiet)
                {
                    var row = progress.Row;
                    ConsoleHelper.WriteLine(string.Format(CultureInfo.InvariantCulture,
                        "[{0}/{1}] {2} [{3}] выборка {4}, эпох до {5}, {6} — {7}",
                        progress.RunIndex, progress.TotalRuns, row.Network, row.Structure,
                        row.TrainSize, row.EpochsLimit,
                        row.Parallel ? "параллельно (" + row.Threads + " потоков)" : "последовательно",
                        row.Status == "ok"
                            ? string.Format(CultureInfo.InvariantCulture,
                                "ошибка {0:0.#####}, время {1:0.###} с, точность {2:0.00}% ({3}/{4})",
                                row.TrainError, row.TrainSeconds, row.AccuracyPercent, row.Correct, row.Total)
                            : row.Status + ": " + row.Message));
                }
                return;
            }

            if (!quiet && state.LastRun != progress.RunIndex)
            {
                state.LastRun = progress.RunIndex;
                ConsoleHelper.WriteLine(string.Format(CultureInfo.InvariantCulture,
                    "[{0}/{1}] {2} [{3}] выборка {4}, эпох до {5}, {6} — {7}",
                    progress.RunIndex, progress.TotalRuns, progress.Case.NetworkName,
                    progress.Case.StructureText, progress.Case.TrainingSize, progress.Case.EpochsCount,
                    progress.Case.Parallel
                        ? "параллельно (" + progress.Case.Threads + " потоков)"
                        : "последовательно",
                    progress.Message));
            }
        }

        /// <summary>
        /// Состояние журнала: номер прогона, о начале которого уже сообщено.
        /// Объект нужен, чтобы обработчик прогресса мог менять поле через замыкание.
        /// </summary>
        private sealed class RunLogState
        {
            public int LastRun;
        }

        private static void PrintHelp()
        {
            var lines = new[]
            {
                "NeuralNetwork1 — прогон нейросетей по сетке настроек с записью в CSV.",
                "",
                "Использование:",
                "  NeuralNetwork1.exe --experiments [параметры]",
                "",
                "Параметры:",
                "  --plan <файл>        файл плана (по умолчанию – встроенный короткий план)",
                "  --out <файл>         куда писать CSV (по умолчанию experiments.csv)",
                "  --delimiter <символ> разделитель столбцов: ; , tab",
                "  --decimal <.,>       десятичный разделитель в числах",
                "  --networks <список>  имена сетей через «;» или all",
                "  --structures <список> структуры через «|», слои через «;»",
                "  --classes <список>   количества классов через «;»",
                "  --sizes <список>     размеры обучающей выборки через «;»",
                "  --epochs <список>    предельные количества эпох через «;»",
                "  --accuracy <список>  требуемые точности в процентах через «;»",
                "  --parallel <список>  true/false через «;»",
                "  --threads <список>   количества потоков через «;»",
                "  --repeats <n>        повторов каждого прогона",
                "  --test-size <n>      размер тестовой выборки",
                "  --seed <n>           зерно генератора образов",
                "  --quiet              без построчного вывода",
                "  --help               эта справка",
                "",
                "Пример:",
                "  NeuralNetwork1.exe --experiments --sizes \"200;500\" --epochs 20 --accuracy 85 --out result.csv",
                "",
                "Формат файла плана (ключ = значение):",
                ExperimentPlan.DefaultText()
            };
            ConsoleHelper.WriteLine(string.Join(Environment.NewLine, lines));
        }
    }
}
