using Qrve.Application.Interfaces.Common;

namespace Qrve.Application.Interfaces.Repositories.BusinessContainer.BusinessUsers;
public interface IBusinessUsersRepository : IRepositoryBase<Domain.Model.BusinessContainer.BusinessUsers>
{
    Task<IEnumerable<Domain.Model.BusinessContainer.BusinessUsers>> GetByBusinessIdAsync(string businessId);
    Task<IEnumerable<Domain.Model.BusinessContainer.BusinessUsers>> GetByUserIdAsync(string userId);
    Task<Domain.Model.BusinessContainer.BusinessUsers?> GetByBusinessIdAndUserIdAsync(string businessId, string userId);
}