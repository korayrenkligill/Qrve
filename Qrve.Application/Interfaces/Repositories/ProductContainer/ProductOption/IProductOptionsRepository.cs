using Qrve.Application.Interfaces.Common;
using Qrve.Domain.Model.ProductContainer;

namespace Qrve.Application.Interfaces.Repositories.ProductContainer.ProductOption;
public interface IProductOptionsRepository : IRepositoryBase<ProductOptions>
{
    Task<IEnumerable<ProductOptions>> GetByProductId(string productId);
}
