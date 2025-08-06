using Qrve.Application.Interfaces.Common;
using Qrve.Domain.Model.ProductContainer;

namespace Qrve.Application.Interfaces.Repositories.ProductContainer.Product;
public interface IProductRepository : IRepositoryBase<Products>
{
    Task<List<Products>> GetByBusinessId(string id);
}