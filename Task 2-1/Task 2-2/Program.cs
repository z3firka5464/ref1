using System;

namespace Task_2_2
{
    /// <summary>
    /// Рассчитывает стоимость отправки посылки по её массе.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Считывает массу, проверяет её и выводит стоимость отправки.
        /// </summary>
        static void Main()
        {
            if (!TryReadWeight(out double weight) || !IsValidWeight(weight))
            {
                Console.WriteLine("Масса посылки должна быть положительным конечным числом.");
                return;
            }

            double cost = GetCost(weight);

            if (!double.IsFinite(cost))
            {
                Console.WriteLine("Масса слишком велика для расчёта стоимости.");
                return;
            }

            Console.WriteLine($"Стоимость отправки = {cost:F2} руб.");
        }

        /// <summary>
        /// Считывает массу посылки с клавиатуры.
        /// </summary>
        /// <param name="weight">Введённая масса в килограммах.</param>
        /// <returns>Признак успешного преобразования ввода в число.</returns>
        static bool TryReadWeight(out double weight)
        {
            Console.Write("Введите массу посылки (кг) = ");
            return double.TryParse(Console.ReadLine(), out weight);
        }

        /// <summary>
        /// Проверяет, что масса конечна и больше нуля.
        /// </summary>
        /// <param name="weight">Масса посылки в килограммах.</param>
        /// <returns>Признак допустимой массы.</returns>
        static bool IsValidWeight(double weight)
        {
            return double.IsFinite(weight) && weight > 0;
        }

        /// <summary>
        /// Рассчитывает стоимость отправки по ввесовому тарифу.
        /// </summary>
        /// <param name="weight">Допустимая масса посылки в килограммах.</param>
        /// <returns>Стоимость отправки в рублях.</returns>
        static double GetCost(double weight)
        {
            if (weight < 1)
            {
                return 300;
            }
            else if (weight <= 5)
            {
                return 500;
            }
            else
            {
                return 500 + (weight - 5) * 50;
            }
        }
    }
}