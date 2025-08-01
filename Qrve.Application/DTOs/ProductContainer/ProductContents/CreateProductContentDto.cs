namespace Qrve.Application.DTOs.ProductContainer.ProductContents;
public class CreateProductContentDto
{
    public string ProductId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public bool IsAllergen { get; set; } = false;
}
