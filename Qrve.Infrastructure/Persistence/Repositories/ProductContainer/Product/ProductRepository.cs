using Microsoft.EntityFrameworkCore;
using Qrve.Application.Interfaces.Repositories.ProductContainer.Product;
using Qrve.Domain.Model.ProductContainer;
using Qrve.Infrastructure.Persistence.Repositories.Common;

namespace Qrve.Infrastructure.Persistence.Repositories.ProductContainer.Product;
public class ProductRepository : RepositoryBase<Products>, IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<List<Products>> GetAllAsync()
    {
        return await _context.Products
            .Include(x => x.Category)
            .Include(x => x.Contents)
            .Include(x => x.Options)
            .Include(x => x.Likes)
                .ThenInclude(like => like.User)
            .Include(x => x.Variants)
            .ToListAsync();
    }

    public override async Task<Products?> GetByIdAsync(string id)
    {
        return await _context.Products
            .Include(x => x.Category)
            .Include(x => x.Contents)
            .Include(x => x.Options)
            .Include(x => x.Likes)
                .ThenInclude(like => like.User)
            .Include(x => x.Variants)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Products>> GetByBusinessId(string id)
    {
        return await _context.Products
           .Where(x => x.BusinessId == id)
           .Include(x => x.Category)
           .Include(x => x.Contents)
           .Include(x => x.Options)
           .Include(x => x.Likes)
               .ThenInclude(like => like.User)
           .Include(x => x.Variants)
           .ToListAsync();
    }
}
