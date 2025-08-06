using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Qrve.Application.DTOs.UserContainer.Auth;
using Qrve.Application.Interfaces.Services.UserContainer.Auth;
using Qrve.Application.Settings;
using Qrve.Domain.Model.UserContainer;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Qrve.Infrastructure.Services.UserContainer.Auth;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;

    public TokenService(IOptions<JwtSettings> jwtOptions)
    {
        _jwtSettings = jwtOptions.Value;
    }

    public TokenResponseDto GenerateToken(Users user)
    {
        var accessToken = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken(user);

        return new TokenResponseDto
        {
            AccessToken = accessToken.Token,
            AccessTokenExpire = accessToken.ExpireDate,
            RefreshToken = refreshToken.Token,
            RefreshTokenExpire = refreshToken.ExpireDate
        };
    }

    public (string Token, DateTime ExpireDate) GenerateAccessToken(Users user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim("token_type", "access")
        };

        var expireDate = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);

        var jwtToken = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expireDate,
            signingCredentials: creds
        );

        var token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        return (token, expireDate);
    }

    public (string Token, DateTime ExpireDate) GenerateRefreshToken(Users user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim("token_type", "refresh"), 
            new Claim("jti", Guid.NewGuid().ToString())
        };

        var expireDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

        var jwtToken = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expireDate,
            signingCredentials: creds
        );

        var token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        return (token, expireDate);
    }

    public ClaimsPrincipal? DecodeToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = _jwtSettings.Issuer,
            ValidAudience = _jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)),
            ClockSkew = TimeSpan.Zero 
        };

        try
        {
            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
            return principal;
        }
        catch
        {
            return null;
        }
    }

    public bool IsRefreshToken(string token)
    {
        var principal = DecodeToken(token);
        if (principal == null) return false;

        var tokenType = principal.FindFirst("token_type")?.Value;
        return tokenType == "refresh";
    }

    public string? GetUserIdFromToken(string token)
    {
        var principal = DecodeToken(token);
        return principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}