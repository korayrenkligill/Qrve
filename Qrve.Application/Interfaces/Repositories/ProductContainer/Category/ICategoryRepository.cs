using Qrve.Application.Interfaces.Common;
using Qrve.Domain.Model.ProductContainer;

namespace Qrve.Application.Interfaces.Repositories.ProductContainer.Category;
public interface ICategoryRepository : IRepositoryBase<Categories>
{
    Task<List<Categories>> GetByBusinessIdAsync(string businessId);
}
