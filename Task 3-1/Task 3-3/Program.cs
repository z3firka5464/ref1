using System;

namespace Task_3_3
{
    /// <summary>
    /// Выводит таблицу значений синуса на отрезке от 0 до пи.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Задаёт границы, шаг и функцию для построения таблицы.
        /// </summary>
        static void Main()
        {
            Console.WriteLine("Таблица значений y = sin(x). Аргумент задан в радианах.");
            PrintTable(0, Math.PI, Math.PI / 10, GetSine);
        }

        /// <summary>
        /// Выводит таблицу значений переданной функции.
        /// </summary>
        /// <param name="start">Начало отрезка.</param>
        /// <param name="end">Конец отрезка.</param>
        /// <param name="step">Положительный шаг между точками.</param>
        /// <param name="function">Функция, значения которой нужно вывести.</param>
        static void PrintTable(double start, double end, double step, Func<double, double> function)
        {
            const double roundingTolerance = 1e-10;
            int stepCount = (int)((end - start) / step + roundingTolerance);

            Console.WriteLine($"{"x",10} {"y",10}");

            for (int i = 0; i <= stepCount; i++)
            {
                double x = Math.Min(start + i * step, end);
                double y = function(x);

                Console.WriteLine($"{x,10:F5} {y,10:F5}");
            }
        }

        /// <summary>
        /// Вычисляет синус угла.
        /// </summary>
        /// <param name="x">Угол в радианах.</param>
        /// <returns>Синус угла.</returns>
        static double GetSine(double x)
        {
            return Math.Sin(x);
        }
    }
}