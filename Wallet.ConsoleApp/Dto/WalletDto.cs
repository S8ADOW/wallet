namespace Wallet.Consoleapp.Dto;

public class WalletDto
{
    public int WalletId { get; set; }
    public string MobileNo { get; set; } = null!;
    public string OwnerName { get; set; } = null!;
    public decimal Balance { get; set; }
}