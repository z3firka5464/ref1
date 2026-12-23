using System;

namespace Task_3_1
{
    /// <summary>
    /// Выводит таблицу значений функции из варианта 14.
    /// </summary>
    internal static class Program
    {
        private const double A = 2.0;
        private const double B = 1.0;
        private const double C = 3.0;
        private const double ZeroTolerance = 1e-12;

        /// <summary>
        /// Считывает границы отрезка и шаг, затем выводит таблицу.
        /// </summary>
        static void Main()
        {
            if (!TryGetNumber("Введите левую границу = ", out double left)
                || !TryGetNumber("Введите правую границу = ", out double right)
                || !TryGetNumber("Введите шаг = ", out double step))
            {
                Console.WriteLine("Нужно ввести конечные действительные числа.");
                return;
            }

            if (left >= right || step <= 0)
            {
                Console.WriteLine("Левая граница должна быть меньше правой, а шаг — больше нуля.");
                return;
            }

            PrintTable(left, right, step);
        }

        /// <summary>
        /// Считывает конечное действительное число.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <param name="number">Введённое число.</param>
        /// <returns>Признак успешного ввода.</returns>
        static bool TryGetNumber(string message, out double number)
        {
            Console.Write(message);
            return double.TryParse(Console.ReadLine(), out number)
                && double.IsFinite(number);
        }

        /// <summary>
        /// Выводит значения функции в точках отрезка.
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <param name="step">Шаг между точками.</param>
        static void PrintTable(double left, double right, double step)
        {
            double x = left;
            long pointNumber = 0;
            double endTolerance = Math.Min(step * 1e-6,
                ZeroTolerance * Math.Max(1.0, Math.Abs(right)));

            Console.WriteLine($"{"x",18} {"y",18}");

            while (x <= right)
            {
                if (!IsDefined(x))
                {
                    Console.WriteLine($"{x,18:G10} {"Нет значения",18}");
                }
                else
                {
                    double y = GetResult(x);

                    if (double.IsFinite(y))
                    {
                        Console.WriteLine($"{x,18:G10} {y,18:G10}");
                    }
                    else
                    {
                        Console.WriteLine($"{x,18:G10} {"Переполнение",18}");
                    }
                }

                if (x == right)
                {
                    break;
                }

                pointNumber++;
                double nextX = left + pointNumber * step;

                if (Math.Abs(nextX - right) <= endTolerance)
                {
                    nextX = right;
                }

                if (nextX <= x)
                {
                    Console.WriteLine("Шаг слишком мал для перехода к следующей точке.");
                    break;
                }

                x = nextX;
            }
        }

        /// <summary>
        /// Проверяет подкоренное выражение, знаменатель и существование тангенса.
        /// </summary>
        /// <param name="x">Аргумент функции в радианах.</param>
        /// <returns>Признак того, что функция определена.</returns>
        static bool IsDefined(double x)
        {
            double absoluteX = Math.Abs(x);

            return (absoluteX == 0 || absoluteX >= B)
                && Math.Abs(x * x - A) > ZeroTolerance
                && Math.Abs(Math.Cos(x / 3.0)) > ZeroTolerance;
        }

        /// <summary>
        /// Вычисляет значение функции в допустимой точке.
        /// </summary>
        /// <param name="x">Аргумент функции в радианах.</param>
        /// <returns>Значение функции.</returns>
        static double GetResult(double x)
        {
            double xSquared = x * x;
            double radicand = xSquared - B * Math.Abs(x);
            double denominator = xSquared - A;

            return 3.0 / 4.0 * A * Math.Sqrt(radicand)
                + C * Math.Tan(x / 3.0) / denominator;
        }
    }
}