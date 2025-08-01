namespace Qrve.Application.DTOs.ProductContainer.Product;
public class UpdateProductDto
{
    public string Id { get; set; } = default!;
    public string? CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool? IsActive { get; set; }
    public int? Order { get; set; }
}
