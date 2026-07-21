using BankAccountApi.DTOs;
using BankAccountApi.Interfaces;
using BankAccountApi.Models;
using Microsoft.AspNetCore.Identity;

namespace BankAccountApi.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly PasswordHasher<User> _passwordHasher;
    private readonly ITokenService _tokenService;

    public UserService(IUserRepository repository, ITokenService tokenService)
    {
        _repository = repository;
        _tokenService = tokenService;
        _passwordHasher = new PasswordHasher<User>();
    }

    public async Task<UserResponseDto> RegisterAsync(CreateUserDto dto)
    {
        var existingUser = await _repository.GetByEmailAsync(dto.Email);

        if (existingUser is not null)
            throw new Exception("E-mail already registered.");

        var user = new User(
            dto.Name,
            dto.Email,
            string.Empty
        );

        var passwordHash = _passwordHasher.HashPassword(user, dto.Password);

        user.ChangePassword(passwordHash);

        await _repository.AddAsync(user);

        return MapToResponse(user);
    }

public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
{
    var user = await _repository.GetByEmailAsync(dto.Email);

    if (user is null)
        throw new Exception("Invalid email or password.");

    var result = _passwordHasher.VerifyHashedPassword(
        user,
        user.PasswordHash,
        dto.Password);

    if (result == PasswordVerificationResult.Failed)
        throw new Exception("Invalid email or password.");


    var token = _tokenService.GenerateToken(user);

    return new LoginResponseDto
    {
        Token = token
    };
}

    private static UserResponseDto MapToResponse(User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }
}