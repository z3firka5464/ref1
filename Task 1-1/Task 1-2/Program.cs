using System;

namespace Task_1_2
{
    /// <summary>
    /// Программа для вычисления пути лодки по течению.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            double boatSpeed = GetNumber("Введите скорость лодки в стоячей воде (км/ч) = ");
            double currentSpeed = GetNumber("Введите скорость течения (км/ч) = ");
            double time = GetNumber("Введите время движения (ч) = ");

            double distance = GetDistance(boatSpeed, currentSpeed, time);

            Console.WriteLine($"Путь лодки по течению = {distance} км");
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
        /// Вычисляет путь, пройденный лодкой по течению.
        /// </summary>
        /// <param name="boatSpeed">Скорость лодки в стоячей воде в км/ч.</param>
        /// <param name="currentSpeed">Скорость течения в км/ч.</param>
        /// <param name="time">Время движения в часах.</param>
        /// <returns>Путь лодки в километрах.</returns>
        static double GetDistance(double boatSpeed, double currentSpeed, double time)
        {
            return (boatSpeed + currentSpeed) * time;
        }
    }
}
