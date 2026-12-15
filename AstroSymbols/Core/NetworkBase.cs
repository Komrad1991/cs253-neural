using System;
using System.Collections.Generic;
using System.Text;

namespace AstroSymbols
{
    /// <summary>
    /// Общий контракт двух реализаций нейросети: «самописной» (MlpNetwork) и библиотечной
    /// (AccordNetwork). Обучение выполняется по одной эпохе за вызов – интерфейс сам управляет
    /// прогрессом, отображением ошибки и возможностью прервать обучение.
    /// </summary>
    public abstract class NetworkBase
    {
        private int maxParallelThreads = Environment.ProcessorCount;

        protected NetworkBase(string name, int[] structure)
        {
            if (structure == null) throw new ArgumentNullException(nameof(structure));
            if (structure.Length < 2)
                throw new ArgumentException("В структуре сети должно быть не менее двух слоёв", nameof(structure));
            for (int i = 0; i < structure.Length; i++)
                if (structure[i] <= 0)
                    throw new ArgumentException($"Некорректное число нейронов в слое {i}", nameof(structure));

            Name = name;
            Structure = (int[])structure.Clone();
        }

        /// <summary>
        /// Отображаемое имя реализации
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Структура сети: число нейронов по слоям, начиная с сенсорного
        /// </summary>
        public int[] Structure { get; private set; }

        public int InputsCount
        {
            get { return Structure[0]; }
        }

        public int OutputsCount
        {
            get { return Structure[Structure.Length - 1]; }
        }

        /// <summary>
        /// Распараллеливать ли вычисления
        /// </summary>
        public bool UseParallel { get; set; } = true;

        /// <summary>
        /// Ограничение числа потоков при распараллеливании
        /// </summary>
        public int MaxParallelThreads
        {
            get { return maxParallelThreads; }
            set { maxParallelThreads = value < 1 ? Environment.ProcessorCount : value; }
        }

        /// <summary>
        /// Ошибка на последней эпохе обучения
        /// </summary>
        public double LastEpochError { get; protected set; } = double.NaN;

        /// <summary>
        /// Минимальная достигнутая ошибка
        /// </summary>
        public double BestEpochError { get; protected set; } = double.MaxValue;

        /// <summary>
        /// Суммарное время обучения, мс
        /// </summary>
        public long TotalTrainMilliseconds { get; protected set; }

        /// <summary>
        /// Сколько эпох сеть обучена
        /// </summary>
        public int EpochsTrained { get; protected set; }

        public string StructureText
        {
            get
            {
                var text = new StringBuilder();
                for (int i = 0; i < Structure.Length; i++)
                {
                    if (i > 0) text.Append("–");
                    text.Append(Structure[i]);
                }
                return text.ToString();
            }
        }

        /// <summary>
        /// Одна эпоха обучения на выборке
        /// </summary>
        /// <returns>Средняя квадратичная ошибка на образ</returns>
        public abstract double TrainEpoch(IList<Sample> samples, bool parallel);

        /// <summary>
        /// Прямой проход: выходы сети по значениям сенсоров
        /// </summary>
        public abstract double[] Compute(float[] input);

        /// <summary>
        /// Номер класса с максимальным выходом
        /// </summary>
        public int Predict(float[] input)
        {
            return ArgMax(Compute(input));
        }

        public static int ArgMax(double[] values)
        {
            if (values == null || values.Length == 0) return -1;
            int best = 0;
            for (int i = 1; i < values.Length; i++)
                if (values[i] > values[best]) best = i;
            return best;
        }

        /// <summary>
        /// Сброс обученных весов (переинициализация)
        /// </summary>
        public abstract void Reset();

        public abstract void Save(string path);

        public abstract void Load(string path);

        /// <summary>
        /// Ограничение параллелизма для текущего режима
        /// </summary>
        protected int EffectiveThreads(bool parallel, int itemsCount)
        {
            if (!parallel) return 1;
            int threads = Math.Min(MaxParallelThreads, Math.Max(1, itemsCount));
            return Math.Max(1, threads);
        }
    }
}
