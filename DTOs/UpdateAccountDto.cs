namespace BankAccountApi.DTOs;

public class UpdateAccountDto
{
    public string HolderName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}
