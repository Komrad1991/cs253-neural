using System;

namespace NeuralNetwork1
{
    /// <summary>
    /// Человекочитаемые названия классов фигур: используются в интерфейсе и в отчётах,
    /// чтобы названия классов не расползались по коду копиями одного и того же switch.
    /// </summary>
    public static class FigureInfo
    {
        /// <summary>
        /// Русское название класса фигуры
        /// </summary>
        public static string Name(FigureType type)
        {
            switch (type)
            {
                case FigureType.Triangle: return "Треугольник";
                case FigureType.Rectangle: return "Прямоугольник";
                case FigureType.Circle: return "Окружность";
                case FigureType.Sinusiod: return "Синусоида";
                default: return "не определён";
            }
        }

        /// <summary>
        /// Короткое название класса – для узких колонок таблиц и подписей на графике
        /// </summary>
        public static string ShortName(FigureType type)
        {
            switch (type)
            {
                case FigureType.Triangle: return "треуг.";
                case FigureType.Rectangle: return "прямоуг.";
                case FigureType.Circle: return "окружн.";
                case FigureType.Sinusiod: return "синус.";
                default: return "не опр.";
            }
        }
    }
}
