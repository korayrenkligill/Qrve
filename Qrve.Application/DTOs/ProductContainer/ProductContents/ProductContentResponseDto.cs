namespace Qrve.Application.DTOs.ProductContainer.ProductContents;
public class ProductContentResponseDto
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public bool IsAllergen { get; set; } = false;
    public DateTime CreatedDate { get; set; }
}
