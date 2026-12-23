using System;

namespace Task_3_3
{
    /// <summary>
    /// Выводит таблицу значений синуса на отрезке от 0 до пи.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Задаёт границы отрезка и шаг табулирования.
        /// </summary>
        static void Main()
        {
            Console.WriteLine("Таблица значений y = sin(x). Аргумент задан в радианах.");
            PrintTable(0, Math.PI, Math.PI / 10);
        }

        /// <summary>
        /// Выводит таблицу значений функции на заданном отрезке.
        /// </summary>
        /// <param name="start">Начало отрезка.</param>
        /// <param name="end">Конец отрезка.</param>
        /// <param name="step">Положительный шаг между точками.</param>
        static void PrintTable(double start, double end, double step)
        {
            int stepCount = (int)((end - start) / step);

            Console.WriteLine($"{"x",10} {"y",10}");

            for (int i = 0; i <= stepCount; i++)
            {
                double x = start + i * step;
                double y = GetResult(x);

                Console.WriteLine($"{x,10:F5} {y,10:F5}");
            }
        }

        /// <summary>
        /// Вычисляет значение функции для заданного аргумента.
        /// </summary>
        /// <param name="x">Угол в радианах.</param>
        /// <returns>Синус угла.</returns>
        static double GetResult(double x)
        {
            return Math.Sin(x);
        }
    }
}