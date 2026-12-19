using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NeuralNetwork1
{
    public partial class NeuralNetworksStand : Form
    {
        /// <summary>
        /// Генератор изображений (образов)
        /// </summary>
        GenerateImage generator = new GenerateImage();

        /// <summary>
        /// Текущая выбранная через селектор нейросеть
        /// </summary>
        public BaseNetwork Net
        {
            get
            {
                string selectedItem = netTypeBox.SelectedItem as string;
                if (selectedItem == null)
                    throw new InvalidOperationException("Тип нейросети не выбран.");

                if (!networksCache.ContainsKey(selectedItem))
                    networksCache.Add(selectedItem, CreateNetwork(selectedItem));

                return networksCache[selectedItem];
            }
        }

        private readonly Dictionary<string, Func<int[], BaseNetwork>> networksFabric;
        private Dictionary<string, BaseNetwork> networksCache = new Dictionary<string, BaseNetwork>();

        /// <summary>
        /// Конструктор формы стенда для работы с сетями
        /// </summary>
        /// <param name="networksFabric">Словарь функций, создающих сети с заданной структурой</param>
        public NeuralNetworksStand(Dictionary<string, Func<int[], BaseNetwork>> networksFabric)
        {
            InitializeComponent();
            netStructureBox.TextChanged += NetStructureBox_TextChanged;
            this.networksFabric = networksFabric;
            netTypeBox.Items.AddRange(this.networksFabric.Keys.Select(s => (object) s).ToArray());
            netTypeBox.SelectedIndex = 0;
            generator.FigureCount = (int) classCounter.Value;

            // По умолчанию предлагаем все доступные логические процессоры
            threadsCounter.Maximum = Math.Max(1, Environment.ProcessorCount * 4);
            threadsCounter.Value = Math.Min(threadsCounter.Maximum, Environment.ProcessorCount);
            parallelCheckBox_CheckedChanged(this, null);

            UpdateClassLegend();

            button3_Click(this, null);
            pictureBox1.Image = Properties.Resources.Title;
        }

        private void NetStructureBox_TextChanged(object sender, EventArgs e)
        {
            // Любое изменение структуры делает ранее созданные сети несовместимыми с ней
            ResetNetworkCache();
        }

        private void ResetNetworkCache()
        {
            foreach (var network in networksCache.Values)
                network.TrainProgress -= UpdateLearningInfo;
            networksCache.Clear();
        }

        public void UpdateLearningInfo(double progress, double error, TimeSpan elapsedTime)
        {
            if (progressBar1.InvokeRequired)
            {
                progressBar1.Invoke(new TrainProgressHandler(UpdateLearningInfo), progress, error, elapsedTime);
                return;
            }

            StatusLabel.Text = "Ошибка: " + error;
            int progressPercent = (int) Math.Round(progress * 100);
            progressPercent = Math.Min(100, Math.Max(0, progressPercent));
            elapsedTimeLabel.Text = "Затраченное время : " + elapsedTime.Duration().ToString(@"hh\:mm\:ss\:ff");
            progressBar1.Value = progressPercent;
        }


        private void set_result(Sample figure, bool updateImage = true)
        {
            bool hasTeacher = figure.actualClass != FigureType.Undef;
            label1.ForeColor = !hasTeacher || figure.Correct() ? Color.Green : Color.Red;

            label1.Text = "Распознано : " + FigureName(figure.recognizedClass) +
                          (hasTeacher ? $" (истинный класс : {FigureName(figure.actualClass)})" : string.Empty);

            label8.Text = string.Join("\n", figure.Output.Select(d => d.ToString(CultureInfo.InvariantCulture)));

            if (updateImage)
            {
                pictureBox1.Image = generator.GenBitmap();
                pictureBox1.Invalidate();
            }
        }

        /// <summary>
        /// Русское название класса фигуры
        /// </summary>
        private static string FigureName(FigureType type)
        {
            return FigureInfo.Name(type);
        }

        /// <summary>
        /// Обновляет легенду выходов сети названиями классов
        /// </summary>
        private void UpdateClassLegend()
        {
            int count = Math.Min(generator.FigureCount, (int) FigureType.Undef);
            var lines = new List<string>();
            for (int i = 0; i < count; i++)
                lines.Add($"{i}: {FigureName((FigureType) i)}");
            label9.Text = string.Join("\n", lines);
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (!TryGetNet(out BaseNetwork network)) return;

            Sample fig = generator.GenerateFigure();

            network.Predict(fig);

            set_result(fig);
        }

        /// <summary>
        /// Безопасно получает текущую сеть, показывая сообщение при ошибке в структуре
        /// </summary>
        private bool TryGetNet(out BaseNetwork network)
        {
            network = null;
            try
            {
                network = Net;
                return true;
            }
            catch (Exception exception)
            {
                MessageBox.Show("Не удалось создать нейросеть: " + exception.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private async Task<double> train_networkAsync(int training_size, int epoches, double acceptable_error,
            bool parallel = true)
        {
            //  Выключаем всё ненужное
            label1.Text = "Выполняется обучение...";
            label1.ForeColor = Color.Red;
            groupBox1.Enabled = false;
            pictureBox1.Enabled = false;
            trainOneButton.Enabled = false;

            //  Создаём новую обучающую выборку
            SamplesSet samples = new SamplesSet();

            for (int i = 0; i < training_size; i++)
                samples.AddSample(generator.GenerateFigure());
            try
            {
                //  Обучение запускаем асинхронно, чтобы не блокировать форму
                var curNet = Net;
                curNet.MaxParallelThreads = parallel ? (int) threadsCounter.Value : 1;
                double f = await Task.Run(() => curNet.TrainOnDataSet(samples, epoches, acceptable_error, parallel));

                label1.Text = "Щелкните на картинку для теста нового образа";
                label1.ForeColor = Color.Green;
                StatusLabel.Text = "Ошибка: " + f;
                StatusLabel.ForeColor = Color.Green;
                return f;
            }
            catch (Exception e)
            {
                label1.Text = $"Исключение: {e.Message}";
                StatusLabel.Text = "Ошибка обучения";
                StatusLabel.ForeColor = Color.Red;
            }
            finally
            {
                // Управление должно вернуться пользователю и после неудачного обучения
                if (!IsDisposed)
                {
                    groupBox1.Enabled = true;
                    pictureBox1.Enabled = true;
                    trainOneButton.Enabled = true;
                }
            }

            return 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            train_networkAsync((int) TrainingSizeCounter.Value, (int) EpochesCounter.Value,
                (100 - AccuracyCounter.Value) / 100.0, parallelCheckBox.Checked);
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Enabled = false;
            try
            {
                //  Тут просто тестирование новой выборки
                //  Создаём новую обучающую выборку
                SamplesSet samples = new SamplesSet();

                for (int i = 0; i < (int) TrainingSizeCounter.Value; i++)
                    samples.AddSample(generator.GenerateFigure());

                double accuracy = samples.TestNeuralNetwork(Net);

                StatusLabel.Text = $"Точность на тестовой выборке : {accuracy * 100,5:F2}%";
                StatusLabel.ForeColor = accuracy * 100 >= AccuracyCounter.Value ? Color.Green : Color.Red;
            }
            catch (Exception exception)
            {
                StatusLabel.Text = "Ошибка тестирования: " + exception.Message;
                StatusLabel.ForeColor = Color.Red;
            }
            finally
            {
                Enabled = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //  Проверяем корректность задания структуры сети
            if (!TryReadNetworkStructure(out _, out string error))
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Сети будут созданы заново с новой структурой при следующем обращении.
            // Старые подписки при этом снимаются, чтобы они не держали обработчики формы.
            ResetNetworkCache();
        }

        private int[] CurrentNetworkStructure()
        {
            if (!TryReadNetworkStructure(out int[] structure, out string error))
                throw new InvalidOperationException(error);
            return structure;
        }

        /// <summary>
        /// Разбирает и проверяет структуру сети: не менее двух слоёв,
        /// 400 входов, положительное число нейронов в каждом слое,
        /// число выходов равно текущему числу классов.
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

            int[] values = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                string token = parts[i].Trim();
                if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out values[i]) ||
                    values[i] <= 0)
                {
                    error = $"Слой {i + 1}: «{token}» не является целым положительным числом.";
                    return false;
                }
            }

            if (values[0] != 400)
            {
                error = "Первый слой должен содержать 400 нейронов (сенсоров).";
                return false;
            }

            if (values[values.Length - 1] != generator.FigureCount)
            {
                error = $"Последний слой должен содержать {generator.FigureCount} нейронов – по числу классов.";
                return false;
            }

            structure = values;
            return true;
        }

        private void classCounter_ValueChanged(object sender, EventArgs e)
        {
            generator.FigureCount = (int) classCounter.Value;
            var vals = netStructureBox.Text.Split(';');
            if (vals.Length > 0 && int.TryParse(vals[vals.Length - 1].Trim(), out _))
            {
                vals[vals.Length - 1] = classCounter.Value.ToString();
                netStructureBox.Text = string.Join(";", vals);
            }

            // Размер выходного слоя изменился – старые сети больше не подходят
            ResetNetworkCache();
            UpdateClassLegend();
        }

        private void btnTrainOne_Click(object sender, EventArgs e)
        {
            if (!TryGetNet(out BaseNetwork network)) return;

            try
            {
                Sample fig = generator.GenerateFigure();
                pictureBox1.Image = generator.GenBitmap();
                pictureBox1.Invalidate();
                network.MaxParallelThreads = parallelCheckBox.Checked ? (int) threadsCounter.Value : 1;
                network.Train(fig, 0.00005, parallelCheckBox.Checked);
                network.Predict(fig);
                set_result(fig);
            }
            catch (Exception exception)
            {
                label1.Text = $"Исключение: {exception.Message}";
                label1.ForeColor = Color.Red;
            }
        }

        private BaseNetwork CreateNetwork(string networkName)
        {
            var network = networksFabric[networkName](CurrentNetworkStructure());
            network.TrainProgress += UpdateLearningInfo;
            return network;
        }

        private void recreateNetButton_MouseEnter(object sender, EventArgs e)
        {
            infoStatusLabel.Text = "Заново пересоздаёт сеть с указанными параметрами";
        }

        private void parallelCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = parallelCheckBox.Checked;
            threadsCounter.Enabled = enabled;
            labelThreads.Enabled = enabled;
        }

        private void netTrainButton_MouseEnter(object sender, EventArgs e)
        {
            infoStatusLabel.Text = parallelCheckBox.Checked
                ? $"Обучить нейросеть с указанными параметрами (потоков: {threadsCounter.Value})"
                : "Обучить нейросеть с указанными параметрами (последовательно)";
        }

        private void testNetButton_MouseEnter(object sender, EventArgs e)
        {
            infoStatusLabel.Text = "Тестировать нейросеть на тестовой выборке такого же размера";
        }

        /// <summary>
        /// Открывает вторую версию интерфейса – одновременное сравнение всех сетей.
        /// </summary>
        private void openComparisonButton_Click(object sender, EventArgs e)
        {
            using (var form = new ComparisonForm(networksFabric))
                form.ShowDialog(this);
        }

        private void openComparisonButton_MouseEnter(object sender, EventArgs e)
        {
            infoStatusLabel.Text = "Вторая версия стенда: обе сети обучаются и тестируются одновременно";
        }

        /// <summary>
        /// Открывает окно автоматического прогона сетей по сетке настроек с записью в CSV.
        /// </summary>
        private void openExperimentsButton_Click(object sender, EventArgs e)
        {
            using (var form = new ExperimentsForm(networksFabric))
                form.ShowDialog(this);
        }

        private void openExperimentsButton_MouseEnter(object sender, EventArgs e)
        {
            infoStatusLabel.Text = "Прогон всех сетей по разным настройкам с записью результатов в CSV-таблицу";
        }
    }
}
