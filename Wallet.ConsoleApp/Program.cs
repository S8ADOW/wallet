using System.Data;
using Microsoft.Data.SqlClient;
using Wallet.Consoleapp.Services;
using Wallet.Consoleapp.Dto;


WalletService walletService = new();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Wallet App ===");
    Console.WriteLine("1. Create Wallet");
    Console.WriteLine("2. Check Balance");
    Console.WriteLine("0. Exit");
    Console.Write("Enter your choice: ");
    string choice = Console.ReadLine()!.Trim();

    switch (choice)
    {
        case "1":
        {
            Console.Write("Mobile No: ");
            string mobileNo = Console.ReadLine()!.Trim();
            Console.Write("Owner Name: ");
            string ownerName = Console.ReadLine()!.Trim();
            Console.Write("PIN (6 digits): ");
            string pin = Console.ReadLine()!.Trim();

            walletService.CreateWallet(mobileNo, ownerName, pin);
            break;
        }
        case "2":
        {
            Console.Write("Mobile No: ");
            string mobileNo = Console.ReadLine()!.Trim();
            Console.Write("PIN: ");
            string pin = Console.ReadLine()!.Trim();

            walletService.CheckBalance(mobileNo, pin);
            break;
        }
        case "0":
            return;
        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}


