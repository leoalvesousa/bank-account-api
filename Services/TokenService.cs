using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BankAccountApi.Interfaces;
using BankAccountApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace BankAccountApi.Services;

public class TokenService : ITokenService
{
    public string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email)
        };


        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(EnvVars.JwtKey));


        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );


        var token = new JwtSecurityToken(
            issuer: EnvVars.JwtIssuer,
            audience: EnvVars.JwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials
        );


        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}