namespace Qrve.Domain.Model.ProductContainer;
public class Categories : BaseModel
{
    public string BusinessId { get; set; } = default!;
    public Businesses Business { get; set; } = default!;
    public string Name { get; set; } = default!;
    public int Order { get; set; } = default;
    public ICollection<Products> Products { get; set; } = new List<Products>();
}
