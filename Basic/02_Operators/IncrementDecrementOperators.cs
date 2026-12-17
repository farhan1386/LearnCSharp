using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._02_Operators
{
    public class IncrementDecrementOperators
    {
        public static void Run()
        {
            int valueOne = 10;
            int valueTwo = 20;
           
            Console.WriteLine("=== Increment and Decrement Operators ===\n");

            Console.WriteLine("Initial value of valueOne: " + valueOne);
            Console.WriteLine("Initial value of valueTwo: " + valueTwo);
            
            valueOne++; 
            Console.WriteLine("After incrementing, valueOne: " + valueOne);
            
            valueTwo--;
            Console.WriteLine("After decrementing, valueTwo: " + valueTwo);
            Console.ReadLine();
        }   
    }
}
