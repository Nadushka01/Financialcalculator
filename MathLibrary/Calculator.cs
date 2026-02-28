using System;

namespace MathLibrary
{
    public class Calculator
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            if (double.IsNaN(a) || double.IsNaN(b))
            {
                throw new ArithmeticException("Операция не определена для NaN");
            }

            if (double.IsInfinity(a) || double.IsInfinity(b))
            {
                throw new ArithmeticException("Операция не определена для бесконечности");
            }

            if (Math.Abs(b) < double.Epsilon)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю.");
            }

            return a / b;
        }

        public static bool IsPrime(int number)
        {
            if (number < 2)
            {
                return false;
            }

            if (number == 2)
            {
                return true;
            }

            if (number % 2 == 0)
            {
                return false;
            }
            int limit = (int)Math.Sqrt(number);

            for (int i = 3; i <= limit; i += 2)
            {
                if (number % i == 0)
                {
                    return false; 
                }
            }

            return true;
        }


        public static double Power(double number, double power)
        {
            return Math.Pow(number, power);
        }

        public static long Factorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Факториал отрицательного числа не определён.", nameof(n));
            }

            if (n <= 1)
            {
                return 1;
            }

            if (n > 20)
            {
                throw new OverflowException($"Факториал {n}! слишком велик для типа long. Максимальное значение: 20!");
            }

            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                checked
                {
                    result *= i;
                }
            }

            return result;
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = x2 = null;

            double d = b * b - 4 * a * c;

            if (d < 0)
                return false;

            if (Math.Abs(d) < double.Epsilon)
            {
                x1 = -b / (2 * a);
                return true;
            }

            double sqrtD = Math.Sqrt(d);
            x1 = (-b + sqrtD) / (2 * a);
            x2 = (-b - sqrtD) / (2 * a);
            return true;
        }
    }
}