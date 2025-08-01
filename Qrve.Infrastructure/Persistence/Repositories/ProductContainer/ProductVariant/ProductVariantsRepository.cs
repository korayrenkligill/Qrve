using Microsoft.EntityFrameworkCore;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductVariant;
using Qrve.Domain.Model.ProductContainer;
using Qrve.Infrastructure.Persistence.Repositories.Common;

namespace Qrve.Infrastructure.Persistence.Repositories.ProductContainer.ProductContent;
public class ProductVariantsRepository : RepositoryBase<ProductVariants>, IProductVariantsRepository
{
    private readonly AppDbContext _context;

    public ProductVariantsRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }
    public async Task<IEnumerable<ProductVariants>> GetByProductId(string productId)
    {
        return await _context.ProductVariants
                            .AsQueryable()
                            .Where(p => p.ProductId == productId)
                            .ToListAsync();

    }
}
