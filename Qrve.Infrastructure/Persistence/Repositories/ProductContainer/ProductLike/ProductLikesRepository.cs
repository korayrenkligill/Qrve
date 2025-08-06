using Microsoft.EntityFrameworkCore;
using Qrve.Application.DTOs.ProductContainer.ProductLikes;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductContent;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductLike;
using Qrve.Domain.Model;
using Qrve.Domain.Model.ProductContainer;
using Qrve.Infrastructure.Persistence.Repositories.Common;

namespace Qrve.Infrastructure.Persistence.Repositories.ProductContainer.ProductContent;
public class ProductLikesRepository : RepositoryBase<ProductLikes>, IProductLikesRepository
{
    private readonly AppDbContext _context;

    public ProductLikesRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }
    public async Task<IEnumerable<ProductLikes>> GetByProductId(string productId)
    {
        return await _context.ProductLikes
                            .AsQueryable()
                            .Where(p => p.ProductId == productId)
                            .ToListAsync();
    }
    public async Task<IEnumerable<ProductLikeCompactDto>> GetByBusinessId(string businessId)
    {
        return await _context.ProductLikes
                    .Include(like => like.Product)
                    .Include(like => like.User)
                    .Where(like => like.Product.BusinessId == businessId)
                    .Select(like => new ProductLikeCompactDto
                    {
                        ProductId = like.ProductId,
                        ProductName = like.Product.Name,
                        UserId = like.User.Id,
                        UserFullName = like.User.FullName,
                        IsLiked = like.IsLiked,
                        CreatedDate = like.CreatedDate
                    })
                    .ToListAsync();
    }
}
