namespace Qrve.Application.DTOs.ProductContainer.ProductLikes;
public class CreateProductLikesDto
{
    public string ProductId { get; set; } = default!;
    public bool IsLiked { get; set; } = true;
}
