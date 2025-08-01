namespace Qrve.Application.DTOs.ProductContainer.ProductVariants;

public class CreateProductVariantsDto
{
    public string ProductId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public decimal AdditionalPrice { get; set; } = 0;
}
