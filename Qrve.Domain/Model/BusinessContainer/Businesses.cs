using Qrve.Domain.Enums.Businesses;
using Qrve.Domain.Model.ProductContainer;

namespace Qrve.Domain.Model;
public class Businesses : BaseModel
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string Slug { get; set; } = default!;
    public string? LogoUrl { get; set; }
    public BusinessType Type { get; set; }
    public ICollection<Products> Products { get; set; } = new List<Products>();
    public ICollection<Categories> Categories { get; set; } = new List<Categories>();

}
