using Qrve.Application.Interfaces.Common;
using Qrve.Domain.Enums.Businesses;
using Qrve.Domain.Model;

namespace Qrve.Application.Interfaces.Repositories.BusinessContainer.Business;
public interface IBusinessesRepository : IRepositoryBase<Businesses>
{

    Task<Businesses?> GetBySlugAsync(string slug, bool included = false);
    Task<IEnumerable<Businesses>> GetByTypeAsync(BusinessType type, bool included = false);

}