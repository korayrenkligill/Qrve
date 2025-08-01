namespace Qrve.Application.DTOs.ProductContainer.ProductContents;
public class UpdateProductContentDto
{
    public string Id { get; set; } = default!;
    public string? Name { get; set; }
    public bool? IsAllergen { get; set; }
}
