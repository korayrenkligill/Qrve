using Qrve.Application.Interfaces.Common;
using Qrve.Domain.Model.ProductContainer;

namespace Qrve.Application.Interfaces.Repositories.ProductContainer.ProductVariant;
public interface IProductVariantsRepository : IRepositoryBase<ProductVariants>
{
    Task<IEnumerable<ProductVariants>> GetByProductId(string productId);
}
