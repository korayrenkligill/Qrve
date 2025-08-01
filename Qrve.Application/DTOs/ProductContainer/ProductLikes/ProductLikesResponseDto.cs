namespace Qrve.Application.DTOs.ProductContainer.ProductLikes;
public class ProductLikesResponseDto
{
    public string Id { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public bool IsLiked { get; set; } = true;
    public DateTime CreatedDate { get; set; }
}
