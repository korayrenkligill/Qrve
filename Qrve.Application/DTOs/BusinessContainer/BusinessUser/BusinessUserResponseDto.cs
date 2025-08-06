using Qrve.Domain.Enums.Businesses;
using Qrve.Domain.Enums.BusinessUsers;

namespace Qrve.Application.DTOs.BusinessContainer.BusinessUser;
public class BusinessUserResponseDto
{
    public string Id { get; set; } = default!;
    public BusinessUserType Role { get; set; } = default!;
    public UserHolderDto User { get; set; } = default!;
    public BusinessHolderDto Business { get; set; } = default!;
    public DateTime CreatedDate;
}

public class UserHolderDto
{
    public string Id { get; set; } = default!;
    public string FullName { get; set; } = default!;
}
public class BusinessHolderDto
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string? LogoUrl { get; set; }
    public BusinessType Type { get; set; }

}
