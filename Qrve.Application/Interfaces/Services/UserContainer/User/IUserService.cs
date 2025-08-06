using Qrve.Application.DTOs.UserContainer.Auth;
using Qrve.Application.DTOs.UserContainer.User;
using Qrve.Application.Wrappers;

namespace Qrve.Application.Interfaces.Services.UserContainer.User;
public interface IUserService
{
    Task<Response<TokenResponseDto>> RegisterAsync(RegisterDto dto);
    Task<Response<TokenResponseDto>> LoginAsync(LoginDto dto);
    Task<Response<bool>> ChangePasswordAsync(ChangePasswordDto dto);
    Task<Response<bool>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<Response<bool>> ResetPasswordAsync(ResetPasswordDto dto);

    Task<Response<ProfileDto>> GetProfileAsync();
    Task<Response<bool>> UpdateProfileAsync(UpdateProfileDto dto);

    Task<Response<List<ProfileDto>>> GetAllUsersAsync();
    Task<Response<ProfileDto>> GetUserByIdAsync(string Id);
    Task<Response<TokenResponseDto>> RefreshTokenAsync(RefreshTokenDto dto);
    Task<Response<ProfileDto>> GetByEmail(string email);
}
