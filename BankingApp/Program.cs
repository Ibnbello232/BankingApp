using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Transactions;

class Program
{
    class Records
    {
        public long AccountNumber;
        public string AccountName;
        public string UserName;
        public decimal Balance;
        public int pin;
    }
    private static List<Records> records = new List<Records>();
    private static void Main()
    {
        Console.WriteLine("Welcome to F&k Bank LTD");
        Console.WriteLine("1. Create new account \n2. Login existing account \n3. Exit ");
        Console.Write("select your option ...");

        string inputChoice = Console.ReadLine();
        int.TryParse(inputChoice, out int choice);
        Console.Clear();
        if (choice == 1 || choice == 2 || choice == 3)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("creating Account");
                    CreateAccount(records);
                    break;
                case 2:
                    Console.WriteLine("Login ");
                    FetchAccount(records);
                    break;
                case 3:
                    Console.WriteLine("Thank you for choosing f&k LTD");
                    break;
            }
        }

        else
        {
            Console.WriteLine("Incorrect option , try again ..");
            Main();
        }
    }
    private static void CreateAccount(List<Records> records)
    {
        Random random = new Random();
        Console.Write("Enter Fullname: ");
        string? accountName = Console.ReadLine();
        Console.Clear();
        Console.Write("Enter Username: ");
        string? userName = Console.ReadLine();
        Console.Clear();
        Console.Write("Enter Pin");
        string? pin = Console.ReadLine();
        long accountNumber = new Random().NextInt64(2500000000L, 2599999999L);
        records.Add(new Records() { AccountNumber = accountNumber, AccountName = accountName, UserName = userName, Balance = 0.0m });
        Console.WriteLine("Account Created:Details;");
        Console.WriteLine($"AccountNumber:{accountNumber}");
        Console.Write("Press enter to go back to menu...");
        Console.ReadLine();
        Console.Clear();
        Main();
    }
    private static void FetchAccount(List<Records> records)
    {
        Console.Write("Enter Username: ");
        string? input = Console.ReadLine();


        var account = records.FirstOrDefault(r => r.UserName != null && r.UserName.Equals(input));
        if (account == null)
        {
            Console.Write("Account not found, create an account first!\nPress enter to go back to menu...");
            Console.ReadLine();
            Console.Clear();
            Main();
            return;
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Welcome {account.AccountName}\nYour current balance is {account.Balance}");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Deposit money");
            Console.WriteLine("3. Withdraw money");
            Console.WriteLine("4. Exit");
            Console.Write("Enter Operation> ");
            string inputChoice = Console.ReadLine();
            if (!int.TryParse(inputChoice, out int choice))
            {
                Console.WriteLine("Invalid Option , Press enter...");
                Console.ReadLine();
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine($"Balance: {account.Balance}");
                    Console.ReadLine();
                    break;
                case 2:
                    Console.Write("Enter amount to deposit ... ");
                    var dep = Console.ReadLine();
                    if (decimal.TryParse(dep, out decimal deposit))
                        account.Balance += deposit;
                    else
                        Console.WriteLine("Invalid amount.");
                    Console.ReadLine();
                    break;
                case 3:
                    Console.Write("Enter amount to withdraw ...");
                    var w = Console.ReadLine();
                    Console.Write("Enter Pin");
                    string? Pin = Console.ReadLine();
                    if (Pin == Console.ReadLine())
                    {
                        Console.WriteLine("Incorrect Pin");
                    } 
                    else if (decimal.TryParse(w, out decimal withdraw) && withdraw <= account.Balance)
                        account.Balance -= withdraw;
                    else if (account.Balance >=withdraw)
                    {
                        Console.WriteLine("Transaction Approved") ;
                    }



                    else
                        Console.WriteLine("Insufficient funds.");
                    Console.ReadLine();
                    break;
                case 4:
                    Console.Clear();
                    Main();
                    return;
                default:
                    Console.WriteLine("Incorrect option, try again.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
