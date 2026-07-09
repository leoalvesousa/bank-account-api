using BankAccountApi.Models;

namespace BankAccountApi.Interfaces;

public interface IAccountRepository
{
    Task AddAsync(Account account);

    Task<List<Account>> GetAllAsync();

    Task<Account?> GetByIdAsync(int id);

    Task UpdateAsync(Account account);

    Task DeleteAsync(int id);
}