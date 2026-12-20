using System;

namespace Task_2_2
{
    /// <summary>
    /// Рассчитывает стоимость отправки посылки по её массе.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Считывает массу посылки и выводит стоимость отправки.
        /// </summary>
        static void Main()
        {
            Console.Write("Введите массу посылки (кг) = ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal weight) || weight <= 0m)
            {
                Console.WriteLine("Масса посылки должна быть положительным числом.");
                return;
            }

            try
            {
                decimal cost = GetCost(weight);
                Console.WriteLine($"Стоимость отправки = {cost:F2} руб.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Масса слишком велика для расчёта стоимости.");
            }
        }

        /// <summary>
        /// Определяет стоимость отправки по весовому тарифу.
        /// </summary>
        /// <param name="weight">Масса посылки в килограммах.</param>
        /// <returns>Стоимость отправки в рублях.</returns>
        static decimal GetCost(decimal weight)
        {
            if (weight < 1m)
            {
                return 300m;
            }
            else if (weight <= 5m)
            {
                return 500m;
            }
            else
            {
                return 500m + (weight - 5m) * 50m;
            }
        }
    }
}