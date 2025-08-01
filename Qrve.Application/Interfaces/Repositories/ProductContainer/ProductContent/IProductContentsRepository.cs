using Qrve.Application.Interfaces.Common;
using Qrve.Domain.Model.ProductContainer;

namespace Qrve.Application.Interfaces.Repositories.ProductContainer.ProductContent;
public interface IProductContentsRepository : IRepositoryBase<ProductContents>
{
    Task<IEnumerable<ProductContents>> GetByProductId(string productId);
}
