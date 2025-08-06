using Qrve.Application.DTOs.ProductContainer.Product;
using Qrve.Application.DTOs.ProductContainer.ProductContents;
using Qrve.Application.DTOs.ProductContainer.ProductLikes;
using Qrve.Application.DTOs.ProductContainer.ProductOptions;
using Qrve.Application.DTOs.ProductContainer.ProductVariants;
using Qrve.Application.Wrappers;

namespace Qrve.Application.Interfaces.Services.ProductContainer.Product;
public interface IProductService
{
    Task<Response<List<ProductResponseDto>>> GetAllProducts();
    Task<Response<ProductResponseDto>> GetProduct(string id);
    Task<Response<List<ProductResponseDto>>> GetByBusinessId(string id);
    Task<Response> CreateProduct(CreateProductDto dto);
    Task<Response> UpdateProduct(UpdateProductDto dto);
    Task<Response> DeleteProduct(string id);
    Task<Response> ChangeIsActive(string id,bool status);
    Task<Response> AddProductContent(CreateProductContentDto dto);
    Task<Response> UpdateProductContent(UpdateProductContentDto dto);
    Task<Response> DeleteProductContent(string id);
    Task<Response<List<ProductContentResponseDto>>> GetProductContentByProductId(string id);
    Task<Response<List<ProductLikeCompactDto>>> LikeOrDisslikeByBusinessId(string businessId);
    Task<Response> LikeOrDisslikeProject(CreateProductLikesDto dto);
    Task<Response> DeleteLikeOrDisslikeProject(string id);
    Task<Response> AddProductOption(CreateProductOptionsDto dto);
    Task<Response> UpdateProductOption(UpdateProductOptionsDto dto);
    Task<Response> DeleteProductOption(string id);
    Task<Response<List<ProductOptionsResponseDto>>> GetProductOptionsByProductId(string id);
    Task<Response> AddProductVariants(CreateProductVariantsDto dto);
    Task<Response> UpdateProductVariants(UpdateProductVariantsDto dto);
    Task<Response> DeleteProductVariants(string id);
    Task<Response<List<ProductVariantsResponseDto>>> GetProductVariantsByProductId(string id);
}
