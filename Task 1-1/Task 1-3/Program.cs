using System;

namespace Task_2_3
{
    /// <summary>
    /// Определяет номер числа, которое отличается от трёх остальных.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Считывает четыре числа и выводит номер отличающегося числа.
        /// </summary>
        static void Main()
        {
            if (!TryGetNumber("Введите a1 = ", out decimal a1)
                || !TryGetNumber("Введите a2 = ", out decimal a2)
                || !TryGetNumber("Введите a3 = ", out decimal a3)
                || !TryGetNumber("Введите a4 = ", out decimal a4))
            {
                Console.WriteLine("Нужно ввести четыре числа.");
                return;
            }

            int n = GetDifferentNumberIndex(a1, a2, a3, a4);

            if (n == 0)
            {
                Console.WriteLine("По условию три числа должны быть равны, а четвёртое — отличаться.");
            }
            else
            {
                Console.WriteLine($"n = {n}");
            }
        }

        /// <summary>
        /// Считывает число с клавиатуры.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <param name="number">Введённое число.</param>
        /// <returns>Признак успешного чтения числа.</returns>
        static bool TryGetNumber(string message, out decimal number)
        {
            Console.Write(message);
            return decimal.TryParse(Console.ReadLine(), out number);
        }

        /// <summary>
        /// Находит номер числа, отличающегося от трёх равных чисел.
        /// </summary>
        /// <param name="a1">Первое число.</param>
        /// <param name="a2">Второе число.</param>
        /// <param name="a3">Третье число.</param>
        /// <param name="a4">Четвёртое число.</param>
        /// <returns>Номер от 1 до 4 или 0 при нарушении условия.</returns>
        static int GetDifferentNumberIndex(decimal a1, decimal a2, decimal a3, decimal a4)
        {
            if (a1 == a2)
            {
                if (a3 == a1 && a4 != a1)
                {
                    return 4;
                }

                if (a4 == a1 && a3 != a1)
                {
                    return 3;
                }
            }
            else if (a3 == a4)
            {
                if (a3 == a1)
                {
                    return 2;
                }

                if (a3 == a2)
                {
                    return 1;
                }
            }

            return 0;
        }
    }
}