using ConsoleAppBankingSystemDelegateDemo.Model;

namespace ConsoleAppBankingSystemDelegateDemo
{
    // Delegate representing transaction method signature
    public delegate void TransactionDelegate(int accountNumber, double amount);
    public class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();
            TransactionDelegate transactionHandler;

            // Create a sample account
            bank.CreateAccount(1001, 5000);

            while (true)
            {
                Console.WriteLine("\n===== BANK MENU =====");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Check Balance");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("❌ Invalid Input!");
                    continue;
                }

                if (choice == 4)
                    break;

                Console.Write("Enter Account Number: ");
                if (!int.TryParse(Console.ReadLine(), out int accNo))
                {
                    Console.WriteLine("❌ Invalid Account Number!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter Deposit Amount: ");
                        if (double.TryParse(Console.ReadLine(), out double depAmount))
                        {
                            transactionHandler = bank.Deposit;
                            transactionHandler(accNo, depAmount);
                        }
                        else
                            Console.WriteLine("❌ Invalid Amount!");
                        break;

                    case 2:
                        Console.Write("Enter Withdrawal Amount: ");
                        if (double.TryParse(Console.ReadLine(), out double withAmount))
                        {
                            transactionHandler = bank.Withdraw;
                            transactionHandler(accNo, withAmount);
                        }
                        else
                            Console.WriteLine("❌ Invalid Amount!");
                        break;

                    case 3:
                        bank.CheckBalance(accNo);
                        break;

                    default:
                        Console.WriteLine("❌ Invalid Choice!");
                        break;
                }
            }

            Console.WriteLine("Thank you for using the Banking System!");
            Console.ReadLine();
        }
    }
}


// BankAccount Class
public class BankAccount
    {
        public int AccountNumber { get; private set; }
        public double Balance { get; private set; }

        public BankAccount(int accNo, double initialBalance)
        {
            AccountNumber = accNo;
            Balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            Balance += amount;
            Console.WriteLine($"Deposit Successful! New Balance: {Balance}");
        }

        public void Withdraw(double amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawal Successful! New Balance: {Balance}");
            }
            else
            {
                Console.WriteLine(" Insufficient Balance! Transaction Failed.");
            }
        }

        public void DisplayBalance()
        {
            Console.WriteLine($"Account Balance: {Balance}");
        }
    }
