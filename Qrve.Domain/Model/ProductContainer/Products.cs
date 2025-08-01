namespace Qrve.Domain.Model.ProductContainer;
public class Products : BaseModel
{
    public string BusinessId { get; set; } = default!;
    public Businesses Business { get; set; } = default!;
    public string CategoryId { get; set; } = default!;
    public Categories Category { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public decimal Price { get; set; } = 0;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int Order { get; set; } = 0;
    public ICollection<ProductContents> Contents { get; set; } = new List<ProductContents>();
    public ICollection<ProductVariants> Variants { get; set; } = new List<ProductVariants>();
    public ICollection<ProductLikes> Likes { get; set; } = new List<ProductLikes>();
    public ICollection<ProductOptions> Options { get; set; } = new List<ProductOptions>();
}

