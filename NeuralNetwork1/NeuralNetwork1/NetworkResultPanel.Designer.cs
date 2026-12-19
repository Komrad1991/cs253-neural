namespace NeuralNetwork1
{
    partial class NetworkResultPanel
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.box = new System.Windows.Forms.GroupBox();
            this.grid = new System.Windows.Forms.TableLayoutPanel();
            this.recognizedTitle = new System.Windows.Forms.Label();
            this.recognizedLabel = new System.Windows.Forms.Label();
            this.actualTitle = new System.Windows.Forms.Label();
            this.actualLabel = new System.Windows.Forms.Label();
            this.outputsTitle = new System.Windows.Forms.Label();
            this.outputsLabel = new System.Windows.Forms.Label();
            this.errorTitle = new System.Windows.Forms.Label();
            this.errorLabel = new System.Windows.Forms.Label();
            this.timeTitle = new System.Windows.Forms.Label();
            this.timeLabel = new System.Windows.Forms.Label();
            this.accuracyTitle = new System.Windows.Forms.Label();
            this.accuracyLabel = new System.Windows.Forms.Label();
            this.stateLabel = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.box.SuspendLayout();
            this.grid.SuspendLayout();
            this.SuspendLayout();
            //
            // box
            //
            this.box.Controls.Add(this.grid);
            this.box.Dock = System.Windows.Forms.DockStyle.Fill;
            this.box.Name = "box";
            this.box.Padding = new System.Windows.Forms.Padding(6);
            this.box.TabIndex = 0;
            this.box.TabStop = false;
            this.box.Text = "Нейросеть";
            //
            // grid
            //
            this.grid.ColumnCount = 2;
            this.grid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.grid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.grid.Controls.Add(this.recognizedTitle, 0, 0);
            this.grid.Controls.Add(this.recognizedLabel, 1, 0);
            this.grid.Controls.Add(this.actualTitle, 0, 1);
            this.grid.Controls.Add(this.actualLabel, 1, 1);
            this.grid.Controls.Add(this.outputsTitle, 0, 2);
            this.grid.Controls.Add(this.outputsLabel, 1, 2);
            this.grid.Controls.Add(this.errorTitle, 0, 3);
            this.grid.Controls.Add(this.errorLabel, 1, 3);
            this.grid.Controls.Add(this.timeTitle, 0, 4);
            this.grid.Controls.Add(this.timeLabel, 1, 4);
            this.grid.Controls.Add(this.accuracyTitle, 0, 5);
            this.grid.Controls.Add(this.accuracyLabel, 1, 5);
            this.grid.Controls.Add(this.stateLabel, 0, 6);
            this.grid.Controls.Add(this.progressBar, 0, 7);
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Name = "grid";
            this.grid.RowCount = 8;
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.grid.SetColumnSpan(this.stateLabel, 2);
            this.grid.SetColumnSpan(this.progressBar, 2);
            this.grid.TabIndex = 0;
            //
            // recognizedTitle
            //
            this.recognizedTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.recognizedTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.recognizedTitle.Name = "recognizedTitle";
            this.recognizedTitle.TabIndex = 0;
            this.recognizedTitle.Text = "Распознано";
            this.recognizedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // recognizedLabel
            //
            this.recognizedLabel.AutoSize = true;
            this.recognizedLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.recognizedLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.recognizedLabel.Name = "recognizedLabel";
            this.recognizedLabel.TabIndex = 1;
            this.recognizedLabel.Text = "нет данных";
            //
            // actualTitle
            //
            this.actualTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actualTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.actualTitle.Name = "actualTitle";
            this.actualTitle.TabIndex = 2;
            this.actualTitle.Text = "Истинный класс";
            this.actualTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // actualLabel
            //
            this.actualLabel.AutoSize = true;
            this.actualLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.actualLabel.Name = "actualLabel";
            this.actualLabel.TabIndex = 3;
            this.actualLabel.Text = "–";
            //
            // outputsTitle
            //
            this.outputsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputsTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.outputsTitle.Name = "outputsTitle";
            this.outputsTitle.TabIndex = 4;
            this.outputsTitle.Text = "Выходы сети";
            this.outputsTitle.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            //
            // outputsLabel
            //
            this.outputsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputsLabel.Font = new System.Drawing.Font("Consolas", 9F);
            this.outputsLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.outputsLabel.Name = "outputsLabel";
            this.outputsLabel.TabIndex = 5;
            this.outputsLabel.Text = "–";
            //
            // errorTitle
            //
            this.errorTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.errorTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.errorTitle.Name = "errorTitle";
            this.errorTitle.TabIndex = 6;
            this.errorTitle.Text = "Ошибка обучения";
            this.errorTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // errorLabel
            //
            this.errorLabel.AutoSize = true;
            this.errorLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.errorLabel.Name = "errorLabel";
            this.errorLabel.TabIndex = 7;
            this.errorLabel.Text = "–";
            //
            // timeTitle
            //
            this.timeTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.timeTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.timeTitle.Name = "timeTitle";
            this.timeTitle.TabIndex = 8;
            this.timeTitle.Text = "Время обучения";
            this.timeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // timeLabel
            //
            this.timeLabel.AutoSize = true;
            this.timeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.timeLabel.Name = "timeLabel";
            this.timeLabel.TabIndex = 9;
            this.timeLabel.Text = "–";
            //
            // accuracyTitle
            //
            this.accuracyTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accuracyTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.accuracyTitle.Name = "accuracyTitle";
            this.accuracyTitle.TabIndex = 10;
            this.accuracyTitle.Text = "Точность (тест)";
            this.accuracyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // accuracyLabel
            //
            this.accuracyLabel.AutoSize = true;
            this.accuracyLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.accuracyLabel.Name = "accuracyLabel";
            this.accuracyLabel.TabIndex = 11;
            this.accuracyLabel.Text = "–";
            //
            // stateLabel
            //
            this.stateLabel.AutoSize = true;
            this.stateLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stateLabel.Margin = new System.Windows.Forms.Padding(2, 4, 2, 0);
            this.stateLabel.Name = "stateLabel";
            this.stateLabel.TabIndex = 12;
            this.stateLabel.Text = "ожидание";
            //
            // progressBar
            //
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressBar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.progressBar.Name = "progressBar";
            this.progressBar.TabIndex = 13;
            //
            // NetworkResultPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.box);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "NetworkResultPanel";
            this.Size = new System.Drawing.Size(300, 320);
            this.box.ResumeLayout(false);
            this.grid.ResumeLayout(false);
            this.grid.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox box;
        private System.Windows.Forms.TableLayoutPanel grid;
        private System.Windows.Forms.Label recognizedTitle;
        private System.Windows.Forms.Label recognizedLabel;
        private System.Windows.Forms.Label actualTitle;
        private System.Windows.Forms.Label actualLabel;
        private System.Windows.Forms.Label outputsTitle;
        private System.Windows.Forms.Label outputsLabel;
        private System.Windows.Forms.Label errorTitle;
        private System.Windows.Forms.Label errorLabel;
        private System.Windows.Forms.Label timeTitle;
        private System.Windows.Forms.Label timeLabel;
        private System.Windows.Forms.Label accuracyTitle;
        private System.Windows.Forms.Label accuracyLabel;
        private System.Windows.Forms.Label stateLabel;
        private System.Windows.Forms.ProgressBar progressBar;
    }
}
