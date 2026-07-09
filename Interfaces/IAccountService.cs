using BankAccountApi.DTOs;

namespace BankAccountApi.Interfaces;

public interface IAccountService
{
    Task<AccountResponseDto> CreateAsync(CreateAccountDto dto);

    Task<List<AccountResponseDto>> GetAllAsync();

    Task<AccountResponseDto> UpdateAsync(int id, UpdateAccountDto dto);

    Task DeleteAsync(int id);
}