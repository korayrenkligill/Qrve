namespace Qrve.Domain.Model.ProductContainer;
public class ProductVariants : BaseModel
{
    public string ProductId { get; set; } = default!;
    public Products Product { get; set; } = default!;

    public string Name { get; set; } = default!;
    public decimal AdditionalPrice { get; set; } = 0;
}

