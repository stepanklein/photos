using Photos.App.Config;
using Photos.Data.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Photos.Data.Entities;
using Photos.App.Models;

namespace Photos.App.Services;

public interface IAuthService
{
    Task<string?> Login(LoginModel loginModel);
}

sealed class AuthService(IUserRepository userRepository, AuthConfig config) : IAuthService
{

    public async Task<string?> Login(LoginModel loginModel)
    {
        var user = await userRepository.GetByUsername(loginModel.Username);
        if (user is null)
        {
            return null;
        }

        var passwordHash = PasswordHasher.ComputeHash(loginModel.Password);

        if (user.PasswordHash != user.PasswordHash)
        {
            return null;
        }

        return GenerateToken(user);
    }

    private string GenerateToken(UserEntity user)
    {
        var subject = new ClaimsIdentity(GetClaims(user));
        return CreateToken(subject, DateTime.UtcNow.AddDays(config.ValidityInDays));

    }




    private string CreateToken(ClaimsIdentity subject, DateTime? expireDate)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(config.ApiSecret);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = subject,
            Expires = expireDate,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature),
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }


    private static IEnumerable<Claim> GetClaims(UserEntity user)
    {
        yield return new Claim(ClaimTypes.Name, user.Username);
        yield return new Claim(ClaimTypes.NameIdentifier, user.Username);
    }
}
