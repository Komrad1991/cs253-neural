using System;

namespace NeuralNetwork1
{
    public delegate void TrainProgressHandler(double progress, double error, TimeSpan time);

    /// <summary>
    /// Гиперпараметры обучения, которые поддерживают не все реализации: например,
    /// Accord.Net обучается Resilient Backpropagation и скорость обучения не использует.
    /// Сети, поддерживающие настройку, реализуют этот интерфейс.
    /// </summary>
    public interface INetworkTuning
    {
        /// <summary>
        /// Скорость обучения
        /// </summary>
        double LearningRate { get; set; }

        /// <summary>
        /// Коэффициент инерции (momentum), сглаживающий шаг обучения
        /// </summary>
        double Momentum { get; set; }

        /// <summary>
        /// Размер мини-выборки, по которой накапливается и применяется градиент
        /// </summary>
        int BatchSize { get; set; }
    }

    /// <summary>
    /// Базовый класс для реализации как самодельного персептрона, так и обёртки для ActivationNetwork из Accord.Net
    /// </summary>
    public abstract class BaseNetwork
    {
        // Событие обновления прогресса обучения (форма подписывается для того чтобы знать о том, сколько процентов работы сделано, и обновлять прогрессбар)
        public event TrainProgressHandler TrainProgress;

        private int maxParallelThreads = Environment.ProcessorCount;

        /// <summary>
        /// Максимальное количество потоков, используемых при распараллеливании вычислений.
        /// Значение меньше единицы означает «по числу логических процессоров».
        /// Конкретная сеть может не поддерживать ограничение числа потоков (например, Accord.Net)
        /// </summary>
        public virtual int MaxParallelThreads
        {
            get => maxParallelThreads;
            set => maxParallelThreads = value < 1 ? Environment.ProcessorCount : value;
        }

        /// <summary>
        /// Обучение сети одному образу
        /// </summary>
        /// <param name="sample">Образец для обучения с известным классом</param>
        /// <param name="acceptableError">Примемлемый уровень ошибки, при достижении которого надо остановить обучение</param>
        /// <param name="parallel">Распараллеливать ли обучение, если поддерживается
        ///     Для реализации распараллеливания можно использовать System.Threading.Tasks.Parallel.For https://metanit.com/sharp/tutorial/12.4.php
        /// </param>
        /// <returns>Количество итераций для достижения заданного уровня ошибки</returns>
        public abstract int Train(Sample sample, double acceptableError, bool parallel);
        /// <summary>
        /// Обучение сети на основе датасета
        /// </summary>
        /// <param name="samplesSet">Обучающая выборка</param>
        /// <param name="epochsCount">Максимальное количество эпох обучения</param>
        /// <param name="acceptableError">Желаемый уровень ошибки</param>
        /// <param name="parallel">Распараллеливать ли обучение</param>
        /// <returns></returns>
        public abstract double TrainOnDataSet(SamplesSet samplesSet, int epochsCount, double acceptableError, bool parallel);

        /// <summary>
        /// Подсчёт результата работы сети на данном входе.
        /// </summary>
        /// <param name="input">Входные данные для первого слоя</param>
        /// <returns></returns>
        protected abstract double[] Compute(double[] input);

        /// <summary>
        /// Угадывает тип фигуры на основе результатов подсчётов сети.
        /// </summary>
        /// <param name="sample">Фигура, которую необходимо определить</param>
        /// <returns></returns>
        public FigureType Predict(Sample sample)
        {
            return sample.ProcessPrediction(Compute(sample.input));
        }

        /// <summary>
        /// Обёртка над событием для оповещения подписчиков
        /// </summary>
        /// <param name="progress">Приблизительная оценка прогресса от 0 до 1</param>
        /// <param name="error">Текущая ошибка</param>
        /// <param name="time">Сколько времени прошло с начала обучения</param>
        protected virtual void OnTrainProgress(double progress, double error, TimeSpan time)
        {
            TrainProgress?.Invoke(progress, error, time);
        }
    }
}
