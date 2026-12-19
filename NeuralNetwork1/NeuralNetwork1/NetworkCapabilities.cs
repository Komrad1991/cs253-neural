using System;
using System.Collections.Generic;

namespace NeuralNetwork1
{
    /// <summary>
    /// Определяет, какие зарегистрированные сети умеют настраивать гиперпараметры обучения.
    /// Для этого каждая фабрика один раз вызывается с крошечной структурой: создание
    /// сети из 400 входов и 4 выходов практически ничего не стоит.
    /// </summary>
    public static class NetworkCapabilities
    {
        public static Dictionary<string, bool> Probe(
            IEnumerable<string> networkNames,
            Dictionary<string, Func<int[], BaseNetwork>> networksFabric)
        {
            var result = new Dictionary<string, bool>(StringComparer.Ordinal);
            if (networkNames == null || networksFabric == null)
                return result;

            var probeStructure = new[] { ExperimentPlan.SensorCount, ExperimentPlan.MaxClasses };
            foreach (string name in networkNames)
            {
                bool supported = false;
                Func<int[], BaseNetwork> factory;
                if (networksFabric.TryGetValue(name, out factory))
                {
                    try
                    {
                        supported = factory((int[]) probeStructure.Clone()) is INetworkTuning;
                    }
                    catch (Exception)
                    {
                        // Если сеть не создаётся, эксперимент всё равно покажет это ошибкой прогона.
                        supported = false;
                    }
                }

                result[name] = supported;
            }

            return result;
        }
    }
}
