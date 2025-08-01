namespace Qrve.Application.DTOs.ProductContainer.Category;
public class CreateCategoryDto
{
    public string BusinessId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public int Order {  get; set; }
}
