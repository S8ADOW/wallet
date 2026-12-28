using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using Wallet.Consoleapp.Dto;

namespace Wallet.Consoleapp.Services;

public class WalletService
{
    private readonly string _connectionString = new SqlConnectionStringBuilder
    {
        DataSource = ".",
        InitialCatalog = "WalletPay",
        UserID = "sa",
        Password = "sasa@123",
        TrustServerCertificate = true
    }.ConnectionString;

    public bool CreateWallet(string mobileNo, string ownerName, string pin)
    {
        // 1. Validate input
        if (mobileNo.Length < 9 || mobileNo.Length > 11
            || !mobileNo.StartsWith("09") || !mobileNo.All(char.IsDigit))
        {
            Console.WriteLine("Invalid mobile number. Use 9 to 11 digits starting with 09.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(ownerName))
        {
            Console.WriteLine("Name cannot be empty.");
            return false;
        }

        if (pin.Length != 6 || !pin.All(char.IsDigit))
        {
            Console.WriteLine("PIN must be exactly 6 digits.");
            return false;
        }

        // 2. Check for an existing wallet
        using IDbConnection db = new SqlConnection(_connectionString);
        db.Open();

        int count = db.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM TblWallet WHERE MobileNo = @MobileNo",
            new { MobileNo = mobileNo });

        if (count > 0)
        {
            Console.WriteLine("This mobile number already has a wallet.");
            return false;
        }

        // 3. Insert
        int result = db.Execute(
            @"INSERT INTO TblWallet (MobileNo, OwnerName, Pin)
              VALUES (@MobileNo, @OwnerName, @Pin)",
            new { MobileNo = mobileNo, OwnerName = ownerName, Pin = pin });

        Console.WriteLine(result > 0 ? "Wallet created successfully." : "Failed to create wallet.");
        return result > 0;
    }

    public WalletDto? CheckBalance(string mobileNo, string pin)
{
    using IDbConnection db = new SqlConnection(_connectionString);
    db.Open();

    WalletDto? wallet = db.Query<WalletDto>(
        @"SELECT WalletId, MobileNo, OwnerName, Balance
          FROM TblWallet
          WHERE MobileNo = @MobileNo AND Pin = @Pin AND DeleteFlag = 0",
        new { MobileNo = mobileNo, Pin = pin }).FirstOrDefault();

    if (wallet is null)
    {
        Console.WriteLine("Invalid mobile number or PIN.");
        return null;
    }

    Console.WriteLine($"Wallet No : {wallet.WalletId}");
    Console.WriteLine($"Owner     : {wallet.OwnerName}");
    Console.WriteLine($"Balance   : {wallet.Balance:N2}");
    return wallet;
}
}

