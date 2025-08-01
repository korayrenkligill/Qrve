using Qrve.Domain.Model.UserContainer;

namespace Qrve.Domain.Model.ProductContainer;
public class ProductLikes : BaseModel
{
    public string ProductId { get; set; } = default!;
    public Products Product { get; set; } = default!;

    public string UserId { get; set; } = default!;
    public Users User { get; set; } = default!;

    public bool IsLiked { get; set; } = true;
}

