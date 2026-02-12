using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public abstract class BankAccount :IService
    {
        public string Name;
        public string IFSC_code;
        public long AcNumber;
        public long PhNumber;
        public string Address;


        public decimal Balance;
        

        public BankAccount(string name, string ifsc, long acno, long phnumber, string address)
        {
            Name = name;
            IFSC_code = ifsc;
            AcNumber = acno;
            PhNumber = phnumber;
            Address = address;

        }

        public void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public abstract void Withdraw(decimal amount);

        public virtual void CalculateIntrest() {
            Console.WriteLine("No Intrest");
        }

        public decimal GetBalance()
        {
            return Balance; 
        }

        public abstract void GetAccountDetails();

        public void Withdraw1(decimal limit, decimal amount)
        {
            if (Balance + limit > amount)
            {
                Balance -= amount;
                Console.WriteLine($"Amount {amount} withdraw");
            }
            else
            {
                Console.WriteLine("Insufficient amount");
            }
        }

        public void Intrest(decimal percent)
        {
            var intrestAmount = Balance * percent / 100;
            Console.WriteLine($"Intrest amount for the period : {intrestAmount}");
            Balance += intrestAmount;
            Console.WriteLine($"Total Avilable Balance : {Balance}");
        }
        
    }
}
