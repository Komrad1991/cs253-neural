namespace AstroSymbols
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.GroupBox groupCamera;
        private System.Windows.Forms.GroupBox groupProcess;
        private System.Windows.Forms.GroupBox groupResult;
        private System.Windows.Forms.GroupBox groupSensors;
        private System.Windows.Forms.GroupBox groupTraining;

        private System.Windows.Forms.TableLayoutPanel cameraLayout;
        private System.Windows.Forms.TableLayoutPanel processLayout;
        private System.Windows.Forms.TableLayoutPanel resultLayout;
        private System.Windows.Forms.TableLayoutPanel sensorsLayout;
        private System.Windows.Forms.TableLayoutPanel trainingLayout;
        private System.Windows.Forms.TableLayoutPanel trainingControls;

        private System.Windows.Forms.FlowLayoutPanel flowCameraButtons;
        private System.Windows.Forms.FlowLayoutPanel flowProcessSettings;
        private System.Windows.Forms.FlowLayoutPanel flowNetwork;
        private System.Windows.Forms.FlowLayoutPanel flowClasses;
        private System.Windows.Forms.FlowLayoutPanel flowTrain;
        private System.Windows.Forms.FlowLayoutPanel flowData;

        private System.Windows.Forms.Label labelDevice;
        private System.Windows.Forms.Label labelResolution;
        private System.Windows.Forms.Label labelCameraInfo;
        private System.Windows.Forms.Label labelProcessInfo;
        private System.Windows.Forms.Label labelPredictedMlp;
        private System.Windows.Forms.Label labelPredictedAccord;
        private System.Windows.Forms.Label labelComparison;
        private System.Windows.Forms.Label labelTop3Mlp;
        private System.Windows.Forms.Label labelTop3Accord;
        private System.Windows.Forms.Label labelTiming;
        private System.Windows.Forms.Label labelSensorsLegend;
        private System.Windows.Forms.Label labelStatistics;
        private System.Windows.Forms.Label labelProgress;

        private System.Windows.Forms.ComboBox comboDevice;
        private System.Windows.Forms.ComboBox comboResolution;
        private System.Windows.Forms.ComboBox comboNetwork;
        private System.Windows.Forms.ComboBox comboClass;

        private System.Windows.Forms.CheckedListBox checkedListClasses;
        private System.Windows.Forms.Button buttonClassesAll;
        private System.Windows.Forms.Button buttonClassesInvert;

        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.Button buttonTrain;
        private System.Windows.Forms.Button buttonTrainBoth;
        private System.Windows.Forms.Button buttonStopTrain;
        private System.Windows.Forms.Button buttonTest;
        private System.Windows.Forms.Button buttonAddSample;
        private System.Windows.Forms.Button buttonDemoSet;
        private System.Windows.Forms.Button buttonPhotoSet;
        private System.Windows.Forms.Button buttonViewPhotos;
        private System.Windows.Forms.Button buttonClearDataset;
        private System.Windows.Forms.Button buttonSaveDataset;
        private System.Windows.Forms.Button buttonLoadDataset;
        private System.Windows.Forms.Button buttonSaveWeights;
        private System.Windows.Forms.Button buttonLoadWeights;

        private System.Windows.Forms.PictureBox pictureFrame;
        private System.Windows.Forms.PictureBox pictureBinary;
        private System.Windows.Forms.PictureBox pictureGlyph;
        private System.Windows.Forms.PictureBox pictureClasses;
        private System.Windows.Forms.PictureBox pictureSensors;

        private System.Windows.Forms.CheckBox checkAdaptive;
        private System.Windows.Forms.CheckBox checkCenterSquare;
        private System.Windows.Forms.CheckBox checkParallel;

        private System.Windows.Forms.NumericUpDown numericThreshold;
        private System.Windows.Forms.NumericUpDown numericMedian;
        private System.Windows.Forms.NumericUpDown numericBorder;
        private System.Windows.Forms.NumericUpDown numericEpochs;
        private System.Windows.Forms.NumericUpDown numericRate;
        private System.Windows.Forms.NumericUpDown numericBatch;
        private System.Windows.Forms.NumericUpDown numericThreads;
        private System.Windows.Forms.NumericUpDown numericAugment;
        private System.Windows.Forms.NumericUpDown numericDemoPerClass;
        private System.Windows.Forms.NumericUpDown numericPhotoVariants;

        private System.Windows.Forms.TextBox textStructure;
        private System.Windows.Forms.TextBox textLog;
        private System.Windows.Forms.ProgressBar progressTrain;
        private System.Windows.Forms.ProgressBar progressTrainAccord;

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripStatusLabel statusFps;
        private System.Windows.Forms.ToolStripStatusLabel statusDataset;
        private System.Windows.Forms.ToolTip toolTip;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.groupCamera = new System.Windows.Forms.GroupBox();
            this.groupProcess = new System.Windows.Forms.GroupBox();
            this.groupResult = new System.Windows.Forms.GroupBox();
            this.groupSensors = new System.Windows.Forms.GroupBox();
            this.groupTraining = new System.Windows.Forms.GroupBox();
            this.cameraLayout = new System.Windows.Forms.TableLayoutPanel();
            this.processLayout = new System.Windows.Forms.TableLayoutPanel();
            this.resultLayout = new System.Windows.Forms.TableLayoutPanel();
            this.sensorsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.trainingLayout = new System.Windows.Forms.TableLayoutPanel();
            this.trainingControls = new System.Windows.Forms.TableLayoutPanel();
            this.flowCameraButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.flowProcessSettings = new System.Windows.Forms.FlowLayoutPanel();
            this.flowNetwork = new System.Windows.Forms.FlowLayoutPanel();
            this.flowClasses = new System.Windows.Forms.FlowLayoutPanel();
            this.flowTrain = new System.Windows.Forms.FlowLayoutPanel();
            this.flowData = new System.Windows.Forms.FlowLayoutPanel();
            this.labelDevice = Caption("Камера:");
            this.labelResolution = Caption("Разрешение:");
            this.labelCameraInfo = new System.Windows.Forms.Label();
            this.labelProcessInfo = new System.Windows.Forms.Label();
            this.labelPredictedMlp = new System.Windows.Forms.Label();
            this.labelPredictedAccord = new System.Windows.Forms.Label();
            this.labelComparison = new System.Windows.Forms.Label();
            this.labelTop3Mlp = new System.Windows.Forms.Label();
            this.labelTop3Accord = new System.Windows.Forms.Label();
            this.labelTiming = new System.Windows.Forms.Label();
            this.labelSensorsLegend = new System.Windows.Forms.Label();
            this.labelStatistics = new System.Windows.Forms.Label();
            this.labelProgress = new System.Windows.Forms.Label();
            this.comboDevice = new System.Windows.Forms.ComboBox();
            this.comboResolution = new System.Windows.Forms.ComboBox();
            this.comboNetwork = new System.Windows.Forms.ComboBox();
            this.comboClass = new System.Windows.Forms.ComboBox();
            this.checkedListClasses = new System.Windows.Forms.CheckedListBox();
            this.buttonClassesAll = new System.Windows.Forms.Button();
            this.buttonClassesInvert = new System.Windows.Forms.Button();
            this.buttonStart = new System.Windows.Forms.Button();
            this.buttonStop = new System.Windows.Forms.Button();
            this.buttonTrain = new System.Windows.Forms.Button();
            this.buttonTrainBoth = new System.Windows.Forms.Button();
            this.buttonStopTrain = new System.Windows.Forms.Button();
            this.buttonTest = new System.Windows.Forms.Button();
            this.buttonAddSample = new System.Windows.Forms.Button();
            this.buttonDemoSet = new System.Windows.Forms.Button();
            this.buttonClearDataset = new System.Windows.Forms.Button();
            this.buttonSaveDataset = new System.Windows.Forms.Button();
            this.buttonLoadDataset = new System.Windows.Forms.Button();
            this.buttonSaveWeights = new System.Windows.Forms.Button();
            this.buttonLoadWeights = new System.Windows.Forms.Button();
            this.pictureFrame = new System.Windows.Forms.PictureBox();
            this.pictureBinary = new System.Windows.Forms.PictureBox();
            this.pictureGlyph = new System.Windows.Forms.PictureBox();
            this.pictureClasses = new System.Windows.Forms.PictureBox();
            this.pictureSensors = new System.Windows.Forms.PictureBox();
            this.checkAdaptive = new System.Windows.Forms.CheckBox();
            this.checkCenterSquare = new System.Windows.Forms.CheckBox();
            this.checkParallel = new System.Windows.Forms.CheckBox();
            this.numericThreshold = new System.Windows.Forms.NumericUpDown();
            this.numericMedian = new System.Windows.Forms.NumericUpDown();
            this.numericBorder = new System.Windows.Forms.NumericUpDown();
            this.numericEpochs = new System.Windows.Forms.NumericUpDown();
            this.numericRate = new System.Windows.Forms.NumericUpDown();
            this.numericBatch = new System.Windows.Forms.NumericUpDown();
            this.numericThreads = new System.Windows.Forms.NumericUpDown();
            this.numericAugment = new System.Windows.Forms.NumericUpDown();
            this.numericDemoPerClass = new System.Windows.Forms.NumericUpDown();
            this.numericPhotoVariants = new System.Windows.Forms.NumericUpDown();
            this.buttonPhotoSet = new System.Windows.Forms.Button();
            this.buttonViewPhotos = new System.Windows.Forms.Button();
            this.textStructure = new System.Windows.Forms.TextBox();
            this.textLog = new System.Windows.Forms.TextBox();
            this.progressTrain = new System.Windows.Forms.ProgressBar();
            this.progressTrainAccord = new System.Windows.Forms.ProgressBar();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusFps = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusDataset = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.mainLayout.SuspendLayout();
            this.groupCamera.SuspendLayout();
            this.groupProcess.SuspendLayout();
            this.groupResult.SuspendLayout();
            this.groupSensors.SuspendLayout();
            this.groupTraining.SuspendLayout();
            this.cameraLayout.SuspendLayout();
            this.processLayout.SuspendLayout();
            this.resultLayout.SuspendLayout();
            this.sensorsLayout.SuspendLayout();
            this.trainingLayout.SuspendLayout();
            this.trainingControls.SuspendLayout();
            this.flowCameraButtons.SuspendLayout();
            this.flowProcessSettings.SuspendLayout();
            this.flowNetwork.SuspendLayout();
            this.flowClasses.SuspendLayout();
            this.flowTrain.SuspendLayout();
            this.flowData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureFrame)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBinary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureGlyph)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureClasses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureSensors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMedian)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericBorder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEpochs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericBatch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericThreads)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAugment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDemoPerClass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPhotoVariants)).BeginInit();
            this.SuspendLayout();            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 3;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.mainLayout.Controls.Add(this.groupCamera, 0, 0);
            this.mainLayout.Controls.Add(this.groupProcess, 1, 0);
            this.mainLayout.Controls.Add(this.groupResult, 2, 0);
            this.mainLayout.Controls.Add(this.groupSensors, 0, 1);
            this.mainLayout.Controls.Add(this.groupTraining, 0, 2);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(6);
            this.mainLayout.RowCount = 3;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.mainLayout.SetColumnSpan(this.groupSensors, 3);
            this.mainLayout.SetColumnSpan(this.groupTraining, 3);
            this.mainLayout.Size = new System.Drawing.Size(1400, 916);
            this.mainLayout.TabIndex = 0;
            // 
            // groupCamera
            // 
            this.groupCamera.Controls.Add(this.cameraLayout);
            this.groupCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupCamera.Location = new System.Drawing.Point(9, 9);
            this.groupCamera.Name = "groupCamera";
            this.groupCamera.Padding = new System.Windows.Forms.Padding(6, 4, 6, 6);
            this.groupCamera.Size = new System.Drawing.Size(466, 410);
            this.groupCamera.TabIndex = 0;
            this.groupCamera.TabStop = false;
            this.groupCamera.Text = "1. Камера";
            // 
            // cameraLayout
            // 
            this.cameraLayout.ColumnCount = 2;
            this.cameraLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cameraLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cameraLayout.Controls.Add(this.labelDevice, 0, 0);
            this.cameraLayout.Controls.Add(this.comboDevice, 1, 0);
            this.cameraLayout.Controls.Add(this.labelResolution, 0, 1);
            this.cameraLayout.Controls.Add(this.comboResolution, 1, 1);
            this.cameraLayout.Controls.Add(this.flowCameraButtons, 0, 2);
            this.cameraLayout.Controls.Add(this.pictureFrame, 0, 3);
            this.cameraLayout.Controls.Add(this.labelCameraInfo, 0, 4);
            this.cameraLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cameraLayout.Name = "cameraLayout";
            this.cameraLayout.RowCount = 5;
            this.cameraLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cameraLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cameraLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cameraLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cameraLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cameraLayout.SetColumnSpan(this.flowCameraButtons, 2);
            this.cameraLayout.SetColumnSpan(this.pictureFrame, 2);
            this.cameraLayout.SetColumnSpan(this.labelCameraInfo, 2);
            this.flowCameraButtons.Controls.Add(this.buttonStart);
            this.flowCameraButtons.Controls.Add(this.buttonStop);
            ConfigureFlow(this.flowCameraButtons);
            this.comboDevice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDevice.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.comboDevice.Name = "comboDevice";
            this.comboResolution.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboResolution.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboResolution.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.comboResolution.Name = "comboResolution";
            this.buttonStart.AutoSize = true;
            this.buttonStart.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Text = "Запустить камеру";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStop.AutoSize = true;
            this.buttonStop.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonStop.Name = "buttonStop";
            this.buttonStop.Text = "Остановить";
            this.buttonStop.UseVisualStyleBackColor = true;
            this.pictureFrame.BackColor = System.Drawing.Color.White;
            this.pictureFrame.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureFrame.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureFrame.Name = "pictureFrame";
            this.pictureFrame.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureFrame.TabIndex = 3;
            this.pictureFrame.TabStop = false;
            this.labelCameraInfo.AutoSize = true;
            this.labelCameraInfo.ForeColor = System.Drawing.Color.DimGray;
            this.labelCameraInfo.Margin = new System.Windows.Forms.Padding(2);
            this.labelCameraInfo.Name = "labelCameraInfo";
            this.labelCameraInfo.Text = "Камера не запущена";
            // 
            // groupProcess
            // 
            this.groupProcess.Controls.Add(this.processLayout);
            this.groupProcess.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupProcess.Location = new System.Drawing.Point(481, 9);
            this.groupProcess.Name = "groupProcess";
            this.groupProcess.Padding = new System.Windows.Forms.Padding(6, 4, 6, 6);
            this.groupProcess.Size = new System.Drawing.Size(452, 410);
            this.groupProcess.TabIndex = 1;
            this.groupProcess.TabStop = false;
            this.groupProcess.Text = "2. Предобработка кадра";
            // 
            // processLayout
            // 
            this.processLayout.ColumnCount = 1;
            this.processLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.processLayout.Controls.Add(this.flowProcessSettings, 0, 0);
            this.processLayout.Controls.Add(this.pictureBinary, 0, 1);
            this.processLayout.Controls.Add(this.labelProcessInfo, 0, 2);
            this.processLayout.Controls.Add(this.pictureGlyph, 0, 3);
            this.processLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.processLayout.Name = "processLayout";
            this.processLayout.RowCount = 4;
            this.processLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.processLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.processLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.processLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.flowProcessSettings.Controls.Add(this.checkAdaptive);
            this.flowProcessSettings.Controls.Add(Caption("порог"));
            this.flowProcessSettings.Controls.Add(this.numericThreshold);
            this.flowProcessSettings.Controls.Add(Caption("медиана"));
            this.flowProcessSettings.Controls.Add(this.numericMedian);
            this.flowProcessSettings.Controls.Add(Caption("отступ"));
            this.flowProcessSettings.Controls.Add(this.numericBorder);
            this.flowProcessSettings.Controls.Add(this.checkCenterSquare);
            ConfigureFlow(this.flowProcessSettings);
            this.checkAdaptive.AutoSize = true;
            this.checkAdaptive.Checked = true;
            this.checkAdaptive.Margin = new System.Windows.Forms.Padding(2, 7, 2, 3);
            this.checkAdaptive.Name = "checkAdaptive";
            this.checkAdaptive.Text = "адаптивный";
            this.checkAdaptive.UseVisualStyleBackColor = true;
            this.checkCenterSquare.AutoSize = true;
            this.checkCenterSquare.Checked = false;
            this.checkCenterSquare.Margin = new System.Windows.Forms.Padding(6, 7, 2, 3);
            this.checkCenterSquare.Name = "checkCenterSquare";
            this.checkCenterSquare.Text = "центр. квадрат";
            this.checkCenterSquare.UseVisualStyleBackColor = true;
            ConfigureNumeric(this.numericThreshold, 0M, 255M, 140M, 62, "numericThreshold");
            ConfigureNumeric(this.numericMedian, 0M, 5M, 3M, 50, "numericMedian");
            ConfigureNumeric(this.numericBorder, 0M, 200M, 12M, 58, "numericBorder");
            this.pictureBinary.BackColor = System.Drawing.Color.White;
            this.pictureBinary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBinary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBinary.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureBinary.Name = "pictureBinary";
            this.pictureBinary.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBinary.TabIndex = 1;
            this.pictureBinary.TabStop = false;
            this.labelProcessInfo.AutoSize = true;
            this.labelProcessInfo.ForeColor = System.Drawing.Color.DimGray;
            this.labelProcessInfo.Margin = new System.Windows.Forms.Padding(2);
            this.labelProcessInfo.Name = "labelProcessInfo";
            this.labelProcessInfo.Text = "Нет данных";
            this.pictureGlyph.BackColor = System.Drawing.Color.White;
            this.pictureGlyph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureGlyph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureGlyph.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureGlyph.Name = "pictureGlyph";
            this.pictureGlyph.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureGlyph.TabIndex = 3;
            this.pictureGlyph.TabStop = false;            // 
            // groupResult
            // 
            this.groupResult.Controls.Add(this.resultLayout);
            this.groupResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupResult.Location = new System.Drawing.Point(939, 9);
            this.groupResult.Name = "groupResult";
            this.groupResult.Padding = new System.Windows.Forms.Padding(6, 4, 6, 6);
            this.groupResult.Size = new System.Drawing.Size(452, 410);
            this.groupResult.TabIndex = 2;
            this.groupResult.TabStop = false;
            this.groupResult.Text = "3. Распознавание";
            // 
            // resultLayout
            // 
            this.resultLayout.ColumnCount = 1;
            this.resultLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.resultLayout.Controls.Add(this.labelPredictedMlp, 0, 0);
            this.resultLayout.Controls.Add(this.labelPredictedAccord, 0, 1);
            this.resultLayout.Controls.Add(this.labelComparison, 0, 2);
            this.resultLayout.Controls.Add(this.pictureClasses, 0, 3);
            this.resultLayout.Controls.Add(this.labelTop3Mlp, 0, 4);
            this.resultLayout.Controls.Add(this.labelTop3Accord, 0, 5);
            this.resultLayout.Controls.Add(this.labelTiming, 0, 6);
            this.resultLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resultLayout.Name = "resultLayout";
            this.resultLayout.RowCount = 7;
            this.resultLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.resultLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.resultLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.resultLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.resultLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.resultLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.resultLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.labelPredictedMlp.AutoSize = true;
            this.labelPredictedMlp.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelPredictedMlp.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.labelPredictedMlp.Name = "labelPredictedMlp";
            this.labelPredictedMlp.Text = "самописная: —";
            this.labelPredictedAccord.AutoSize = true;
            this.labelPredictedAccord.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelPredictedAccord.Margin = new System.Windows.Forms.Padding(2, 0, 2, 2);
            this.labelPredictedAccord.Name = "labelPredictedAccord";
            this.labelPredictedAccord.Text = "Accord: —";
            this.labelComparison.AutoSize = true;
            this.labelComparison.ForeColor = System.Drawing.Color.DimGray;
            this.labelComparison.Margin = new System.Windows.Forms.Padding(2, 0, 2, 4);
            this.labelComparison.Name = "labelComparison";
            this.labelComparison.Text = "—";
            this.pictureClasses.BackColor = System.Drawing.Color.White;
            this.pictureClasses.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureClasses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureClasses.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureClasses.Name = "pictureClasses";
            this.pictureClasses.TabIndex = 1;
            this.pictureClasses.TabStop = false;
            this.labelTop3Mlp.AutoSize = true;
            this.labelTop3Mlp.ForeColor = System.Drawing.Color.DimGray;
            this.labelTop3Mlp.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.labelTop3Mlp.Name = "labelTop3Mlp";
            this.labelTop3Mlp.Text = "—";
            this.labelTop3Accord.AutoSize = true;
            this.labelTop3Accord.ForeColor = System.Drawing.Color.DimGray;
            this.labelTop3Accord.Margin = new System.Windows.Forms.Padding(2, 0, 2, 2);
            this.labelTop3Accord.Name = "labelTop3Accord";
            this.labelTop3Accord.Text = "—";
            this.labelTiming.AutoSize = true;
            this.labelTiming.ForeColor = System.Drawing.Color.DimGray;
            this.labelTiming.Margin = new System.Windows.Forms.Padding(2);
            this.labelTiming.Name = "labelTiming";
            this.labelTiming.Text = "—";
            // 
            // groupSensors
            // 
            this.groupSensors.Controls.Add(this.sensorsLayout);
            this.groupSensors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupSensors.Location = new System.Drawing.Point(9, 425);
            this.groupSensors.Name = "groupSensors";
            this.groupSensors.Padding = new System.Windows.Forms.Padding(6, 4, 6, 6);
            this.groupSensors.Size = new System.Drawing.Size(1382, 190);
            this.groupSensors.TabIndex = 3;
            this.groupSensors.TabStop = false;
            this.groupSensors.Text = "4. Сенсоры (вход сети)";
            // 
            // sensorsLayout
            // 
            this.sensorsLayout.ColumnCount = 1;
            this.sensorsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sensorsLayout.Controls.Add(this.labelSensorsLegend, 0, 0);
            this.sensorsLayout.Controls.Add(this.pictureSensors, 0, 1);
            this.sensorsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sensorsLayout.Name = "sensorsLayout";
            this.sensorsLayout.RowCount = 2;
            this.sensorsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.sensorsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.labelSensorsLegend.AutoSize = true;
            this.labelSensorsLegend.ForeColor = System.Drawing.Color.DimGray;
            this.labelSensorsLegend.Margin = new System.Windows.Forms.Padding(2);
            this.labelSensorsLegend.Name = "labelSensorsLegend";
            this.labelSensorsLegend.Text = "сенсоры";
            this.pictureSensors.BackColor = System.Drawing.Color.White;
            this.pictureSensors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureSensors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureSensors.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureSensors.Name = "pictureSensors";
            this.pictureSensors.TabIndex = 1;
            this.pictureSensors.TabStop = false;
            // 
            // groupTraining
            // 
            this.groupTraining.Controls.Add(this.trainingLayout);
            this.groupTraining.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupTraining.Location = new System.Drawing.Point(9, 621);
            this.groupTraining.Name = "groupTraining";
            this.groupTraining.Padding = new System.Windows.Forms.Padding(6, 4, 6, 6);
            this.groupTraining.Size = new System.Drawing.Size(1382, 286);
            this.groupTraining.TabIndex = 4;
            this.groupTraining.TabStop = false;
            this.groupTraining.Text = "5. Обучение и статистика";
            // 
            // trainingLayout
            // 
            this.trainingLayout.ColumnCount = 2;
            this.trainingLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76F));
            this.trainingLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.trainingLayout.Controls.Add(this.trainingControls, 0, 0);
            this.trainingLayout.Controls.Add(this.textLog, 1, 0);
            this.trainingLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trainingLayout.Name = "trainingLayout";
            this.trainingLayout.RowCount = 1;
            this.trainingLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // trainingControls
            // 
            this.trainingControls.ColumnCount = 1;
            this.trainingControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.trainingControls.Controls.Add(this.flowNetwork, 0, 0);
            this.trainingControls.Controls.Add(this.flowClasses, 0, 1);
            this.trainingControls.Controls.Add(this.flowTrain, 0, 2);
            this.trainingControls.Controls.Add(this.flowData, 0, 3);
            this.trainingControls.Controls.Add(this.labelStatistics, 0, 4);
            this.trainingControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trainingControls.Name = "trainingControls";
            this.trainingControls.RowCount = 5;
            this.trainingControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.trainingControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.trainingControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.trainingControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.trainingControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.flowNetwork.Controls.Add(Caption("сеть:"));
            this.flowNetwork.Controls.Add(this.comboNetwork);
            this.flowNetwork.Controls.Add(Caption("структура:"));
            this.flowNetwork.Controls.Add(this.textStructure);
            this.flowNetwork.Controls.Add(Caption("эпох:"));
            this.flowNetwork.Controls.Add(this.numericEpochs);
            this.flowNetwork.Controls.Add(Caption("скорость:"));
            this.flowNetwork.Controls.Add(this.numericRate);
            this.flowNetwork.Controls.Add(Caption("пакет:"));
            this.flowNetwork.Controls.Add(this.numericBatch);
            ConfigureFlow(this.flowNetwork);
            this.comboNetwork.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboNetwork.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.comboNetwork.Name = "comboNetwork";
            this.comboNetwork.Width = 290;
            this.textStructure.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textStructure.Name = "textStructure";
            this.textStructure.Text = "109;64;24;10";
            this.textStructure.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textStructure.Width = 118;
            ConfigureNumeric(this.numericEpochs, 1M, 20000M, 120M, 62, "numericEpochs");
            ConfigureNumeric(this.numericRate, 0.001M, 2M, 0.25M, 62, "numericRate");
            this.numericRate.DecimalPlaces = 3;
            this.numericRate.Increment = 0.025M;
            ConfigureNumeric(this.numericBatch, 1M, 256M, 16M, 54, "numericBatch");
            this.flowClasses.Controls.Add(Caption("классы для обучения:"));
            this.flowClasses.Controls.Add(this.checkedListClasses);
            this.flowClasses.Controls.Add(this.buttonClassesAll);
            this.flowClasses.Controls.Add(this.buttonClassesInvert);
            ConfigureFlow(this.flowClasses);
            this.checkedListClasses.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.checkedListClasses.CheckOnClick = true;
            this.checkedListClasses.ColumnWidth = 150;
            this.checkedListClasses.FormattingEnabled = true;
            this.checkedListClasses.IntegralHeight = false;
            this.checkedListClasses.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.checkedListClasses.MultiColumn = true;
            this.checkedListClasses.Name = "checkedListClasses";
            this.checkedListClasses.Size = new System.Drawing.Size(470, 64);
            this.buttonClassesAll.AutoSize = true;
            this.buttonClassesAll.Margin = new System.Windows.Forms.Padding(6, 3, 2, 3);
            this.buttonClassesAll.Name = "buttonClassesAll";
            this.buttonClassesAll.Text = "Все";
            this.buttonClassesAll.UseVisualStyleBackColor = true;
            this.buttonClassesInvert.AutoSize = true;
            this.buttonClassesInvert.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonClassesInvert.Name = "buttonClassesInvert";
            this.buttonClassesInvert.Text = "Инвертировать";
            this.buttonClassesInvert.UseVisualStyleBackColor = true;
            this.flowTrain.Controls.Add(this.checkParallel);
            this.flowTrain.Controls.Add(Caption("потоков:"));
            this.flowTrain.Controls.Add(this.numericThreads);
            this.flowTrain.Controls.Add(this.buttonTrain);
            this.flowTrain.Controls.Add(this.buttonTrainBoth);
            this.flowTrain.Controls.Add(this.buttonStopTrain);
            this.flowTrain.Controls.Add(this.buttonTest);
            this.flowTrain.Controls.Add(this.progressTrain);
            this.flowTrain.Controls.Add(this.progressTrainAccord);
            this.flowTrain.Controls.Add(this.labelProgress);
            ConfigureFlow(this.flowTrain);
            this.checkParallel.AutoSize = true;
            this.checkParallel.Checked = true;
            this.checkParallel.Margin = new System.Windows.Forms.Padding(2, 7, 2, 3);
            this.checkParallel.Name = "checkParallel";
            this.checkParallel.Text = "параллельно";
            this.checkParallel.UseVisualStyleBackColor = true;
            ConfigureNumeric(this.numericThreads, 1M, 64M, 4M, 54, "numericThreads");
            this.buttonTrain.AutoSize = true;
            this.buttonTrain.Margin = new System.Windows.Forms.Padding(6, 3, 2, 3);
            this.buttonTrain.Name = "buttonTrain";
            this.buttonTrain.Text = "Обучить выбранную";
            this.buttonTrain.UseVisualStyleBackColor = true;
            this.buttonTrainBoth.AutoSize = true;
            this.buttonTrainBoth.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonTrainBoth.Name = "buttonTrainBoth";
            this.buttonTrainBoth.Text = "Обучить обе";
            this.buttonTrainBoth.UseVisualStyleBackColor = true;
            this.buttonStopTrain.AutoSize = true;
            this.buttonStopTrain.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonStopTrain.Name = "buttonStopTrain";
            this.buttonStopTrain.Text = "Прервать";
            this.buttonStopTrain.UseVisualStyleBackColor = true;
            this.buttonTest.AutoSize = true;
            this.buttonTest.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonTest.Name = "buttonTest";
            this.buttonTest.Text = "Проверить";
            this.buttonTest.UseVisualStyleBackColor = true;
            this.progressTrain.Margin = new System.Windows.Forms.Padding(6, 6, 2, 3);
            this.progressTrain.Name = "progressTrain";
            this.progressTrain.Size = new System.Drawing.Size(180, 20);
            this.progressTrainAccord.Margin = new System.Windows.Forms.Padding(2, 6, 2, 3);
            this.progressTrainAccord.Name = "progressTrainAccord";
            this.progressTrainAccord.Size = new System.Drawing.Size(180, 20);
            this.progressTrainAccord.Visible = false;
            this.labelProgress.AutoSize = true;
            this.labelProgress.Margin = new System.Windows.Forms.Padding(4, 9, 2, 3);
            this.labelProgress.Name = "labelProgress";
            this.labelProgress.Text = "—";
            this.flowData.Controls.Add(Caption("класс:"));
            this.flowData.Controls.Add(this.comboClass);
            this.flowData.Controls.Add(Caption("искажений:"));
            this.flowData.Controls.Add(this.numericAugment);
            this.flowData.Controls.Add(Caption("на класс:"));
            this.flowData.Controls.Add(this.numericDemoPerClass);
            this.flowData.Controls.Add(Caption("фото×"));
            this.flowData.Controls.Add(this.numericPhotoVariants);
            this.flowData.Controls.Add(this.buttonPhotoSet);
            this.flowData.Controls.Add(this.buttonViewPhotos);
            this.flowData.Controls.Add(this.buttonAddSample);
            this.flowData.Controls.Add(this.buttonDemoSet);
            this.flowData.Controls.Add(this.buttonClearDataset);
            this.flowData.Controls.Add(this.buttonSaveDataset);
            this.flowData.Controls.Add(this.buttonLoadDataset);
            this.flowData.Controls.Add(this.buttonSaveWeights);
            this.flowData.Controls.Add(this.buttonLoadWeights);
            ConfigureFlow(this.flowData);
            this.comboClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboClass.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.comboClass.Name = "comboClass";
            this.comboClass.Width = 150;
            ConfigureNumeric(this.numericAugment, 0M, 20M, 3M, 52, "numericAugment");
            ConfigureNumeric(this.numericDemoPerClass, 10M, 400M, 60M, 60, "numericDemoPerClass");
            ConfigureNumeric(this.numericPhotoVariants, 1M, 200M, 40M, 56, "numericPhotoVariants");
            this.buttonPhotoSet.AutoSize = true;
            this.buttonPhotoSet.Margin = new System.Windows.Forms.Padding(6, 3, 2, 3);
            this.buttonPhotoSet.Name = "buttonPhotoSet";
            this.buttonPhotoSet.Text = "Фото-выборка";
            this.buttonPhotoSet.UseVisualStyleBackColor = true;
            this.buttonViewPhotos.AutoSize = true;
            this.buttonViewPhotos.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonViewPhotos.Name = "buttonViewPhotos";
            this.buttonViewPhotos.Text = "Просмотр выборки";
            this.buttonViewPhotos.UseVisualStyleBackColor = true;
            this.buttonAddSample.AutoSize = true;
            this.buttonAddSample.Margin = new System.Windows.Forms.Padding(6, 3, 2, 3);
            this.buttonAddSample.Name = "buttonAddSample";
            this.buttonAddSample.Text = "Добавить образ в выборку";
            this.buttonAddSample.UseVisualStyleBackColor = true;
            this.buttonDemoSet.AutoSize = true;
            this.buttonDemoSet.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonDemoSet.Name = "buttonDemoSet";
            this.buttonDemoSet.Text = "Демо-выборка";
            this.buttonDemoSet.UseVisualStyleBackColor = true;
            this.buttonClearDataset.AutoSize = true;
            this.buttonClearDataset.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonClearDataset.Name = "buttonClearDataset";
            this.buttonClearDataset.Text = "Очистить выборку";
            this.buttonClearDataset.UseVisualStyleBackColor = true;
            this.buttonSaveDataset.AutoSize = true;
            this.buttonSaveDataset.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonSaveDataset.Name = "buttonSaveDataset";
            this.buttonSaveDataset.Text = "Сохранить выборку";
            this.buttonSaveDataset.UseVisualStyleBackColor = true;
            this.buttonLoadDataset.AutoSize = true;
            this.buttonLoadDataset.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonLoadDataset.Name = "buttonLoadDataset";
            this.buttonLoadDataset.Text = "Загрузить выборку";
            this.buttonLoadDataset.UseVisualStyleBackColor = true;
            this.buttonSaveWeights.AutoSize = true;
            this.buttonSaveWeights.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonSaveWeights.Name = "buttonSaveWeights";
            this.buttonSaveWeights.Text = "Сохранить веса";
            this.buttonSaveWeights.UseVisualStyleBackColor = true;
            this.buttonLoadWeights.AutoSize = true;
            this.buttonLoadWeights.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonLoadWeights.Name = "buttonLoadWeights";
            this.buttonLoadWeights.Text = "Загрузить веса";
            this.buttonLoadWeights.UseVisualStyleBackColor = true;
            this.labelStatistics.AutoSize = true;
            this.labelStatistics.Margin = new System.Windows.Forms.Padding(4, 8, 2, 2);
            this.labelStatistics.Name = "labelStatistics";
            this.labelStatistics.Text = "Выборка не собрана";
            // 
            // textLog
            // 
            this.textLog.BackColor = System.Drawing.Color.White;
            this.textLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.textLog.Margin = new System.Windows.Forms.Padding(4, 3, 2, 3);
            this.textLog.Multiline = true;
            this.textLog.Name = "textLog";
            this.textLog.ReadOnly = true;
            this.textLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textLog.TabIndex = 1;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.statusLabel, this.statusFps, this.statusDataset
            });
            this.statusStrip.Location = new System.Drawing.Point(0, 916);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1400, 24);
            this.statusStrip.TabIndex = 1;
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Готово";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusFps.Name = "statusFps";
            this.statusFps.Text = "FPS: —";
            this.statusDataset.Name = "statusDataset";
            this.statusDataset.Text = "Выборка: 0";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 940);
            this.Controls.Add(this.mainLayout);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1240, 800);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Распознавание рукописных астрологических символов";
            this.mainLayout.ResumeLayout(false);
            this.groupCamera.ResumeLayout(false);
            this.groupProcess.ResumeLayout(false);
            this.groupResult.ResumeLayout(false);
            this.groupSensors.ResumeLayout(false);
            this.groupTraining.ResumeLayout(false);
            this.cameraLayout.ResumeLayout(false);
            this.cameraLayout.PerformLayout();
            this.processLayout.ResumeLayout(false);
            this.processLayout.PerformLayout();
            this.resultLayout.ResumeLayout(false);
            this.resultLayout.PerformLayout();
            this.sensorsLayout.ResumeLayout(false);
            this.sensorsLayout.PerformLayout();
            this.trainingLayout.ResumeLayout(false);
            this.trainingControls.ResumeLayout(false);
            this.trainingControls.PerformLayout();
            this.flowCameraButtons.ResumeLayout(false);
            this.flowProcessSettings.ResumeLayout(false);
            this.flowNetwork.ResumeLayout(false);
            this.flowClasses.ResumeLayout(false);
            this.flowClasses.PerformLayout();
            this.flowTrain.ResumeLayout(false);
            this.flowData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureFrame)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBinary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureGlyph)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureClasses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureSensors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMedian)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericBorder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEpochs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericBatch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericThreads)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericAugment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDemoPerClass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPhotoVariants)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        /// <summary>
        /// Подпись рядом с элементом управления
        /// </summary>
        private static System.Windows.Forms.Label Caption(string text)
        {
            return new System.Windows.Forms.Label
            {
                Text = text,
                AutoSize = true,
                Margin = new System.Windows.Forms.Padding(4, 9, 2, 3)
            };
        }

        private static void ConfigureFlow(System.Windows.Forms.FlowLayoutPanel panel)
        {
            panel.AutoSize = true;
            panel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            panel.Dock = System.Windows.Forms.DockStyle.Fill;
            panel.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            panel.WrapContents = true;
            panel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
        }

        private static void ConfigureNumeric(System.Windows.Forms.NumericUpDown control, decimal minimum,
            decimal maximum, decimal value, int width, string name)
        {
            control.Minimum = minimum;
            control.Maximum = maximum;
            control.Value = value;
            control.Width = width;
            control.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            control.Name = name;
            control.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
        }
    }
}