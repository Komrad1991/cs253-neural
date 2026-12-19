using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace AstroSymbols
{
    /// <summary>
    /// «Самописная» реализация: многослойный персептрон (сенсорный слой, два скрытых слоя
    /// и выходной слой по числу классов), обучение методом обратного распространения ошибки
    /// с мини-пакетами и инерцией. Поддерживает переключаемое распараллеливание.
    /// </summary>
    public sealed class MlpNetwork : NetworkBase
    {
        private const int FileVersion = 1;

        private readonly int layersCount;
        private readonly double[][,] weights;
        private readonly double[][] biases;

        // Инерция должна жить между эпохами: если обнулять её на каждой эпохе,
        // шаг обучения «сбрасывается» и веса начинают колебаться вместо сходимости
        private readonly double[][,] previousWeightUpdates;
        private readonly double[][] previousBiasUpdates;

        private readonly Random random = new Random();
        private readonly Stopwatch stopwatch = new Stopwatch();

        public MlpNetwork(int[] structure) : base("Самописная сеть (обратное распространение)", structure)
        {
            layersCount = Structure.Length - 1;
            weights = new double[layersCount][,];
            biases = new double[layersCount][];
            previousWeightUpdates = new double[layersCount][,];
            previousBiasUpdates = new double[layersCount][];
            Allocate();
            Reset();
        }

        /// <summary>Скорость обучения</summary>
        public double LearningRate { get; set; } = 0.1;

        /// <summary>Коэффициент инерции</summary>
        public double Momentum { get; set; } = 0.9;

        /// <summary>Размер мини-пакета</summary>
        public int BatchSize { get; set; } = 16;

        private void Allocate()
        {
            for (int l = 0; l < layersCount; l++)
            {
                weights[l] = new double[Structure[l + 1], Structure[l]];
                biases[l] = new double[Structure[l + 1]];
                previousWeightUpdates[l] = new double[Structure[l + 1], Structure[l]];
                previousBiasUpdates[l] = new double[Structure[l + 1]];
            }
        }

        public override void Reset()
        {
            for (int l = 0; l < layersCount; l++)
            {
                int inputsCount = Structure[l];
                int neuronsCount = Structure[l + 1];

                // Инициализация по Ксавье: разброс весов согласован с числом входов и выходов слоя
                double limit = Math.Sqrt(6.0 / (inputsCount + neuronsCount));
                for (int i = 0; i < neuronsCount; i++)
                {
                    for (int j = 0; j < inputsCount; j++)
                    {
                        weights[l][i, j] = (random.NextDouble() * 2.0 - 1.0) * limit;
                        previousWeightUpdates[l][i, j] = 0.0;
                    }
                    biases[l][i] = 0.0;
                    previousBiasUpdates[l][i] = 0.0;
                }
            }

            LastEpochError = double.NaN;
            BestEpochError = double.MaxValue;
            EpochsTrained = 0;
            TotalTrainMilliseconds = 0;
        }

        public override double TrainEpoch(IList<Sample> samples, bool parallel)
        {
            if (samples == null) throw new ArgumentNullException(nameof(samples));
            if (samples.Count == 0) return 0.0;

            int batchSize = Math.Max(1, Math.Min(BatchSize, samples.Count));
            int workersCount = EffectiveThreads(parallel, batchSize);

            // У каждого потока собственные буферы активаций, дельт и градиентов,
            // поэтому потоки никогда не пишут в одну и ту же память
            var workspaces = new Workspace[workersCount];
            for (int w = 0; w < workspaces.Length; w++)
                workspaces[w] = new Workspace(Structure, layersCount);

            var accumulated = new Gradient(Structure, layersCount);

            // Перемешивание образов на каждой эпохе – иначе порядок классов начнёт влиять на веса
            int count = samples.Count;
            var order = new int[count];
            for (int i = 0; i < count; i++) order[i] = i;
            for (int i = count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int temp = order[i];
                order[i] = order[j];
                order[j] = temp;
            }

            stopwatch.Restart();
            double error = 0.0;

            for (int start = 0; start < count; start += batchSize)
            {
                int end = Math.Min(start + batchSize, count);
                accumulated.Clear();
                error += RunBatch(samples, order, start, end, accumulated, workspaces, parallel);
                ApplyGradients(accumulated, 1.0 / (end - start), previousWeightUpdates, previousBiasUpdates,
                    parallel);
            }

            stopwatch.Stop();
            TotalTrainMilliseconds += stopwatch.ElapsedMilliseconds;
            ++EpochsTrained;

            LastEpochError = error / count;
            if (LastEpochError < BestEpochError) BestEpochError = LastEpochError;
            return LastEpochError;
        }

        public override double[] Compute(float[] input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (input.Length != Structure[0])
                throw new ArgumentException(
                    $"На вход сети ожидалось {Structure[0]} сигналов, получено {input.Length}", nameof(input));

            double[][] activations = CreateActivations();
            double[] first = activations[0];
            for (int j = 0; j < input.Length; j++)
                first[j] = Clamp(input[j]);

            for (int l = 0; l < layersCount; l++)
                ForwardLayer(l, activations[l], activations[l + 1]);

            return activations[layersCount];
        }

        /// <summary>
        /// Прямой проход по одному слою: скрытые слои – гиперболический тангенс, выходной – сигмоида
        /// </summary>
        private void ForwardLayer(int layer, double[] layerInput, double[] layerOutput)
        {
            double[,] layerWeights = weights[layer];
            double[] layerBiases = biases[layer];
            int neuronsCount = layerOutput.Length;
            int inputsCount = layerInput.Length;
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
        /// Обратный проход по одному образу: накапливает градиент в буфере потока
        /// </summary>
        /// <returns>Суммарная квадратичная ошибка сети на данном образе</returns>
        private double Backpropagate(Sample sample, Workspace workspace)
        {
            float[] input = sample.Input;
            double[] first = workspace.Activations[0];
            for (int j = 0; j < input.Length; j++)
                first[j] = Clamp(input[j]);

            for (int l = 0; l < layersCount; l++)
                ForwardLayer(l, workspace.Activations[l], workspace.Activations[l + 1]);

            double[] output = workspace.Activations[layersCount];
            int outputsCount = output.Length;
            int actualClass = sample.Output;

            double sampleError = 0.0;
            double[] outputDelta = workspace.Deltas[layersCount - 1];
            for (int i = 0; i < outputsCount; i++)
            {
                double target = i == actualClass ? 1.0 : 0.0;
                double difference = output[i] - target;
                sampleError += difference * difference;
                outputDelta[i] = difference * output[i] * (1.0 - output[i]);
            }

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
        /// Обрабатывает диапазон образов [start, end) и добавляет их градиенты в общий накопитель
        /// </summary>
        private double RunBatch(IList<Sample> samples, int[] order, int start, int end, Gradient accumulated,
            Workspace[] workspaces, bool parallel)
        {
            int count = end - start;

            if (!parallel || count <= 1 || workspaces.Length == 1)
            {
                Workspace workspace = workspaces[0];
                workspace.Gradient.Clear();
                for (int i = start; i < end; i++)
                    Backpropagate(samples[order[i]], workspace);

                accumulated.Add(workspace.Gradient);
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
                    Backpropagate(samples[order[i]], workspace);
            });

            // Сведение результатов выполняем последовательно, уже после завершения потоков
            double error = 0.0;
            for (int w = 0; w < workersCount; w++)
            {
                accumulated.Add(workspaces[w].Gradient);
                error += workspaces[w].Gradient.Error;
            }

            return error;
        }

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
                double update = Momentum * previousWeightUpdates[neuron, j] -
                                LearningRate * scale * weightGradient[neuron, j];
                previousWeightUpdates[neuron, j] = update;
                layerWeights[neuron, j] += update;
            }

            double biasUpdate = Momentum * previousBiasUpdates[neuron] -
                                LearningRate * scale * biasGradient[neuron];
            previousBiasUpdates[neuron] = biasUpdate;
            layerBiases[neuron] += biasUpdate;
        }

        private static double Clamp(double value)
        {
            if (value < 0.0) return 0.0;
            if (value > 1.0) return 1.0;
            return value;
        }

        private static double Sigmoid(double value)
        {
            return 1.0 / (1.0 + Math.Exp(-value));
        }

        private double[][] CreateActivations()
        {
            var activations = new double[layersCount + 1][];
            for (int l = 0; l <= layersCount; l++)
                activations[l] = new double[Structure[l]];
            return activations;
        }

        public override void Save(string path)
        {
            using (var stream = File.Create(path))
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(FileVersion);
                writer.Write(Structure.Length);
                for (int i = 0; i < Structure.Length; i++)
                    writer.Write(Structure[i]);
                for (int l = 0; l < layersCount; l++)
                {
                    for (int i = 0; i < weights[l].GetLength(0); i++)
                        for (int j = 0; j < weights[l].GetLength(1); j++)
                            writer.Write(weights[l][i, j]);
                    for (int i = 0; i < biases[l].Length; i++)
                        writer.Write(biases[l][i]);
                }
                writer.Write(EpochsTrained);
            }
        }

        public override void Load(string path)
        {
            using (var stream = File.OpenRead(path))
            using (var reader = new BinaryReader(stream))
            {
                int version = reader.ReadInt32();
                if (version != FileVersion)
                    throw new InvalidDataException($"Неизвестная версия файла весов: {version}");

                int layers = reader.ReadInt32();
                var structure = new int[layers];
                for (int i = 0; i < layers; i++)
                    structure[i] = reader.ReadInt32();

                if (layers != Structure.Length)
                    throw new InvalidDataException(
                        $"Файл весов содержит {layers} слоёв, у сети {Structure.Length}");
                for (int i = 0; i < layers; i++)
                    if (structure[i] != Structure[i])
                        throw new InvalidDataException(
                            $"Структура в файле ({string.Join("–", structure)}) не совпадает со структурой сети ({StructureText})");

                for (int l = 0; l < layersCount; l++)
                {
                    for (int i = 0; i < weights[l].GetLength(0); i++)
                        for (int j = 0; j < weights[l].GetLength(1); j++)
                            weights[l][i, j] = reader.ReadDouble();
                    for (int i = 0; i < biases[l].Length; i++)
                        biases[l][i] = reader.ReadDouble();
                }
                EpochsTrained = reader.ReadInt32();
            }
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
