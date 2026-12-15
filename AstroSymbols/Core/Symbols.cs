using System;
using System.Collections.Generic;

namespace AstroSymbols
{
    /// <summary>
    /// Классы образов – астрологические символы планет (10 классов).
    /// Набор классов переключается: сеть учится только на включённых символах,
    /// выходной слой содержит ровно столько нейронов, сколько классов включено.
    /// Номер выхода сети – позиция класса в списке включённых (см. OutputOf/SymbolOf).
    /// </summary>
    public static class Symbols
    {
        /// <summary>
        /// Полное количество классов (не зависит от того, какие включены)
        /// </summary>
        public const int Count = 10;

        /// <summary>
        /// Названия классов (индекс = номер выхода сети)
        /// </summary>
        public static readonly string[] Names =
        {
            "Солнце", "Луна", "Меркурий", "Венера", "Марс",
            "Юпитер", "Сатурн", "Уран", "Нептун", "Плутон"
        };

        /// <summary>
        /// Символы Юникода для подписей (только для оформления интерфейса)
        /// </summary>
        public static readonly string[] Signs =
        {
            "\u2609", "\u263D", "\u263F", "\u2640", "\u2642",
            "\u2643", "\u2644", "\u2645", "\u2646", "\u2647"
        };

        /// <summary>
        /// Подпись класса для интерфейса и отчётов
        /// </summary>
        public static string Name(int index)
        {
            if (index < 0 || index >= Count) return "не определён";
            return Names[index];
        }

        /// <summary>
        /// Список названий для выпадающих списков
        /// </summary>
        public static List<string> NamesList()
        {
            var result = new List<string>(Count);
            for (int i = 0; i < Count; i++)
                result.Add($"{i}: {Names[i]}");
            return result;
        }

        #region Переключаемый набор классов

        private static readonly bool[] enabled = CreateAllEnabled();

        private static bool[] CreateAllEnabled()
        {
            var flags = new bool[Count];
            for (int i = 0; i < Count; i++) flags[i] = true;
            return flags;
        }

        /// <summary>
        /// Включён ли класс в обучение и распознавание
        /// </summary>
        public static bool IsEnabled(int symbol)
        {
            return symbol >= 0 && symbol < Count && enabled[symbol];
        }

        /// <summary>
        /// Включить или выключить класс. Последний включённый класс выключить нельзя:
        /// сети нужен хотя бы один выход.
        /// </summary>
        public static bool SetEnabled(int symbol, bool value)
        {
            if (symbol < 0 || symbol >= Count) return false;
            if (enabled[symbol] == value) return true;
            if (!value && ActiveCount <= 1) return false;
            enabled[symbol] = value;
            return true;
        }

        /// <summary>
        /// Включить все классы
        /// </summary>
        public static void EnableAll()
        {
            for (int i = 0; i < Count; i++) enabled[i] = true;
        }

        /// <summary>
        /// Инвертировать набор классов (последний включённый остаётся включённым)
        /// </summary>
        public static void Invert()
        {
            for (int i = 0; i < Count; i++) enabled[i] = !enabled[i];
            if (ActiveCount == 0) enabled[0] = true;
        }

        /// <summary>
        /// Сколько классов включено – это число выходов сети
        /// </summary>
        public static int ActiveCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Count; i++)
                    if (enabled[i]) ++count;
                return count;
            }
        }

        /// <summary>
        /// Номера включённых классов по порядку – индекс массива равен номеру выхода сети
        /// </summary>
        public static int[] ActiveIndices()
        {
            var result = new List<int>(Count);
            for (int i = 0; i < Count; i++)
                if (enabled[i]) result.Add(i);
            return result.ToArray();
        }

        /// <summary>
        /// Номер выхода сети для класса; -1, если класс выключен
        /// </summary>
        public static int OutputOf(int symbol)
        {
            if (symbol < 0 || symbol >= Count || !enabled[symbol]) return -1;
            int output = 0;
            for (int i = 0; i < symbol; i++)
                if (enabled[i]) ++output;
            return output;
        }

        /// <summary>
        /// Класс по номеру выхода сети; -1, если выход вне диапазона
        /// </summary>
        public static int SymbolOf(int output)
        {
            if (output < 0) return -1;
            int index = 0;
            for (int i = 0; i < Count; i++)
            {
                if (!enabled[i]) continue;
                if (index == output) return i;
                ++index;
            }
            return -1;
        }

        /// <summary>
        /// Подпись класса по номеру выхода сети
        /// </summary>
        public static string ActiveName(int output)
        {
            return Name(SymbolOf(output));
        }

        /// <summary>
        /// Символ Юникода по номеру выхода сети
        /// </summary>
        public static string ActiveSign(int output)
        {
            int symbol = SymbolOf(output);
            return symbol < 0 ? "?" : Signs[symbol];
        }

        /// <summary>
        /// Список подписей включённых классов для интерфейса
        /// </summary>
        public static List<string> ActiveNamesList()
        {
            var result = new List<string>(Count);
            for (int i = 0; i < Count; i++)
                if (enabled[i]) result.Add($"{i}: {Names[i]}");
            return result;
        }

        #endregion
    }
}
