using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetwork1
{
    /// <summary>
    /// Тип фигуры
    /// </summary>
    public enum FigureType : byte { Triangle = 0, Rectangle, Circle, Sinusiod, Undef };
    
    public class GenerateImage
    {
        /// <summary>
        /// Бинарное представление образа
        /// </summary>
        public bool[,] img = new bool[200, 200];
        
        //  private int margin = 50;
        private readonly Random rand;

        /// <summary>
        /// Генератор с нефиксированным зерном: каждая выборка уникальна (обычный режим работы формы)
        /// </summary>
        public GenerateImage() : this(new Random())
        {
        }

        /// <summary>
        /// Генератор с фиксированным зерном: последовательность фигур воспроизводима,
        /// что необходимо для честного сравнения сетей на одинаковых выборках
        /// </summary>
        public GenerateImage(int seed) : this(new Random(seed))
        {
        }

        public GenerateImage(Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));
            rand = random;
        }

        private int figureCount = 4;
        private int figureCenterGitter = 50;
        private int figureSizeGitter = 50;
        private int figureSize = 100;
        
        /// <summary>
        /// Текущая сгенерированная фигура
        /// </summary>
        public FigureType currentFigure = FigureType.Undef;

        /// <summary>
        /// Количество классов генерируемых фигур (4 - максимум)
        /// </summary>
        public int FigureCount
        {
            get => figureCount;
            set
            {
                if (value < 1 || value > 4)
                    throw new ArgumentOutOfRangeException(nameof(FigureCount), "Количество классов должно быть от 1 до 4.");
                figureCount = value;
            }
        }

        /// <summary>
        /// Диапазон смещения центра окружности (допустимо от 0 до 72)
        /// </summary>
        public int FigureCenterGitter
        {
            get => figureCenterGitter;
            set
            {
                if (value < 0 || value > 72)
                    throw new ArgumentOutOfRangeException(nameof(FigureCenterGitter), "Разброс центра должен быть от 0 до 72.");
                figureCenterGitter = value;
            }
        }

        /// <summary>
        /// Диапазон разброса размера фигур (от 0 до 50, строго меньше FigureSize)
        /// </summary>
        public int FigureSizeGitter
        {
            get => figureSizeGitter;
            set
            {
                if (value < 0 || value > 50)
                    throw new ArgumentOutOfRangeException(nameof(FigureSizeGitter), "Разброс размера должен быть от 0 до 50.");
                if (value >= figureSize)
                    throw new ArgumentOutOfRangeException(nameof(FigureSizeGitter), "Разброс размера должен быть меньше размера фигуры.");
                figureSizeGitter = value;
            }
        }

        /// <summary>
        /// Базовый размер фигуры (от 1 до 151, строго больше FigureSizeGitter)
        /// </summary>
        public int FigureSize
        {
            get => figureSize;
            set
            {
                if (value < 1 || value > 151)
                    throw new ArgumentOutOfRangeException(nameof(FigureSize), "Размер фигуры должен быть от 1 до 151.");
                if (value <= figureSizeGitter)
                    throw new ArgumentOutOfRangeException(nameof(FigureSize), "Размер фигуры должен быть больше разброса размера.");
                figureSize = value;
            }
        }
        
        /// <summary>
        /// Очистка образа
        /// </summary>
        public void ClearImage()
        {
            for (int i = 0; i < 200; ++i)
                for (int j = 0; j < 200; ++j)
                    img[i, j] = false;
        }

        public Sample GenerateFigure()
        {
            generate_figure();
            return CreateSample(currentFigure);
        }

        /// <summary>
        /// Формирует образ по текущему бинарному изображению:
        /// 400 сенсоров - количество закрашенных пикселей в каждой строке и каждом столбце
        /// </summary>
        /// <param name="type">Класс фигуры, если он известен</param>
        public Sample CreateSample(FigureType type = FigureType.Undef)
        {
            double[] input = new double[400];

            for (int i = 0; i < 200; i++)
                for (int j = 0; j < 200; j++)
                    if (img[i, j])
                    { 
                        input[i] += 1;
                        input[200 + j] += 1;
                    }
            return new Sample(input, FigureCount, type);
        }

        private Point GetLeftUpperPoint()
        {
            int x = 100 - FigureSize / 2 + rand.Next(-FigureSizeGitter / 2, FigureSizeGitter / 2);
            int y = 100 - FigureSize / 2 + rand.Next(-FigureSizeGitter / 2, FigureSizeGitter / 2);
            return new Point(x,y);
        }

        private Point GetRightDownPoint()
        {
            int x = 100 + FigureSize / 2 + rand.Next(-FigureSizeGitter / 2, FigureSizeGitter / 2);
            int y = 100 + FigureSize / 2 + rand.Next(-FigureSizeGitter / 2, FigureSizeGitter / 2);
            return new Point(x, y);
        }

        private Point GetCenterPoint()
        {
            int x = 100 + rand.Next(-FigureCenterGitter / 2, FigureCenterGitter / 2);
            int y = 100 + rand.Next(-FigureCenterGitter / 2, FigureCenterGitter / 2);
            return new Point(x, y);
        }
       
        public void get_random_figure()
        {
            // generate_figure сам выбирает класс в диапазоне 0..FigureCount-1
            generate_figure();
        }

        private void Bresenham(int x, int y, int x2, int y2)
        {
            int w = x2 - x;
            int h = y2 - y;
            int dx1 = 0, dy1 = 0, dx2 = 0, dy2 = 0;
            if (w < 0) dx1 = -1; else if (w > 0) dx1 = 1;
            if (h < 0) dy1 = -1; else if (h > 0) dy1 = 1;
            if (w < 0) dx2 = -1; else if (w > 0) dx2 = 1;
            int longest = Math.Abs(w);
            int shortest = Math.Abs(h);

            if (!(longest > shortest))
            {
                longest = Math.Abs(h);
                shortest = Math.Abs(w);
                if (h < 0) dy2 = -1; else if (h > 0) dy2 = 1;
                dx2 = 0;
            }

            int numerator = longest >> 1;
            for (int i = 0; i <= longest; i++)
            {
                img[x, y] = true;
                numerator += shortest;
                if (!(numerator < longest))
                {
                    numerator -= longest;
                    x += dx1;
                    y += dy1;
                }
                else
                {
                    x += dx2;
                    y += dy2;
                }
            }
        }

        public bool create_triangle()
        {
            currentFigure = FigureType.Triangle;
            Point leftUpper = GetLeftUpperPoint();
            Point downLeft = GetRightDownPoint();
            // Вершина должна быть над серединой горизонтального основания,
            // иначе при смещении фигуры получается не треугольник, а «флажок»
            int centerX = (leftUpper.X + downLeft.X) / 2;


            Bresenham(leftUpper.X, downLeft.Y, centerX, leftUpper.Y);
            Bresenham(centerX, leftUpper.Y, downLeft.X, downLeft.Y);
            Bresenham(downLeft.X, downLeft.Y, leftUpper.X, downLeft.Y);

            return true;
        }

        public bool create_rectangle()
        {
            currentFigure = FigureType.Rectangle;

            Point leftUpper = GetLeftUpperPoint();
            Point downLeft = GetRightDownPoint();

            Bresenham(leftUpper.X, leftUpper.Y, downLeft.X, leftUpper.Y);
            Bresenham(downLeft.X, leftUpper.Y, downLeft.X, downLeft.Y);
            Bresenham(downLeft.X, downLeft.Y, leftUpper.X, downLeft.Y);
            Bresenham(leftUpper.X, downLeft.Y, leftUpper.X, leftUpper.Y);
            return true;
        }

        public bool create_circle()
        {
            currentFigure = FigureType.Circle;

            int radius = rand.Next(50, 65);
            Point center = GetCenterPoint();

            for (double t = 0; t < 2 * Math.PI; t += 0.01)
            {
                double x = center.X + radius * Math.Cos(t);
                double y = center.Y + radius * Math.Sin(t);
                img[(int)x, (int)y] = true;
            }
            return true;
        }

        public bool create_sin()
        {
            currentFigure = FigureType.Sinusiod;

            Point leftUpper = GetLeftUpperPoint();
            Point downLeft = GetRightDownPoint();

            int amp = (downLeft.Y - leftUpper.Y) / 2;
            int centerY = leftUpper.Y + amp;

            double sx = 0.25;
            for (double x = leftUpper.X; x <= downLeft.X; x += 0.05)
            {
                double y = Math.Round(centerY + amp * Math.Sin(sx * x));
                img[(int)x, (int)y] = true;
            }

            return true;
        }


        public void generate_figure(FigureType type = FigureType.Undef)
        {

            if (type == FigureType.Undef || (int)type >= FigureCount)
                type = (FigureType)rand.Next(FigureCount);
            ClearImage();
            switch (type)
            {
                case FigureType.Rectangle : create_rectangle(); break;
                case FigureType.Triangle  : create_triangle(); break;
                case FigureType.Circle    : create_circle(); break;
                case FigureType.Sinusiod  : create_sin(); break;

                default:
                    type = FigureType.Undef;
                    throw new Exception("WTF?!!! Не могу я создать такую фигуру!");
            }
        }

        /// <summary>
        /// Возвращает битовое изображение для вывода образа
        /// </summary>
        /// <returns></returns>
        public Bitmap GenBitmap()
        {
            Bitmap drawArea = new Bitmap(200, 200);
            for (int i = 0; i < 200; ++i)
                for (int j = 0; j < 200; ++j)
                    if (img[i, j])
                        drawArea.SetPixel(i, j, Color.Black);
            return drawArea;
        }
    }

}
