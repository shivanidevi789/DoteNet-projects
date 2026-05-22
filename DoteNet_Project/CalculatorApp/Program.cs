#nullable enable
using System;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Simple Calculator");
            Console.WriteLine("---------------");

            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter operator (+, -, *, /): ");
            string? op = Console.ReadLine();

            if (string.IsNullOrEmpty(op))
            {
                Console.WriteLine("Error: Operator cannot be empty.");
                return;
            }

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result = Calculate(num1, op, num2);

            Console.WriteLine($"Result: {num1} {op} {num2} = {result}");
        }

        static double Calculate(double num1, string op, double num2)
        {
            switch (op)
            {
                case "+":
                    return num1 + num2;
                case "-":
                    return num1 - num2;
                case "*":
                    return num1 * num2;
                case "/":
                    if (num2 != 0)
                        return num1 / num2;
                    else
                    {
                        Console.WriteLine("Error: Division by zero!");
                        return 0;
                    }
                default:
                    Console.WriteLine("Error: Invalid operator!");
                    return 0;
            }
        }
    }
}
