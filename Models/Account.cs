namespace BankAccountApi.Models;

public class Account
{
    public int Id { get; private set; }
    public string HolderName { get; private set; }
    public decimal Balance { get; private set; }
    public string AccountNumber { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Account()
    {
        HolderName = string.Empty;
        AccountNumber = string.Empty;
    }

    public Account(string holderName)
    {
        ValidateHolderName(holderName);

        HolderName = holderName;
        AccountNumber = GenerateAccountNumber();
        Balance = 0;
        CreatedAt = DateTime.UtcNow;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than 0");
        }
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than 0");
        }
        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient funds");
        }
        Balance -= amount;
    }
    private static void ValidateHolderName(string holderName)
    {
        if (string.IsNullOrWhiteSpace(holderName))
            throw new ArgumentException("Holder name is required.");

        if (holderName.Length > 100)
            throw new ArgumentException("Holder name cannot exceed 100 characters.");
    }

    private static string GenerateAccountNumber()
    {
        return Random.Shared.Next(1000, 9999).ToString();
    }

    public void ChangeHolderName(string holderName)
    {
        ValidateHolderName(holderName);

        HolderName = holderName;
    }

    public void ChangeBalance(decimal balance)
    {
        if (balance < 0)
        {
            throw new ArgumentException("Balance must be greater than 0");
        }
        Balance = balance;
    }
}