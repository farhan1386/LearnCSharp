using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced._07_RefactoringAndCapstone
{
    public class InventoryManagementApp
    {
        public static void Run()
        {
            // Sample inventory data
            Dictionary<string, int> inventory = new Dictionary<string, int>
            {
                { "Laptop", 10 },
                { "Mouse", 50 },
                { "Keyboard", 30 }
            };
        }
    }
}
