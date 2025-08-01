using Microsoft.EntityFrameworkCore;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductContent;
using Qrve.Domain.Model.ProductContainer;
using Qrve.Infrastructure.Persistence.Repositories.Common;

namespace Qrve.Infrastructure.Persistence.Repositories.ProductContainer.ProductContent;
public class ProductContentsRepository : RepositoryBase<ProductContents>, IProductContentsRepository
{
    private readonly AppDbContext _context;

    public ProductContentsRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }
    public async Task<IEnumerable<ProductContents>> GetByProductId(string productId)
    {
        return await _context.ProductContents
                            .AsQueryable()
                            .Where(p => p.ProductId == productId)
                            .ToListAsync();

    }
}
