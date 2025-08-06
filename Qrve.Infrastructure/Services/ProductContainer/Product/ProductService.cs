using Qrve.Application.DTOs.ProductContainer.Product;
using Qrve.Application.DTOs.ProductContainer.ProductContents;
using Qrve.Application.DTOs.ProductContainer.ProductLikes;
using Qrve.Application.DTOs.ProductContainer.ProductOptions;
using Qrve.Application.DTOs.ProductContainer.ProductVariants;
using Qrve.Application.Interfaces.Common;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.Business;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.BusinessUsers;
using Qrve.Application.Interfaces.Repositories.ProductContainer.Product;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductContent;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductLike;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductOption;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductVariant;
using Qrve.Application.Interfaces.Repositories.UserContainer.User;
using Qrve.Application.Interfaces.Services.ProductContainer.Product;
using Qrve.Application.Wrappers;
using Qrve.Domain.Enums.BusinessUsers;
using Qrve.Domain.Model.ProductContainer;
using System.Diagnostics;

namespace Qrve.Infrastructure.Services.ProductContainer.Product;
public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    private readonly IProductRepository _pr;
    private readonly IBusinessesRepository _bu;
    private readonly IBusinessUsersRepository _bur;
    private readonly IActiveUser _activeUser;
    private readonly IProductContentsRepository _prc;
    private readonly IProductLikesRepository _prl;
    private readonly IProductOptionsRepository _pro;
    private readonly IProductVariantsRepository _prv;
    private readonly IUserRepository _userRepository;
    public ProductService(IUnitOfWork uow, IProductRepository pr, IBusinessesRepository bu, IBusinessUsersRepository bur, IActiveUser activeUser, IProductContentsRepository prc, IProductLikesRepository prl, IProductOptionsRepository pro, IProductVariantsRepository prv, IUserRepository userRepository)
    {
        _uow = uow;
        _pr = pr;
        _bu = bu;
        _activeUser = activeUser;
        _bur = bur;
        _prc = prc;
        _prl = prl;
        _pro = pro;
        _prv = prv;
        _userRepository = userRepository;
    }

    public async Task<Response<List<ProductResponseDto>>> GetAllProducts()
    {
        var products = await _pr.GetAllAsync();

        var responseList = products.Select(x => new ProductResponseDto
        {
            Id = x.Id,
            BusinessId = x.BusinessId,
            CategoryId = x.CategoryId,
            CategoryName = x.Category.Name,
            Name = x.Name,
            Description = x.Description,
            Price = x.Price,
            ImageUrl = x.ImageUrl,
            IsActive = x.IsActive,
            Order = x.Order,
            CreatedDate = x.CreatedDate,
            Contents = x.Contents.Select(pc => new ProductContentResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                IsAllergen = pc.IsAllergen,
                CreatedDate = pc.CreatedDate,
            }).ToList(),
            Likes = x.Likes.Select(pl => new ProductLikesResponseDto
            {
                Id = pl.Id,
                FullName = pl.User.FullName,
                IsLiked = pl.IsLiked,
                CreatedDate = pl.CreatedDate,
            }).ToList(),
            Options = x.Options.Select(po => new ProductOptionsResponseDto
            {
                Id = po.Id,
                OptionName = po.OptionName,
                ExtraPrice = po.ExtraPrice,
                IsRequired = po.IsRequired,
                CreatedDate = po.CreatedDate,
            }).ToList(),
            Variants = x.Variants.Select(pv => new ProductVariantsResponseDto
            {
                Id = pv.Id,
                Name = pv.Name,
                AdditionalPrice = pv.AdditionalPrice,
                CreatedDate = pv.CreatedDate,
            }).ToList()
        }).ToList();

        return Response<List<ProductResponseDto>>.Success(responseList, "Ürünler başarıyla listelendi");
    }
    public async Task<Response<ProductResponseDto>> GetProduct(string id)
    {
        var product = await _pr.GetByIdAsync(id);
        if (product == null)
            return Response<ProductResponseDto>.Fail("Ürün bulunamadı!");

        var response = new ProductResponseDto
        {
            Id = product.Id,
            BusinessId = product.BusinessId,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.Name,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            IsActive = product.IsActive,
            Order = product.Order,
            CreatedDate = product.CreatedDate,
            Contents = product.Contents.Select(pc => new ProductContentResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                IsAllergen = pc.IsAllergen,
                CreatedDate = pc.CreatedDate,
            }).ToList(),
            Likes = product.Likes.Select(pl => new ProductLikesResponseDto
            {
                Id = pl.Id,
                FullName = pl.User.FullName,
                IsLiked = pl.IsLiked,
                CreatedDate = pl.CreatedDate,
            }).ToList(),
            Variants = product.Variants.Select(pv => new ProductVariantsResponseDto
            {
                Id = pv.Id,
                Name = pv.Name,
                AdditionalPrice = pv.AdditionalPrice,
                CreatedDate = pv.CreatedDate,
            }).ToList()
        };

        return Response<ProductResponseDto>.Success(response, "Ürün başarıyla listelendi");
    }
    public async Task<Response<List<ProductResponseDto>>> GetByBusinessId(string id)
    {
        var products = await _pr.GetByBusinessId(id);

        var responseList = products.Select(x => new ProductResponseDto
        {
            Id = x.Id,
            BusinessId = x.BusinessId,
            CategoryId = x.CategoryId,
            CategoryName = x.Category.Name,
            Name = x.Name,
            Description = x.Description,
            Price = x.Price,
            ImageUrl = x.ImageUrl,
            IsActive = x.IsActive,
            Order = x.Order,
            CreatedDate = x.CreatedDate,
            Contents = x.Contents.Select(pc => new ProductContentResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                IsAllergen = pc.IsAllergen,
                CreatedDate = pc.CreatedDate,
            }).ToList(),
            Likes = x.Likes.Select(pl => new ProductLikesResponseDto
            {
                Id = pl.Id,
                FullName = pl.User.FullName,
                IsLiked = pl.IsLiked,
                CreatedDate = pl.CreatedDate,
            }).ToList(),
            Options = x.Options.Select(po => new ProductOptionsResponseDto
            {
                Id = po.Id,
                OptionName = po.OptionName,
                ExtraPrice = po.ExtraPrice,
                IsRequired = po.IsRequired,
                CreatedDate = po.CreatedDate,
            }).ToList(),
            Variants = x.Variants.Select(pv => new ProductVariantsResponseDto
            {
                Id = pv.Id,
                Name = pv.Name,
                AdditionalPrice = pv.AdditionalPrice,
                CreatedDate = pv.CreatedDate,
            }).ToList()
        }).ToList();

        return Response<List<ProductResponseDto>>.Success(responseList, "Ürünler başarıyla listelendi");
    }

    public async Task<Response> CreateProduct(CreateProductDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(dto.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        var business = await _bu.GetByIdAsync(dto.BusinessId);
        if (business == null)
            return Response.Fail("İşletme bulunamadı.");

        Debug.WriteLine("ürün oluşturuldu");
        Debug.WriteLine(dto.BusinessId, dto.CategoryId);

        var response = new Products
        {
            BusinessId = dto.BusinessId,
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            ImageUrl = dto.ImageUrl,
            IsActive = dto.IsActive,
            Order = dto.Order,
        };

        await _pr.AddAsync(response);
        await _uow.SaveChangesAsync();

        return Response.Success("Ürün başarıyla eklendi.");
    }
    public async Task<Response> UpdateProduct(UpdateProductDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var product = await _pr.GetByIdAsync(dto.Id);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        var business = await _bu.GetByIdAsync(product.BusinessId);
        if (business == null)
            return Response.Fail("İşletme bulunamadı.");

        if (!string.IsNullOrWhiteSpace(dto.CategoryId))
            product.CategoryId = dto.CategoryId;
        if (!string.IsNullOrWhiteSpace(dto.Name))
            product.Name = dto.Name;
        if (!string.IsNullOrWhiteSpace(dto.Description))
            product.Description = dto.Description;
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            product.ImageUrl = dto.ImageUrl;
        if (dto.Price.HasValue)
            product.Price = dto.Price.Value;
        if (dto.IsActive.HasValue)
            product.IsActive = dto.IsActive.Value;
        if (dto.Order.HasValue)
            product.Order = dto.Order.Value;

        await _pr.UpdateAsync(product);
        await _uow.SaveChangesAsync();

        return Response.Success("Ürün başarıyla güncellendi");

    }
    public async Task<Response> DeleteProduct(string productId)
    {
        var currentUserId = _activeUser.UserId;

        var product = await _pr.GetByIdAsync(productId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);
        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        await _pr.DeleteAsync(product);
        await _uow.SaveChangesAsync();

        return Response.Success("Çalışan işletmeden kaldırıldı.");
    }

    public async Task<Response> ChangeIsActive(string id, bool status)
    {
        var currentUserId = _activeUser.UserId;

        var product = await _pr.GetByIdAsync(id);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        var business = await _bu.GetByIdAsync(product.BusinessId);
        if (business == null)
            return Response.Fail("İşletme bulunamadı.");

        product.IsActive = status;

        await _pr.UpdateAsync(product);
        await _uow.SaveChangesAsync();
        return Response.Success("Ürün başarıyla güncellendi");
    }

    public async Task<Response> AddProductContent(CreateProductContentDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var product = await _pr.GetByIdAsync(dto.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        var productContent = new ProductContents
        {
            ProductId = dto.ProductId,
            Name = dto.Name,
            IsAllergen = dto.IsAllergen,
        };

        await _prc.AddAsync(productContent);
        await _uow.SaveChangesAsync();
        return Response.Success("Ürün içeriği eklendi");
    }
    public async Task<Response> UpdateProductContent(UpdateProductContentDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var productContent = await _prc.GetByIdAsync(dto.Id);
        if (productContent == null)
            return Response.Fail("İstenilen ürün içeriği bulunamadı.");

        var product = await _pr.GetByIdAsync(productContent.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");



        if (!string.IsNullOrWhiteSpace(dto.Name))
            productContent.Name = dto.Name;
        if (dto.IsAllergen.HasValue)
            productContent.IsAllergen = dto.IsAllergen.Value;

        await _prc.UpdateAsync(productContent);
        await _uow.SaveChangesAsync();
        return Response.Success("Ürün içeriği düzenlendi");
    }
    public async Task<Response> DeleteProductContent(string id)
    {
        var currentUserId = _activeUser.UserId;

        var productContent = await _prc.GetByIdAsync(id);
        if (productContent == null)
            return Response.Fail("İstenilen ürün içeriği bulunamadı.");

        var product = await _pr.GetByIdAsync(productContent.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        await _prc.DeleteAsync(productContent);
        await _uow.SaveChangesAsync();
        return Response.Success("İstenilen ürün içeriği kaldırıldı");
    }
    public async Task<Response<List<ProductContentResponseDto>>> GetProductContentByProductId(string id)
    {
        var product = await _pr.GetByIdAsync(id);
        if (product == null)
            return Response<List<ProductContentResponseDto>>.Fail("Ürün bulunamadı.");

        var productContents = await _prc.GetByProductId(id);
        var dto = productContents.Select(pc => new ProductContentResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            IsAllergen = pc.IsAllergen,
            CreatedDate = pc.CreatedDate,
        }).ToList();

        return Response<List<ProductContentResponseDto>>.Success(dto, "İstenilen ürün içerikleri listelendi");
    }

    public async Task<Response> LikeOrDisslikeProject(CreateProductLikesDto dto)
    {
        var userId = _activeUser.UserId;

        var product = await _pr.GetByIdAsync(dto.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var whoLiked = await _userRepository.GetByIdAsync(userId);
        if (whoLiked == null)
            return Response.Fail("Kullanıcı bulunamadı.");

        var productContent = new ProductLikes
        {
            ProductId = dto.ProductId,
            UserId = userId,
            IsLiked = dto.IsLiked
        };

        await _prl.AddAsync(productContent);
        await _uow.SaveChangesAsync();
        return Response.Success("Ürün tepkisi eklendi");
    }
    public async Task<Response<List<ProductLikeCompactDto>>> LikeOrDisslikeByBusinessId(string businessId)
    {
        var userId = _activeUser.UserId;
        
        var business = await _bu.GetByIdAsync(businessId);
        if (business == null)
            return Response<List<ProductLikeCompactDto>>.Fail("İşletme bulunamadı.");

        var likes = await _prl.GetByBusinessId(businessId);

        var likesDto = likes.Select(like => new ProductLikeCompactDto
        {
            ProductId = like.ProductId,
            ProductName = like.ProductName,
            UserId = like.UserId,
            UserFullName = like.UserFullName,
            IsLiked = like.IsLiked,
            CreatedDate = like.CreatedDate
        }).ToList();

        return Response<List<ProductLikeCompactDto>>.Success(likesDto, "Ürün tepkileri getirildi");
    }
    public async Task<Response> DeleteLikeOrDisslikeProject(string id)
    {
        var likeOrDisslike = await _prl.GetByIdAsync(id);
        if (likeOrDisslike == null)
            return Response.Fail("Kullanıcı tepkisi bulunamadı.");

        var whoLiked = await _userRepository.GetByIdAsync(likeOrDisslike.UserId);
        if (whoLiked == null)
            return Response.Fail("Kullanıcı bulunamadı.");

        var product = await _pr.GetByIdAsync(likeOrDisslike.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        await _prl.DeleteAsync(likeOrDisslike);
        await _uow.SaveChangesAsync();
        return Response.Success("Kullanıcı tepkisi üründen silindi eklendi");
    }

    public async Task<Response> AddProductOption(CreateProductOptionsDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var product = await _pr.GetByIdAsync(dto.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        var productOption = new ProductOptions
        {
            ProductId = dto.ProductId,
            OptionName = dto.OptionName,
            ExtraPrice = dto.ExtraPrice,
            IsRequired = dto.IsRequired,
        };

        await _pro.AddAsync(productOption);
        await _uow.SaveChangesAsync();
        return Response.Success("Ürün opsiyonu eklendi");
    }
    public async Task<Response> UpdateProductOption(UpdateProductOptionsDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var productOption = await _pro.GetByIdAsync(dto.Id);
        if (productOption == null)
            return Response.Fail("İstenilen ürün opsiyonu bulunamadı.");

        var product = await _pr.GetByIdAsync(productOption.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");



        if (!string.IsNullOrWhiteSpace(dto.OptionName))
            productOption.OptionName = dto.OptionName;
        if (dto.ExtraPrice.HasValue)
            productOption.ExtraPrice = dto.ExtraPrice.Value;
        if (dto.IsRequired.HasValue)
            productOption.IsRequired = dto.IsRequired.Value;

        await _pro.UpdateAsync(productOption);
        await _uow.SaveChangesAsync();
        return Response.Success("Ürün opsiyonu düzenlendi");
    }
    public async Task<Response> DeleteProductOption(string id)
    {
        var currentUserId = _activeUser.UserId;

        var productOption = await _pro.GetByIdAsync(id);
        if (productOption == null)
            return Response.Fail("İstenilen ürün opsiyonu bulunamadı.");

        var product = await _pr.GetByIdAsync(productOption.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        await _pro.DeleteAsync(productOption);
        await _uow.SaveChangesAsync();
        return Response.Success("İstenilen ürün opsiyonu kaldırıldı");
    }
    public async Task<Response<List<ProductOptionsResponseDto>>> GetProductOptionsByProductId(string id)
    {
        var product = await _pr.GetByIdAsync(id);
        if (product == null)
            return Response<List<ProductOptionsResponseDto>>.Fail("Ürün bulunamadı.");

        var productContents = await _pro.GetByProductId(id);
        var dto = productContents.Select(po => new ProductOptionsResponseDto
        {
            Id = po.Id,
            OptionName = po.OptionName,
            ExtraPrice = po.ExtraPrice,
            IsRequired = po.IsRequired,
            CreatedDate = po.CreatedDate
        }).ToList();

        return Response<List<ProductOptionsResponseDto>>.Success(dto, "İstenilen ürün opsiyonları listelendi");
    }

    public async Task<Response> AddProductVariants(CreateProductVariantsDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var product = await _pr.GetByIdAsync(dto.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        var productVariant = new ProductVariants
        {
            ProductId = dto.ProductId,
            Name = dto.Name,
            AdditionalPrice = dto.AdditionalPrice
        };

        await _prv.AddAsync(productVariant);
        await _uow.SaveChangesAsync();
        return Response.Success("Ürün varyasyonu eklendi");
    }
    public async Task<Response> UpdateProductVariants(UpdateProductVariantsDto dto)
    {
        var currentUserId = _activeUser.UserId;

        var productVariant = await _prv.GetByIdAsync(dto.Id);
        if (productVariant == null)
            return Response.Fail("İstenilen ürün varyasyonu bulunamadı.");

        var product = await _pr.GetByIdAsync(productVariant.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");



        if (!string.IsNullOrWhiteSpace(dto.Name))
            productVariant.Name = dto.Name;
        if (dto.AdditionalPrice.HasValue)
            productVariant.AdditionalPrice = dto.AdditionalPrice.Value;

        await _prv.UpdateAsync(productVariant);
        await _uow.SaveChangesAsync();
        return Response.Success("Ürün varyasyonu düzenlendi");
    }
    public async Task<Response> DeleteProductVariants(string id)
    {
        var currentUserId = _activeUser.UserId;

        var productVariant = await _prv.GetByIdAsync(id);
        if (productVariant == null)
            return Response.Fail("İstenilen ürün varyasyonu bulunamadı.");

        var product = await _pr.GetByIdAsync(productVariant.ProductId);
        if (product == null)
            return Response.Fail("Ürün bulunamadı.");

        var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(product.BusinessId, currentUserId);

        if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
            return Response.Fail("Bu işlem için yetkiniz yok.");

        await _prv.DeleteAsync(productVariant);
        await _uow.SaveChangesAsync();
        return Response.Success("İstenilen ürün varyasyonu kaldırıldı");
    }
    public async Task<Response<List<ProductVariantsResponseDto>>> GetProductVariantsByProductId(string id)
    {
        var product = await _pr.GetByIdAsync(id);
        if (product == null)
            return Response<List<ProductVariantsResponseDto>>.Fail("Ürün bulunamadı.");

        var productContents = await _prv.GetByProductId(id);
        var dto = productContents.Select(pv => new ProductVariantsResponseDto
        {
            Id = pv.Id,
            Name = pv.Name,
            AdditionalPrice = pv.AdditionalPrice,
            CreatedDate = pv.CreatedDate,
        }).ToList();

        return Response<List<ProductVariantsResponseDto>>.Success(dto, "İstenilen ürün varyasyonları listelendi");
    }
}
