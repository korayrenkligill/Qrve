using Qrve.Application.DTOs.ProductContainer.Category;
using Qrve.Application.DTOs.ProductContainer.Product;
using Qrve.Application.Interfaces.Common;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.Business;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.BusinessUsers;
using Qrve.Application.Interfaces.Repositories.ProductContainer.Category;
using Qrve.Application.Interfaces.Services.ProductContainer.Category;
using Qrve.Application.Wrappers;
using Qrve.Domain.Enums.BusinessUsers;
using Qrve.Domain.Model.ProductContainer;

namespace Qrve.Infrastructure.Services.ProductContainer.Category;
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _cr;
    private readonly IUnitOfWork _uow;
    private readonly IBusinessUsersRepository _bur;
    private readonly IBusinessesRepository _bu;
    private readonly IActiveUser _activeUser;

    public CategoryService(ICategoryRepository cr, IUnitOfWork uow, IBusinessUsersRepository bur, IBusinessesRepository bu, IActiveUser activeUser)
    {
        _cr = cr;
        _uow = uow;
        _bur = bur;
        _bu = bu;
        _activeUser = activeUser;
    }

    public async Task<Response<List<CategoryResponseDto>>> GetAll()
    {
        var categories = await _cr.GetAllAsync();


        var responseList = categories.Select(x => new CategoryResponseDto
        {
            Id = x.Id,
            BusinessId = x.BusinessId,
            Name = x.Name,
            Order = x.Order,
            CreatedDate = x.CreatedDate,

            Products = x.Products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                BusinessId = p.BusinessId,
                CategoryId = p.CategoryId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                Order = p.Order,
                CreatedDate = p.CreatedDate,
            }).ToList()
        }).ToList();

        return Response<List<CategoryResponseDto>>.Success(responseList, "Kategoriler başarıyla listelendi");
    }
    public async Task<Response<List<CategoryResponseDto>>> GetByBusinessId(string businessId)
    {
        var categories = await _cr.GetByBusinessIdAsync(businessId);


        var responseList = categories.Select(x => new CategoryResponseDto
        {
            Id = x.Id,
            BusinessId = x.BusinessId,
            Name = x.Name,
            Order = x.Order,
            CreatedDate = x.CreatedDate,

            Products = x.Products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                BusinessId = p.BusinessId,
                CategoryId = p.CategoryId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                Order = p.Order,
                CreatedDate = p.CreatedDate,
            }).ToList()
        }).ToList();

        return Response<List<CategoryResponseDto>>.Success(responseList, "Kategoriler başarıyla listelendi");
    }
    public async Task<Response<CategoryResponseDto>> GetById(string id)
    {
        var category = await _cr.GetByIdAsync(id);
        if (category == null)
            return Response<CategoryResponseDto>.Fail("Kategori bulunamadı!",404);


        var response = new CategoryResponseDto
        {
            Id = category.Id,
            BusinessId = category.BusinessId,
            Name = category.Name,
            Order = category.Order,
            CreatedDate = category.CreatedDate,

            Products = category.Products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                BusinessId = p.BusinessId,
                CategoryId = p.CategoryId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                Order = p.Order,
                CreatedDate= p.CreatedDate,
            }).ToList()
        };

        return Response<CategoryResponseDto>.Success(response, "Kategoriler başarıyla listelendi");
    }
    public async Task<Response> Create(CreateCategoryDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(dto.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        var business = await _bu.GetByIdAsync(dto.BusinessId);
        if (business == null)
            return Response.Fail("İşletme bulunamadı.");

        var category = new Categories
        {
            BusinessId = dto.BusinessId,
            Name = dto.Name,
            Order = dto.Order,
        };
        await _cr.AddAsync(category);
        await _uow.SaveChangesAsync();

        return Response.Success("Kategori başarıyla eklendi");
    }
    public async Task<Response> Update(UpdateCategoryDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var category = await _cr.GetByIdAsync(dto.Id);
        if (category == null)
            return Response.Fail("Kategori bulunamadı!", 404);

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(category.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        var business = await _bu.GetByIdAsync(category.BusinessId);
        if (business == null)
            return Response.Fail("İşletme bulunamadı.");

        if (!string.IsNullOrWhiteSpace(dto.Name))
        {
            category.Name = dto.Name;
        }
        if (dto.Order.HasValue)
        {
            category.Order = dto.Order.Value;
        }

        await _cr.UpdateAsync(category);
        await _uow.SaveChangesAsync();

        return Response.Success("Kategori başarıyla güncellendi");
    }
    public async Task<Response> Delete(string id)
    {
        var currentUserId = _activeUser.UserId;

        var category = await _cr.GetByIdAsync(id);
        if (category == null)
            return Response.Fail("Kategori bulunamadı!", 404);

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(category.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        var business = await _bu.GetByIdAsync(category.BusinessId);
        if (business == null)
            return Response.Fail("İşletme bulunamadı.");

        await _cr.DeleteAsync(category);
        await _uow.SaveChangesAsync();

        return Response.Success("Kategori başarıyla silindi");
    }

}
