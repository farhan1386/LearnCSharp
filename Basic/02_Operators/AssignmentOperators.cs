using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._02_Operators
{
    public class AssignmentOperators
    {
        public static void Run()
        {
            Console.WriteLine("=== Assignment Operators ===\n");

            int x = 10;
            Console.WriteLine($"Simple Assignment (x = 10)   : {x}");

            x += 5;
            Console.WriteLine($"Addition Assignment (x += 5) : {x}");

            x -= 3;
            Console.WriteLine($"Subtraction (x -= 3)         : {x}");

            x *= 2;
            Console.WriteLine($"Multiplication (x *= 2)      : {x}");

            x /= 4;
            Console.WriteLine($"Division (x /= 4)            : {x}");

            x %= 4;
            Console.WriteLine($"Remainder (x %= 4)           : {x}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}