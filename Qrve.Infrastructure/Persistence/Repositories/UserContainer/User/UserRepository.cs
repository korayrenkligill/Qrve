using Microsoft.EntityFrameworkCore;
using Qrve.Application.Interfaces.Repositories.UserContainer.User;
using Qrve.Domain.Model.UserContainer;
using Qrve.Infrastructure.Persistence.Repositories.Common;

namespace Qrve.Infrastructure.Persistence.Repositories.UserContainer.User;
public class UserRepository : RepositoryBase<Users>, IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Users?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> AnyByEmailAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }
}
