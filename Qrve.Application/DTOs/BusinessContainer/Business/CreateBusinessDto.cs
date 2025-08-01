using Qrve.Domain.Enums.Businesses;

namespace Qrve.Application.DTOs.BusinessContainer.Business;
public class CreateBusinessDto
{
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public BusinessType Type { get; set; }
}
