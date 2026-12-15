using System;
using System.Collections.Generic;

namespace AstroSymbols
{
    /// <summary>
    /// Классы образов – астрологические символы планет (10 классов).
    /// Порядок элементов совпадает с номером выхода нейросети.
    /// </summary>
    public static class Symbols
    {
        /// <summary>
        /// Количество распознаваемых классов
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
    }
}
