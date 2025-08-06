using Qrve.Application.DTOs.ProductContainer.Product;

namespace Qrve.Application.DTOs.ProductContainer.Category;
public class CategoryResponseWithoutProductsDto
{
    public string Id { get; set; } = default!;
    public string BusinessId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public int Order { get; set; } = default;
    public DateTime CreatedDate { get; set; }
    public int ProductCount { get; set; } = 0;
}