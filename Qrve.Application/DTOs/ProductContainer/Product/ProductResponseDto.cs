using Qrve.Application.DTOs.ProductContainer.ProductContents;
using Qrve.Application.DTOs.ProductContainer.ProductLikes;
using Qrve.Application.DTOs.ProductContainer.ProductOptions;
using Qrve.Application.DTOs.ProductContainer.ProductVariants;

namespace Qrve.Application.DTOs.ProductContainer.Product;
public class ProductResponseDto
{
    public string Id { get; set; } = default!;
    public string BusinessId { get; set; } = default!;
    public string CategoryId { get; set; } = default!;
    public string CategoryName { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public decimal Price { get; set; } = 0;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int Order { get; set; } = 0;
    public DateTime CreatedDate { get; set; }
    public List<ProductContentResponseDto> Contents { get; set; } = new List<ProductContentResponseDto>();
    public List<ProductLikesResponseDto> Likes { get; set; } = new List<ProductLikesResponseDto>();
    public List<ProductOptionsResponseDto> Options { get; set; } = new List<ProductOptionsResponseDto>();
    public List<ProductVariantsResponseDto> Variants { get; set; } = new List<ProductVariantsResponseDto>();
}