using System;

namespace Task_3_2
{
    /// <summary>
    /// Суммирует нечётные числа до ввода третьего чётного числа.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Запускает ввод чисел и выводит сумму нечётных.
        /// </summary>
        static void Main()
        {
            Console.WriteLine("Вводите целые числа. Ввод закончится после третьего чётного числа.");

            if (TryGetOddSum(out long oddSum))
            {
                Console.WriteLine($"Сумма нечётных чисел = {oddSum}");
            }
        }

        /// <summary>
        /// Считывает числа и суммирует нечётные до третьего чётного числа.
        /// </summary>
        /// <param name="oddSum">Сумма нечётных чисел.</param>
        /// <returns>Признак успешного завершения ввода.</returns>
        static bool TryGetOddSum(out long oddSum)
        {
            const int requiredEvenCount = 3;

            int evenCount = 0;
            oddSum = 0;

            do
            {
                Console.Write("Введите целое число = ");

                if (!int.TryParse(Console.ReadLine(), out int number))
                {
                    Console.WriteLine("Ошибка ввода. Нужно ввести целое число типа int.");
                    return false;
                }

                if (number % 3 == 0)
                {
                    evenCount++;
                }
                else
                {
                    oddSum += number;
                }
            }
            while (evenCount < requiredEvenCount);

            return true;
        }
    }
}