using Qrve.Domain.Enums.BusinessUsers;

namespace Qrve.Application.DTOs.BusinessContainer.BusinessUser;
public class UpdateBusinessUserDto
{
    public string? UserId { get; set; }
    public string? BusinessId { get; set; }
    public BusinessUserType? Role { get; set; }
}
