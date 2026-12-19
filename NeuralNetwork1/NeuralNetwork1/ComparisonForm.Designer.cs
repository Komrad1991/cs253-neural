namespace NeuralNetwork1
{
    partial class ComparisonForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Label labelStructure;
            System.Windows.Forms.Label labelClasses;
            System.Windows.Forms.Label labelTrainSize;
            System.Windows.Forms.Label labelEpochs;
            System.Windows.Forms.Label labelAccuracy;
            System.Windows.Forms.Label labelThreads;
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.leftLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.sampleLabel = new System.Windows.Forms.Label();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.rightLayout = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.netStructureBox = new System.Windows.Forms.TextBox();
            this.recreateNetButton = new System.Windows.Forms.Button();
            this.classCounter = new System.Windows.Forms.NumericUpDown();
            this.TrainingSizeCounter = new System.Windows.Forms.NumericUpDown();
            this.EpochesCounter = new System.Windows.Forms.NumericUpDown();
            this.AccuracyCounter = new System.Windows.Forms.TrackBar();
            this.parallelCheckBox = new System.Windows.Forms.CheckBox();
            this.threadsCounter = new System.Windows.Forms.NumericUpDown();
            this.autoTestCheckBox = new System.Windows.Forms.CheckBox();
            this.trainBothButton = new System.Windows.Forms.Button();
            this.testBothButton = new System.Windows.Forms.Button();
            this.trainOneBothButton = new System.Windows.Forms.Button();
            this.legendLabel = new System.Windows.Forms.Label();
            this.comparePanel = new System.Windows.Forms.TableLayoutPanel();
            this.verdictLabel = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.infoStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            labelStructure = new System.Windows.Forms.Label();
            labelClasses = new System.Windows.Forms.Label();
            labelTrainSize = new System.Windows.Forms.Label();
            labelEpochs = new System.Windows.Forms.Label();
            labelAccuracy = new System.Windows.Forms.Label();
            labelThreads = new System.Windows.Forms.Label();
            this.mainLayout.SuspendLayout();
            this.leftLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.rightPanel.SuspendLayout();
            this.rightLayout.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.classCounter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrainingSizeCounter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EpochesCounter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AccuracyCounter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.threadsCounter)).BeginInit();
            this.comparePanel.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // mainLayout
            //
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 620F));
            this.mainLayout.Controls.Add(this.leftLayout, 0, 0);
            this.mainLayout.Controls.Add(this.rightPanel, 1, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.TabIndex = 0;
            //
            // leftLayout
            //
            this.leftLayout.ColumnCount = 1;
            this.leftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftLayout.Controls.Add(this.pictureBox1, 0, 0);
            this.leftLayout.Controls.Add(this.sampleLabel, 0, 1);
            this.leftLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftLayout.Margin = new System.Windows.Forms.Padding(10, 10, 5, 10);
            this.leftLayout.Name = "leftLayout";
            this.leftLayout.RowCount = 2;
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.leftLayout.TabIndex = 0;
            //
            // pictureBox1
            //
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseClick);
            //
            // sampleLabel
            //
            this.sampleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sampleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.sampleLabel.Name = "sampleLabel";
            this.sampleLabel.TabIndex = 1;
            this.sampleLabel.Text = "Щёлкните по картинке, чтобы распознать образ обеими сетями";
            this.sampleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // rightPanel
            //
            this.rightPanel.AutoScroll = true;
            this.rightPanel.Controls.Add(this.rightLayout);
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Margin = new System.Windows.Forms.Padding(5, 10, 10, 10);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.TabIndex = 1;
            //
            // rightLayout
            //
            this.rightLayout.ColumnCount = 1;
            this.rightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightLayout.Controls.Add(this.groupBox1, 0, 0);
            this.rightLayout.Controls.Add(this.legendLabel, 0, 1);
            this.rightLayout.Controls.Add(this.comparePanel, 0, 2);
            this.rightLayout.Controls.Add(this.verdictLabel, 0, 3);
            this.rightLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.rightLayout.Location = new System.Drawing.Point(0, 0);
            this.rightLayout.Name = "rightLayout";
            this.rightLayout.RowCount = 4;
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 470F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.rightLayout.Size = new System.Drawing.Size(590, 1000);
            this.rightLayout.TabIndex = 0;
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(labelStructure);
            this.groupBox1.Controls.Add(this.netStructureBox);
            this.groupBox1.Controls.Add(labelClasses);
            this.groupBox1.Controls.Add(this.classCounter);
            this.groupBox1.Controls.Add(labelTrainSize);
            this.groupBox1.Controls.Add(this.TrainingSizeCounter);
            this.groupBox1.Controls.Add(labelEpochs);
            this.groupBox1.Controls.Add(this.EpochesCounter);
            this.groupBox1.Controls.Add(labelAccuracy);
            this.groupBox1.Controls.Add(this.AccuracyCounter);
            this.groupBox1.Controls.Add(this.parallelCheckBox);
            this.groupBox1.Controls.Add(labelThreads);
            this.groupBox1.Controls.Add(this.threadsCounter);
            this.groupBox1.Controls.Add(this.autoTestCheckBox);
            this.groupBox1.Controls.Add(this.recreateNetButton);
            this.groupBox1.Controls.Add(this.trainBothButton);
            this.groupBox1.Controls.Add(this.testBothButton);
            this.groupBox1.Controls.Add(this.trainOneBothButton);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Общие параметры обеих сетей";
            //
            // labelStructure
            //
            labelStructure.AutoSize = true;
            labelStructure.Location = new System.Drawing.Point(14, 32);
            labelStructure.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelStructure.Name = "labelStructure";
            labelStructure.Size = new System.Drawing.Size(126, 20);
            labelStructure.TabIndex = 0;
            labelStructure.Text = "Структура сетей";
            //
            // netStructureBox
            //
            this.netStructureBox.Location = new System.Drawing.Point(200, 28);
            this.netStructureBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.netStructureBox.Name = "netStructureBox";
            this.netStructureBox.Size = new System.Drawing.Size(200, 26);
            this.netStructureBox.TabIndex = 1;
            this.netStructureBox.Text = "400;500;20;4";
            this.netStructureBox.TextChanged += new System.EventHandler(this.netStructureBox_TextChanged);
            //
            // labelClasses
            //
            labelClasses.AutoSize = true;
            labelClasses.Location = new System.Drawing.Point(14, 72);
            labelClasses.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelClasses.Name = "labelClasses";
            labelClasses.Size = new System.Drawing.Size(165, 20);
            labelClasses.TabIndex = 2;
            labelClasses.Text = "Количество классов";
            //
            // classCounter
            //
            this.classCounter.Location = new System.Drawing.Point(200, 68);
            this.classCounter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.classCounter.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            this.classCounter.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.classCounter.Name = "classCounter";
            this.classCounter.Size = new System.Drawing.Size(200, 26);
            this.classCounter.TabIndex = 3;
            this.classCounter.Value = new decimal(new int[] { 4, 0, 0, 0 });
            this.classCounter.ValueChanged += new System.EventHandler(this.classCounter_ValueChanged);
            //
            // labelTrainSize
            //
            labelTrainSize.AutoSize = true;
            labelTrainSize.Location = new System.Drawing.Point(14, 112);
            labelTrainSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelTrainSize.Name = "labelTrainSize";
            labelTrainSize.Size = new System.Drawing.Size(223, 20);
            labelTrainSize.TabIndex = 4;
            labelTrainSize.Text = "Размер обучающей выборки";
            //
            // TrainingSizeCounter
            //
            this.TrainingSizeCounter.Location = new System.Drawing.Point(200, 108);
            this.TrainingSizeCounter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TrainingSizeCounter.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.TrainingSizeCounter.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.TrainingSizeCounter.Name = "TrainingSizeCounter";
            this.TrainingSizeCounter.Size = new System.Drawing.Size(200, 26);
            this.TrainingSizeCounter.TabIndex = 5;
            this.TrainingSizeCounter.Value = new decimal(new int[] { 300, 0, 0, 0 });
            //
            // labelEpochs
            //
            labelEpochs.AutoSize = true;
            labelEpochs.Location = new System.Drawing.Point(14, 152);
            labelEpochs.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelEpochs.Name = "labelEpochs";
            labelEpochs.Size = new System.Drawing.Size(138, 20);
            labelEpochs.TabIndex = 6;
            labelEpochs.Text = "Количество эпох";
            //
            // EpochesCounter
            //
            this.EpochesCounter.Location = new System.Drawing.Point(200, 148);
            this.EpochesCounter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.EpochesCounter.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.EpochesCounter.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.EpochesCounter.Name = "EpochesCounter";
            this.EpochesCounter.Size = new System.Drawing.Size(200, 26);
            this.EpochesCounter.TabIndex = 7;
            this.EpochesCounter.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // labelAccuracy
            //
            labelAccuracy.AutoSize = true;
            labelAccuracy.Location = new System.Drawing.Point(14, 196);
            labelAccuracy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelAccuracy.Name = "labelAccuracy";
            labelAccuracy.Size = new System.Drawing.Size(80, 20);
            labelAccuracy.TabIndex = 8;
            labelAccuracy.Text = "Точность";
            //
            // AccuracyCounter
            //
            this.AccuracyCounter.Location = new System.Drawing.Point(190, 198);
            this.AccuracyCounter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.AccuracyCounter.Maximum = 100;
            this.AccuracyCounter.Name = "AccuracyCounter";
            this.AccuracyCounter.Size = new System.Drawing.Size(380, 60);
            this.AccuracyCounter.TabIndex = 9;
            this.AccuracyCounter.TickFrequency = 10;
            this.AccuracyCounter.Value = 80;
            //
            // parallelCheckBox
            //
            this.parallelCheckBox.AutoSize = true;
            this.parallelCheckBox.Checked = true;
            this.parallelCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.parallelCheckBox.Location = new System.Drawing.Point(18, 268);
            this.parallelCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.parallelCheckBox.Name = "parallelCheckBox";
            this.parallelCheckBox.Size = new System.Drawing.Size(208, 24);
            this.parallelCheckBox.TabIndex = 10;
            this.parallelCheckBox.Text = "Параллельный расчёт";
            this.parallelCheckBox.UseVisualStyleBackColor = true;
            this.parallelCheckBox.CheckedChanged += new System.EventHandler(this.parallelCheckBox_CheckedChanged);
            //
            // labelThreads
            //
            labelThreads.AutoSize = true;
            labelThreads.Location = new System.Drawing.Point(280, 272);
            labelThreads.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelThreads.Name = "labelThreads";
            labelThreads.Size = new System.Drawing.Size(82, 20);
            labelThreads.TabIndex = 11;
            labelThreads.Text = "Потоков:";
            //
            // threadsCounter
            //
            this.threadsCounter.Location = new System.Drawing.Point(380, 268);
            this.threadsCounter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.threadsCounter.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            this.threadsCounter.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.threadsCounter.Name = "threadsCounter";
            this.threadsCounter.Size = new System.Drawing.Size(70, 26);
            this.threadsCounter.TabIndex = 12;
            this.threadsCounter.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // autoTestCheckBox
            //
            this.autoTestCheckBox.AutoSize = true;
            this.autoTestCheckBox.Checked = true;
            this.autoTestCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.autoTestCheckBox.Location = new System.Drawing.Point(18, 310);
            this.autoTestCheckBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.autoTestCheckBox.Name = "autoTestCheckBox";
            this.autoTestCheckBox.Size = new System.Drawing.Size(330, 24);
            this.autoTestCheckBox.TabIndex = 13;
            this.autoTestCheckBox.Text = "После обучения сразу сравнить точность";
            this.autoTestCheckBox.UseVisualStyleBackColor = true;
            //
            // recreateNetButton
            //
            this.recreateNetButton.Location = new System.Drawing.Point(14, 352);
            this.recreateNetButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.recreateNetButton.Name = "recreateNetButton";
            this.recreateNetButton.Size = new System.Drawing.Size(200, 44);
            this.recreateNetButton.TabIndex = 14;
            this.recreateNetButton.Text = "Пересоздать сети";
            this.recreateNetButton.UseVisualStyleBackColor = true;
            this.recreateNetButton.Click += new System.EventHandler(this.recreateNetButton_Click);
            this.recreateNetButton.MouseEnter += new System.EventHandler(this.recreateNetButton_MouseEnter);
            //
            // trainBothButton
            //
            this.trainBothButton.Location = new System.Drawing.Point(224, 352);
            this.trainBothButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.trainBothButton.Name = "trainBothButton";
            this.trainBothButton.Size = new System.Drawing.Size(160, 44);
            this.trainBothButton.TabIndex = 15;
            this.trainBothButton.Text = "Обучить обе";
            this.trainBothButton.UseVisualStyleBackColor = true;
            this.trainBothButton.Click += new System.EventHandler(this.trainBothButton_Click);
            this.trainBothButton.MouseEnter += new System.EventHandler(this.trainBothButton_MouseEnter);
            //
            // testBothButton
            //
            this.testBothButton.Location = new System.Drawing.Point(394, 352);
            this.testBothButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.testBothButton.Name = "testBothButton";
            this.testBothButton.Size = new System.Drawing.Size(170, 44);
            this.testBothButton.TabIndex = 16;
            this.testBothButton.Text = "Тест обеих";
            this.testBothButton.UseVisualStyleBackColor = true;
            this.testBothButton.Click += new System.EventHandler(this.testBothButton_Click);
            this.testBothButton.MouseEnter += new System.EventHandler(this.testBothButton_MouseEnter);
            //
            // trainOneBothButton
            //
            this.trainOneBothButton.Location = new System.Drawing.Point(14, 410);
            this.trainOneBothButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.trainOneBothButton.Name = "trainOneBothButton";
            this.trainOneBothButton.Size = new System.Drawing.Size(550, 42);
            this.trainOneBothButton.TabIndex = 17;
            this.trainOneBothButton.Text = "Обучить образцу (обе сети, один и тот же образ)";
            this.trainOneBothButton.UseVisualStyleBackColor = true;
            this.trainOneBothButton.Click += new System.EventHandler(this.trainOneBothButton_Click);
            //
            // legendLabel
            //
            this.legendLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.legendLabel.Margin = new System.Windows.Forms.Padding(6, 4, 4, 4);
            this.legendLabel.Name = "legendLabel";
            this.legendLabel.TabIndex = 1;
            this.legendLabel.Text = "Классы:";
            //
            // comparePanel
            //
            this.comparePanel.ColumnCount = 2;
            this.comparePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.comparePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.comparePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comparePanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comparePanel.Name = "comparePanel";
            this.comparePanel.RowCount = 1;
            this.comparePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.comparePanel.TabIndex = 2;
            //
            // verdictLabel
            //
            this.verdictLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.verdictLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.verdictLabel.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.verdictLabel.Name = "verdictLabel";
            this.verdictLabel.TabIndex = 3;
            this.verdictLabel.Text = "Обучение ещё не выполнялось.";
            //
            // statusStrip1
            //
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.infoStatusLabel });
            this.statusStrip1.Location = new System.Drawing.Point(0, 800);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(2, 0, 21, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1280, 32);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            //
            // infoStatusLabel
            //
            this.infoStatusLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.infoStatusLabel.Name = "infoStatusLabel";
            this.infoStatusLabel.Size = new System.Drawing.Size(400, 25);
            this.infoStatusLabel.Text = "Обе сети обучаются на одной и той же выборке и тестируются на одной и той же.";
            this.infoStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ComparisonForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 860);
            this.Controls.Add(this.mainLayout);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.MinimumSize = new System.Drawing.Size(1080, 720);
            this.Name = "ComparisonForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Сравнение нейросетей";
            this.mainLayout.ResumeLayout(false);
            this.leftLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.rightPanel.ResumeLayout(false);
            this.rightLayout.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.classCounter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrainingSizeCounter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EpochesCounter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AccuracyCounter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.threadsCounter)).EndInit();
            this.comparePanel.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.TableLayoutPanel leftLayout;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label sampleLabel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.TableLayoutPanel rightLayout;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox netStructureBox;
        private System.Windows.Forms.Button recreateNetButton;
        private System.Windows.Forms.NumericUpDown classCounter;
        private System.Windows.Forms.NumericUpDown TrainingSizeCounter;
        private System.Windows.Forms.NumericUpDown EpochesCounter;
        private System.Windows.Forms.TrackBar AccuracyCounter;
        private System.Windows.Forms.CheckBox parallelCheckBox;
        private System.Windows.Forms.NumericUpDown threadsCounter;
        private System.Windows.Forms.CheckBox autoTestCheckBox;
        private System.Windows.Forms.Button trainBothButton;
        private System.Windows.Forms.Button testBothButton;
        private System.Windows.Forms.Button trainOneBothButton;
        private System.Windows.Forms.Label legendLabel;
        private System.Windows.Forms.TableLayoutPanel comparePanel;
        private System.Windows.Forms.Label verdictLabel;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel infoStatusLabel;
    }
}
