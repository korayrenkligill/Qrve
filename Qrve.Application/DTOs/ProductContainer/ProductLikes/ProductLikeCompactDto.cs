namespace Qrve.Application.DTOs.ProductContainer.ProductLikes;
public class ProductLikeCompactDto
{
    public string ProductId { get; set; } = default!;
    public string ProductName { get; set; } = default!;
    public string UserId { get; set; } = default!;
    public string UserFullName { get; set; } = default!;
    public bool IsLiked { get; set; }
    public DateTime CreatedDate { get; set; }
}

