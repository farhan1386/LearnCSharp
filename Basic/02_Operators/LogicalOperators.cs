using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._02_Operators
{
    public class LogicalOperators
    {
        public static void Run()
        {
            int valueOne = 10;
            int valueTwo = 20;

            Console.WriteLine("=== Logical Operators ===\n");
            Console.WriteLine("Logical AND (valueOne < 15 && valueTwo > 15): " + (valueOne < 15 && valueTwo > 15));
            Console.WriteLine("Logical OR (valueOne < 15 || valueTwo > 15): " + (valueOne < 15 || valueTwo > 15));
            Console.WriteLine("Logical NOT !(valueOne < 15): " + (!(valueOne < 15)));
            Console.ReadLine();
        }
    }
}
