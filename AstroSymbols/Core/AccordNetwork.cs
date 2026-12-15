using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Accord.Neuro;
using Accord.Neuro.Learning;

namespace AstroSymbols
{
    /// <summary>
    /// Библиотечная реализация: нейронная сеть из Accord.NET с тем же числом слоёв,
    /// что и у «самописной» сети, обучение устойчивым обратным распространением (RPROP).
    /// </summary>
    public sealed class AccordNetwork : NetworkBase
    {
        private const int FileVersion = 1;

        private ActivationNetwork network;
        private ISupervisedLearning teacher;
        private bool? teacherParallel;

        public AccordNetwork(int[] structure) : base("Библиотечная сеть Accord.NET (RPROP)", structure)
        {
            Reset();
        }

        public override void Reset()
        {
            // Сеть той же структуры, что и самописная: сигмоида на всех слоях
            network = new ActivationNetwork(new SigmoidFunction(2.0), Structure[0],
                Structure.Skip(1).ToArray());

            // Встряска «мозгов» сети – рандомизация весов связей
            new NguyenWidrow(network).Randomize();

            teacher = null;
            teacherParallel = null;

            LastEpochError = double.NaN;
            BestEpochError = double.MaxValue;
            EpochsTrained = 0;
            TotalTrainMilliseconds = 0;
        }

        public override double TrainEpoch(IList<Sample> samples, bool parallel)
        {
            if (samples == null) throw new ArgumentNullException(nameof(samples));
            if (samples.Count == 0) return 0.0;

            // Обучатель создаётся один раз: он хранит состояние RPROP между эпохами
            if (teacher == null || teacherParallel != parallel)
            {
                teacher = MakeTeacher(parallel);
                teacherParallel = parallel;
            }

            int count = samples.Count;
            var inputs = new double[count][];
            var outputs = new double[count][];
            for (int i = 0; i < count; i++)
            {
                Sample sample = samples[i];
                var input = new double[sample.Input.Length];
                for (int j = 0; j < input.Length; j++)
                    input[j] = sample.Input[j];
                inputs[i] = input;
                outputs[i] = sample.Target(OutputsCount);
            }

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            // RunEpoch возвращает суммарную ошибку по выборке – приводим к ошибке на образ
            double error = teacher.RunEpoch(inputs, outputs) / count;
            stopwatch.Stop();

            TotalTrainMilliseconds += stopwatch.ElapsedMilliseconds;
            ++EpochsTrained;

            LastEpochError = error;
            if (error < BestEpochError) BestEpochError = error;
            return error;
        }

        private ISupervisedLearning MakeTeacher(bool parallel)
        {
            if (parallel)
                return new ParallelResilientBackpropagationLearning(network);
            return new ResilientBackpropagationLearning(network);
        }

        public override double[] Compute(float[] input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (input.Length != Structure[0])
                throw new ArgumentException(
                    $"На вход сети ожидалось {Structure[0]} сигналов, получено {input.Length}", nameof(input));

            var values = new double[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                double value = input[i];
                if (value < 0.0) value = 0.0;
                else if (value > 1.0) value = 1.0;
                values[i] = value;
            }

            return network.Compute(values);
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

                for (int l = 0; l < network.Layers.Length; l++)
                {
                    Layer layer = network.Layers[l];
                    for (int n = 0; n < layer.Neurons.Length; n++)
                    {
                        var neuron = (ActivationNeuron)layer.Neurons[n];
                        writer.Write(neuron.Threshold);
                        for (int w = 0; w < neuron.Weights.Length; w++)
                            writer.Write(neuron.Weights[w]);
                    }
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
                    throw new InvalidDataException($"Файл весов содержит {layers} слоёв, у сети {Structure.Length}");
                for (int i = 0; i < layers; i++)
                    if (structure[i] != Structure[i])
                        throw new InvalidDataException(
                            $"Структура в файле ({string.Join("–", structure)}) не совпадает со структурой сети ({StructureText})");

                for (int l = 0; l < network.Layers.Length; l++)
                {
                    Layer layer = network.Layers[l];
                    for (int n = 0; n < layer.Neurons.Length; n++)
                    {
                        var neuron = (ActivationNeuron)layer.Neurons[n];
                        neuron.Threshold = reader.ReadDouble();
                        for (int w = 0; w < neuron.Weights.Length; w++)
                            neuron.Weights[w] = reader.ReadDouble();
                    }
                }

                EpochsTrained = reader.ReadInt32();
            }
        }
    }
}
