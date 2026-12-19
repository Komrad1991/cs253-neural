using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace NeuralNetwork1
{
    /// <summary>
    /// Панель результатов одной сети: распознанный класс, выходы, ошибка и время обучения,
    /// точность на тестовой выборке и прогресс. Две такие панели рядом – суть сравнения сетей.
    /// </summary>
    public partial class NetworkResultPanel : UserControl
    {
        public NetworkResultPanel()
        {
            InitializeComponent();
        }

        /// <summary>Имя сети, оно же заголовок панели.</summary>
        public string NetworkName
        {
            get { return box.Text; }
        }

        public void SetNetworkName(string name)
        {
            box.Text = name;
        }

        public void ResetResults()
        {
            recognizedLabel.Text = "нет данных";
            recognizedLabel.ForeColor = SystemColors.ControlText;
            actualLabel.Text = "–";
            outputsLabel.Text = "–";
            errorLabel.Text = "–";
            timeLabel.Text = "–";
            accuracyLabel.Text = "–";
            stateLabel.Text = "ожидание";
            progressBar.Value = 0;
        }

        /// <summary>
        /// Показывает реакцию сети на конкретный образ. Выходы копируются в текст сразу,
        /// потому что один и тот же объект Sample обрабатывается по очереди всеми сетями.
        /// </summary>
        public void ShowPrediction(FigureType recognized, FigureType actual, double[] output)
        {
            bool hasTeacher = actual != FigureType.Undef;
            bool correct = hasTeacher && recognized == actual;

            recognizedLabel.Text = FigureInfo.Name(recognized);
            recognizedLabel.ForeColor = hasTeacher ? (correct ? Color.Green : Color.Red) : SystemColors.ControlText;
            actualLabel.Text = hasTeacher ? FigureInfo.Name(actual) : "не задан";

            outputsLabel.Text = output == null
                ? "–"
                : string.Join(Environment.NewLine, output.Select(
                    (value, index) => string.Format(CultureInfo.InvariantCulture,
                        "{0}: {1:0.######}", index, value)));
        }

        public void ShowTraining(double error, TimeSpan elapsed)
        {
            errorLabel.Text = error.ToString("0.######", CultureInfo.InvariantCulture);
            timeLabel.Text = elapsed.ToString(@"hh\:mm\:ss\:ff", CultureInfo.InvariantCulture);
        }

        public void ShowAccuracy(double percent)
        {
            accuracyLabel.Text = percent.ToString("0.00", CultureInfo.InvariantCulture) + "%";
        }

        public void SetProgressValue(int percent)
        {
            progressBar.Value = Math.Max(progressBar.Minimum, Math.Min(progressBar.Maximum, percent));
        }

        public void SetState(string state)
        {
            stateLabel.Text = state;
        }
    }
}
