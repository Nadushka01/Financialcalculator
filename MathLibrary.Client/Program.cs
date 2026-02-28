using System;
using MathLibrary;

namespace MathLibrary.Client
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("== Демонстрация работы MathLibrary.dll ==\n");

            double x = 10, y = 4;

            Console.WriteLine(" Базовые операции ");
            Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x, y)}");
            Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"Умножение: {x} * {y} = {Calculator.Multiply(x, y)}");
            Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}");

            Console.WriteLine("\n Проверка деления на ноль ");
            try
            {
                Calculator.Divide(x, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\n Проверка простых чисел");
            int[] testNumbers = { 2, 3, 4, 17, 19, 20, 97 };
            foreach (int num in testNumbers)
            {
                Console.WriteLine($"Число {num} простое? {Calculator.IsPrime(num)}");
            }

            Console.WriteLine("\nВозведение в степень");
            Console.WriteLine($"2^3 = {Calculator.Power(2, 3)}");
            Console.WriteLine($"5^0 = {Calculator.Power(5, 0)}");
            Console.WriteLine($"9^0.5 = {Calculator.Power(9, 0.5)}");

            Console.WriteLine("\n Факториал");
            int[] factNumbers = { 0, 1, 5, 7, 10 };
            foreach (int num in factNumbers)
            {
                try
                {
                    Console.WriteLine($"{num}! = {Calculator.Factorial(num)}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка для числа {num}: {ex.Message}");
                }
            }

            try
            {
                Calculator.Factorial(-5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nПроверка отрицательного числа: {ex.Message}");
            }

            Console.WriteLine("\nРешение квадратных уравнений");

            SolveAndPrint(1, -3, 2);

            SolveAndPrint(1, -2, 1);

            SolveAndPrint(1, 0, 1);

            SolveAndPrint(0, 2, 1);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void SolveAndPrint(double a, double b, double c)
        {
            Console.Write($"Уравнение {a}x^2 + {b}x + {c} = 0: ");

            if (Calculator.SolveQuadratic(a, b, c, out double? x1, out double? x2))
            {
                if (x2 == null)
                    Console.WriteLine($"один корень x = {x1}");
                else
                    Console.WriteLine($"корни x1 = {x1}, x2 = {x2}");
            }
            else
            {
                Console.WriteLine("действительных корней нет");
            }
        }
    }
}