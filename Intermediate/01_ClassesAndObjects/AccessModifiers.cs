using System;

namespace Intermediate._01_ClassesAndObjects
{
    public class AccessModifiers
    {
        public static void Run()
        {
            var myAccount = new SavingsAccount
            {
                AccountHolder = "Farhan Ahmed",
                BranchName = "Downtown Branch"
            };

            myAccount.InitializeAccount(8899, "RT-IND-9876");
            myAccount.Deposit(5000);
            myAccount.ApplyInterest();
            myAccount.DisplayAccountSummary();

            Console.ReadLine();
        }
    }

    public class BankAccount
    {
        public required string AccountHolder { get; set; }
        internal string? BranchName { get; set; }
        private int AccountPin { get; set; }
        protected string? RoutingNumber { get; set; }

        public void InitializeAccount(int pin, string routing)
        {
            AccountPin = pin;
            RoutingNumber = routing;
        }

        public void DisplayAccountSummary()
        {
            Console.WriteLine($"Holder: {AccountHolder}");
            Console.WriteLine($"Branch: {BranchName}");
            Console.WriteLine($"PIN Masked: ****{(AccountPin % 100):D2}");
        }
    }

    public class SavingsAccount : BankAccount
    {
        public double Balance { get; private set; }

        public void Deposit(double amount)
        {
            Balance += amount;
        }

        public void ApplyInterest()
        {
            if (!string.IsNullOrEmpty(RoutingNumber))
            {
                Balance += Balance * 0.04;
                Console.WriteLine($"[Success] Interest applied via routing pipeline: {RoutingNumber}");
            }
        }
    }
}