using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._02_Operators
{
    public class NullCoalescingOperator
    {
        public static void Run()
        {
            string? nullableString = null;
            
            Console.WriteLine("=== Null-Coalescing Operator ===\n");
            string result = nullableString ?? "Default Value";
            Console.WriteLine(result); 
            Console.ReadLine();
        }
    }
}
