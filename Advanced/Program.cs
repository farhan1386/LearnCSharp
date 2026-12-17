using System.Text;
using Advanced._01_NullSafetyAndStrings;
using Advanced._02_CollectionsAndInterfaces;
using Advanced._03_GenericsAndLinearStructures;
using Advanced._04_ExceptionHandling;
using Advanced._05_DelegatesAndLambdas;
using Advanced._06_Linq;
using Advanced._07_RefactoringAndCapstone;

namespace Advanced
{
    public class Program
    {
        private record TopicItem(Action RuntimeTask, string DisplayTitle, string Category);

        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var topicsRegistry = new TopicItem[]
            {
                // 01. Null Safety & Strings
                new(NullHandlingOperators.Run, "Null Handling Operators", "01. Null Safety & Strings"),
                new(StringBuilderDemo.Run, "StringBuilder Optimization", "01. Null Safety & Strings"),

                // 02. Collections & Interfaces
                new(ListCollection.Run, "List<T> Collection", "02. Collections & Interfaces"),
                new(DictionaryCollection.Run, "Dictionary<TKey, TValue> Collection", "02. Collections & Interfaces"),
                new(ICollectionExample.Run, "ICollection Example", "02. Collections & Interfaces"),
                new(IEnumerableExample.Run, "IEnumerable Example", "02. Collections & Interfaces"),
                new(IListExample.Run, "IList Example", "02. Collections & Interfaces"),
                new(IQueryableExample.Run, "IQueryable Example", "02. Collections & Interfaces"),

                // 03. Generics & Linear Structures
                new(GenericsBasics.Run, "Generics Basics", "03. Generics & Linear Structures"),
                new(QueueAndStack.Run, "Queue & Stack", "03. Generics & Linear Structures"),

                // 04. Exception Handling
                new(TryCatchFinally.Run, "Try-Catch-Finally", "04. Exception Handling"),
                new(CustomExceptions.Run, "Custom Exceptions", "04. Exception Handling"),

                // 05. Delegates & Lambdas
                new(DelegatesBasics.Run, "Delegates Basics", "05. Delegates & Lambdas"),
                new(LambdaExpressions.Run, "Lambda Expressions", "05. Delegates & Lambdas"),

                // 06. LINQ
                new(LinqMethodSyntax.Run, "LINQ Method Syntax", "06. LINQ"),
                new(LinqQuerySyntax.Run, "LINQ Query Syntax", "06. LINQ"),

                // 07. Refactoring & Capstone
                new(CodeRefactoring.Run, "Code Refactoring", "07. Refactoring & Capstone"),
                new(InventoryManagementApp.Run, "Inventory Management App", "07. Refactoring & Capstone")
            };

            bool keepRunningWorkspace = true;

            while (keepRunningWorkspace)
            {
                Console.Clear();
                Console.WriteLine("==================================================================");
                Console.WriteLine("🚀 Phase 3: Advanced C# Programming");
                Console.WriteLine("==================================================================");
                Console.WriteLine("Select a topic file to execute:\n");

                string currentCategory = string.Empty;

                for (int i = 0; i < topicsRegistry.Length; i++)
                {
                    if (topicsRegistry[i].Category != currentCategory)
                    {
                        currentCategory = topicsRegistry[i].Category;
                        Console.WriteLine($"\n--- {currentCategory} ---");
                    }

                    Console.WriteLine($" [{i + 1,2}] {topicsRegistry[i].DisplayTitle}");
                }

                Console.WriteLine("\n==================================================================");
                Console.WriteLine(" [ 0] Exit Application Workspace");
                Console.WriteLine("==================================================================");

                Console.Write($"\nEnter choice entry index (0-{topicsRegistry.Length}): ");
                string? choiceInput = Console.ReadLine();

                if (!int.TryParse(choiceInput, out int targetSelection) || targetSelection < 0 || targetSelection > topicsRegistry.Length)
                {
                    Console.WriteLine("\n[Selection Warning]: Invalid selection constraints.");
                    PromptToContinue(ref keepRunningWorkspace);
                    continue;
                }

                if (targetSelection == 0)
                {
                    Console.WriteLine("\nReleasing active workspace console session. Goodbye!");
                    break;
                }

                Console.Clear();
                int arrayIndex = targetSelection - 1;
                var selectedTopic = topicsRegistry[arrayIndex];

                Console.WriteLine("==================================================================");
                Console.WriteLine($"⚙️ Running -> [{selectedTopic.Category}] {selectedTopic.DisplayTitle}");
                Console.WriteLine("==================================================================\n");

                try
                {
                    selectedTopic.RuntimeTask();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Runtime Pipeline Halt Failure]: {ex.Message}");
                }

                PromptToContinue(ref keepRunningWorkspace);
            }
        }

        private static void PromptToContinue(ref bool keepRunningWorkspace)
        {
            Console.WriteLine("\n--------------------------------------------------");
            Console.Write("Execution complete. Do you want to continue? (Y/N): ");
            string? input = Console.ReadLine()?.Trim();

            if (!string.Equals(input, "Y", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(input, "YES", StringComparison.OrdinalIgnoreCase))
            {
                keepRunningWorkspace = false;
                Console.WriteLine("\nReleasing active workspace console session. Goodbye!");
            }
        }
    }
}
