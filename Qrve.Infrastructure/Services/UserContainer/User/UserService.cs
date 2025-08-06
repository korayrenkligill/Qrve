using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using Qrve.Application.DTOs.UserContainer.Auth;
using Qrve.Application.DTOs.UserContainer.User;
using Qrve.Application.Interfaces.Common;
using Qrve.Application.Interfaces.Repositories.UserContainer.User;
using Qrve.Application.Interfaces.Services.UserContainer.Auth;
using Qrve.Application.Interfaces.Services.UserContainer.User;
using Qrve.Application.Wrappers;
using Qrve.Domain.Model.UserContainer;

namespace Qrve.Infrastructure.Services.UserContainer.User;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IActiveUser _activeUser;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMemoryCache _memoryCache;
    private readonly IEmailService _emailService;

    public UserService(
        IUserRepository userRepository,
        ITokenService tokenService,
        IActiveUser activeUser,
        IUnitOfWork unitOfWork,
        IMemoryCache memoryCache,
        IEmailService emailService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _activeUser = activeUser;
        _unitOfWork = unitOfWork;
        _memoryCache = memoryCache;
        _emailService = emailService;
    }

    public async Task<Response<TokenResponseDto>> RegisterAsync(RegisterDto dto)
    {
        var existing = await _userRepository.GetByEmailAsync(dto.Email);
        if (existing != null)
            return Response<TokenResponseDto>.Fail("Email zaten kayıtlı.", 400);

        var newUser = new Users
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
        };

        await _userRepository.AddAsync(newUser);
        await _unitOfWork.SaveChangesAsync();

        var token = _tokenService.GenerateToken(newUser);
        return Response<TokenResponseDto>.Success(token, "Kayıt başarılı");
    }

    public async Task<Response<TokenResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Response<TokenResponseDto>.Fail("Email veya şifre yanlış", 401);

        var token = _tokenService.GenerateToken(user);
        return Response<TokenResponseDto>.Success(token, "Giriş başarılı");
    }

    public async Task<Response<List<ProfileDto>>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        var Response = users.Select(u => new ProfileDto
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            CreatedDate = u.CreatedDate,
        }).ToList();

        return Response<List<ProfileDto>>.Success(Response, "Profiller başarıyla listelendi");
    }

    public async Task<Response<bool>> ChangePasswordAsync(ChangePasswordDto dto)
    {
        if (dto.NewPassword != dto.NewPasswordConfirm)
            return Response<bool>.Fail("Şifreler Eşleşmiyor!", 400);

        var userId = _activeUser.UserId;
        var currentUser = await _userRepository.GetByIdAsync(userId);

        if (currentUser == null)
            return Response<bool>.Fail("Kullanıcı bulunamadı!", 404);

        var passwordMatch = BCrypt.Net.BCrypt.Verify(dto.OldPassword, currentUser.PasswordHash);
        if (!passwordMatch)
            return Response<bool>.Fail("Yanlış şifre girildi!", 401);

        currentUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _userRepository.UpdateAsync(currentUser);
        await _unitOfWork.SaveChangesAsync();

        return Response<bool>.Success(true, "Şifre başarıyla güncellendi");
    }

    public async Task<Response<bool>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);
        if (user == null)
            return Response<bool>.Fail("Kullanıcı bulunamadı.");

        var otpCode = new Random().Next(1000, 9999).ToString();

        _memoryCache.Set($"otp_{dto.Email}", otpCode, TimeSpan.FromMinutes(5));

        var subject = "Şifre Sıfırlama Kodu";
        var body = $"Şifre sıfırlama için OTP kodunuz: {otpCode}";

        var mailResult = await _emailService.SendEmailAsync(dto.Email, subject, body);
        if (!mailResult)
            return Response<bool>.Fail("Mail gönderilemedi");

        return Response<bool>.Success(true, "Mail gönderildi");
    }

    public async Task<Response<bool>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var currentUser = await _userRepository.GetByEmailAsync(dto.Email);
        if (currentUser == null)
            return Response<bool>.Fail("Kullanıcı bulunamadı.");

        if (!_memoryCache.TryGetValue($"otp_{dto.Email}", out string otpInCache))
            return Response<bool>.Fail("OTP süresi dolmuş ya da geçersiz.");

        if (otpInCache != dto.Code)
            return Response<bool>.Fail("OTP kodu yanlış.");

        currentUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _userRepository.UpdateAsync(currentUser);
        await _unitOfWork.SaveChangesAsync();

        _memoryCache.Remove($"otp_{dto.Email}");

        return Response<bool>.Success(true, "Şifre değiştirildi");
    }

    public async Task<Response<ProfileDto>> GetProfileAsync()
    {
        var userId = _activeUser.UserId;
        var currentUser = await _userRepository.GetByIdAsync(userId);

        if (currentUser == null)
            return Response<ProfileDto>.Fail("Kullanıcı bulunamadı!", 404);
        var user = new ProfileDto
        {
            Id = userId,
            FullName = currentUser.FullName,
            Email = currentUser.Email,
            CreatedDate = currentUser.CreatedDate,
        };
        return Response<ProfileDto>.Success(user, "Al sana profil");
    }
    public async Task<Response<bool>> UpdateProfileAsync(UpdateProfileDto dto)
    {
        var userId = _activeUser.UserId;
        var currentUser = await _userRepository.GetByIdAsync(userId);

        if (currentUser == null)
            return Response<bool>.Fail("Kullanıcı bulunamadı!", 404);

        currentUser.FullName = dto.FullName;

        await _userRepository.UpdateAsync(currentUser);
        await _unitOfWork.SaveChangesAsync();

        return Response<bool>.Success(true, "Başarıyla güncellendi");
    }

    public async Task<Response<ProfileDto>> GetUserByIdAsync(string Id)
    {
        var user = await _userRepository.GetByIdAsync(Id);
        if (user == null)
            return Response<ProfileDto>.Fail("Kullanıcı bulunamadı!");

        var Response = new ProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            CreatedDate = user.CreatedDate,
        };

        return Response<ProfileDto>.Success(Response, "Profiller başarıyla listelendi");
    }

    public async Task<Response<TokenResponseDto>> RefreshTokenAsync(RefreshTokenDto dto)
    {
        try
        {
            if (string.IsNullOrEmpty(dto.RefreshToken))
                return Response<TokenResponseDto>.Fail("Refresh token boş olamaz!");

            if (!_tokenService.IsRefreshToken(dto.RefreshToken))
                return Response<TokenResponseDto>.Fail("Geçersiz token!");

            var userId = _tokenService.GetUserIdFromToken(dto.RefreshToken);
            if (string.IsNullOrEmpty(userId))
                return Response<TokenResponseDto>.Fail("Kullanıcı bulunamadı!");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return Response<TokenResponseDto>.Fail("Kullanıcı bulunamadı!");

            var newTokens = _tokenService.GenerateToken(user);

            return Response<TokenResponseDto>.Success(newTokens, "Yeni tokenler üretildi");
        }
        catch
        {
            return Response<TokenResponseDto>.Fail("Bir sorun ile karşılaşıldı!");
        }
    }

    public async Task<Response<ProfileDto>> GetByEmail(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
            return Response<ProfileDto>.Fail("Kullanıcı bulunamadı!", 404);

        var response = new ProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            CreatedDate = user.CreatedDate,
        };
        return Response<ProfileDto>.Success(response, "Kullanıcı bulundu");
    }
}
