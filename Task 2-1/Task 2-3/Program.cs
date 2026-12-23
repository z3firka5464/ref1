using System;

namespace Task_2_3
{
    /// <summary>
    /// Определяет номер числа, которое отличается от трёх остальных.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Считывает четыре целых числа, проверяет условие и выводит результат.
        /// </summary>
        static void Main()
        {
            Console.WriteLine("Введите четыре целых числа, каждое с новой строки.");

            if (!int.TryParse(Console.ReadLine(), out int firstNumber)
                || !int.TryParse(Console.ReadLine(), out int secondNumber)
                || !int.TryParse(Console.ReadLine(), out int thirdNumber)
                || !int.TryParse(Console.ReadLine(), out int fourthNumber))
            {
                Console.WriteLine("Ошибка ввода. Нужно ввести четыре целых числа.");
                return;
            }

            if (!HasExactlyOneDifferentNumber(firstNumber, secondNumber, thirdNumber, fourthNumber))
            {
                Console.WriteLine("Три числа должны быть равны, а четвёртое должно отличаться.");
                return;
            }

            int differentNumberPosition = GetDifferentNumberPosition(
                firstNumber, secondNumber, thirdNumber, fourthNumber);

            Console.WriteLine($"n = {differentNumberPosition}");
        }

        /// <summary>
        /// Проверяет, что ровно три числа равны между собой.
        /// </summary>
        /// <param name="firstNumber">Первое число.</param>
        /// <param name="secondNumber">Второе число.</param>
        /// <param name="thirdNumber">Третье число.</param>
        /// <param name="fourthNumber">Четвёртое число.</param>
        /// <returns>Признак выполнения условия задачи.</returns>
        static bool HasExactlyOneDifferentNumber(
            int firstNumber, int secondNumber, int thirdNumber, int fourthNumber)
        {
            if (firstNumber == secondNumber)
            {
                return (thirdNumber == firstNumber && fourthNumber != firstNumber)
                    || (fourthNumber == firstNumber && thirdNumber != firstNumber);
            }

            return thirdNumber == fourthNumber
                && (thirdNumber == firstNumber || thirdNumber == secondNumber);
        }

        /// <summary>
        /// Определяет номер отличающегося числа после проверки условия.
        /// </summary>
        /// <param name="firstNumber">Первое число.</param>
        /// <param name="secondNumber">Второе число.</param>
        /// <param name="thirdNumber">Третье число.</param>
        /// <param name="fourthNumber">Четвёртое число.</param>
        /// <returns>Номер отличающегося числа от 1 до 4.</returns>
        static int GetDifferentNumberPosition(
            int firstNumber, int secondNumber, int thirdNumber, int fourthNumber)
        {
            if (secondNumber == thirdNumber && thirdNumber == fourthNumber
                && firstNumber != secondNumber)
            {
                return 1;
            }

            if (firstNumber == thirdNumber && thirdNumber == fourthNumber
                && secondNumber != firstNumber)
            {
                return 2;
            }

            if (firstNumber == secondNumber && secondNumber == fourthNumber
                && thirdNumber != firstNumber)
            {
                return 3;
            }

            return 4;
        }
    }
}