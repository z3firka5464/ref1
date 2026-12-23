using System;

namespace Task_3_2
{
    /// <summary>
    /// Суммирует нечётные числа до ввода третьего чётного числа.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Управляет вводом чисел и выводит сумму нечётных.
        /// </summary>
        static void Main()
        {
            const int requiredEvenCount = 3;

            int evenCount = 0;
            int oddSum = 0;

            Console.WriteLine("Вводите целые числа. Ввод закончится после третьего чётного числа.");

            do
            {
                if (!TryReadNumber(out int number))
                {
                    Console.WriteLine("Ошибка ввода. Нужно ввести целое число типа int.");
                    return;
                }

                if (IsEven(number))
                {
                    evenCount++;
                }
                else
                {
                    if (!CanAdd(oddSum, number))
                    {
                        Console.WriteLine("Текущая сумма нечётных чисел выходит за пределы типа int.");
                        return;
                    }

                    oddSum += number;
                }
            }
            while (evenCount < requiredEvenCount);

            Console.WriteLine($"Сумма нечётных чисел = {oddSum}");
        }

        /// <summary>
        /// Считывает целое число с клавиатуры.
        /// </summary>
        /// <param name="number">Введённое число при успешном чтении.</param>
        /// <returns>Признак успешного ввода.</returns>
        static bool TryReadNumber(out int number)
        {
            Console.Write("Введите целое число = ");
            return int.TryParse(Console.ReadLine(), out number);
        }

        /// <summary>
        /// Проверяет, делится ли число на два без остатка.
        /// </summary>
        /// <param name="number">Проверяемое число.</param>
        /// <returns>Признак чётности числа.</returns>
        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        /// <summary>
        /// Проверяет, поместится ли результат сложения в тип int.
        /// </summary>
        /// <param name="sum">Текущая сумма.</param>
        /// <param name="number">Число, которое нужно прибавить.</param>
        /// <returns>Признак того, что сложение можно выполнить без переполнения.</returns>
        static bool CanAdd(int sum, int number)
        {
            if (number > 0)
            {
                return sum <= int.MaxValue - number;
            }

            return sum >= int.MinValue - number;
        }
    }
}