namespace BankAccountApi.Models;

public class Account
{
    public int Id { get; private set; }
    public string HolderName { get; private set; }
    public decimal Balance { get; private set; }
    public string AccountNumber { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Account(string holderName, string accountNumber)
    {
        ValidateHolderName(holderName);
        ValidateAccountNumber(accountNumber);

        HolderName = holderName;
        AccountNumber = accountNumber;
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

    private static void ValidateAccountNumber(string accountNumber)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number is required.");

        if (accountNumber.Length != 4)
            throw new ArgumentException("Account number must contain 4 digits.");

        if (!accountNumber.All(char.IsDigit))
            throw new ArgumentException("Account number must contain only numbers.");
    }
}