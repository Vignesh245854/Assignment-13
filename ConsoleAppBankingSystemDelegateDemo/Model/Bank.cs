using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBankingSystemDelegateDemo.Model
{
    public class Bank
    {
        private Dictionary<int, BankAccount> accounts = new Dictionary<int, BankAccount>();

        public void CreateAccount(int accNo, double initialBalance)
        {
            if (!accounts.ContainsKey(accNo))
            {
                accounts.Add(accNo, new BankAccount(accNo, initialBalance));
                Console.WriteLine("Account Created Successfully!");
            }
            else

                Console.WriteLine(" Account already exists!");
        }
        

        public void Deposit(int accNo, double amount)
        {
            if (accounts.ContainsKey(accNo))
                accounts[accNo].Deposit(amount);
            else
                Console.WriteLine(" Account not found!");
        }

        public void Withdraw(int accNo, double amount)
        {
            if (accounts.ContainsKey(accNo))
                accounts[accNo].Withdraw(amount);
            else
                Console.WriteLine("Account not found!");
        }

        public void CheckBalance(int accNo)
        {
            if (accounts.ContainsKey(accNo))
                accounts[accNo].DisplayBalance();
            else
                Console.WriteLine(" Account not found!");
        }
    }
}
