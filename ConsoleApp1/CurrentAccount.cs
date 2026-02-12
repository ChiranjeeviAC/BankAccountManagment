using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class CurrentAccount : BankAccount
    {

        public CurrentAccount(string name, string ifsc, long acno, long phnumber, string address) : base(name, ifsc, acno, phnumber, address)
        {
            Console.WriteLine("Curent Account created");
        }

        public override void Withdraw(decimal amount)
        {
            if (Balance > amount)
            {
                Balance -= amount;
            }
            else
            {
                Console.WriteLine("Insufficient amount");
            }
        }
        

    public override void GetAccountDetails()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"IFSC Code: {IFSC_code}");
            Console.WriteLine($"Account No: {AcNumber}");
            Console.WriteLine($"Phone No: {PhNumber}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine("Account type: Current Account");
        }
    }
}
