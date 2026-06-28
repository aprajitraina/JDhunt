using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JDhunt.Api.Configuration;
using JDhunt.Application.DTOs;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace JDhunt.Api.Services;

public interface IAuthService
{
    LoginResponse? Authenticate(LoginRequest request);
}

public class AuthService : IAuthService
{
    private readonly AppAuthSettings _appAuth;
    private readonly JwtSettings _jwtSettings;

    public AuthService(IOptions<AppAuthSettings> appAuth, IOptions<JwtSettings> jwtSettings)
    {
        _appAuth = appAuth.Value;
        _jwtSettings = jwtSettings.Value;
    }

    public LoginResponse? Authenticate(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(_appAuth.Username) || string.IsNullOrWhiteSpace(_appAuth.Password))
        {
            return null;
        }

        var usernameMatch = string.Equals(request.Username, _appAuth.Username, StringComparison.Ordinal);
        var passwordMatch = string.Equals(request.Password, _appAuth.Password, StringComparison.Ordinal);

        if (!usernameMatch || !passwordMatch)
        {
            return null;
        }

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);
        var token = GenerateToken(request.Username, expiresAt);

        return new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            Username = request.Username
        };
    }

    private string GenerateToken(string username, DateTime expiresAt)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
