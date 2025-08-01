namespace Qrve.Application.DTOs.ProductContainer.Product;
public class CreateProductDto
{
    public string BusinessId { get; set; } = default!;
    public string CategoryId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public decimal Price { get; set; } = 0;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int Order { get; set; } = 0;
}
