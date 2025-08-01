using Qrve.Application.DTOs.UserContainer.Auth;
using Qrve.Domain.Model.UserContainer;
using System.Security.Claims;

namespace Qrve.Application.Interfaces.Services.UserContainer.Auth
{
    public interface ITokenService
    {
        TokenResponseDto GenerateToken(Users user);
        string CreateRefreshToken();
        ClaimsPrincipal? DecodeToken(string token);
    }
}
