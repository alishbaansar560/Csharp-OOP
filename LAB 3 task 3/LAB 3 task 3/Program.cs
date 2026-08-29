using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static LAB_3_task_3.Program;

namespace LAB_3_task_3
{
    internal class Program
    {
        public class Account
        {
            // data members
            public string AccountTitle;
            public float Balance;

            // default constructor
            public Account()
            {
                AccountTitle = "";
                Balance = 0;

            }
            // parameterized  constructor
            public Account(string a, float b)
            {
                this.AccountTitle = a;
                this.Balance = b;

            }
            // display deposit
            public void DisplayDeposit(float Amount)
            {
                if (Amount > 0)
                {
                    Balance += Amount; 
                    Console.WriteLine($"Deposited {Amount} successfully. New Balance: {this.Balance}");
                }
                else
                {
                    Console.WriteLine("Deposit amount must be greater than zero.");
                }
            }
            public void DisplayWithdraw(float Amount)
            {
                if (Balance >= Amount && Amount > 0)
                {
                    Balance -= Amount;
                    Console.WriteLine($"Withdrew {Amount} successfully. New Balance: {this.Balance}");
                }
                else if (Amount <= 0)
                {
                    Console.WriteLine("Withdrawal amount must be greater than zero.");
                }
                else
                {
                    Console.WriteLine("Your balance is insufficient.");
                }
            }
            public void Display()
            {
                Console.WriteLine("\n Account Info");
                Console.WriteLine($"Account Title: {this.AccountTitle}");
                Console.WriteLine($"Current Balance: {this.Balance}");

            }
        }

        class AccountTest
        {
            static void Main(string[] args)
            {
                Account A1 = new Account();

                // User input
                Console.Write("Enter account title: ");
                string title = Console.ReadLine();

                Console.Write("Enter initial total amount: ");
                float initialBalance = Convert.ToSingle(Console.ReadLine());

                A1.AccountTitle = title;
                A1.Balance = initialBalance;

                A1.Display();

                Console.Write("Enter amount you want to deposit: ");
                float depositAmount = Convert.ToSingle(Console.ReadLine());
                A1.DisplayDeposit(depositAmount);

                Console.Write("Enter amount you want to withdraw: ");
                float withdrawAmount = Convert.ToSingle(Console.ReadLine());
                A1.DisplayWithdraw(withdrawAmount);

                A1.Display();
            }
        }
    }
}

