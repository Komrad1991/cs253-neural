using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AstroSymbols
{
    /// <summary>
    /// Главное окно: камера → предобработка → сенсоры → сеть → результат,
    /// плюс сбор обучающей выборки, обучение двух реализаций сети и статистика.
    /// </summary>
    public partial class MainForm : Form
    {
        private const string DatasetFilter = "Выборка (*.astro)|*.astro|Все файлы (*.*)|*.*";
        private const string WeightsFilter = "Веса сети (*.weights)|*.weights|Все файлы (*.*)|*.*";

        private readonly CameraController camera = new CameraController();
        private readonly ImageProcessor processor = new ImageProcessor();
        private readonly Random random = new Random();
        private readonly System.Windows.Forms.Timer uiTimer = new System.Windows.Forms.Timer();

        private MlpNetwork mlp;
        private AccordNetwork accord;
        private volatile NetworkBase activeNetwork;

        private Dataset dataset = new Dataset();
        private Dataset trainSet;
        private Dataset testSet;

        private PhotoSet photoSet;
        private List<PhotoVariant> photoVariants = new List<PhotoVariant>();

        private Glyph lastGlyph;
        private float[] lastFeatures;
        private double[] lastOutputMlp;
        private double[] lastOutputAccord;
        private double lastMsMlp;
        private double lastMsAccord;

        private bool trainedMlp;
        private bool trainedAccord;
        private bool updatingClassList;

        private CancellationTokenSource trainingCts;
        private volatile bool training;
        private volatile bool trainingBoth;
        private int trainingEpochs;
        private int epochMlp;
        private int epochAccord;
        private double errorMlp = double.NaN;
        private double errorAccord = double.NaN;
        private int framePending;

        private Bitmap frameImage;
        private Bitmap binaryImage;
        private Bitmap glyphImage;
        private Bitmap classImage;
        private Bitmap sensorImage;

        public MainForm()
        {
            InitializeComponent();

            BuildClassList();
            BuildClassCombo();
            BuildNetworkCombo();
            WireEvents();

            uiTimer.Interval = 500;
            uiTimer.Tick += UiTimer_Tick;
            uiTimer.Start();

            toolTip.SetToolTip(checkAdaptive, "Адаптивный порог (метод Брэдли) – устойчив к неравномерному освещению");
            toolTip.SetToolTip(numericThreshold, "Порог бинаризации при отключённом адаптивном режиме");
            toolTip.SetToolTip(numericMedian, "Размер окна медианного фильтра (0 – выключен)");
            toolTip.SetToolTip(numericBorder, "Отступ, отбрасываемый по краям кадра");
            toolTip.SetToolTip(checkCenterSquare, "Отбрасывать поля и работать с центральным квадратом кадра");
            toolTip.SetToolTip(textStructure, "Слои сети: сенсоры; скрытый; скрытый; классы");
            toolTip.SetToolTip(checkParallel, "Распараллелить вычисления между потоками");
            toolTip.SetToolTip(numericThreads, "Максимальное число потоков при распараллеливании");
            toolTip.SetToolTip(numericAugment, "Сколько искажённых копий образа добавить в выборку");
            toolTip.SetToolTip(numericPhotoVariants, "Сколько искажённых вариантов генерировать из каждой фотографии");
            toolTip.SetToolTip(buttonPhotoSet, "Загрузить папку pictures и добавить в выборку только искажённые копии фотографий");
            toolTip.SetToolTip(buttonViewPhotos, "Показать фотографии и все искажённые варианты, на которых обучается сеть");
            toolTip.SetToolTip(pictureSensors, "Значения сенсоров для текущего образа");
            toolTip.SetToolTip(pictureClasses, "Выходы обеих сетей по классам: синий – самописная, оранжевый – Accord");
            toolTip.SetToolTip(labelPredictedMlp, "Предсказание самописной сети (обратное распространение)");
            toolTip.SetToolTip(labelPredictedAccord, "Предсказание библиотечной сети Accord.NET (RPROP)");
            toolTip.SetToolTip(labelComparison, "Совпадают ли предсказания двух сетей на текущем кадре");
            toolTip.SetToolTip(checkedListClasses, "Отметьте символы, на которых будет обучаться сеть. " +
                                                   "Выходной слой равен числу отмеченных классов");
            toolTip.SetToolTip(buttonClassesAll, "Включить все десять классов");
            toolTip.SetToolTip(buttonClassesInvert, "Инвертировать набор классов");

            AppendLog("Сенсоров на входе сети: " + FeatureExtractor.Count);
            AppendLog("Структура по умолчанию: " + textStructure.Text + " (сенсорный, два скрытых, выходной)");
            AppendLog("Классы: " + string.Join(", ", Symbols.NamesList()));

            ApplyProcessingSettings();
            buttonStopTrain.Enabled = false;
            EnsureNetworks(false);
            RefreshStatistics();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            EnumerateCameras();
        }

        private void WireEvents()
        {
            camera.FrameReady += OnCameraFrame;
            camera.Error += OnCameraError;

            comboDevice.SelectedIndexChanged += ComboDevice_SelectedIndexChanged;
            comboNetwork.SelectedIndexChanged += (s, e) => UpdateActiveNetwork();

            buttonStart.Click += ButtonStart_Click;
            buttonStop.Click += ButtonStop_Click;

            checkAdaptive.CheckedChanged += (s, e) => ApplyProcessingSettings();
            checkCenterSquare.CheckedChanged += (s, e) => ApplyProcessingSettings();
            numericThreshold.ValueChanged += (s, e) => ApplyProcessingSettings();
            numericMedian.ValueChanged += (s, e) => ApplyProcessingSettings();
            numericBorder.ValueChanged += (s, e) => ApplyProcessingSettings();

            checkParallel.CheckedChanged += (s, e) => ApplyNetworkSettings();
            numericThreads.ValueChanged += (s, e) => ApplyNetworkSettings();
            numericRate.ValueChanged += (s, e) => ApplyNetworkSettings();
            numericBatch.ValueChanged += (s, e) => ApplyNetworkSettings();

            buttonTrain.Click += (s, e) => StartTraining(false);
            buttonTrainBoth.Click += (s, e) => StartTraining(true);
            buttonStopTrain.Click += (s, e) => StopTraining();
            buttonTest.Click += ButtonTest_Click;

            buttonAddSample.Click += ButtonAddSample_Click;
            buttonDemoSet.Click += ButtonDemoSet_Click;
            buttonPhotoSet.Click += ButtonPhotoSet_Click;
            buttonViewPhotos.Click += ButtonViewPhotos_Click;
            buttonClearDataset.Click += ButtonClearDataset_Click;
            buttonSaveDataset.Click += ButtonSaveDataset_Click;
            buttonLoadDataset.Click += ButtonLoadDataset_Click;
            buttonSaveWeights.Click += ButtonSaveWeights_Click;
            buttonLoadWeights.Click += ButtonLoadWeights_Click;

            checkedListClasses.ItemCheck += CheckedListClasses_ItemCheck;
            buttonClassesAll.Click += (s, e) => ApplyClassSelection(AllClasses());
            buttonClassesInvert.Click += (s, e) =>
            {
                var flags = new bool[Symbols.Count];
                for (int i = 0; i < Symbols.Count; i++) flags[i] = !Symbols.IsEnabled(i);
                ApplyClassSelection(flags);
            };

            pictureSensors.SizeChanged += (s, e) => RedrawSensorChart();
            pictureClasses.SizeChanged += (s, e) => RedrawClassChart();
        }

        private static bool[] AllClasses()
        {
            var flags = new bool[Symbols.Count];
            for (int i = 0; i < Symbols.Count; i++) flags[i] = true;
            return flags;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            uiTimer.Stop();
            StopTraining();
            camera.Stop();
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                uiTimer.Stop();
                uiTimer.Dispose();

                if (trainingCts != null)
                {
                    trainingCts.Dispose();
                    trainingCts = null;
                }

                SwapImage(pictureFrame, ref frameImage, null);
                SwapImage(pictureBinary, ref binaryImage, null);
                SwapImage(pictureGlyph, ref glyphImage, null);
                SwapImage(pictureClasses, ref classImage, null);
                SwapImage(pictureSensors, ref sensorImage, null);

                if (camera != null) camera.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Камера

        private void BuildNetworkCombo()
        {
            comboNetwork.Items.Clear();
            comboNetwork.Items.Add("Самописная сеть (обратное распространение)");
            comboNetwork.Items.Add("Библиотечная сеть Accord.NET (RPROP)");
            comboNetwork.SelectedIndex = 0;
        }

        /// <summary>
        /// Пункт списка классов: хранит номер символа, а не позицию в списке
        /// </summary>
        private sealed class ClassItem
        {
            public readonly int Symbol;

            public ClassItem(int symbol)
            {
                Symbol = symbol;
            }

            public override string ToString()
            {
                return $"{Symbols.Signs[Symbol]}  {Symbols.Names[Symbol]}";
            }
        }

        /// <summary>
        /// Список классов для обучения: отметка = класс участвует в обучении
        /// </summary>
        private void BuildClassList()
        {
            // Добавление пункта с отметкой поднимает ItemCheck – на время перестройки его гасим
            updatingClassList = true;
            try
            {
                checkedListClasses.Items.Clear();
                for (int i = 0; i < Symbols.Count; i++)
                    checkedListClasses.Items.Add($"{Symbols.Signs[i]}  {Symbols.Names[i]}", Symbols.IsEnabled(i));
            }
            finally
            {
                updatingClassList = false;
            }
        }

        private void BuildClassCombo()
        {
            int previous = comboClass.SelectedItem is ClassItem ? ((ClassItem)comboClass.SelectedItem).Symbol : -1;

            comboClass.Items.Clear();
            foreach (int symbol in Symbols.ActiveIndices())
                comboClass.Items.Add(new ClassItem(symbol));

            int index = 0;
            for (int i = 0; i < comboClass.Items.Count; i++)
                if (((ClassItem)comboClass.Items[i]).Symbol == previous) index = i;
            if (comboClass.Items.Count > 0) comboClass.SelectedIndex = index;
        }

        /// <summary>
        /// Отметка класса в списке: набор классов меняется, сети пересоздаются
        /// </summary>
        private void CheckedListClasses_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (updatingClassList) return;
            if (e.Index < 0 || e.Index >= Symbols.Count) return;

            bool value = e.NewValue == CheckState.Checked;
            if (!value && Symbols.ActiveCount <= 1)
            {
                e.NewValue = CheckState.Checked;
                AppendLog("Должен остаться хотя бы один класс");
                return;
            }

            var flags = new bool[Symbols.Count];
            for (int i = 0; i < Symbols.Count; i++) flags[i] = Symbols.IsEnabled(i);
            flags[e.Index] = value;

            // Отметка ещё не применена к списку – переносим изменение в набор классов
            if (IsHandleCreated) BeginInvoke(new Action(() => ApplyClassSelection(flags)));
            else ApplyClassSelection(flags);
        }

        /// <summary>
        /// Применение нового набора классов: пересоздание сетей и обновление интерфейса
        /// </summary>
        private void ApplyClassSelection(bool[] flags)
        {
            if (training)
            {
                AppendLog("Идёт обучение – набор классов изменить нельзя");
                BuildClassList();
                return;
            }

            if (flags != null)
            {
                for (int i = 0; i < Symbols.Count; i++)
                    Symbols.SetEnabled(i, flags[i]);
            }

            BuildClassList();
            BuildClassCombo();

            int classes = Symbols.ActiveCount;
            textStructure.Text = $"{FeatureExtractor.Count};64;24;{classes}";

            // Число выходов изменилось – старые веса больше не подходят
            EnsureNetworks(false);
            lastOutputMlp = null;
            lastOutputAccord = null;
            ShowPrediction(labelPredictedMlp, mlp, null, false);
            ShowPrediction(labelPredictedAccord, accord, null, false);
            labelComparison.Text = "набор классов изменён – сети пересозданы";
            labelComparison.ForeColor = Color.DimGray;
            labelTop3Mlp.Text = "—";
            labelTop3Accord.Text = "—";
            UpdateClassChart(null, null);
            RefreshStatistics();

            AppendLog($"Классы для обучения ({classes}): " +
                      string.Join(", ", Symbols.ActiveIndices().Select(i => Symbols.Names[i])));
        }

        private void EnumerateCameras()
        {
            List<CameraDevice> devices;
            try
            {
                devices = CameraController.Enumerate();
            }
            catch (Exception ex)
            {
                AppendLog("Не удалось получить список камер: " + ex.Message);
                return;
            }

            comboDevice.Items.Clear();
            foreach (CameraDevice device in devices)
                comboDevice.Items.Add(device);

            if (devices.Count == 0)
            {
                comboDevice.Items.Add(new CameraDevice
                {
                    Name = "Камера не найдена",
                    Moniker = string.Empty,
                    Resolutions = new[] { new Size(640, 480) }
                });
                comboDevice.SelectedIndex = 0;
                labelCameraInfo.Text = "Камера не найдена – доступна только демо-выборка";
                AppendLog("Веб-камера не обнаружена. Для обучения используйте демонстрационную выборку.");
                return;
            }

            comboDevice.SelectedIndex = 0;
            AppendLog($"Найдено камер: {devices.Count}");
        }

        private void ComboDevice_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboResolution.Items.Clear();
            var device = comboDevice.SelectedItem as CameraDevice;
            if (device == null || device.Resolutions == null) return;

            foreach (Size size in device.Resolutions)
                comboResolution.Items.Add(size);
            if (comboResolution.Items.Count > 0)
                comboResolution.SelectedIndex = comboResolution.Items.Count - 1;
        }

        private void ButtonStart_Click(object sender, EventArgs e)
        {
            var device = comboDevice.SelectedItem as CameraDevice;
            if (device == null || string.IsNullOrEmpty(device.Moniker))
            {
                AppendLog("Камера не выбрана");
                return;
            }

            var resolution = comboResolution.SelectedItem is Size
                ? (Size)comboResolution.SelectedItem
                : new Size(640, 480);

            try
            {
                if (camera.Start(device.Moniker, resolution))
                {
                    labelCameraInfo.Text = $"{device.Name} · {resolution.Width}×{resolution.Height}";
                    statusLabel.Text = "Камера запущена";
                    AppendLog($"Камера запущена: {device.Name}, {resolution.Width}×{resolution.Height}");
                }
                else
                {
                    AppendLog("Не удалось запустить камеру");
                }
            }
            catch (Exception ex)
            {
                AppendLog("Ошибка запуска камеры: " + ex.Message);
            }
        }

        private void ButtonStop_Click(object sender, EventArgs e)
        {
            camera.Stop();
            labelCameraInfo.Text = "Камера не запущена";
            statusLabel.Text = "Камера остановлена";
            statusFps.Text = "FPS: —";
        }

        private void OnCameraError(string description)
        {
            RunOnUi(() =>
            {
                AppendLog("Ошибка камеры: " + description);
                labelCameraInfo.Text = "Ошибка камеры";
            });
        }

        private void OnCameraFrame(Bitmap frame)
        {
            // Кадры обрабатываются в потоке камеры; если предыдущий ещё не готов – кадр отбрасывается
            if (Interlocked.Exchange(ref framePending, 1) == 1)
            {
                frame.Dispose();
                return;
            }

            ProcessResult result = null;
            float[] features = null;
            double[] outputMlp = null;
            double[] outputAccord = null;
            double msMlp = 0;
            double msAccord = 0;
            string error = null;

            try
            {
                result = processor.Process(frame);
                if (result.Found)
                {
                    features = FeatureExtractor.Extract(result.Glyph);

                    // Обе сети считаются на каждом кадре: результат показывается рядом,
                    // чтобы реализации можно было сравнивать в реальном времени
                    MlpNetwork mlpNetwork = mlp;
                    AccordNetwork accordNetwork = accord;

                    if (mlpNetwork != null)
                    {
                        var watch = Stopwatch.StartNew();
                        outputMlp = mlpNetwork.Compute(features);
                        watch.Stop();
                        msMlp = watch.Elapsed.TotalMilliseconds;
                    }

                    if (accordNetwork != null)
                    {
                        var watch = Stopwatch.StartNew();
                        outputAccord = accordNetwork.Compute(features);
                        watch.Stop();
                        msAccord = watch.Elapsed.TotalMilliseconds;
                    }
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            finally
            {
                frame.Dispose();
                Interlocked.Exchange(ref framePending, 0);
            }

            try
            {
                BeginInvoke(new Action(() => ApplyFrame(result, features, outputMlp, msMlp, outputAccord, msAccord,
                    error)));
            }
            catch (Exception)
            {
                if (result != null) result.Dispose();
            }
        }

        private void ApplyFrame(ProcessResult result, float[] features, double[] outputMlp, double msMlp,
            double[] outputAccord, double msAccord, string error)
        {
            if (result == null)
            {
                if (!string.IsNullOrEmpty(error)) AppendLog("Ошибка обработки кадра: " + error);
                return;
            }

            SwapImage(pictureFrame, ref frameImage, result.Frame);
            result.Frame = null;
            SwapImage(pictureBinary, ref binaryImage, result.Binary);
            result.Binary = null;

            labelProcessInfo.Text = string.IsNullOrEmpty(result.Note) ? "—" : result.Note;

            if (!result.Found)
            {
                lastGlyph = null;
                lastFeatures = null;
                lastOutputMlp = null;
                lastOutputAccord = null;
                SwapImage(pictureGlyph, ref glyphImage, null);
                ShowPrediction(labelPredictedMlp, mlp, null, false);
                ShowPrediction(labelPredictedAccord, accord, null, false);
                labelComparison.Text = "образ не найден";
                labelComparison.ForeColor = Color.DimGray;
                labelTop3Mlp.Text = "—";
                labelTop3Accord.Text = "—";
                labelTiming.Text = "—";
                UpdateClassChart(null, null);
                result.Dispose();
                return;
            }

            lastGlyph = result.Glyph;
            lastFeatures = features;
            lastOutputMlp = outputMlp;
            lastOutputAccord = outputAccord;
            lastMsMlp = msMlp;
            lastMsAccord = msAccord;
            result.Dispose();

            SwapImage(pictureGlyph, ref glyphImage, lastGlyph.ToBitmap());
            UpdateClassChart(outputMlp, outputAccord);

            if (features != null) UpdateSensorChart(features);

            ShowPrediction(labelPredictedMlp, mlp, outputMlp, trainedMlp);
            ShowPrediction(labelPredictedAccord, accord, outputAccord, trainedAccord);

            labelTop3Mlp.Text = Top3(outputMlp);
            labelTop3Accord.Text = Top3(outputAccord);

            UpdateComparison(outputMlp, outputAccord);

            var timing = new StringBuilder();
            timing.Append($"самописная: {msMlp:F3} мс");
            timing.Append($" · Accord: {msAccord:F3} мс");
            if (features != null) timing.Append($" · сенсоров {features.Length}");
            if (mlp != null) timing.Append($" · структура {mlp.StructureText}");
            labelTiming.Text = timing.ToString();
        }

        /// <summary>
        /// Предсказание одной сети в свою метку
        /// </summary>
        private static void ShowPrediction(Label label, NetworkBase network, double[] output, bool trained)
        {
            if (label == null) return;

            if (network == null)
            {
                label.Text = "сеть не создана";
                label.ForeColor = Color.DimGray;
                return;
            }

            if (output == null || output.Length != Symbols.ActiveCount)
            {
                label.Text = "сеть не готова";
                label.ForeColor = Color.DimGray;
                return;
            }

            int best = NetworkBase.ArgMax(output);
            label.Text = trained
                ? $"{Symbols.ActiveSign(best)}  {Symbols.ActiveName(best)}   ({output[best]:P0})"
                : $"{Symbols.ActiveSign(best)}  {Symbols.ActiveName(best)}   — сеть не обучена";
            label.ForeColor = trained ? Color.FromArgb(0, 110, 60) : Color.DimGray;
        }

        private static string Top3(double[] output)
        {
            if (output == null || output.Length != Symbols.ActiveCount) return "—";

            var order = Enumerable.Range(0, output.Length)
                .OrderByDescending(i => output[i])
                .Take(3)
                .Select(i => $"{Symbols.ActiveSign(i)} {Symbols.ActiveName(i)} — {output[i]:F3}");
            return string.Join(Environment.NewLine, order);
        }

        /// <summary>
        /// Строка сравнения: совпали ли предсказания двух сетей
        /// </summary>
        private void UpdateComparison(double[] outputMlp, double[] outputAccord)
        {
            if (outputMlp == null || outputAccord == null
                || outputMlp.Length != Symbols.ActiveCount || outputAccord.Length != Symbols.ActiveCount)
            {
                labelComparison.Text = "сравнение недоступно – сеть не готова";
                labelComparison.ForeColor = Color.DimGray;
                return;
            }

            int bestMlp = NetworkBase.ArgMax(outputMlp);
            int bestAccord = NetworkBase.ArgMax(outputAccord);

            if (bestMlp == bestAccord)
            {
                labelComparison.Text = $"✔ сети согласны: {Symbols.ActiveSign(bestMlp)} {Symbols.ActiveName(bestMlp)}";
                labelComparison.ForeColor = Color.FromArgb(0, 110, 60);
            }
            else
            {
                labelComparison.Text = $"✖ сети расходятся: самописная – {Symbols.ActiveSign(bestMlp)} " +
                                       $"{Symbols.ActiveName(bestMlp)}, Accord – {Symbols.ActiveSign(bestAccord)} " +
                                       $"{Symbols.ActiveName(bestAccord)}";
                labelComparison.ForeColor = Color.FromArgb(190, 90, 20);
            }
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            statusFps.Text = camera.IsRunning ? $"FPS: {camera.Fps:F1}" : "FPS: —";
        }

        private void ApplyProcessingSettings()
        {
            ProcessingSettings settings = processor.Settings;
            settings.AdaptiveThreshold = checkAdaptive.Checked;
            settings.Threshold = (byte)numericThreshold.Value;
            settings.Median = (int)numericMedian.Value;
            settings.Border = (int)numericBorder.Value;
            settings.CropCenterSquare = checkCenterSquare.Checked;
        }

        #endregion

        #region Сеть

        private bool IsTrained(NetworkBase network)
        {
            if (network == null) return false;
            return network == mlp ? trainedMlp : trainedAccord;
        }

        private void SetTrained(NetworkBase network, bool value)
        {
            if (network == mlp) trainedMlp = value;
            else if (network == accord) trainedAccord = value;
        }

        private void ApplyNetworkSettings()
        {
            bool parallel = checkParallel.Checked;
            int threads = (int)numericThreads.Value;

            if (mlp != null)
            {
                mlp.UseParallel = parallel;
                mlp.MaxParallelThreads = threads;
                mlp.LearningRate = (double)numericRate.Value;
                mlp.BatchSize = (int)numericBatch.Value;
            }

            if (accord != null)
            {
                accord.UseParallel = parallel;
                accord.MaxParallelThreads = threads;
            }
        }

        private bool TryParseStructure(out int[] structure)
        {
            structure = null;
            string[] parts = textStructure.Text.Split(new[] { ';', ',', ' ', '-', '–', '—', '|' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 4)
            {
                AppendLog("Структура сети: ожидается четыре слоя – сенсоры; скрытый; скрытый; классы");
                return false;
            }

            var values = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out values[i]) || values[i] < 1 || values[i] > 8192)
                {
                    AppendLog($"Структура сети: некорректное число «{parts[i]}»");
                    return false;
                }
            }

            if (values[0] != FeatureExtractor.Count)
            {
                AppendLog($"Первый слой должен быть равен числу сенсоров ({FeatureExtractor.Count})");
                return false;
            }

            if (values[3] != Symbols.ActiveCount)
            {
                AppendLog($"Выходной слой должен быть равен числу включённых классов ({Symbols.ActiveCount})");
                return false;
            }

            structure = values;
            return true;
        }

        private bool EnsureNetworks(bool reset)
        {
            int[] structure;
            if (!TryParseStructure(out structure)) return false;

            bool same = mlp != null && accord != null
                && mlp.Structure.Length == structure.Length
                && mlp.Structure.SequenceEqual(structure);

            if (!same)
            {
                mlp = new MlpNetwork(structure);
                accord = new AccordNetwork(structure);
                trainedMlp = false;
                trainedAccord = false;
                AppendLog($"Созданы сети структуры {mlp.StructureText} (обе реализации)");
            }
            else if (reset)
            {
                mlp.Reset();
                accord.Reset();
                trainedMlp = false;
                trainedAccord = false;
                AppendLog("Веса обеих сетей сброшены");
            }

            UpdateActiveNetwork();
            return true;
        }

        private void UpdateActiveNetwork()
        {
            if (mlp == null || accord == null)
            {
                activeNetwork = null;
                return;
            }

            activeNetwork = comboNetwork.SelectedIndex == 1 ? (NetworkBase)accord : mlp;
            ApplyNetworkSettings();
        }

        private void StartTraining(bool both)
        {
            if (training)
            {
                AppendLog("Обучение уже выполняется");
                return;
            }

            if (!EnsureNetworks(false)) return;

            // Обучение идёт только на включённых классах: выключенные образы в выборке не мешают
            Dataset active = dataset.FilterActive();
            if (active.Count < Symbols.ActiveCount)
            {
                AppendLog($"Слишком мало образов включённых классов ({active.Count} на {Symbols.ActiveCount} классов) – " +
                          "соберите данные или нажмите «Демо-выборка»");
                return;
            }

            int epochs = (int)numericEpochs.Value;
            bool parallel = checkParallel.Checked;

            active.Split(new Random(12345), 0.8, out trainSet, out testSet);
            if (trainSet.Count == 0 || testSet.Count == 0)
            {
                AppendLog("Не удалось разделить выборку на обучающую и контрольную части");
                return;
            }

            ApplyNetworkSettings();

            var networks = both
                ? new NetworkBase[] { mlp, accord }
                : new NetworkBase[] { activeNetwork };

            AppendLog($"Обучение: {networks.Length} сеть(ей), классов {Symbols.ActiveCount}, {epochs} эпох, " +
                      $"обучающая часть {trainSet.Count}, контрольная {testSet.Count}, " +
                      $"потоков {(parallel ? numericThreads.Value.ToString() : "1")}" +
                      (networks.Length > 1 ? " · сети обучаются одновременно" : string.Empty));

            training = true;
            trainingBoth = networks.Length > 1;
            trainingEpochs = epochs;
            epochMlp = 0;
            epochAccord = 0;
            errorMlp = double.NaN;
            errorAccord = double.NaN;

            trainingCts = new CancellationTokenSource();
            CancellationToken token = trainingCts.Token;
            SetTrainingState(true);
            progressTrain.Maximum = epochs;
            progressTrain.Value = 0;
            progressTrainAccord.Maximum = epochs;
            progressTrainAccord.Value = 0;
            progressTrainAccord.Visible = trainingBoth;
            UpdateProgressText();

            var report = new StringBuilder();
            int cancelledCount = 0;

            Task.Run(() =>
            {
                // Обе сети обучаются одновременно, каждая в своём потоке:
                // сравнение имеет смысл, когда реализации видят одни и те же данные
                var tasks = new List<Task>();
                foreach (NetworkBase network in networks)
                {
                    NetworkBase current = network;
                    tasks.Add(Task.Run(() => TrainNetwork(current, epochs, parallel, token, report,
                        () => Interlocked.Increment(ref cancelledCount)), token));
                }

                try
                {
                    Task.WaitAll(tasks.ToArray());
                }
                catch (AggregateException)
                {
                    // Отмена – не ошибка: состояние обучения уже отражено в отчёте
                }
            }, token).ContinueWith(_ =>
            {
                RunOnUi(() =>
                {
                    training = false;
                    SetTrainingState(false);
                    progressTrain.Value = 0;
                    progressTrainAccord.Value = 0;
                    progressTrainAccord.Visible = false;
                    labelProgress.Text = "—";

                    if (cancelledCount > 0) AppendLog("Обучение прервано пользователем");
                    if (report.Length > 0) AppendLog(report.ToString().TrimEnd());
                    RefreshStatistics();
                    statusLabel.Text = "Обучение завершено";
                });
            });
        }

        /// <summary>
        /// Обучение одной сети: сброс весов, эпохи, проверка на контрольной выборке
        /// </summary>
        private void TrainNetwork(NetworkBase network, int epochs, bool parallel, CancellationToken token,
            StringBuilder report, Action onCancelled)
        {
            network.Reset();
            SetTrained(network, false);
            ReportTrainingStart(network, epochs);

            for (int epoch = 1; epoch <= epochs; epoch++)
            {
                if (token.IsCancellationRequested)
                {
                    onCancelled();
                    return;
                }

                double error = network.TrainEpoch(trainSet.Items, parallel);
                ReportTrainingEpoch(network, epoch, epochs, error);
            }

            SetTrained(network, true);

            double milliseconds;
            Confusion confusion = testSet.Test(network, out milliseconds);

            lock (report)
            {
                report.AppendLine($"{network.Name}  [{network.StructureText}]");
                report.AppendLine($"  эпох: {network.EpochsTrained}, время обучения: " +
                                  $"{network.TotalTrainMilliseconds} мс, ошибка {network.BestEpochError:F5}");
                report.AppendLine($"  контрольная выборка: {confusion.Accuracy:P1} " +
                                  $"({confusion.Correct}/{confusion.Total}), прямой проход {milliseconds:F2} мс");
                report.AppendLine(confusion.ToText());
            }
        }

        private void StopTraining()
        {
            if (!training || trainingCts == null) return;
            trainingCts.Cancel();
            statusLabel.Text = "Останавливаю обучение…";
        }

        private void SetTrainingState(bool busy)
        {
            buttonTrain.Enabled = !busy;
            buttonTrainBoth.Enabled = !busy;
            buttonDemoSet.Enabled = !busy;
            buttonPhotoSet.Enabled = !busy;
            buttonViewPhotos.Enabled = !busy;
            buttonAddSample.Enabled = !busy;
            buttonClearDataset.Enabled = !busy;
            buttonLoadDataset.Enabled = !busy;
            buttonLoadWeights.Enabled = !busy;
            buttonStopTrain.Enabled = busy;
            textStructure.Enabled = !busy;
            comboNetwork.Enabled = !busy;
            checkedListClasses.Enabled = !busy;
            buttonClassesAll.Enabled = !busy;
            buttonClassesInvert.Enabled = !busy;
        }

        private void ReportTrainingStart(NetworkBase network, int epochs)
        {
            RunOnUi(() =>
            {
                if (network is MlpNetwork)
                {
                    progressTrain.Maximum = epochs;
                    progressTrain.Value = 0;
                    epochMlp = 0;
                    errorMlp = double.NaN;
                }
                else
                {
                    progressTrainAccord.Maximum = epochs;
                    progressTrainAccord.Value = 0;
                    epochAccord = 0;
                    errorAccord = double.NaN;
                }

                UpdateProgressText();
                AppendLog($"--- {network.Name} [{network.StructureText}], эпох: {epochs} ---");
            });
        }

        private void ReportTrainingEpoch(NetworkBase network, int epoch, int epochs, double error)
        {
            int every = Math.Max(1, epochs / 20);
            if (epoch != 1 && epoch != epochs && epoch % every != 0) return;

            RunOnUi(() =>
            {
                if (network is MlpNetwork)
                {
                    epochMlp = epoch;
                    errorMlp = error;
                    progressTrain.Value = Math.Min(epoch, progressTrain.Maximum);
                }
                else
                {
                    epochAccord = epoch;
                    errorAccord = error;
                    progressTrainAccord.Value = Math.Min(epoch, progressTrainAccord.Maximum);
                }

                UpdateProgressText();
                AppendLog($"{ShortName(network)}: эпоха {epoch}/{epochs}, ошибка {error:F5}");
            });
        }

        /// <summary>
        /// Строка прогресса: при одновременном обучении показываются обе сети
        /// </summary>
        private void UpdateProgressText()
        {
            if (trainingBoth)
            {
                labelProgress.Text = $"самописная {epochMlp}/{trainingEpochs} · ошибка {FormatError(errorMlp)}" +
                                     $"   |   Accord {epochAccord}/{trainingEpochs} · ошибка {FormatError(errorAccord)}";
                return;
            }

            NetworkBase network = activeNetwork;
            if (network == null)
            {
                labelProgress.Text = "—";
                return;
            }

            bool isMlp = network is MlpNetwork;
            labelProgress.Text = $"{ShortName(network)} · эпоха {(isMlp ? epochMlp : epochAccord)}/{trainingEpochs}" +
                                 $" · ошибка {FormatError(isMlp ? errorMlp : errorAccord)}";
        }

        private static string FormatError(double error)
        {
            return double.IsNaN(error) ? "—" : error.ToString("F5");
        }

        private static string ShortName(NetworkBase network)
        {
            return network is MlpNetwork ? "самописная" : "Accord";
        }

        private void ButtonTest_Click(object sender, EventArgs e)
        {
            if (!EnsureNetworks(false)) return;
            if (dataset.Count == 0)
            {
                AppendLog("Выборка пуста – проверять нечего");
                return;
            }

            Dataset target = testSet != null && testSet.Count > 0 ? testSet : dataset;

            // Проверяются обе сети: смысл сравнения – увидеть их рядом на одной выборке
            foreach (NetworkBase network in new NetworkBase[] { mlp, accord })
            {
                if (network == null) continue;

                double milliseconds;
                Confusion confusion = target.Test(network, out milliseconds);
                AppendLog($"{network.Name}  [{network.StructureText}]");
                AppendLog($"  проверка на {target.Count} образах: {confusion.Accuracy:P1} " +
                          $"({confusion.Correct}/{confusion.Total}), прямой проход {milliseconds:F2} мс");
                AppendLog(confusion.ToText());
            }
        }

        #endregion

        #region Выборка

        private void ButtonAddSample_Click(object sender, EventArgs e)
        {
            if (lastGlyph == null || lastFeatures == null)
            {
                AppendLog("В кадре нет образа – добавление невозможно");
                return;
            }

            var selected = comboClass.SelectedItem as ClassItem;
            if (selected == null)
            {
                AppendLog("Не выбран класс образа");
                return;
            }

            int symbolClass = selected.Symbol;

            dataset.Add(new Sample(lastFeatures, symbolClass, "камера"));
            int added = 1;

            int variants = (int)numericAugment.Value;
            foreach (Glyph variant in Augmenter.Generate(lastGlyph, variants, random))
            {
                dataset.Add(new Sample(FeatureExtractor.Extract(variant), symbolClass, "камера+искажение"));
                ++added;
            }

            AppendLog($"В выборку добавлено {added} образов класса «{Symbols.Name(symbolClass)}»");
            RefreshStatistics();
        }

        private void ButtonDemoSet_Click(object sender, EventArgs e)
        {
            if (training) return;
            if (!EnsureNetworks(false)) return;

            int perClass = (int)numericDemoPerClass.Value;
            var demoProcessor = new ImageProcessor();
            CopySettings(processor.Settings, demoProcessor.Settings);

            AppendLog($"Генерирую демонстрационную выборку: {perClass} образов на класс…");
            statusLabel.Text = "Генерация демонстрационной выборки…";
            buttonDemoSet.Enabled = false;

            var seed = random.Next();
            Task.Run(() =>
            {
                Dataset generated = DemoSetGenerator.Generate(demoProcessor, perClass, new Random(seed),
                    done => RunOnUi(() =>
                        statusLabel.Text = $"Генерация выборки: класс {done}/{Symbols.ActiveCount}"));

                RunOnUi(() =>
                {
                    dataset.AddRange(generated.Items);
                    buttonDemoSet.Enabled = !training;
                    statusLabel.Text = "Демонстрационная выборка готова";
                    AppendLog($"Демонстрационная выборка: +{generated.Count} образов, всего {dataset.Count}");
                    RefreshStatistics();
                });
            });
        }

        private void ButtonPhotoSet_Click(object sender, EventArgs e)
        {
            if (training) return;
            if (!EnsureNetworks(false)) return;

            string folder = PhotoSet.FindFolder();
            if (string.IsNullOrEmpty(folder))
            {
                AppendLog("Папка pictures не найдена – положите фотографии рядом с программой или в корень репозитория");
                return;
            }

            int perPhoto = (int)numericPhotoVariants.Value;
            var photoProcessor = new ImageProcessor();
            CopySettings(processor.Settings, photoProcessor.Settings);

            AppendLog($"Загружаю фотографии из {folder}…");
            statusLabel.Text = "Загрузка фотографий…";
            buttonPhotoSet.Enabled = false;

            var seed = random.Next();
            Task.Run(() =>
            {
                try
                {
                    var set = new PhotoSet();
                    set.Load(folder, photoProcessor, (done, total) =>
                        RunOnUi(() => statusLabel.Text = $"Обработка фотографий: {done}/{total}"));

                    List<PhotoVariant> generated = set.BuildVariants(perPhoto, new Random(seed), (done, total) =>
                        RunOnUi(() => statusLabel.Text = $"Искажение образов: {done}/{total}"));

                    var samples = new List<Sample>(generated.Count);
                    foreach (PhotoVariant variant in generated)
                        samples.Add(new Sample(FeatureExtractor.Extract(variant.Glyph), variant.Class, "фото+искажение"));

                    RunOnUi(() =>
                    {
                        photoSet = set;
                        photoVariants = generated;
                        dataset.AddRange(samples);
                        buttonPhotoSet.Enabled = !training;
                        statusLabel.Text = "Фото-выборка готова";
                        AppendLog($"Фото-выборка: фотографий {set.Count} (образ найден на {set.FoundCount}), " +
                                  $"искажённых вариантов {generated.Count} – в выборку добавлены только они");
                        if (set.SplitCount > 0)
                            AppendLog($"  листов с сеткой пропущено: {set.SplitCount} – они уже разбиты на части");
                        foreach (PhotoEntry entry in set.Entries)
                            if (entry.Glyph == null && !entry.Split)
                                AppendLog($"  не распознано: {entry.FileName} – {entry.Note}");
                        RefreshStatistics();
                    });
                }
                catch (Exception exception)
                {
                    RunOnUi(() =>
                    {
                        buttonPhotoSet.Enabled = !training;
                        statusLabel.Text = "Ошибка загрузки фотографий";
                        AppendLog("Ошибка загрузки фотографий: " + exception.Message);
                    });
                }
            });
        }

        private void ButtonViewPhotos_Click(object sender, EventArgs e)
        {
            if (photoSet == null || photoSet.Count == 0)
            {
                AppendLog("Фото-выборка ещё не загружена – нажмите «Фото-выборка»");
                return;
            }

            try
            {
                using (var viewer = new PhotoViewerForm(photoSet, photoVariants))
                    viewer.ShowDialog(this);
            }
            catch (Exception exception)
            {
                AppendLog("Не удалось открыть просмотр изображений: " + exception.Message);
            }
        }

        private void ButtonClearDataset_Click(object sender, EventArgs e)
        {
            dataset.Clear();
            photoVariants = new List<PhotoVariant>();
            trainSet = null;
            testSet = null;
            AppendLog("Выборка очищена");
            RefreshStatistics();
        }

        private void ButtonSaveDataset_Click(object sender, EventArgs e)
        {
            if (dataset.Count == 0)
            {
                AppendLog("Выборка пуста – сохранять нечего");
                return;
            }

            using (var dialog = new SaveFileDialog { Filter = DatasetFilter, FileName = "dataset.astro" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    dataset.Save(dialog.FileName);
                    AppendLog($"Выборка сохранена: {dialog.FileName} ({dataset.Count} образов)");
                }
                catch (Exception ex)
                {
                    AppendLog("Ошибка сохранения выборки: " + ex.Message);
                }
            }
        }

        private void ButtonLoadDataset_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = DatasetFilter })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    dataset = Dataset.Load(dialog.FileName);
                    trainSet = null;
                    testSet = null;
                    AppendLog($"Выборка загружена: {dialog.FileName} ({dataset.Count} образов)");
                    RefreshStatistics();
                }
                catch (Exception ex)
                {
                    AppendLog("Ошибка загрузки выборки: " + ex.Message);
                }
            }
        }

        private void ButtonSaveWeights_Click(object sender, EventArgs e)
        {
            if (!EnsureNetworks(false)) return;

            NetworkBase network = activeNetwork;
            using (var dialog = new SaveFileDialog { Filter = WeightsFilter, FileName = "weights.weights" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    network.Save(dialog.FileName);
                    AppendLog($"Веса сохранены: {dialog.FileName} ({network.Name}, {network.StructureText})");
                }
                catch (Exception ex)
                {
                    AppendLog("Ошибка сохранения весов: " + ex.Message);
                }
            }
        }

        private void ButtonLoadWeights_Click(object sender, EventArgs e)
        {
            if (!EnsureNetworks(false)) return;

            NetworkBase network = activeNetwork;
            using (var dialog = new OpenFileDialog { Filter = WeightsFilter })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    network.Load(dialog.FileName);
                    SetTrained(network, true);
                    AppendLog($"Веса загружены: {dialog.FileName} ({network.Name}, эпох {network.EpochsTrained})");
                }
                catch (Exception ex)
                {
                    AppendLog("Ошибка загрузки весов: " + ex.Message);
                    AppendLog($"Файл весов должен соответствовать текущему набору классов " +
                              $"({Symbols.ActiveCount} выходов, структура {network.StructureText}).");
                }
            }
        }

        private void RefreshStatistics()
        {
            int[] histogram = dataset.Histogram();
            var text = new StringBuilder();
            text.Append($"Образов: {dataset.Count}   классов: {Symbols.ActiveCount}");
            if (dataset.Count > 0)
            {
                text.Append("   ");
                for (int i = 0; i < histogram.Length; i++)
                {
                    // Выключенные классы показываются в скобках – их образы в обучение не идут
                    if (Symbols.IsEnabled(i)) text.Append($"{Symbols.Signs[i]}{histogram[i]}  ");
                    else if (histogram[i] > 0) text.Append($"({Symbols.Signs[i]}{histogram[i]})  ");
                }
            }

            labelStatistics.Text = text.ToString();
            statusDataset.Text = $"Выборка: {dataset.Count}";
        }

        private static void CopySettings(ProcessingSettings source, ProcessingSettings target)
        {
            target.Border = source.Border;
            target.CropCenterSquare = source.CropCenterSquare;
            target.AdaptiveThreshold = source.AdaptiveThreshold;
            target.Threshold = source.Threshold;
            target.DifferenceLimit = source.DifferenceLimit;
            target.Median = source.Median;
            target.Margin = source.Margin;
            target.CanvasSize = source.CanvasSize;
            target.MinInkRatio = source.MinInkRatio;
            target.MinComponentArea = source.MinComponentArea;
        }

        #endregion

        #region Отрисовка

        private void UpdateClassChart(double[] outputMlp, double[] outputAccord)
        {
            int width = Math.Max(260, pictureClasses.ClientSize.Width);
            int height = Math.Max(140, pictureClasses.ClientSize.Height);
            var bitmap = new Bitmap(width, height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int bestMlp = outputMlp == null ? -1 : NetworkBase.ArgMax(outputMlp);
                int bestAccord = outputAccord == null ? -1 : NetworkBase.ArgMax(outputAccord);

                int classes = Math.Max(1, Symbols.ActiveCount);
                int legendHeight = 16;
                int rowHeight = Math.Max(12, (height - 10 - legendHeight) / classes);
                int labelWidth = Math.Min(180, Math.Max(90, width / 3));
                int valueWidth = 52;

                using (var font = new Font("Segoe UI", 8.5f))
                using (var boldFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (var legendFont = new Font("Segoe UI", 7.5f))
                using (var grayBrush = new SolidBrush(Color.Gainsboro))
                using (var mlpBrush = new SolidBrush(Color.FromArgb(70, 130, 190)))
                using (var accordBrush = new SolidBrush(Color.FromArgb(225, 150, 60)))
                using (var textBrush = new SolidBrush(Color.Black))
                using (var legendBrush = new SolidBrush(Color.DimGray))
                using (var pen = new Pen(Color.FromArgb(210, 210, 210)))
                {
                    for (int i = 0; i < classes; i++)
                    {
                        int y = 4 + i * rowHeight;
                        if (y + rowHeight > height - legendHeight) break;

                        int barLeft = labelWidth + 4;
                        int barRight = width - valueWidth - 6;
                        int barWidth = Math.Max(10, barRight - barLeft);

                        graphics.FillRectangle(grayBrush, barLeft, y + 2, barWidth, rowHeight - 5);

                        // Две серии в одной строке: сверху полоса самописной сети,
                        // снизу – Accord, чтобы расхождение было видно сразу
                        int half = Math.Max(2, (rowHeight - 5) / 2);
                        if (outputMlp != null)
                        {
                            double value = Math.Max(0.0, Math.Min(1.0, outputMlp[i]));
                            int filled = (int)Math.Round(barWidth * value);
                            if (filled > 0)
                                graphics.FillRectangle(mlpBrush, barLeft, y + 2, filled, half);
                        }

                        if (outputAccord != null)
                        {
                            double value = Math.Max(0.0, Math.Min(1.0, outputAccord[i]));
                            int filled = (int)Math.Round(barWidth * value);
                            if (filled > 0)
                                graphics.FillRectangle(accordBrush, barLeft, y + 2 + half, filled,
                                    Math.Max(1, rowHeight - 5 - half));
                        }

                        bool best = i == bestMlp || i == bestAccord;
                        string caption = $"{Symbols.ActiveSign(i)} {Symbols.ActiveName(i)}";
                        graphics.DrawString(caption, best ? boldFont : font, textBrush, 2, y);

                        string values = string.Empty;
                        if (outputMlp != null) values += outputMlp[i].ToString("F2");
                        if (outputAccord != null)
                            values += (values.Length > 0 ? " / " : string.Empty) + outputAccord[i].ToString("F2");
                        if (values.Length > 0)
                            graphics.DrawString(values, font, textBrush, barRight + 4, y);
                    }

                    // Легенда серий
                    int legendY = height - legendHeight + 2;
                    graphics.FillRectangle(mlpBrush, 2, legendY + 2, 10, 8);
                    graphics.DrawString("самописная", legendFont, legendBrush, 15, legendY);
                    graphics.FillRectangle(accordBrush, 82, legendY + 2, 10, 8);
                    graphics.DrawString("Accord", legendFont, legendBrush, 95, legendY);

                    graphics.DrawLine(pen, 0, height - 1, width, height - 1);
                }
            }

            SwapImage(pictureClasses, ref classImage, bitmap);
        }

        private void RedrawClassChart()
        {
            if (classImage == null) return;
            UpdateClassChart(lastOutputMlp, lastOutputAccord);
        }

        private void UpdateSensorChart(float[] features)
        {
            if (features == null || features.Length == 0) return;

            int width = Math.Max(320, pictureSensors.ClientSize.Width);
            int height = Math.Max(90, pictureSensors.ClientSize.Height);
            var bitmap = new Bitmap(width, height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                int labelHeight = 26;
                int plotHeight = Math.Max(20, height - labelHeight - 6);
                int count = features.Length;
                int barWidth = Math.Max(2, (width - 8) / count);
                int left = 4;

                using (var separator = new Pen(Color.FromArgb(190, 190, 190)))
                using (var font = new Font("Segoe UI", 7.5f))
                using (var textBrush = new SolidBrush(Color.DimGray))
                using (var groupBrush = new SolidBrush(Color.FromArgb(235, 235, 235)))
                {
                    for (int i = 0; i < count; i++)
                    {
                        int x = left + i * barWidth;
                        if (x + barWidth > width) break;

                        double value = Math.Max(0.0, Math.Min(1.0, features[i]));
                        int barHeight = (int)Math.Round(plotHeight * value);
                        Color color = GroupColor(FeatureExtractor.GroupOf(i));

                        using (var brush = new SolidBrush(Color.FromArgb(200, color)))
                            graphics.FillRectangle(brush, x, plotHeight - barHeight + 2, barWidth - 1, barHeight);
                    }

                    // Разделители групп и их подписи
                    for (int group = 0; group < FeatureExtractor.GroupCount; group++)
                    {
                        int start = FeatureExtractor.GroupStart(group);
                        int size = FeatureExtractor.GroupSize(group);
                        int x = left + start * barWidth;
                        int groupWidth = Math.Max(1, size * barWidth - 2);

                        if (group > 0) graphics.DrawLine(separator, x - 1, 0, x - 1, plotHeight + 2);

                        graphics.FillRectangle(groupBrush, x, plotHeight + 4, groupWidth, labelHeight - 6);

                        int maxChars = Math.Max(0, (groupWidth - 4) / 6);
                        if (maxChars < 3) continue;

                        string name = FeatureExtractor.GroupName(group);
                        if (name.Length > maxChars) name = name.Substring(0, maxChars - 1) + "…";
                        graphics.DrawString(name, font, textBrush, x + 1, plotHeight + 6);
                    }
                }
            }

            SwapImage(pictureSensors, ref sensorImage, bitmap);
            labelSensorsLegend.Text = BuildSensorLegend(features);
        }

        private void RedrawSensorChart()
        {
            if (lastFeatures != null) UpdateSensorChart(lastFeatures);
        }

        private static string BuildSensorLegend(float[] features)
        {
            var text = new StringBuilder();
            text.Append($"Сенсоров: {FeatureExtractor.Count} (групп: {FeatureExtractor.GroupCount})");
            if (features != null && features.Length > 0)
            {
                double sum = 0;
                double max = 0;
                for (int i = 0; i < features.Length; i++)
                {
                    sum += features[i];
                    if (features[i] > max) max = features[i];
                }

                text.Append($" · среднее {sum / features.Length:F3} · максимум {max:F3}");
            }

            return text.ToString();
        }

        private static Color GroupColor(int group)
        {
            switch (group)
            {
                case 0: return Color.FromArgb(70, 130, 190);
                case 1: return Color.FromArgb(90, 160, 200);
                case 2: return Color.FromArgb(220, 150, 60);
                case 3: return Color.FromArgb(235, 180, 90);
                case 4: return Color.FromArgb(110, 175, 110);
                case 5: return Color.FromArgb(180, 120, 190);
                case 6: return Color.FromArgb(200, 90, 90);
                case 7: return Color.FromArgb(200, 130, 130);
                default: return Color.FromArgb(120, 120, 120);
            }
        }

        private static void SwapImage(PictureBox box, ref Bitmap holder, Bitmap next)
        {
            Bitmap previous = holder;
            holder = next;
            if (box != null) box.Image = next;
            if (previous != null && !ReferenceEquals(previous, next)) previous.Dispose();
        }

        #endregion

        #region Вспомогательное

        private void AppendLog(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            if (InvokeRequired)
            {
                RunOnUi(() => AppendLog(message));
                return;
            }

            try
            {
                textLog.AppendText(message + Environment.NewLine);
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private void RunOnUi(Action action)
        {
            if (action == null) return;
            if (IsDisposed || Disposing) return;

            try
            {
                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        #endregion
    }
}
