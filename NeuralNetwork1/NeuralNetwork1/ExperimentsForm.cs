using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NeuralNetwork1
{
    /// <summary>
    /// Окно автоматического прогона: нейросети по очереди, все комбинации настроек из плана,
    /// результат каждого прогона сразу дописывается в CSV-таблицу.
    /// </summary>
    public partial class ExperimentsForm : Form
    {
        /// <summary>Сколько прогонов выполнять без дополнительного подтверждения.</summary>
        private const int WarnRunCount = 200;

        private readonly Dictionary<string, Func<int[], BaseNetwork>> networksFabric;
        private readonly Dictionary<string, bool> tuningSupport;
        private CancellationTokenSource cancellation;
        private bool running;
        private int loggedRun;
        private string lastOutputPath;

        public ExperimentsForm(Dictionary<string, Func<int[], BaseNetwork>> networksFabric)
        {
            InitializeComponent();
            this.networksFabric = networksFabric;
            tuningSupport = NetworkCapabilities.Probe(networksFabric.Keys, networksFabric);

            delimiterBox.SelectedIndex = 0;
            decimalBox.SelectedIndex = 0;
            outputBox.Text = Path.Combine(Environment.CurrentDirectory, "experiments.csv");

            ResetToDefaultPlan();
            AppendLog("Готово к работе. Проверьте план и нажмите «Запустить».");
        }

        /// <summary>
        /// План собирается из текста в редакторе, а путь к файлу, разделитель столбцов
        /// и десятичный разделитель берутся из элементов управления – они нагляднее.
        /// </summary>
        private ExperimentPlan BuildPlanFromEditor()
        {
            string text = planBox.Text + Environment.NewLine +
                          "output = " + outputBox.Text.Trim() + Environment.NewLine +
                          "delimiter = " + delimiterBox.Text + Environment.NewLine +
                          "decimal = " + decimalBox.Text + Environment.NewLine;
            return ExperimentPlan.Parse(text);
        }

        private void SyncControlsFromPlan(ExperimentPlan plan)
        {
            outputBox.Text = plan.OutputPath;
            SelectComboValue(delimiterBox, plan.Delimiter == "\t" ? "tab" : plan.Delimiter);
            SelectComboValue(decimalBox, plan.DecimalSeparator);
        }

        private static void SelectComboValue(ComboBox box, string value)
        {
            int index = box.FindStringExact(value);
            if (index >= 0)
                box.SelectedIndex = index;
        }

        private void ResetToDefaultPlan()
        {
            planBox.Text = ExperimentPlan.DefaultText();
            try
            {
                SyncControlsFromPlan(ExperimentPlan.Parse(planBox.Text));
            }
            catch (ExperimentPlanException)
            {
                // Встроенный план корректен по построению; сюда попасть нельзя.
            }
        }

        private void loadPlanButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Загрузить план эксперимента";
                dialog.Filter = "План (*.ini;*.txt)|*.ini;*.txt|Все файлы (*.*)|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    planBox.Text = File.ReadAllText(dialog.FileName, Encoding.UTF8);
                    SyncControlsFromPlan(ExperimentPlan.Parse(planBox.Text));
                    AppendLog("План загружен: " + dialog.FileName);
                    ShowPlanPreview(false);
                }
                catch (Exception exception)
                {
                    AppendLog("Не удалось загрузить план: " + exception.Message);
                    MessageBox.Show(this, exception.Message, "Ошибка плана",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void savePlanButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Сохранить план эксперимента";
                dialog.Filter = "План (*.ini)|*.ini|Все файлы (*.*)|*.*";
                dialog.FileName = "experiments.plan.ini";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    File.WriteAllText(dialog.FileName, BuildPlanFromEditor().Save(), new UTF8Encoding(true));
                    AppendLog("План сохранён: " + dialog.FileName);
                }
                catch (Exception exception)
                {
                    AppendLog("Не удалось сохранить план: " + exception.Message);
                }
            }
        }

        private void defaultPlanButton_Click(object sender, EventArgs e)
        {
            ResetToDefaultPlan();
            AppendLog("Восстановлен план по умолчанию.");
            ShowPlanPreview(false);
        }

        private void validateButton_Click(object sender, EventArgs e)
        {
            ShowPlanPreview(true);
        }

        /// <summary>
        /// Разбирает план и показывает, сколько прогонов предстоит выполнить.
        /// </summary>
        private bool ShowPlanPreview(bool reportSuccess)
        {
            try
            {
                ExperimentPlan plan = BuildPlanFromEditor();
                string description = plan.Describe(networksFabric.Keys, tuningSupport);
                statusLabel.Text = description;
                statusLabel.ForeColor = Color.Green;
                if (reportSuccess)
                    AppendLog(description + ". Результаты: " + Path.GetFullPath(plan.OutputPath));
                return true;
            }
            catch (Exception exception)
            {
                statusLabel.Text = "Ошибка плана: " + exception.Message;
                statusLabel.ForeColor = Color.Red;
                AppendLog("Ошибка плана: " + exception.Message);
                return false;
            }
        }

        private async void runButton_Click(object sender, EventArgs e)
        {
            if (running)
                return;

            ExperimentPlan plan;
            List<ExperimentCase> cases;
            try
            {
                plan = BuildPlanFromEditor();
                cases = plan.BuildCases(networksFabric.Keys, tuningSupport);
            }
            catch (Exception exception)
            {
                statusLabel.Text = "Ошибка плана: " + exception.Message;
                statusLabel.ForeColor = Color.Red;
                AppendLog("Ошибка плана: " + exception.Message);
                MessageBox.Show(this, exception.Message, "Ошибка плана",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cases.Count > WarnRunCount)
            {
                DialogResult answer = MessageBox.Show(this,
                    string.Format("План содержит {0} прогонов – это надолго. Продолжить?", cases.Count),
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes)
                    return;
            }

            running = true;
            loggedRun = 0;
            lastOutputPath = Path.GetFullPath(plan.OutputPath);
            SetRunningState(true);
            progressBar.Value = 0;
            statusLabel.Text = "Выполняется…";
            statusLabel.ForeColor = Color.Black;

            AppendLog("=== Запуск. " + plan.Describe(networksFabric.Keys, tuningSupport));
            AppendLog("Результаты: " + lastOutputPath);

            cancellation = new CancellationTokenSource();
            var runner = new ExperimentRunner(networksFabric);
            try
            {
                ExperimentSummary summary =
                    await Task.Run(() => runner.Run(plan, OnRunnerProgress, cancellation.Token));

                AppendLog(summary.ToLogLine());
                AppendLog("Таблица: " + summary.OutputPath);
                AppendLog("Сводка:  " + summary.SummaryPath);
                AppendLog("План:    " + summary.PlanPath);
                statusLabel.Text = summary.ToLogLine();
                statusLabel.ForeColor = summary.Failed > 0 ? Color.Red : Color.Green;
            }
            catch (Exception exception)
            {
                AppendLog("Прогон прерван: " + exception.Message);
                statusLabel.Text = "Ошибка: " + exception.Message;
                statusLabel.ForeColor = Color.Red;
            }
            finally
            {
                running = false;
                SetRunningState(false);
                if (cancellation != null)
                {
                    cancellation.Dispose();
                    cancellation = null;
                }
            }
        }

        /// <summary>
        /// Обработчик прогресса приходит из фонового потока, поэтому данные извлекаются сразу,
        /// а в интерфейс передаются уже готовые строки.
        /// </summary>
        private void OnRunnerProgress(ExperimentProgress progress)
        {
            int percent = (int) Math.Round(progress.OverallFraction * 100);
            string status = string.Format(CultureInfo.InvariantCulture,
                "{0}/{1}: {2}", progress.CompletedRuns, progress.TotalRuns, progress.Message);

            string line = null;
            if (progress.Row != null)
            {
                ExperimentRow row = progress.Row;
                if (row.Status == "ok")
                    line = string.Format(CultureInfo.InvariantCulture,
                        "[{0}/{1}] {2} [{3}], выборка {4}, эпох до {5}, {6} — ошибка {7:0.#####}, " +
                        "время {8:0.###} с, точность {9:0.00}% ({10}/{11})",
                        progress.RunIndex, progress.TotalRuns, row.Network, row.Structure, row.TrainSize,
                        row.EpochsLimit,
                        row.Parallel ? "параллельно, потоков " + row.Threads : "последовательно",
                        row.TrainError, row.TrainSeconds, row.AccuracyPercent, row.Correct, row.Total);
                else
                    line = string.Format("[{0}/{1}] {2} — {3}: {4}",
                        progress.RunIndex, progress.TotalRuns, row.Network, row.Status, row.Message);
            }
            else if (loggedRun != progress.RunIndex)
            {
                loggedRun = progress.RunIndex;
                line = string.Format("[{0}/{1}] {2} — {3}",
                    progress.RunIndex, progress.TotalRuns, progress.Case, progress.Message);
            }

            UpdateUi(percent, status, line);
        }

        private void UpdateUi(int percent, string status, string logLine)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(new Action(delegate
                {
                    if (IsDisposed)
                        return;

                    progressBar.Value = Math.Max(0, Math.Min(100, percent));
                    if (!string.IsNullOrEmpty(status))
                        statusLabel.Text = status;
                    if (!string.IsNullOrEmpty(logLine))
                        AppendLog(logLine);
                }));
            }
            catch (InvalidOperationException)
            {
                // Форма закрывается – обновлять уже нечего.
            }
        }

        private void AppendLog(string message)
        {
            if (logBox.IsDisposed)
                return;

            if (logBox.TextLength > 400000)
                logBox.Clear();

            logBox.AppendText(DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) +
                              "  " + message + Environment.NewLine);
            logBox.SelectionStart = logBox.TextLength;
            logBox.ScrollToCaret();
        }

        private void SetRunningState(bool busy)
        {
            runButton.Enabled = !busy;
            stopButton.Enabled = busy;
            planBox.ReadOnly = busy;
            outputBox.ReadOnly = busy;
            loadPlanButton.Enabled = !busy;
            savePlanButton.Enabled = !busy;
            defaultPlanButton.Enabled = !busy;
            validateButton.Enabled = !busy;
            browseButton.Enabled = !busy;
            delimiterBox.Enabled = !busy;
            decimalBox.Enabled = !busy;
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            if (cancellation == null)
                return;

            cancellation.Cancel();
            AppendLog("Запрошена остановка: текущий прогон завершится, дальше работа не пойдёт.");
            stopButton.Enabled = false;
        }

        private void browseButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Куда записать таблицу результатов";
                dialog.Filter = "CSV-таблица (*.csv)|*.csv|Все файлы (*.*)|*.*";
                dialog.FileName = Path.GetFileName(outputBox.Text);
                try
                {
                    dialog.InitialDirectory = Path.GetDirectoryName(Path.GetFullPath(outputBox.Text));
                }
                catch (Exception)
                {
                }

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    outputBox.Text = dialog.FileName;
            }
        }

        private void openCsvButton_Click(object sender, EventArgs e)
        {
            string path = lastOutputPath;
            if (string.IsNullOrEmpty(path))
            {
                try
                {
                    path = Path.GetFullPath(outputBox.Text.Trim());
                }
                catch (Exception)
                {
                    path = null;
                }
            }

            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show(this, "Файл с результатами ещё не создан.", "Результаты",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Process.Start(path);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Не удалось открыть файл",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (running)
            {
                DialogResult answer = MessageBox.Show(this,
                    "Прогон ещё идёт. Остановить его и закрыть окно?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }

                if (cancellation != null)
                    cancellation.Cancel();
            }

            base.OnFormClosing(e);
        }
    }
}
