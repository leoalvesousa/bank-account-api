using BankAccountApi.DTOs;

namespace BankAccountApi.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(CreateUserDto dto);

    Task<LoginResponseDto> LoginAsync(LoginDto dto);
}