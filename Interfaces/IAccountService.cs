using BankAccountApi.DTOs;

namespace BankAccountApi.Interfaces;

public interface IAccountService
{
    Task<AccountResponseDto> CreateAsync(CreateAccountDto dto);
    Task<List<AccountResponseDto>> GetAllAsync();
    Task<AccountResponseDto?> GetByIdAsync(int id);
    Task<AccountResponseDto> UpdateAsync(int id, UpdateAccountDto dto);
    Task<AccountResponseDto> DepositAsync(int id, decimal amount);
    Task<AccountResponseDto> WithdrawAsync(int id, decimal amount);
    Task DeleteAsync(int id);
}