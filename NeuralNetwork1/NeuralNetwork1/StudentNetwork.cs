using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace NeuralNetwork1
{
    /// <summary>
    /// Многослойный персептрон (сенсорный слой, два скрытых слоя и выходной слой по числу классов),
    /// обучаемый методом обратного распространения ошибки.
    /// Поддерживает переключаемое распараллеливание вычислений с ограничением числа потоков (MaxParallelThreads).
    /// </summary>
    public class StudentNetwork : BaseNetwork, INetworkTuning
    {
        /// <summary>
        /// Нормировка сенсоров: количество закрашенных пикселей строки/столбца (0..200) сжимается в 0..1,
        /// при этом слабые сигналы (1-3 пикселя) не теряются на фоне редких «всплесков»
        /// </summary>
        private const double SensorScale = 1.0 / 20.0;

        /// <summary>
        /// Значения гиперпараметров по умолчанию
        /// </summary>
        private const double DefaultLearningRate = 0.3;
        private const double DefaultMomentum = 0.9;
        private const int DefaultBatchSize = 32;

        private double learningRate = DefaultLearningRate;
        private double momentum = DefaultMomentum;
        private int miniBatchSize = DefaultBatchSize;

        /// <summary>
        /// Ограничение числа итераций при обучении одному образу (защита от бесконечного цикла)
        /// </summary>
        private const int MaxTrainIterations = 5000;

        /// <summary>
        /// Структура сети: количество нейронов на каждом слое, начиная с сенсорного
        /// </summary>
        private readonly int[] structure;

        /// <summary>
        /// Количество слоёв весов (на единицу меньше количества слоёв нейронов)
        /// </summary>
        private readonly int layersCount;

        /// <summary>
        /// Веса связей: weights[l][нейрон слоя l + 1, нейрон слоя l]
        /// </summary>
        private readonly double[][,] weights;

        /// <summary>
        /// Пороги (смещения) нейронов: biases[l][нейрон слоя l + 1]
        /// </summary>
        private readonly double[][] biases;

        private readonly Random random = new Random();
        private readonly Stopwatch stopWatch = new Stopwatch();

        public StudentNetwork(int[] structure)
        {
            if (structure == null)
                throw new ArgumentNullException(nameof(structure));
            if (structure.Length < 2)
                throw new ArgumentException("В структуре сети должно быть не менее двух слоёв", nameof(structure));
            for (int l = 0; l < structure.Length; l++)
                if (structure[l] <= 0)
                    throw new ArgumentException($"Некорректное число нейронов в слое {l}", nameof(structure));

            this.structure = (int[])structure.Clone();
            layersCount = structure.Length - 1;

            weights = new double[layersCount][,];
            biases = new double[layersCount][];

            for (int l = 0; l < layersCount; l++)
            {
                int inputsCount = structure[l];
                int neuronsCount = structure[l + 1];

                weights[l] = new double[neuronsCount, inputsCount];
                biases[l] = new double[neuronsCount];

                // Инициализация по Ксавье: разброс весов согласован с числом входов и выходов слоя
                double limit = Math.Sqrt(6.0 / (inputsCount + neuronsCount));
                for (int i = 0; i < neuronsCount; i++)
                    for (int j = 0; j < inputsCount; j++)
                        weights[l][i, j] = (random.NextDouble() * 2.0 - 1.0) * limit;
            }
        }

        /// <summary>
        /// Скорость обучения. Меняется в экспериментах: слишком большая приводит к расходимости,
        /// слишком маленькая – к медленному обучению.
        /// </summary>
        public double LearningRate
        {
            get { return learningRate; }
            set
            {
                if (value <= 0.0 || value > 10.0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Скорость обучения должна быть в диапазоне (0; 10].");
                learningRate = value;
            }
        }

        /// <summary>
        /// Коэффициент инерции: доля предыдущего шага, добавляемая к текущему
        /// </summary>
        public double Momentum
        {
            get { return momentum; }
            set
            {
                if (value < 0.0 || value >= 1.0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Коэффициент инерции должен быть в диапазоне [0; 1).");
                momentum = value;
            }
        }

        /// <summary>
        /// Размер мини-выборки, по которой накапливается и применяется градиент
        /// </summary>
        public int BatchSize
        {
            get { return miniBatchSize; }
            set
            {
                if (value < 1)
                    throw new ArgumentOutOfRangeException(nameof(value), "Размер мини-выборки должен быть положительным.");
                miniBatchSize = value;
            }
        }

        /// <summary>
        /// Обучение сети одному образу
        /// </summary>
        /// <param name="sample">Образец для обучения с известным классом</param>
        /// <param name="acceptableError">Примемлемый уровень ошибки, при достижении которого надо остановить обучение</param>
        /// <param name="parallel">Распараллеливать ли пересчёт весов</param>
        /// <returns>Количество итераций для достижения заданного уровня ошибки</returns>
        public override int Train(Sample sample, double acceptableError, bool parallel)
        {
            if (sample == null)
                throw new ArgumentNullException(nameof(sample));

            var workspace = new Workspace(structure, layersCount);
            var previousWeightUpdates = CreateZeroLike(weights);
            var previousBiasUpdates = CreateZeroLike(biases);

            int iterations = 0;
            double error;
            do
            {
                workspace.Gradient.Clear();
                error = Backpropagate(sample, workspace);

                // Градиент по одному образу уже усреднён, поэтому масштаб равен единице
                ApplyGradients(workspace.Gradient, 1.0, previousWeightUpdates, previousBiasUpdates, parallel);
                ++iterations;
            }
            while (error > acceptableError && iterations < MaxTrainIterations);

            return iterations;
        }

        /// <summary>
        /// Обучение сети на основе датасета (мини-пакетный градиентный спуск)
        /// </summary>
        /// <param name="samplesSet">Обучающая выборка</param>
        /// <param name="epochsCount">Максимальное количество эпох обучения</param>
        /// <param name="acceptableError">Желаемый уровень ошибки</param>
        /// <param name="parallel">Распараллеливать ли обучение</param>
        /// <returns>Суммарная квадратичная ошибка сети, усреднённая по образам выборки</returns>
        public override double TrainOnDataSet(SamplesSet samplesSet, int epochsCount, double acceptableError,
            bool parallel)
        {
            if (samplesSet == null)
                throw new ArgumentNullException(nameof(samplesSet));
            if (epochsCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(epochsCount));

            int samplesCount = samplesSet.Count;
            if (samplesCount == 0)
                return 0.0;

            int batchSize = Math.Min(miniBatchSize, samplesCount);

            // У каждого потока собственные буферы активаций, дельт и градиентов,
            // поэтому потоки никогда не пишут в одну и ту же память
            int workersCount = parallel ? Math.Max(1, Math.Min(MaxParallelThreads, batchSize)) : 1;
            var workspaces = new Workspace[workersCount];
            for (int w = 0; w < workersCount; w++)
                workspaces[w] = new Workspace(structure, layersCount);

            var accumulatedGradient = new Gradient(structure, layersCount);
            var previousWeightUpdates = CreateZeroLike(weights);
            var previousBiasUpdates = CreateZeroLike(biases);

            double error = double.PositiveInfinity;
            int epoch = 0;

            stopWatch.Restart();
            OnTrainProgress(0.0, error, stopWatch.Elapsed);

            while (epoch < epochsCount && error > acceptableError)
            {
                ++epoch;
                double epochError = 0.0;

                for (int batchStart = 0; batchStart < samplesCount; batchStart += batchSize)
                {
                    int batchEnd = Math.Min(batchStart + batchSize, samplesCount);
                    int batchCount = batchEnd - batchStart;

                    accumulatedGradient.Clear();
                    epochError += RunBatch(samplesSet, batchStart, batchEnd, accumulatedGradient, workspaces,
                        parallel);

                    // Усредняем градиент по мини-выборке, чтобы шаг не зависел от её размера
                    ApplyGradients(accumulatedGradient, 1.0 / batchCount, previousWeightUpdates,
                        previousBiasUpdates, parallel);
                }

                // Ошибка на образ: сумма квадратов по выходам, усреднённая по выборке
                error = epochError / samplesCount;
                OnTrainProgress((double)epoch / epochsCount, error, stopWatch.Elapsed);
            }

            stopWatch.Stop();
            OnTrainProgress(1.0, error, stopWatch.Elapsed);

            return error;
        }

        /// <summary>
        /// Подсчёт результата работы сети на данном входе
        /// </summary>
        /// <param name="input">Входные данные для первого слоя</param>
        protected override double[] Compute(double[] input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));
            if (input.Length != structure[0])
                throw new ArgumentException(
                    $"На вход сети ожидалось {structure[0]} сигналов, получено {input.Length}", nameof(input));

            double[][] activations = CreateActivations();
            double[] firstLayer = activations[0];
            for (int j = 0; j < input.Length; j++)
                firstLayer[j] = NormalizeSensor(input[j]);

            for (int l = 0; l < layersCount; l++)
                ForwardLayer(l, activations[l], activations[l + 1]);

            return activations[layersCount];
        }

        /// <summary>
        /// Прямой проход по одному слою: выход слоя l + 1 по активациям слоя l
        /// </summary>
        private void ForwardLayer(int layer, double[] layerInput, double[] layerOutput)
        {
            double[,] layerWeights = weights[layer];
            double[] layerBiases = biases[layer];
            int neuronsCount = layerOutput.Length;
            int inputsCount = layerInput.Length;

            // Скрытые слои — гиперболический тангенс (центрированные активации), выходной — сигмоида
            bool isOutputLayer = layer == layersCount - 1;

            for (int i = 0; i < neuronsCount; i++)
            {
                double sum = layerBiases[i];
                for (int j = 0; j < inputsCount; j++)
                    sum += layerWeights[i, j] * layerInput[j];
                layerOutput[i] = isOutputLayer ? Sigmoid(sum) : Math.Tanh(sum);
            }
        }

        /// <summary>
        /// Обратный проход по одному образу: накапливает градиент в буфере workspace
        /// </summary>
        /// <returns>Суммарная квадратичная ошибка сети на данном образе</returns>
        private double Backpropagate(Sample sample, Workspace workspace)
        {
            double[] input = sample.input;
            if (input.Length != structure[0])
                throw new ArgumentException(
                    $"На вход сети ожидалось {structure[0]} сигналов, получено {input.Length}", nameof(sample));

            // Прямой проход
            double[] firstLayer = workspace.Activations[0];
            for (int j = 0; j < input.Length; j++)
                firstLayer[j] = NormalizeSensor(input[j]);

            for (int l = 0; l < layersCount; l++)
                ForwardLayer(l, workspace.Activations[l], workspace.Activations[l + 1]);

            double[] output = workspace.Activations[layersCount];
            int outputsCount = output.Length;
            bool hasTeacher = sample.actualClass != FigureType.Undef;
            int actualClass = (int)sample.actualClass;

            if (hasTeacher && (actualClass < 0 || actualClass >= outputsCount))
                throw new ArgumentException(
                    $"Класс образа {sample.actualClass} вне диапазона выходов сети (выходов: {outputsCount}). " +
                    "Пересоздайте сеть под текущее число классов.", nameof(sample));
            if (!hasTeacher && (sample.Output == null || sample.Output.Length != outputsCount))
                throw new ArgumentException(
                    $"Выходной вектор образа не соответствует числу выходов сети ({outputsCount}).", nameof(sample));

            // Ошибка выходного слоя. Если класс образа известен, цель берём по нему,
            // иначе - из вектора Output (он мог быть перезаписан результатом распознавания)
            double sampleError = 0.0;
            double[] outputDelta = workspace.Deltas[layersCount - 1];
            for (int i = 0; i < outputsCount; i++)
            {
                double target = hasTeacher ? (i == actualClass ? 1.0 : 0.0) : sample.Output[i];
                double difference = output[i] - target;
                sampleError += difference * difference;
                outputDelta[i] = difference * output[i] * (1.0 - output[i]);
            }

            // Обратный проход по скрытым слоям
            for (int l = layersCount - 2; l >= 0; --l)
            {
                double[,] nextWeights = weights[l + 1];
                double[] nextDelta = workspace.Deltas[l + 1];
                double[] activation = workspace.Activations[l + 1];
                double[] delta = workspace.Deltas[l];

                int nextCount = nextDelta.Length;
                int neuronsCount = delta.Length;

                for (int j = 0; j < neuronsCount; j++)
                {
                    double sum = 0.0;
                    for (int k = 0; k < nextCount; k++)
                        sum += nextWeights[k, j] * nextDelta[k];
                    // Производная гиперболического тангенса: 1 - tanh^2
                    delta[j] = sum * (1.0 - activation[j] * activation[j]);
                }
            }

            // Накопление градиентов весов и порогов
            for (int l = 0; l < layersCount; l++)
            {
                double[] delta = workspace.Deltas[l];
                double[] activation = workspace.Activations[l];
                double[,] weightGradient = workspace.Gradient.Weights[l];
                double[] biasGradient = workspace.Gradient.Biases[l];

                int neuronsCount = delta.Length;
                int inputsCount = activation.Length;

                for (int i = 0; i < neuronsCount; i++)
                {
                    double d = delta[i];
                    biasGradient[i] += d;
                    for (int j = 0; j < inputsCount; j++)
                        weightGradient[i, j] += d * activation[j];
                }
            }

            workspace.Gradient.Error += sampleError;
            return sampleError;
        }

        /// <summary>
        /// Обрабатывает диапазон образов [start, end) и добавляет их градиенты в общий накопитель.
        /// Каждый поток работает со своим workspace, поэтому общих записей во время счёта нет.
        /// </summary>
        /// <returns>Суммарная квадратичная ошибка по обработанным образам</returns>
        private double RunBatch(SamplesSet samplesSet, int start, int end, Gradient accumulatedGradient,
            Workspace[] workspaces, bool parallel)
        {
            int count = end - start;

            if (!parallel || count <= 1 || workspaces.Length == 1)
            {
                Workspace workspace = workspaces[0];
                workspace.Gradient.Clear();
                for (int i = start; i < end; i++)
                    Backpropagate(samplesSet[i], workspace);

                accumulatedGradient.Add(workspace.Gradient);
                return workspace.Gradient.Error;
            }

            int workersCount = Math.Min(workspaces.Length, count);
            var options = new ParallelOptions { MaxDegreeOfParallelism = workersCount };

            // Диапазон образов режется на непрерывные куски, по одному на поток
            Parallel.For(0, workersCount, options, worker =>
            {
                int from = start + count * worker / workersCount;
                int to = start + count * (worker + 1) / workersCount;

                Workspace workspace = workspaces[worker];
                workspace.Gradient.Clear();
                for (int i = from; i < to; i++)
                    Backpropagate(samplesSet[i], workspace);
            });

            // Сведение результатов выполняем последовательно, уже после завершения потоков
            double error = 0.0;
            for (int w = 0; w < workersCount; w++)
            {
                accumulatedGradient.Add(workspaces[w].Gradient);
                error += workspaces[w].Gradient.Error;
            }

            return error;
        }

        /// <summary>
        /// Применение накопленного градиента к весам (градиентный спуск с инерцией)
        /// </summary>
        private void ApplyGradients(Gradient gradient, double scale, double[][,] previousWeightUpdates,
            double[][] previousBiasUpdates, bool parallel)
        {
            for (int l = 0; l < layersCount; l++)
                UpdateLayer(l, gradient, scale, previousWeightUpdates[l], previousBiasUpdates[l], parallel);
        }

        /// <summary>
        /// Обновление весов и порогов одного слоя. При распараллеливании каждый поток
        /// обновляет только свои нейроны, так что гонок за данные не возникает
        /// </summary>
        private void UpdateLayer(int layer, Gradient gradient, double scale, double[,] previousWeightUpdates,
            double[] previousBiasUpdates, bool parallel)
        {
            double[,] layerWeights = weights[layer];
            double[] layerBiases = biases[layer];
            double[,] weightGradient = gradient.Weights[layer];
            double[] biasGradient = gradient.Biases[layer];

            int neuronsCount = layerWeights.GetLength(0);
            int inputsCount = layerWeights.GetLength(1);

            if (parallel && neuronsCount > 1 && MaxParallelThreads > 1)
            {
                var options = new ParallelOptions { MaxDegreeOfParallelism = MaxParallelThreads };
                Parallel.For(0, neuronsCount, options, i => UpdateNeuron(i, layerWeights, layerBiases,
                    weightGradient, biasGradient, previousWeightUpdates, previousBiasUpdates, scale, inputsCount));
                return;
            }

            for (int i = 0; i < neuronsCount; i++)
                UpdateNeuron(i, layerWeights, layerBiases, weightGradient, biasGradient, previousWeightUpdates,
                    previousBiasUpdates, scale, inputsCount);
        }

        private void UpdateNeuron(int neuron, double[,] layerWeights, double[] layerBiases,
            double[,] weightGradient, double[] biasGradient, double[,] previousWeightUpdates,
            double[] previousBiasUpdates, double scale, int inputsCount)
        {
            for (int j = 0; j < inputsCount; j++)
            {
                double update = momentum * previousWeightUpdates[neuron, j] -
                                learningRate * scale * weightGradient[neuron, j];
                previousWeightUpdates[neuron, j] = update;
                layerWeights[neuron, j] += update;
            }

            double biasUpdate = momentum * previousBiasUpdates[neuron] -
                                learningRate * scale * biasGradient[neuron];
            previousBiasUpdates[neuron] = biasUpdate;
            layerBiases[neuron] += biasUpdate;
        }

        private static double NormalizeSensor(double value)
        {
            double scaled = value * SensorScale;
            return scaled > 1.0 ? 1.0 : scaled;
        }

        private static double Sigmoid(double value)
        {
            return 1.0 / (1.0 + Math.Exp(-value));
        }

        private double[][] CreateActivations()
        {
            var activations = new double[layersCount + 1][];
            for (int l = 0; l <= layersCount; l++)
                activations[l] = new double[structure[l]];
            return activations;
        }

        private static double[][,] CreateZeroLike(double[][,] source)
        {
            var result = new double[source.Length][,];
            for (int l = 0; l < source.Length; l++)
                result[l] = new double[source[l].GetLength(0), source[l].GetLength(1)];
            return result;
        }

        private static double[][] CreateZeroLike(double[][] source)
        {
            var result = new double[source.Length][];
            for (int l = 0; l < source.Length; l++)
                result[l] = new double[source[l].Length];
            return result;
        }

        /// <summary>
        /// Рабочие буферы одного потока: активации, дельты и накопленный градиент
        /// </summary>
        private sealed class Workspace
        {
            public readonly double[][] Activations;
            public readonly double[][] Deltas;
            public readonly Gradient Gradient;

            public Workspace(int[] structure, int layersCount)
            {
                Activations = new double[layersCount + 1][];
                for (int l = 0; l <= layersCount; l++)
                    Activations[l] = new double[structure[l]];

                Deltas = new double[layersCount][];
                for (int l = 0; l < layersCount; l++)
                    Deltas[l] = new double[structure[l + 1]];

                Gradient = new Gradient(structure, layersCount);
            }
        }

        /// <summary>
        /// Накопитель градиентов и ошибки
        /// </summary>
        private sealed class Gradient
        {
            public readonly double[][,] Weights;
            public readonly double[][] Biases;
            public double Error;

            public Gradient(int[] structure, int layersCount)
            {
                Weights = new double[layersCount][,];
                Biases = new double[layersCount][];
                for (int l = 0; l < layersCount; l++)
                {
                    Weights[l] = new double[structure[l + 1], structure[l]];
                    Biases[l] = new double[structure[l + 1]];
                }
            }

            public void Clear()
            {
                Error = 0.0;
                for (int l = 0; l < Weights.Length; l++)
                {
                    Array.Clear(Weights[l], 0, Weights[l].Length);
                    Array.Clear(Biases[l], 0, Biases[l].Length);
                }
            }

            public void Add(Gradient other)
            {
                Error += other.Error;
                for (int l = 0; l < Weights.Length; l++)
                {
                    double[,] target = Weights[l];
                    double[,] source = other.Weights[l];
                    int neuronsCount = target.GetLength(0);
                    int inputsCount = target.GetLength(1);
                    for (int i = 0; i < neuronsCount; i++)
                        for (int j = 0; j < inputsCount; j++)
                            target[i, j] += source[i, j];

                    double[] targetBias = Biases[l];
                    double[] sourceBias = other.Biases[l];
                    for (int i = 0; i < targetBias.Length; i++)
                        targetBias[i] += sourceBias[i];
                }
            }
        }
    }
}
