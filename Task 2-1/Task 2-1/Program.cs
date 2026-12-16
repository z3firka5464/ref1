using System;

namespace Task_2_1
{
    /// <summary>
    /// Выполняет вычисления для двух целых чисел в зависимости от их знаков.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Считывает два числа и выводит результат вычислений.
        /// </summary>
        static void Main()
        {
            if (TryGetNumber("Введите a = ", out int a)
                && TryGetNumber("Введите b = ", out int b))
            {
                PrintResult(a, b);
            }
            else
            {
                Console.WriteLine("Нужно ввести два целых числа типа int.");
            }
        }

        /// <summary>
        /// Считывает целое число с клавиатуры.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <param name="number">Введённое число.</param>
        /// <returns>Признак успешного чтения числа.</returns>
        static bool TryGetNumber(string message, out int number)
        {
            Console.Write(message);
            return int.TryParse(Console.ReadLine(), out number);
        }

        /// <summary>
        /// Выводит среднее геометрическое или сумму, разность и среднее арифметическое.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        static void PrintResult(int a, int b)
        {
            if ((a > 0 && b > 0) || (a < 0 && b < 0))
            {
                long product = (long)a * b;
                double geometricMean = Math.Sqrt(product);

                Console.WriteLine($"Среднее геометрическое = {geometricMean}");
            }
            else
            {
                long sum = (long)a + b;
                long difference = (long)a - b;
                double arithmeticMean = sum / 2.0;

                Console.WriteLine($"Сумма = {sum}");
                Console.WriteLine($"Разность = {difference}");
                Console.WriteLine($"Среднее арифметическое = {arithmeticMean}");
            }
        }
    }
}