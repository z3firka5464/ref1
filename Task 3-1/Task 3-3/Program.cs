using System;

namespace Task_3_3
{
    /// <summary>
    /// Выводит таблицу значений синуса на отрезке от 0 до пи.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Выводит пояснение и запускает построение таблицы.
        /// </summary>
        static void Main()
        {
            Console.WriteLine("Таблица значений y = sin(x) с шагом пи / 10.");
            PrintTable();
        }

        /// <summary>
        /// Выводит 11 значений синуса, включая обе границы отрезка.
        /// </summary>
        static void PrintTable()
        {
            const int stepCount = 10;
            double step = Math.PI / stepCount;

            Console.WriteLine($"{"x (рад)",10} {"y",10}");

            for (int i = 0; i <= stepCount; i++)
            {
                double x = i * step;
                double y = Math.Sin(x);

                Console.WriteLine($"{x,10:F5} {y,10:F5}");
            }
        }
    }
}