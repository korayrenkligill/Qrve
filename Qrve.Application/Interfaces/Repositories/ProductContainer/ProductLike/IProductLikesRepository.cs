using Qrve.Application.DTOs.ProductContainer.ProductLikes;
using Qrve.Application.Interfaces.Common;
using Qrve.Domain.Model.ProductContainer;

namespace Qrve.Application.Interfaces.Repositories.ProductContainer.ProductLike;
public interface IProductLikesRepository : IRepositoryBase<ProductLikes>
{
    Task<IEnumerable<ProductLikes>> GetByProductId(string productId);
    Task<IEnumerable<ProductLikeCompactDto>> GetByBusinessId(string businessId);
}
