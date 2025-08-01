namespace Qrve.Application.DTOs.ProductContainer.Category;
public class UpdateCategoryDto
{
    public string Id { get; set; } = default!;
    public string? Name { get; set; }
    public int? Order {  get; set; }
}
