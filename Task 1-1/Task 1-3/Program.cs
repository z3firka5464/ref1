using System;

namespace Task_1_3
{
    /// <summary>
    /// Программа для расчёта количества теплоты при нагревании детали.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            double mass = GetNumber("Введите массу детали (кг) = ");
            double initialTemperature = GetNumber("Введите начальную температуру (°C) = ");
            double finalTemperature = GetNumber("Введите конечную температуру (°C) = ");
            double specificHeatCapacity = GetNumber("Введите удельную теплоёмкость (Дж/(кг·°C)) = ");

            double heatQuantity = GetResult(
                mass, initialTemperature, finalTemperature, specificHeatCapacity);

            Console.WriteLine($"Количество теплоты = {heatQuantity} Дж");
        }

        /// <summary>
        /// Получает число с клавиатуры.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        /// <returns>Число, введённое с клавиатуры.</returns>
        static double GetNumber(string message = "")
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? string.Empty;

            return double.Parse(input);
        }

        /// <summary>
        /// Вычисляет количество теплоты, израсходованное на нагревание детали.
        /// </summary>
        /// <param name="mass">Масса детали в килограммах.</param>
        /// <param name="initialTemperature">Начальная температура в градусах Цельсия.</param>
        /// <param name="finalTemperature">Конечная температура в градусах Цельсия.</param>
        /// <param name="specificHeatCapacity">Удельная теплоёмкость в Дж/(кг·°C).</param>
        /// <returns>Количество теплоты в джоулях.</returns>
        static double GetResult(
            double mass, double initialTemperature, double finalTemperature, double specificHeatCapacity)
        {
            return specificHeatCapacity * mass * (finalTemperature - initialTemperature);
        }
    }
}