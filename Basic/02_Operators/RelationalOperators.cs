using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._02_Operators
{
    public class RelationalOperators
    {
        public static void Run()
        {
            int a = 10;
            int b = 20;

            Console.WriteLine("=== Relational Operators ===\n");
            Console.WriteLine($"Less Than: {a} < {b} = {a < b}");
            Console.WriteLine($"Greater Than: {a} > {b} = {a > b}");
            Console.WriteLine($"Equal To: {a} == {b} = {a == b}");
            Console.WriteLine($"Not Equal To: {a} != {b} = {a != b}");
            Console.WriteLine($"Less Than or Equal To: {a} <= {b} = {a <= b}");
            Console.WriteLine($"Greater Than or Equal To: {a} >= {b} = {a >= b}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
