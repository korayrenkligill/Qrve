using Qrve.Domain.Enums.BusinessUsers;

namespace Qrve.Application.DTOs.BusinessContainer.BusinessUser;
public class CreateBusinessUserDto
{
    public string UserId { get; set; } = default!;
    public string BusinessId { get; set; } = default!;
    public BusinessUserType Role { get; set; } = default!;
}
