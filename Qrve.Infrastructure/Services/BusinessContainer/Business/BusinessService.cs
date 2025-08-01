using Qrve.Application.DTOs.BusinessContainer.Business;
using Qrve.Application.DTOs.ProductContainer.Category;
using Qrve.Application.DTOs.ProductContainer.Product;
using Qrve.Application.DTOs.ProductContainer.ProductContents;
using Qrve.Application.DTOs.ProductContainer.ProductLikes;
using Qrve.Application.DTOs.ProductContainer.ProductOptions;
using Qrve.Application.DTOs.ProductContainer.ProductVariants;
using Qrve.Application.Interfaces.Common;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.Business;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.BusinessUsers;
using Qrve.Application.Interfaces.Services.BusinessContainer.Business;
using Qrve.Application.Wrappers;
using Qrve.Domain.Enums.Businesses;
using Qrve.Domain.Enums.BusinessUsers;
using Qrve.Domain.Model;
using Qrve.Domain.Model.BusinessContainer;
using System.Diagnostics;

namespace Qrve.Infrastructure.Services.BusinessContainer.Business;
public class BusinessService : IBusinessService
{
    private readonly IBusinessesRepository _br;
    private readonly IUnitOfWork _uow;
    private readonly IBusinessUsersRepository _bur;
    private readonly IActiveUser _activeUser;
    public BusinessService(IBusinessesRepository br, IUnitOfWork uow, IBusinessUsersRepository bur,IActiveUser activeUser)
    {
        _br = br;
        _uow = uow;
        _bur = bur;
        _activeUser = activeUser;
    }

    public async Task<Response<List<BusinessResponseDto>>> GetAllBusiness()
    {
        var businesses = await _br.GetAllAsync();
        var Response = businesses.Select(b => new BusinessResponseDto
        {
            Id = b.Id,
            Name = b.Name,
            Description = b.Description ?? "",
            Slug = b.Slug,
            LogoUrl = b.LogoUrl,
            CreatedDate = b.CreatedDate,
            Type = b.Type

        }).ToList();

        return Response<List<BusinessResponseDto>>.Success(Response, "İşletmeler başarıyla listelendi");
    }
    public async Task<Response<BusinessResponseDto>> GetBusiness(string id)
    {
        var b = await _br.GetByIdAsync(id);
        if (b == null)
            return Response<BusinessResponseDto>.Fail("İşletme bulunamadı!");
        var Response = new BusinessResponseDto
        {
            Id = b.Id,
            Name = b.Name,
            Description = b.Description ?? "",
            Slug = b.Slug,
            LogoUrl = b.LogoUrl,
            CreatedDate = b.CreatedDate,
            Type = b.Type
        };

        return Response<BusinessResponseDto>.Success(Response, "İşletme başarıyla listelendi");
    }
    public async Task<Response> CreateBusiness(CreateBusinessDto dto)
    {
        var b = await _br.GetBySlugAsync(dto.Slug);
        if (b != null)
            return Response.Fail("Bu slug zaten kullanılıyor!");

        var business = new Businesses
        {
            Name = dto.Name,
            Description = dto.Description,
            Slug = dto.Slug,
            LogoUrl = dto.LogoUrl,
            Type = dto.Type,
        };
        Debug.WriteLine(business.Id);

        await _br.AddAsync(business);
        await _uow.SaveChangesAsync();

        Debug.WriteLine(business.Id);
        var userId = _activeUser.UserId;

        var businessUser = new BusinessUsers
        {
            BusinessId = business.Id,
            UserId = userId,
            Role = BusinessUserType.Owner
        };

        await _bur.AddAsync(businessUser);
        await _uow.SaveChangesAsync();

        return Response.Success("İşletme başarıyla oluşturuldu");
    }
    public async Task<Response> UpdateBusiness(UpdateBusinessDto dto)
    {
        var b = await _br.GetByIdAsync(dto.Id);
        if (b == null)
            return Response.Fail("İşletme bulunamadı!");

        if (!string.IsNullOrEmpty(dto.Slug))
        {
            var _b = await _br.GetBySlugAsync(dto.Slug);
            if (_b != null)
                return Response.Fail("Bu slug zaten kullanılıyor!");
            b.Slug = dto.Slug;
        }
        if (!string.IsNullOrWhiteSpace(dto.Name))
            b.Name = dto.Name;
        if(!string.IsNullOrEmpty(dto.Description))
            b.Description = dto.Description;
        if (!string.IsNullOrEmpty(dto.LogoUrl))
            b.LogoUrl = dto.LogoUrl;
        if (dto.Type.HasValue && Enum.IsDefined(typeof(BusinessType), dto.Type.Value))
        {
            b.Type = (BusinessType)dto.Type.Value;
        }

        await _br.UpdateAsync(b);
        await _uow.SaveChangesAsync();
        return Response.Success("İşletme başarıyla güncellendi");
    }
    public async Task<Response> DeleteBusiness(string id)
    {
        var b = await _br.GetByIdAsync(id);
        if (b == null)
            return Response.Fail("İşletme bulunamadı!");

        await _br.DeleteAsync(b);
        await _uow.SaveChangesAsync();
        return Response.Success("İşletme başarıyla kaldırıldı");
    }
    public async Task<Response<BusinessResponseDto>> GetBySlug(string slug)
    {
        var b = await _br.GetBySlugAsync(slug,true);
        if (b == null)
            return Response<BusinessResponseDto>.Fail("İşletme bulunamadı!");
        var Response = new BusinessResponseDto
        {
            Id = b.Id,
            Name = b.Name,
            Description = b.Description ?? "",
            Slug = b.Slug,
            LogoUrl = b.LogoUrl,
            CreatedDate = b.CreatedDate,
            Type = b.Type,
            Categories = b.Categories.Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                BusinessId = c.BusinessId,
                Name = c.Name,
                Order = c.Order,
                Products = c.Products.Select(p => new ProductResponseDto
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
                    Contents = p.Contents.Select(pc => new ProductContentResponseDto
                    {
                        Id = pc.Id,
                        Name = pc.Name,
                        IsAllergen = pc.IsAllergen,
                        CreatedDate = pc.CreatedDate,
                    }).ToList(),
                    Likes = p.Likes.Select(pl => new ProductLikesResponseDto
                    {
                        Id = pl.Id,
                        FullName = pl.User.FullName,
                        IsLiked = pl.IsLiked,
                        CreatedDate = pl.CreatedDate,
                    }).ToList(),
                    Options = p.Options.Select(po => new ProductOptionsResponseDto
                    {
                        Id = po.Id,
                        OptionName = po.OptionName,
                        ExtraPrice = po.ExtraPrice,
                        IsRequired = po.IsRequired,
                        CreatedDate = po.CreatedDate,
                    }).ToList(),
                    Variants = p.Variants.Select(pv => new ProductVariantsResponseDto
                    {
                        Id = pv.Id,
                        Name = pv.Name,
                        AdditionalPrice = pv.AdditionalPrice,
                        CreatedDate = pv.CreatedDate,
                    }).ToList()
                }).ToList(),
            }).ToList()

        };

        return Response<BusinessResponseDto>.Success(Response, "İşletme başarıyla listelendi");
    }
    public async Task<Response<List<BusinessResponseDto>>> GetByType(BusinessType type)
    {
        var businesses = await _br.GetByTypeAsync(type);
        var Response = businesses.Select(b => new BusinessResponseDto
        {
            Id = b.Id,
            Name = b.Name,
            Description = b.Description ?? "",
            Slug = b.Slug,
            LogoUrl = b.LogoUrl,
            CreatedDate = b.CreatedDate,
        }).ToList();

        return Response<List<BusinessResponseDto>>.Success(Response, "İşletmeler başarıyla listelendi");
    }

}
