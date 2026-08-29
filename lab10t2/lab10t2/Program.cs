using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab10t2
{
    internal class Program
    {
        public abstract class Account
        {
            public string AccountTitle { get; set; }
          
            public double Balance { get; set; }
     
            public string AccountType { get; set; }
  

          public abstract void Deposit(double amount); 
           public abstract void Withdraw(double amount);
        }

        public class SavingsAccount : Account
        {
            public override void Deposit(double amount)
            {
               
                if (amount > 100)
                    Balance += amount + (amount * 0.01);
                else
                    Balance += amount;
            }

            public override void Withdraw(double amount)
            {
                Balance -= amount; 
            }
        }      
        public class CurrentAccount : Account
        {
            public override void Deposit(double amount)
            {
                
                Balance += amount + (amount * 0.02);
            }

            public override void Withdraw(double amount)
            {
                Balance -= (amount + 2);
            }
        }

        class AccountTest
        {
            static void Main()
            {
                List<Account> accounts = new List<Account>(); 

        accounts.Add(new SavingsAccount { AccountTitle = "Johny", Balance = 1900 });
                accounts.Add(new CurrentAccount { AccountTitle = "Jane Smith", Balance = 800 });

              
                foreach (var acc in accounts)
                {
                    acc.Deposit(200);
                    acc.Withdraw(50);
                    Console.WriteLine($"{acc.AccountTitle} Balance: {acc.Balance}");
                }
            }
        }
    }
}
