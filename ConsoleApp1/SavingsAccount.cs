using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class SavingsAccount : BankAccount
    {
        public SavingsAccount(string name, string ifsc, long acno, long phnumber, string address) : base(name, ifsc, acno, phnumber, address)
        {
            Console.WriteLine("Saving Account created");
        }


        public override void Withdraw(decimal amount)
        {
            if (IFSC_code == "SBI123")
            {
                Withdraw1(1000, amount);
            }
            else if (IFSC_code == "HDFC123")
            {
                Withdraw1(2500, amount);
            }
            else if(IFSC_code == "KBL123")
            {
                Withdraw1(500, amount);
            }
        }
        public override void CalculateIntrest() {
            if (IFSC_code == "SBI123")
            {
                Intrest(6);
            }
            else if (IFSC_code == "HDFC123")
            {
                Intrest(8);
            }
            else if (IFSC_code == "KBL123")
            {
                
                Intrest(7);
            }
        }
        public override void GetAccountDetails()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"IFSC Code: {IFSC_code}");
            Console.WriteLine($"Account No: {AcNumber}");
            Console.WriteLine($"Phone No: {PhNumber}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine("Account type: Saving Account");
        }
    }

}
