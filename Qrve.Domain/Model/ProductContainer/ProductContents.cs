namespace Qrve.Domain.Model.ProductContainer;
public class ProductContents : BaseModel
{
    public string ProductId { get; set; } = default!;
    public Products Product { get; set; } = default!;

    public string Name { get; set; } = default!;
    public bool IsAllergen { get; set; } = false;
}
