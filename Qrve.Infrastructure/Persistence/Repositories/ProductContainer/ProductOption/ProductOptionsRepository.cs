using Microsoft.EntityFrameworkCore;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductOption;
using Qrve.Domain.Model.ProductContainer;
using Qrve.Infrastructure.Persistence.Repositories.Common;

namespace Qrve.Infrastructure.Persistence.Repositories.ProductContainer.ProductContent;
public class ProductOptionsRepository : RepositoryBase<ProductOptions>, IProductOptionsRepository
{
    private readonly AppDbContext _context;

    public ProductOptionsRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }
    public async Task<IEnumerable<ProductOptions>> GetByProductId(string productId)
    {
        return await _context.ProductOptions
                            .AsQueryable()
                            .Where(p => p.ProductId == productId)
                            .ToListAsync();

    }
}
