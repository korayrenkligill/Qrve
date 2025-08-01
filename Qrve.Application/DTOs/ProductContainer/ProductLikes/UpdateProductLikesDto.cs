namespace Qrve.Application.DTOs.ProductContainer.ProductLikes;
public class UpdateProductLikesDto
{
    public string Id { get; set; } = default!;
    public bool IsLiked { get; set; } = true;
}
