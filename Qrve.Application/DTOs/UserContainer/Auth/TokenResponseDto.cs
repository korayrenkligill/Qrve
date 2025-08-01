namespace Qrve.Application.DTOs.UserContainer.Auth;
public class TokenResponseDto
{
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
    public DateTime AccessTokenExpire { get; set; } = default!;
    public DateTime RefreshTokenExpire { get; set; } = default!;
}

