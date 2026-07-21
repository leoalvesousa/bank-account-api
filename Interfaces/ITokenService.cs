using BankAccountApi.Models;

namespace BankAccountApi.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}