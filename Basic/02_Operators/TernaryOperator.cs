using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._02_Operators
{
    public class TernaryOperator
    {
        public static void Run()
        {
            int valueOne = 10;
            int valueTwo = 20;

            Console.WriteLine("=== Ternary Operator ===\n");
            string result = (valueOne > valueTwo) ? "valueOne is greater than valueTwo" : "valueOne is not greater than valueTwo";
            Console.WriteLine(result);
            Console.ReadLine();
        }
    }
}
