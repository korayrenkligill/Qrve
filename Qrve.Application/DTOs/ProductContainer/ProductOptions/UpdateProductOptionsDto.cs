using Qrve.Domain.Model;

namespace Qrve.Application.DTOs.ProductContainer.ProductOptions;
public class UpdateProductOptionsDto
{
    public string Id { get; set; } = default!;
    public string? OptionName { get; set; } = default!;
    public decimal? ExtraPrice { get; set; } = 0;
    public bool? IsRequired { get; set; } = false;
}
