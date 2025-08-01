using Qrve.Domain.Model;

namespace Qrve.Application.DTOs.ProductContainer.ProductOptions;
public class ProductOptionsResponseDto
{
    public string Id { get; set; } = default!;
    public string OptionName { get; set; } = default!;
    public decimal ExtraPrice { get; set; } = 0;
    public bool IsRequired { get; set; } = false;
    public DateTime CreatedDate { get; set; } 
}
