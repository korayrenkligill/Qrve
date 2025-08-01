using Qrve.Application.Interfaces.Common;
using Qrve.Domain.Model.UserContainer;

namespace Qrve.Application.Interfaces.Repositories.UserContainer.User;
public interface IUserRepository : IRepositoryBase<Users>
{
    Task<Users?> GetByEmailAsync(string email);
    Task<bool> AnyByEmailAsync(string email);
}
