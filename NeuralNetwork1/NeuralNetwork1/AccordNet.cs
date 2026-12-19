using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Accord.Neuro;
using Accord.Neuro.Learning;

namespace NeuralNetwork1
{
    class AccordNet : BaseNetwork
    {
        /// <summary>
        /// Реализация нейронной сети из Accord.NET
        /// </summary>
        private ActivationNetwork network;

        private const int MaxTrainIterations = 5000;

        private readonly int inputCount;
        private readonly int outputCount;

        //  Секундомер спортивный, завода «Агат», измеряет время пробегания стометровки, ну и время затраченное на обучение тоже умеет
        public Stopwatch stopWatch = new Stopwatch();

        /// <summary>
        /// Конструктор сети с указанием структуры (количество слоёв и нейронов в них)
        /// </summary>
        /// <param name="structure">Массив с указанием нейронов на каждом слое (включая сенсорный)</param>
        public AccordNet(int[] structure)
        {
            if (structure == null)
                throw new ArgumentNullException(nameof(structure));
            if (structure.Length < 2)
                throw new ArgumentException("В структуре сети должно быть не менее двух слоёв", nameof(structure));
            for (int l = 0; l < structure.Length; l++)
                if (structure[l] <= 0)
                    throw new ArgumentException($"Некорректное число нейронов в слое {l}", nameof(structure));

            inputCount = structure[0];
            outputCount = structure[structure.Length - 1];

            // Создаём сеть - вроде того
            network = new ActivationNetwork(new SigmoidFunction(2.0), structure[0], structure.Skip(1).ToArray());

            //  Встряска "мозгов" сети - рандомизируем веса связей
            new NguyenWidrow(network).Randomize();
        }


        /// <summary>
        /// Обучение сети одному образу
        /// </summary>
        /// <param name="sample"></param>
        /// <returns>Количество итераций для достижения заданного уровня ошибки</returns>
        public override int Train(Sample sample, double acceptableError, bool parallel)
        {
            var teacher = MakeTeacher(parallel);
            double[] target = CreateTarget(sample);

            int iters = 0;
            while (iters < MaxTrainIterations)
            {
                double error = teacher.Run(sample.input, target);
                ++iters;
                // Условие записано так, чтобы NaN тоже завершал обучение
                if (!(error > acceptableError))
                    break;
            }

            return iters;
        }

        //  Создаём "обучателя" - либо параллельного, либо последовательного  
        private ISupervisedLearning MakeTeacher(bool parallel)
        {
            if (parallel)
                return new ParallelResilientBackpropagationLearning(network);
            return new ResilientBackpropagationLearning(network);
        }

        public override double TrainOnDataSet(SamplesSet samplesSet, int epochsCount, double acceptableError,
            bool parallel)
        {
            if (samplesSet == null)
                throw new ArgumentNullException(nameof(samplesSet));
            if (epochsCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(epochsCount));
            if (samplesSet.Count == 0)
                return 0.0;

            //  Сначала надо сконструировать массивы входов и выходов
            double[][] inputs = new double[samplesSet.Count][];
            double[][] outputs = new double[samplesSet.Count][];

            //  Теперь массивы из samplesSet группируем в inputs и outputs
            for (int i = 0; i < samplesSet.Count; ++i)
            {
                Sample sample = samplesSet[i];
                // Цель всегда строим заново по метке класса: Output образа
                // перезаписывается при распознавании и не годится как эталон
                outputs[i] = CreateTarget(sample);
                inputs[i] = sample.input;
            }

            //  Текущий счётчик эпох
            int epoch_to_run = 0;

            //  Создаём "обучателя" - либо параллельного, либо последовательного  
            var teacher = MakeTeacher(parallel);

            double error = double.PositiveInfinity;

            stopWatch.Restart();
            try
            {
                using (StreamWriter errorsFile = TryOpenErrorLog())
                {
                    while (epoch_to_run < epochsCount && error > acceptableError)
                    {
                        epoch_to_run++;
                        error = teacher.RunEpoch(inputs, outputs);
                        if (errorsFile != null)
                            errorsFile.WriteLine(error);
                        OnTrainProgress((epoch_to_run * 1.0) / epochsCount, error, stopWatch.Elapsed);
                    }
                }
            }
            finally
            {
                stopWatch.Stop();
            }

            OnTrainProgress(1.0, error, stopWatch.Elapsed);

            return error;
        }

        /// <summary>
        /// Целевой вектор для обучения: единица в позиции истинного класса.
        /// Для образа без учителя используется его исходный Output.
        /// </summary>
        private double[] CreateTarget(Sample sample)
        {
            if (sample == null)
                throw new ArgumentNullException(nameof(sample));
            if (sample.input == null)
                throw new ArgumentException("Входной вектор образа не задан.", nameof(sample));
            if (sample.input.Length != inputCount)
                throw new ArgumentException(
                    $"На вход сети ожидалось {inputCount} сигналов, получено {sample.input.Length}", nameof(sample));

            double[] target = new double[outputCount];
            int actualClass = (int) sample.actualClass;
            if (actualClass >= 0 && actualClass < outputCount)
            {
                target[actualClass] = 1.0;
                return target;
            }

            if (sample.Output == null || sample.Output.Length != outputCount)
                throw new ArgumentException(
                    $"Выходной вектор образа не соответствует числу выходов сети ({outputCount}).", nameof(sample));

            Array.Copy(sample.Output, target, outputCount);
            return target;
        }

        /// <summary>
        /// В DEBUG-сборке сохраняет ошибку по эпохам в errors.csv. Если файл нельзя
        /// открыть (например, рабочая папка только для чтения), обучение продолжается без лога.
        /// </summary>
        private static StreamWriter TryOpenErrorLog()
        {
#if DEBUG
            try
            {
                return File.CreateText("errors.csv");
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
#else
            return null;
#endif
        }

        protected override double[] Compute(double[] input)
        {
            return network.Compute(input);
        }
    }
}
