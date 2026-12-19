namespace NeuralNetwork1
{
    partial class ExperimentsForm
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
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.leftLayout = new System.Windows.Forms.TableLayoutPanel();
            this.planToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.loadPlanButton = new System.Windows.Forms.Button();
            this.savePlanButton = new System.Windows.Forms.Button();
            this.defaultPlanButton = new System.Windows.Forms.Button();
            this.validateButton = new System.Windows.Forms.Button();
            this.planBox = new System.Windows.Forms.TextBox();
            this.hintLabel = new System.Windows.Forms.Label();
            this.rightLayout = new System.Windows.Forms.TableLayoutPanel();
            this.outputTitleLabel = new System.Windows.Forms.Label();
            this.outputPanel = new System.Windows.Forms.TableLayoutPanel();
            this.outputBox = new System.Windows.Forms.TextBox();
            this.browseButton = new System.Windows.Forms.Button();
            this.formatPanel = new System.Windows.Forms.TableLayoutPanel();
            this.delimiterLabel = new System.Windows.Forms.Label();
            this.delimiterBox = new System.Windows.Forms.ComboBox();
            this.decimalLabel = new System.Windows.Forms.Label();
            this.decimalBox = new System.Windows.Forms.ComboBox();
            this.actionPanel = new System.Windows.Forms.TableLayoutPanel();
            this.runButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.logBox = new System.Windows.Forms.TextBox();
            this.openCsvButton = new System.Windows.Forms.Button();
            this.mainLayout.SuspendLayout();
            this.leftLayout.SuspendLayout();
            this.planToolbar.SuspendLayout();
            this.rightLayout.SuspendLayout();
            this.outputPanel.SuspendLayout();
            this.formatPanel.SuspendLayout();
            this.actionPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // mainLayout
            //
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 400F));
            this.mainLayout.Controls.Add(this.leftLayout, 0, 0);
            this.mainLayout.Controls.Add(this.rightLayout, 1, 0);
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
            this.leftLayout.Controls.Add(this.planToolbar, 0, 0);
            this.leftLayout.Controls.Add(this.planBox, 0, 1);
            this.leftLayout.Controls.Add(this.hintLabel, 0, 2);
            this.leftLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftLayout.Margin = new System.Windows.Forms.Padding(10, 10, 5, 10);
            this.leftLayout.Name = "leftLayout";
            this.leftLayout.RowCount = 3;
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.leftLayout.TabIndex = 0;
            //
            // planToolbar
            //
            this.planToolbar.Controls.Add(this.loadPlanButton);
            this.planToolbar.Controls.Add(this.savePlanButton);
            this.planToolbar.Controls.Add(this.defaultPlanButton);
            this.planToolbar.Controls.Add(this.validateButton);
            this.planToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.planToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.planToolbar.Name = "planToolbar";
            this.planToolbar.TabIndex = 0;
            //
            // loadPlanButton
            //
            this.loadPlanButton.Location = new System.Drawing.Point(0, 0);
            this.loadPlanButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.loadPlanButton.Name = "loadPlanButton";
            this.loadPlanButton.Size = new System.Drawing.Size(160, 40);
            this.loadPlanButton.TabIndex = 0;
            this.loadPlanButton.Text = "Загрузить план…";
            this.loadPlanButton.UseVisualStyleBackColor = true;
            this.loadPlanButton.Click += new System.EventHandler(this.loadPlanButton_Click);
            //
            // savePlanButton
            //
            this.savePlanButton.Location = new System.Drawing.Point(166, 0);
            this.savePlanButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.savePlanButton.Name = "savePlanButton";
            this.savePlanButton.Size = new System.Drawing.Size(160, 40);
            this.savePlanButton.TabIndex = 1;
            this.savePlanButton.Text = "Сохранить план…";
            this.savePlanButton.UseVisualStyleBackColor = true;
            this.savePlanButton.Click += new System.EventHandler(this.savePlanButton_Click);
            //
            // defaultPlanButton
            //
            this.defaultPlanButton.Location = new System.Drawing.Point(332, 0);
            this.defaultPlanButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.defaultPlanButton.Name = "defaultPlanButton";
            this.defaultPlanButton.Size = new System.Drawing.Size(190, 40);
            this.defaultPlanButton.TabIndex = 2;
            this.defaultPlanButton.Text = "План по умолчанию";
            this.defaultPlanButton.UseVisualStyleBackColor = true;
            this.defaultPlanButton.Click += new System.EventHandler(this.defaultPlanButton_Click);
            //
            // validateButton
            //
            this.validateButton.Location = new System.Drawing.Point(528, 0);
            this.validateButton.Margin = new System.Windows.Forms.Padding(0);
            this.validateButton.Name = "validateButton";
            this.validateButton.Size = new System.Drawing.Size(170, 40);
            this.validateButton.TabIndex = 3;
            this.validateButton.Text = "Проверить план";
            this.validateButton.UseVisualStyleBackColor = true;
            this.validateButton.Click += new System.EventHandler(this.validateButton_Click);
            //
            // planBox
            //
            this.planBox.AcceptsReturn = true;
            this.planBox.AcceptsTab = true;
            this.planBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.planBox.Font = new System.Drawing.Font("Consolas", 10F);
            this.planBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.planBox.Multiline = true;
            this.planBox.Name = "planBox";
            this.planBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.planBox.TabIndex = 1;
            this.planBox.WordWrap = false;
            //
            // hintLabel
            //
            this.hintLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hintLabel.Location = new System.Drawing.Point(0, 0);
            this.hintLabel.Margin = new System.Windows.Forms.Padding(0);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(100, 34);
            this.hintLabel.TabIndex = 2;
            this.hintLabel.Text = "Списки значений — через «;», варианты структур — через «|». Комбинации перемножаются.";
            //
            // rightLayout
            //
            this.rightLayout.ColumnCount = 1;
            this.rightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightLayout.Controls.Add(this.outputTitleLabel, 0, 0);
            this.rightLayout.Controls.Add(this.outputPanel, 0, 1);
            this.rightLayout.Controls.Add(this.formatPanel, 0, 2);
            this.rightLayout.Controls.Add(this.actionPanel, 0, 3);
            this.rightLayout.Controls.Add(this.statusLabel, 0, 4);
            this.rightLayout.Controls.Add(this.progressBar, 0, 5);
            this.rightLayout.Controls.Add(this.logBox, 0, 6);
            this.rightLayout.Controls.Add(this.openCsvButton, 0, 7);
            this.rightLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightLayout.Margin = new System.Windows.Forms.Padding(5, 10, 10, 10);
            this.rightLayout.Name = "rightLayout";
            this.rightLayout.RowCount = 8;
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.rightLayout.TabIndex = 1;
            //
            // outputTitleLabel
            //
            this.outputTitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.outputTitleLabel.Name = "outputTitleLabel";
            this.outputTitleLabel.TabIndex = 0;
            this.outputTitleLabel.Text = "Файл с таблицей результатов (CSV)";
            //
            // outputPanel
            //
            this.outputPanel.ColumnCount = 2;
            this.outputPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.outputPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.outputPanel.Controls.Add(this.outputBox, 0, 0);
            this.outputPanel.Controls.Add(this.browseButton, 1, 0);
            this.outputPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.outputPanel.Name = "outputPanel";
            this.outputPanel.RowCount = 1;
            this.outputPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.outputPanel.TabIndex = 1;
            //
            // outputBox
            //
            this.outputBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputBox.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.outputBox.Name = "outputBox";
            this.outputBox.TabIndex = 0;
            //
            // browseButton
            //
            this.browseButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.browseButton.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.browseButton.Name = "browseButton";
            this.browseButton.TabIndex = 1;
            this.browseButton.Text = "Обзор…";
            this.browseButton.UseVisualStyleBackColor = true;
            this.browseButton.Click += new System.EventHandler(this.browseButton_Click);
            //
            // formatPanel
            //
            this.formatPanel.ColumnCount = 4;
            this.formatPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.formatPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.formatPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.formatPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.formatPanel.Controls.Add(this.delimiterLabel, 0, 0);
            this.formatPanel.Controls.Add(this.delimiterBox, 1, 0);
            this.formatPanel.Controls.Add(this.decimalLabel, 2, 0);
            this.formatPanel.Controls.Add(this.decimalBox, 3, 0);
            this.formatPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formatPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.formatPanel.Name = "formatPanel";
            this.formatPanel.RowCount = 1;
            this.formatPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.formatPanel.TabIndex = 2;
            //
            // delimiterLabel
            //
            this.delimiterLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.delimiterLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.delimiterLabel.Name = "delimiterLabel";
            this.delimiterLabel.TabIndex = 0;
            this.delimiterLabel.Text = "Разделитель столбцов";
            this.delimiterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // delimiterBox
            //
            this.delimiterBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.delimiterBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.delimiterBox.Items.AddRange(new object[] { ";", ",", "tab" });
            this.delimiterBox.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.delimiterBox.Name = "delimiterBox";
            this.delimiterBox.TabIndex = 1;
            //
            // decimalLabel
            //
            this.decimalLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.decimalLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.decimalLabel.Name = "decimalLabel";
            this.decimalLabel.TabIndex = 2;
            this.decimalLabel.Text = "Десятичный разделитель";
            this.decimalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // decimalBox
            //
            this.decimalBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.decimalBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.decimalBox.Items.AddRange(new object[] { ".", "," });
            this.decimalBox.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.decimalBox.Name = "decimalBox";
            this.decimalBox.TabIndex = 3;
            //
            // actionPanel
            //
            this.actionPanel.ColumnCount = 2;
            this.actionPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.actionPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.actionPanel.Controls.Add(this.runButton, 0, 0);
            this.actionPanel.Controls.Add(this.stopButton, 1, 0);
            this.actionPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actionPanel.Margin = new System.Windows.Forms.Padding(0);
            this.actionPanel.Name = "actionPanel";
            this.actionPanel.RowCount = 1;
            this.actionPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.actionPanel.TabIndex = 3;
            //
            // runButton
            //
            this.runButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.runButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.runButton.Name = "runButton";
            this.runButton.TabIndex = 0;
            this.runButton.Text = "Запустить";
            this.runButton.UseVisualStyleBackColor = true;
            this.runButton.Click += new System.EventHandler(this.runButton_Click);
            //
            // stopButton
            //
            this.stopButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stopButton.Enabled = false;
            this.stopButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.stopButton.Name = "stopButton";
            this.stopButton.TabIndex = 1;
            this.stopButton.Text = "Остановить";
            this.stopButton.UseVisualStyleBackColor = true;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            //
            // statusLabel
            //
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.TabIndex = 4;
            this.statusLabel.Text = "План не проверен";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // progressBar
            //
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressBar.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.progressBar.Name = "progressBar";
            this.progressBar.TabIndex = 5;
            //
            // logBox
            //
            this.logBox.BackColor = System.Drawing.SystemColors.Window;
            this.logBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logBox.Font = new System.Drawing.Font("Consolas", 9F);
            this.logBox.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.logBox.Multiline = true;
            this.logBox.Name = "logBox";
            this.logBox.ReadOnly = true;
            this.logBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.logBox.TabIndex = 6;
            //
            // openCsvButton
            //
            this.openCsvButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.openCsvButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.openCsvButton.Name = "openCsvButton";
            this.openCsvButton.TabIndex = 7;
            this.openCsvButton.Text = "Открыть CSV";
            this.openCsvButton.UseVisualStyleBackColor = true;
            this.openCsvButton.Click += new System.EventHandler(this.openCsvButton_Click);
            //
            // ExperimentsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 780);
            this.Controls.Add(this.mainLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "ExperimentsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Эксперименты: прогон нейросетей по сетке настроек";
            this.mainLayout.ResumeLayout(false);
            this.leftLayout.ResumeLayout(false);
            this.leftLayout.PerformLayout();
            this.planToolbar.ResumeLayout(false);
            this.rightLayout.ResumeLayout(false);
            this.outputPanel.ResumeLayout(false);
            this.outputPanel.PerformLayout();
            this.formatPanel.ResumeLayout(false);
            this.actionPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.TableLayoutPanel leftLayout;
        private System.Windows.Forms.FlowLayoutPanel planToolbar;
        private System.Windows.Forms.Button loadPlanButton;
        private System.Windows.Forms.Button savePlanButton;
        private System.Windows.Forms.Button defaultPlanButton;
        private System.Windows.Forms.Button validateButton;
        private System.Windows.Forms.TextBox planBox;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.TableLayoutPanel rightLayout;
        private System.Windows.Forms.Label outputTitleLabel;
        private System.Windows.Forms.TableLayoutPanel outputPanel;
        private System.Windows.Forms.TextBox outputBox;
        private System.Windows.Forms.Button browseButton;
        private System.Windows.Forms.TableLayoutPanel formatPanel;
        private System.Windows.Forms.Label delimiterLabel;
        private System.Windows.Forms.ComboBox delimiterBox;
        private System.Windows.Forms.Label decimalLabel;
        private System.Windows.Forms.ComboBox decimalBox;
        private System.Windows.Forms.TableLayoutPanel actionPanel;
        private System.Windows.Forms.Button runButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TextBox logBox;
        private System.Windows.Forms.Button openCsvButton;
    }
}
