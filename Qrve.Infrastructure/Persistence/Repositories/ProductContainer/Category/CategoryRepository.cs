using Microsoft.EntityFrameworkCore;
using Qrve.Application.Interfaces.Repositories.ProductContainer.Category;
using Qrve.Domain.Model.ProductContainer;
using Qrve.Infrastructure.Persistence.Repositories.Common;

namespace Qrve.Infrastructure.Persistence.Repositories.ProductContainer.Category;
public class CategoryRepository : RepositoryBase<Categories>, ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }
    public override async Task<List<Categories>> GetAllAsync()
    {
        return await _context.Categories
            .Include(x => x.Products)
            .ToListAsync();
    }
    public override async Task<Categories?> GetByIdAsync(string id)
    {
        return await _context.Categories
            .Include(x => x.Products)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Categories>> GetByBusinessIdAsync(string businessId)
    {
        return await _context.Categories.Where(b => b.BusinessId == businessId).Include(b => b.Business).Include(b => b.Products).ToListAsync();
    }

}
