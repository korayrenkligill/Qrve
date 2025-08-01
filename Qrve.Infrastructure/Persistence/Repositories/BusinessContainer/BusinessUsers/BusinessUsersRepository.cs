using Microsoft.EntityFrameworkCore;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.BusinessUsers;
using Qrve.Infrastructure.Persistence.Repositories.Common;

namespace Qrve.Infrastructure.Persistence.Repositories.BusinessContainer.BusinessUsers;
public class BusinessUsersRepository : RepositoryBase<Domain.Model.BusinessContainer.BusinessUsers>, IBusinessUsersRepository
{
    private readonly AppDbContext _context;

    public BusinessUsersRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }
    public override async Task<List<Domain.Model.BusinessContainer.BusinessUsers>> GetAllAsync()
    {
        return await _context.BusinessUsers
            .Include(x => x.User)
            .Include(x => x.Business)
            .ToListAsync();
    }
    public override async Task<Domain.Model.BusinessContainer.BusinessUsers?> GetByIdAsync(string id)
    {
        return await _context.BusinessUsers
           .Include(x => x.User)
           .Include(x => x.Business)
           .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IEnumerable<Domain.Model.BusinessContainer.BusinessUsers>> GetByBusinessIdAsync(string businessId)
    {
        return await _context.BusinessUsers.Where(b => b.BusinessId == businessId).Include(b => b.Business).Include(u => u.User).ToListAsync();
    }

    public async Task<IEnumerable<Domain.Model.BusinessContainer.BusinessUsers>> GetByUserIdAsync(string userId)
    {
        return await _context.BusinessUsers.Where(b => b.UserId == userId).Include(b => b.Business).Include(u => u.User).ToListAsync();
    }

    public async Task<Domain.Model.BusinessContainer.BusinessUsers?> GetByBusinessIdAndUserIdAsync(string businessId, string userId)
    {
        return await _context.BusinessUsers
            .FirstOrDefaultAsync(x => x.BusinessId == businessId && x.UserId == userId);
    }

}
