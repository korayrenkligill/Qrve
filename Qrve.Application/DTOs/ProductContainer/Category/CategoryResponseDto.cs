using Qrve.Application.DTOs.ProductContainer.Product;

namespace Qrve.Application.DTOs.ProductContainer.Category;
public class CategoryResponseDto
{
    public string Id { get; set; } = default!;
    public string BusinessId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public int Order { get; set; } = default;
    public List<ProductResponseDto> Products { get; set; } = new List<ProductResponseDto>();
    public DateTime CreatedDate { get; set; }
}