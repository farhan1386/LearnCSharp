using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._02_Operators
{
    public class BitwiseOperators
    {
        public static void Run()
        {
            int valueOne = 5;  
            int valueTwo = 3;  

            Console.WriteLine("=== Bitwise Operators ===\n");
            int andResult = valueOne & valueTwo; 
            Console.WriteLine("Bitwise AND of " + valueOne + " and " + valueTwo + " is: " + andResult);

            int orResult = valueOne | valueTwo; 
            Console.WriteLine("Bitwise OR of " + valueOne + " and " + valueTwo + " is: " + orResult);

            int xorResult = valueOne ^ valueTwo; 
            Console.WriteLine("Bitwise XOR of " + valueOne + " and " + valueTwo + " is: " + xorResult);

            int notResult = ~valueOne;
            Console.WriteLine("Bitwise NOT of " + valueOne + " is: " + notResult);
            Console.ReadLine();
        }
    }
}
