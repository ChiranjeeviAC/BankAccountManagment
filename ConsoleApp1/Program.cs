using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    class Program
    {
        static List<BankAccount> accounts = new List<BankAccount>();

        static void Main(string[] args)
        {
            int mainChoice = 0;

            while (mainChoice != 3)
            {
                Console.WriteLine("\n===== BANK MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Account Operations");
                Console.WriteLine("3. Exit");

                mainChoice = int.Parse(Console.ReadLine());

                switch (mainChoice)
                {
                    case 1:
                        CreateAccount();
                        break;

                    case 2:
                        DoAccountOperations();
                        break;

                    case 3:
                        Console.WriteLine("Thank you!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }

        //  CREATE ACCOUNT
        static void CreateAccount()
        {
            Console.WriteLine("\nSelect Bank:");
            Console.WriteLine("1. SBI");
            Console.WriteLine("2. HDFC");
            Console.WriteLine("3. KBL");

            int bankChoice = int.Parse(Console.ReadLine());
            string ifsc = "";

            switch (bankChoice)
            {
                case 1: ifsc = "SBI123"; break;
                case 2: ifsc = "HDFC123"; break;
                case 3: ifsc = "KBL123"; break;
                default:
                    Console.WriteLine("Invalid bank");
                    return;
            }

            Console.WriteLine("\nSelect Account Type:");
            Console.WriteLine("1. Savings");
            Console.WriteLine("2. Current");

            int accType = int.Parse(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Random random = new Random();
            long acno = random.Next(100000000, 999999999);

            Console.WriteLine("Generated Account No: " + acno);

            Console.Write("Enter Phone Number: ");
            long phone = long.Parse(Console.ReadLine());

            Console.Write("Enter Address: ");
            string address = Console.ReadLine();

            BankAccount account;

            if (accType == 1)
            {
                account = new SavingsAccount(name, ifsc, acno, phone, address);

                // Minimum balance
                if (ifsc == "SBI123") account.Deposit(1000);
                else if (ifsc == "HDFC123") account.Deposit(2500);
                else if (ifsc == "KBL123") account.Deposit(500);
            }
            else
            {
                account = new CurrentAccount(name, ifsc, acno, phone, address);
            }

            accounts.Add(account);

            // Sort accounts by account number
            accounts.Sort((a, b) => a.AcNumber.CompareTo(b.AcNumber));

            Console.WriteLine("Account created successfully!");
        }

        //  ACCOUNT OPERATIONS 
        static void DoAccountOperations()
        {
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts available");
                return;
            }

            Console.Write("\nEnter Account Number: ");
            long searchAccNo = long.Parse(Console.ReadLine());
             
            BankAccount account = BinarySearch(searchAccNo);

            if (account == null)
            {
                Console.WriteLine("Account does not exist");
                return;
            }

            int choice = 0;

            while (choice != 6)
            {
                Console.WriteLine("\n1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Check Balance");
                Console.WriteLine("4. Calculate Interest");
                Console.WriteLine("5. Account Details");
                Console.WriteLine("6. Back");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter amount: ");
                        account.Deposit(decimal.Parse(Console.ReadLine()));
                        break;

                    case 2:
                        Console.Write("Enter amount: ");
                        account.Withdraw(decimal.Parse(Console.ReadLine()));
                        break;

                    case 3:
                        Console.WriteLine("Balance: " + account.GetBalance());
                        break;

                    case 4:
                        account.CalculateIntrest();
                        break;

                    case 5:
                        account.GetAccountDetails();
                        break;

                    case 6:
                        break;

                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }
        }

        // ---------------- BINARY SEARCH ----------------
        static BankAccount BinarySearch(long accNo)
        {
            int low = 0;
            int high = accounts.Count - 1;

            while (low <= high)
            {
                int mid = (low + high) / 2;

                if (accounts[mid].AcNumber == accNo)
                    return accounts[mid];

                if (accounts[mid].AcNumber < accNo)
                    low = mid + 1;
                else
                    high = mid - 1;
            }

            return null;
        }
    }
}
