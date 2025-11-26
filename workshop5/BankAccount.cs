using System;

namespace Workshop5
{
    internal class BankAccount
    {
        // Private fields
        private string accountNumber; 
        private double balance;  

        // Constructor
        public BankAccount(string accNumber, double initialBalance)
        {
            if (string.IsNullOrWhiteSpace(accNumber))
                throw new ArgumentException("Account number cannot be empty.");
            if (initialBalance <= 0)
                throw new ArgumentException("Balance must be greater than 0.");

            accountNumber = accNumber;
            balance = initialBalance;
        }

        // Readonly property for account number
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Readonly property for balance
        public double Balance
        {
            get { return balance; }
        }
        // Deposit money
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Enter an amount greater than 0 to deposit.");
                return;
            }
            balance += amount;
            Console.WriteLine($"{amount} deposited");
        }

        // Withdraw money
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Enter an amount greater than 0 to withdraw.");
                return;
            }
            if (amount > balance)
            {
                Console.WriteLine("Insufficient balance!");
                return;
            }
            balance -= amount;
            Console.WriteLine($"{amount} withdrawn");
        }
    }
}
