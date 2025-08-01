using Microsoft.EntityFrameworkCore;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.Business;
using Qrve.Domain.Enums.Businesses;
using Qrve.Domain.Model;
using Qrve.Infrastructure.Persistence.Repositories.Common;

namespace Qrve.Infrastructure.Persistence.Repositories.BusinessContainer.Business;
public class BusinessesRepository : RepositoryBase<Businesses>, IBusinessesRepository
{
    private readonly AppDbContext _context;

    public BusinessesRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }


    public async Task<Businesses?> GetBySlugAsync(string slug, bool included = false)
    {
        var query = _context.Businesses.AsQueryable();

        if (included)
            query = query
                       .Include(b => b.Categories)
                       .Include(b => b.Products)
                           .ThenInclude(p => p.Contents)
                       .Include(b => b.Products)
                           .ThenInclude(p => p.Options)
                       .Include(b => b.Products)
                           .ThenInclude(p => p.Likes)
                               .ThenInclude(l => l.User)
                       .Include(b => b.Products)
                           .ThenInclude(p => p.Variants);

        return await query.FirstOrDefaultAsync(b => b.Slug == slug);
    }

    public async Task<IEnumerable<Businesses>> GetByTypeAsync(BusinessType type, bool included = false)
    {
        var query = _context.Businesses.Where(b => b.Type == type);

        if (included)
            query = query
                       .Include(b => b.Categories)
                       .Include(b => b.Products)
                           .ThenInclude(p => p.Contents)
                       .Include(b => b.Products)
                           .ThenInclude(p => p.Options)
                       .Include(b => b.Products)
                           .ThenInclude(p => p.Likes)
                               .ThenInclude(l => l.User)
                       .Include(b => b.Products)
                           .ThenInclude(p => p.Variants);

        return await query.ToListAsync();
    }
}
