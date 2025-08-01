namespace Qrve.Domain.Model.ProductContainer;
public class ProductOptions : BaseModel
{
    public string ProductId { get; set; } = default!;
    public Products Product { get; set; } = default!;

    public string OptionName { get; set; } = default!;
    public decimal ExtraPrice { get; set; } = 0;
    public bool IsRequired { get; set; } = false;
}

