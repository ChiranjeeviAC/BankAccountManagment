using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public interface IService
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);

        
        decimal GetBalance();
        void GetAccountDetails();
    }
}
