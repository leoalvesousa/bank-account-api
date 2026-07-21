using BankAccountApi.DTOs;
using BankAccountApi.Interfaces;
using BankAccountApi.Models;

namespace BankAccountApi.AccountServices;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _repository;

    public AccountService(IAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task<AccountResponseDto> CreateAsync(CreateAccountDto dto)
    {
        var account = new Account(dto.HolderName);

        await _repository.AddAsync(account);

        return MapToResponse(account);
    }

    public async Task<List<AccountResponseDto>> GetAllAsync()
    {
        var accounts = await _repository.GetAllAsync();

        return accounts
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<AccountResponseDto?> GetByIdAsync(int id)
    {
        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            return null;

        return MapToResponse(account);
    }

    public async Task<AccountResponseDto> UpdateAsync(int id, UpdateAccountDto dto)
    {
        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            throw new Exception("Conta não encontrada.");

        account.ChangeHolderName(dto.HolderName);

        await _repository.UpdateAsync(account);

        return MapToResponse(account);
    }

    public async Task<AccountResponseDto> DepositAsync(int id, decimal amount)
    {
        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            throw new Exception("Conta não encontrada.");

        account.Deposit(amount);

        await _repository.UpdateAsync(account);

        return MapToResponse(account);
    }

    public async Task<AccountResponseDto> WithdrawAsync(int id, decimal amount)
    {
        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            throw new Exception("Conta não encontrada.");

        account.Withdraw(amount);

        await _repository.UpdateAsync(account);

        return MapToResponse(account);
    }

    public async Task DeleteAsync(int id)
    {
        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            throw new Exception("Conta não encontrada.");

        await _repository.DeleteAsync(id);
    }


    private static AccountResponseDto MapToResponse(Account account)
    {
        return new AccountResponseDto
        {
            Id = account.Id,
            HolderName = account.HolderName,
            AccountNumber = account.AccountNumber,
            Balance = account.Balance
        };
    }
}