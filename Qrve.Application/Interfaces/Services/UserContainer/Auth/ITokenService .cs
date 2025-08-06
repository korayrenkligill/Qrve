using Qrve.Application.DTOs.UserContainer.Auth;
using Qrve.Domain.Model.UserContainer;
using System.Security.Claims;

namespace Qrve.Application.Interfaces.Services.UserContainer.Auth
{
    public interface ITokenService
    {
        TokenResponseDto GenerateToken(Users user);
        (string Token, DateTime ExpireDate) GenerateAccessToken(Users user);
        (string Token, DateTime ExpireDate) GenerateRefreshToken(Users user);
        ClaimsPrincipal? DecodeToken(string token);
        bool IsRefreshToken(string token);
        string? GetUserIdFromToken(string token);
    }
}
