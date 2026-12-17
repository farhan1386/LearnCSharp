using System;

namespace Basic._02_Operators
{
    class ArithmeticOperators
    {
        public static void Run()
        {

            int a = 15;
            int b = 5;

            Console.WriteLine("=== Arithmetic Operators ===");
            Console.WriteLine($"Addition: {a} + {b} = {a + b}");
            Console.WriteLine($"Subtraction: {a} - {b} = {a - b}");
            Console.WriteLine($"Multiplication: {a} * {b} = {a * b}");
            Console.WriteLine($"Division: {a} / {b} = {a / b}");
            Console.WriteLine($"Modulus: {a} % {b} = {a % b}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}