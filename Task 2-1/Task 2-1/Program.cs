using System;

namespace Task_2_1
{
    /// <summary>
    /// Варианты вычислений для двух целых чисел.
    /// </summary>
    internal enum CalculationType
    {
        /// <summary>
        /// Вариант не выбран.
        /// </summary>
        None = 0,

        /// <summary>
        /// Сумма, разность и среднее арифметическое.
        /// </summary>
        Arithmetic = 1,

        /// <summary>
        /// Среднее геометрическое.
        /// </summary>
        GeometricMean = 2
    }

    /// <summary>
    /// Выполняет выбранные вычисления для двух целых чисел.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Считывает два числа, запрашивает режим и выводит результат.
        /// </summary>
        static void Main()
        {
            if (!TryGetNumber("Введите a = ", out int a)
                || !TryGetNumber("Введите b = ", out int b))
            {
                Console.WriteLine("Нужно ввести два целых числа типа int.");
                return;
            }

            CalculationType calculationType = GetCalculationType();

            if (calculationType != CalculationType.None)
            {
                PrintResult(a, b, calculationType);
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
        /// Выводит меню и считывает выбранный режим вычислений.
        /// </summary>
        /// <returns>Выбранный режим или None при неверном вводе.</returns>
        static CalculationType GetCalculationType()
        {
            Console.WriteLine("Выберите режим вычислений.");
            Console.WriteLine($"{(int)CalculationType.Arithmetic} — сумма, разность и среднее арифметическое");
            Console.WriteLine($"{(int)CalculationType.GeometricMean} — среднее геометрическое");

            if (TryGetNumber("Введите номер режима = ", out int choice))
            {
                CalculationType calculationType = (CalculationType)choice;

                if (calculationType == CalculationType.Arithmetic
                    || calculationType == CalculationType.GeometricMean)
                {
                    return calculationType;
                }
            }

            Console.WriteLine(
                $"Введите {(int)CalculationType.Arithmetic} или {(int)CalculationType.GeometricMean}.");
            return CalculationType.None;
        }

        /// <summary>
        /// Выводит результат вычислений для выбранного режима.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <param name="calculationType">Выбранный режим вычислений.</param>
        static void PrintResult(int a, int b, CalculationType calculationType)
        {
            if (calculationType == CalculationType.Arithmetic)
            {
                long sum = (long)a + b;
                long difference = (long)a - b;
                double arithmeticMean = sum / 2.0;

                Console.WriteLine($"Сумма = {sum}");
                Console.WriteLine($"Разность = {difference}");
                Console.WriteLine($"Среднее арифметическое = {arithmeticMean}");
            }
            else if (calculationType == CalculationType.GeometricMean)
            {
                if ((a > 0 && b > 0) || (a < 0 && b < 0))
                {
                    long product = (long)a * b;
                    double geometricMean = Math.Sqrt(product);

                    Console.WriteLine($"Среднее геометрическое = {geometricMean}");
                }
                else
                {
                    Console.WriteLine("Для среднего геометрического числа должны быть одного знака.");
                }
            }
        }
    }
}