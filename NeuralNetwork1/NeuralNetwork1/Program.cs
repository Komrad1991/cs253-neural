using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace NeuralNetwork1
{
    static class Program
    {
        /// <summary>
        /// Список доступных нейросетей: имя для интерфейса и фабрика сетей с заданной структурой.
        /// </summary>
        private static Dictionary<string, Func<int[], BaseNetwork>> CreateNetworksFabric()
        {
            return new Dictionary<string, Func<int[], BaseNetwork>>
            {
                // Тут можно добавить свои нейросети
                {"Accord.Net Perseptron", structure => new AccordNet(structure)},
                {"Студентческий персептрон", structure => new StudentNetwork(structure)},
            };
        }

        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Dictionary<string, Func<int[], BaseNetwork>> networksFabric = CreateNetworksFabric();

            // Режим без интерфейса: прогон сетей по плану и запись результатов в CSV.
            // Включается любым ключом вида --plan/--out/--experiments/--help.
            if (IsConsoleMode(args))
            {
                Environment.ExitCode = ExperimentConsole.Run(args, networksFabric);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NeuralNetworksStand(networksFabric));
        }

        private static bool IsConsoleMode(string[] args)
        {
            if (args == null)
                return false;
            foreach (string arg in args)
                if (!string.IsNullOrEmpty(arg) && arg.StartsWith("--", StringComparison.Ordinal))
                    return true;
            return false;
        }
    }
}
