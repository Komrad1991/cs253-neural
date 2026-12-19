using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NeuralNetwork1
{
    /// <summary>
    /// Вторая версия стенда: полная копия обычного интерфейса, но все действия выполняются
    /// сразу над всеми зарегистрированными сетями. Обе сети получают одну и ту же обучающую
    /// и тестовую выборку, поэтому результаты в панелях можно сравнивать напрямую.
    /// </summary>
    public partial class ComparisonForm : Form
    {
        private readonly Dictionary<string, Func<int[], BaseNetwork>> networksFabric;
        private readonly List<string> networkNames = new List<string>();
        private readonly Dictionary<string, BaseNetwork> networksCache =
            new Dictionary<string, BaseNetwork>();
        private readonly Dictionary<string, NetworkResultPanel> panels =
            new Dictionary<string, NetworkResultPanel>();

        /// <summary>
        /// Общий генератор образов: и обучение, и тестирование всех сетей идут на одних данных.
        /// </summary>
        private readonly GenerateImage generator = new GenerateImage();

        private bool busy;

        public ComparisonForm(Dictionary<string, Func<int[], BaseNetwork>> networksFabric)
        {
            InitializeComponent();
            this.networksFabric = networksFabric;
            networkNames.AddRange(networksFabric.Keys);

            generator.FigureCount = (int) classCounter.Value;

            threadsCounter.Maximum = Math.Max(1, Environment.ProcessorCount * 4);
            threadsCounter.Value = Math.Min(threadsCounter.Maximum, Environment.ProcessorCount);
            parallelCheckBox_CheckedChanged(this, null);

            BuildPanels();
            UpdateLegend();

            pictureBox1.Image = Properties.Resources.Title;
            Text = "Сравнение нейросетей: " + string.Join(" / ", networkNames);
        }

        /// <summary>
        /// Создаёт по панели результатов на каждую зарегистрированную сеть.
        /// </summary>
        private void BuildPanels()
        {
            comparePanel.Controls.Clear();
            comparePanel.ColumnStyles.Clear();
            panels.Clear();

            int count = Math.Max(1, networkNames.Count);
            comparePanel.ColumnCount = count;
            for (int i = 0; i < count; i++)
            {
                comparePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / count));

                var panel = new NetworkResultPanel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(4)
                };
                if (i < networkNames.Count)
                {
                    panel.SetNetworkName(networkNames[i]);
                    panels[networkNames[i]] = panel;
                }

                comparePanel.Controls.Add(panel, i, 0);
            }
        }

        private void UpdateLegend()
        {
            int count = Math.Min(generator.FigureCount, (int) FigureType.Undef);
            var lines = new List<string>();
            for (int i = 0; i < count; i++)
                lines.Add(string.Format("{0}: {1}", i, FigureInfo.Name((FigureType) i)));
            legendLabel.Text = "Классы: " + string.Join(", ", lines) +
                               ".  Обе сети работают с одним и тем же генератором образов.";
        }

        /// <summary>
        /// Разбирает структуру сети из поля ввода: не менее двух слоёв, 400 входов,
        /// последний слой – по числу классов.
        /// </summary>
        private bool TryReadNetworkStructure(out int[] structure, out string error)
        {
            structure = null;
            error = null;

            string[] parts = netStructureBox.Text.Split(';');
            if (parts.Length < 2)
            {
                error = "Структура сети должна содержать не менее двух слоёв, например: 400;500;20;4";
                return false;
            }

            var values = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                string token = parts[i].Trim();
                if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out values[i]) ||
                    values[i] <= 0)
                {
                    error = string.Format("Слой {0}: «{1}» не является целым положительным числом.", i + 1, token);
                    return false;
                }
            }

            if (values[0] != ExperimentPlan.SensorCount)
            {
                error = string.Format("Первый слой должен содержать {0} нейронов (сенсоров).",
                    ExperimentPlan.SensorCount);
                return false;
            }

            if (values[values.Length - 1] != generator.FigureCount)
            {
                error = string.Format("Последний слой должен содержать {0} нейронов – по числу классов.",
                    generator.FigureCount);
                return false;
            }

            structure = values;
            return true;
        }

        /// <summary>
        /// Сети создаются заново после любого изменения структуры или числа классов.
        /// </summary>
        private bool TryBuildNetworks()
        {
            if (networksCache.Count == networkNames.Count)
                return true;

            int[] structure;
            string error;
            if (!TryReadNetworkStructure(out structure, out error))
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            var created = new Dictionary<string, BaseNetwork>();
            try
            {
                foreach (string name in networkNames)
                    created[name] = networksFabric[name](structure);
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось создать нейросеть: " + exception.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            networksCache.Clear();
            foreach (var pair in created)
                networksCache[pair.Key] = pair.Value;
            return true;
        }

        private void ResetNetworks()
        {
            networksCache.Clear();
            foreach (var panel in panels.Values)
                panel.ResetResults();
            verdictLabel.Text = "Параметры сетей изменены, сети будут созданы заново.";
        }

        private void netStructureBox_TextChanged(object sender, EventArgs e)
        {
            ResetNetworks();
        }

        private void classCounter_ValueChanged(object sender, EventArgs e)
        {
            generator.FigureCount = (int) classCounter.Value;

            string[] values = netStructureBox.Text.Split(';');
            if (values.Length > 0)
            {
                int last;
                if (int.TryParse(values[values.Length - 1].Trim(), out last))
                {
                    values[values.Length - 1] = classCounter.Value.ToString(CultureInfo.InvariantCulture);
                    netStructureBox.Text = string.Join(";", values);
                }
            }

            ResetNetworks();
            UpdateLegend();
        }

        private void parallelCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = parallelCheckBox.Checked;
            threadsCounter.Enabled = enabled;
        }

        private void SetBusy(bool value)
        {
            busy = value;
            trainBothButton.Enabled = !value;
            testBothButton.Enabled = !value;
            trainOneBothButton.Enabled = !value;
            recreateNetButton.Enabled = !value;
            netStructureBox.ReadOnly = value;
            classCounter.Enabled = !value;
            TrainingSizeCounter.Enabled = !value;
            EpochesCounter.Enabled = !value;
            AccuracyCounter.Enabled = !value;
            parallelCheckBox.Enabled = !value;
            autoTestCheckBox.Enabled = !value;
            threadsCounter.Enabled = !value && parallelCheckBox.Checked;
            UseWaitCursor = value;
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (busy || !TryBuildNetworks())
                return;

            Sample figure = generator.GenerateFigure();
            pictureBox1.Image = generator.GenBitmap();
            pictureBox1.Invalidate();

            var recognizedBy = new List<string>();
            foreach (string name in networkNames)
            {
                BaseNetwork network = networksCache[name];
                FigureType recognized = network.Predict(figure);

                // Выходы копируются в панель сразу: Sample общий для всех сетей.
                panels[name].ShowPrediction(recognized, figure.actualClass, figure.Output);
                if (recognized == figure.actualClass)
                    recognizedBy.Add(name);
            }

            sampleLabel.Text = "Образ: " + FigureInfo.Name(figure.actualClass);
            verdictLabel.Text = recognizedBy.Count == 0
                ? "Образ не распознала ни одна сеть."
                : "Образ распознали: " + string.Join(", ", recognizedBy);
        }

        private async void trainBothButton_Click(object sender, EventArgs e)
        {
            if (busy || !TryBuildNetworks())
                return;

            SetBusy(true);
            verdictLabel.Text = "Идёт обучение обеих сетей на одной и той же выборке…";

            int size = (int) TrainingSizeCounter.Value;
            int epochs = (int) EpochesCounter.Value;
            double acceptableError = (100.0 - (double) AccuracyCounter.Value) / 100.0;
            bool parallel = parallelCheckBox.Checked;
            int threads = parallel ? (int) threadsCounter.Value : 1;

            SamplesSet samples = GenerateSamples(size);
            var errors = new Dictionary<string, double>();
            var times = new Dictionary<string, TimeSpan>();

            try
            {
                foreach (string name in networkNames)
                {
                    BaseNetwork network = networksCache[name];
                    NetworkResultPanel panel = panels[name];
                    string capturedName = name;

                    network.MaxParallelThreads = threads;
                    panel.SetState("обучение…");
                    panel.SetProgressValue(0);

                    TrainProgressHandler handler = delegate(double progress, double error, TimeSpan time)
                    {
                        ReportTrainingProgress(capturedName, progress, error);
                    };
                    network.TrainProgress += handler;

                    var watch = Stopwatch.StartNew();
                    try
                    {
                        errors[name] = await Task.Run(
                            () => network.TrainOnDataSet(samples, epochs, acceptableError, parallel));
                    }
                    finally
                    {
                        watch.Stop();
                        network.TrainProgress -= handler;
                    }

                    times[name] = watch.Elapsed;
                    panel.ShowTraining(errors[name], watch.Elapsed);
                    panel.SetProgressValue(100);
                    panel.SetState("обучение завершено");
                }

                if (autoTestCheckBox.Checked)
                    await TestBothAsync();
                else
                    verdictLabel.Text = BuildTrainingVerdict(errors, times);
            }
            catch (Exception exception)
            {
                verdictLabel.Text = "Ошибка обучения: " + exception.Message;
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void testBothButton_Click(object sender, EventArgs e)
        {
            if (busy || !TryBuildNetworks())
                return;

            SetBusy(true);
            try
            {
                await TestBothAsync();
            }
            catch (Exception exception)
            {
                verdictLabel.Text = "Ошибка тестирования: " + exception.Message;
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// Обе сети проверяются на одной и той же тестовой выборке – иначе точность несравнима.
        /// </summary>
        private async Task TestBothAsync()
        {
            int size = (int) TrainingSizeCounter.Value;
            SamplesSet samples = GenerateSamples(size);
            var accuracy = new Dictionary<string, double>();

            foreach (string name in networkNames)
            {
                NetworkResultPanel panel = panels[name];
                panel.SetState("тест…");

                BaseNetwork network = networksCache[name];
                double value = await Task.Run(() => samples.TestNeuralNetwork(network));

                accuracy[name] = value * 100.0;
                panel.ShowAccuracy(accuracy[name]);
                panel.SetProgressValue(100);
                panel.SetState("тест выполнен");
            }

            verdictLabel.Text = BuildAccuracyVerdict(accuracy);
        }

        private void trainOneBothButton_Click(object sender, EventArgs e)
        {
            if (busy || !TryBuildNetworks())
                return;

            try
            {
                Sample figure = generator.GenerateFigure();
                pictureBox1.Image = generator.GenBitmap();
                pictureBox1.Invalidate();

                bool parallel = parallelCheckBox.Checked;
                int threads = parallel ? (int) threadsCounter.Value : 1;
                var recognizedBy = new List<string>();

                foreach (string name in networkNames)
                {
                    BaseNetwork network = networksCache[name];
                    NetworkResultPanel panel = panels[name];

                    network.MaxParallelThreads = threads;
                    network.Train(figure, 0.00005, parallel);
                    FigureType recognized = network.Predict(figure);
                    panel.ShowPrediction(recognized, figure.actualClass, figure.Output);
                    panel.SetState("обучена одному образу");
                    if (recognized == figure.actualClass)
                        recognizedBy.Add(name);
                }

                sampleLabel.Text = "Образ: " + FigureInfo.Name(figure.actualClass);
                verdictLabel.Text = recognizedBy.Count == 0
                    ? "После обучения образцу образ не распознала ни одна сеть."
                    : "После обучения образцу образ распознали: " + string.Join(", ", recognizedBy);
            }
            catch (Exception exception)
            {
                verdictLabel.Text = "Ошибка обучения образцу: " + exception.Message;
            }
        }

        private void recreateNetButton_Click(object sender, EventArgs e)
        {
            int[] structure;
            string error;
            if (!TryReadNetworkStructure(out structure, out error))
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ResetNetworks();
            verdictLabel.Text = "Сети будут созданы заново со структурой " + string.Join(";", structure) + ".";
        }

        private SamplesSet GenerateSamples(int count)
        {
            var samples = new SamplesSet();
            for (int i = 0; i < count; i++)
                samples.AddSample(generator.GenerateFigure());
            return samples;
        }

        /// <summary>Прогресс обучения приходит из фонового потока.</summary>
        private void ReportTrainingProgress(string name, double progress, double error)
        {
            NetworkResultPanel panel;
            if (!panels.TryGetValue(name, out panel))
                return;

            int percent = (int) Math.Round(Math.Max(0.0, Math.Min(1.0, progress)) * 100.0);
            string state = string.Format(CultureInfo.InvariantCulture,
                "обучение: {0}% эпох, ошибка {1:0.#####}", percent, error);

            RunOnUi(delegate
            {
                panel.SetProgressValue(percent);
                panel.SetState(state);
            });
        }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(action);
            }
            catch (InvalidOperationException)
            {
                // Форма закрывается – обновлять уже нечего.
            }
        }

        private string BuildTrainingVerdict(Dictionary<string, double> errors,
            Dictionary<string, TimeSpan> times)
        {
            var parts = networkNames.Select(name => string.Format(CultureInfo.InvariantCulture,
                "{0}: ошибка {1:0.#####}, время {2:0.###} с", name, errors[name],
                times[name].TotalSeconds)).ToList();

            string best = networkNames.OrderBy(name => errors[name]).FirstOrDefault();
            return string.Join("; ", parts) +
                   ". Меньше ошибка обучения у: " + best + " (на обучающей выборке).";
        }

        private string BuildAccuracyVerdict(Dictionary<string, double> accuracy)
        {
            var parts = networkNames.Select(name => string.Format(CultureInfo.InvariantCulture,
                "{0}: {1:0.00}%", name, accuracy[name])).ToList();

            double bestValue = networkNames.Max(name => accuracy[name]);
            var best = networkNames.Where(name => Math.Abs(accuracy[name] - bestValue) < 1e-9).ToList();

            return string.Join("; ", parts) +
                   ". Лучше на общей тестовой выборке: " + string.Join(", ", best) + ".";
        }

        private void recreateNetButton_MouseEnter(object sender, EventArgs e)
        {
            infoStatusLabel.Text = "Заново пересоздаёт обе сети с указанной структурой";
        }

        private void trainBothButton_MouseEnter(object sender, EventArgs e)
        {
            infoStatusLabel.Text = parallelCheckBox.Checked
                ? string.Format("Обучить обе сети на одной выборке (потоков: {0}, по очереди)", threadsCounter.Value)
                : "Обучить обе сети на одной выборке (последовательно, по очереди)";
        }

        private void testBothButton_MouseEnter(object sender, EventArgs e)
        {
            infoStatusLabel.Text = "Проверить обе сети на одной и той же новой тестовой выборке";
        }
    }
}
