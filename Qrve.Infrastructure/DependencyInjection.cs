using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Qrve.Application.Interfaces.Common;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.Business;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.BusinessUsers;
using Qrve.Application.Interfaces.Repositories.ProductContainer.Category;
using Qrve.Application.Interfaces.Repositories.ProductContainer.Product;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductContent;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductLike;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductOption;
using Qrve.Application.Interfaces.Repositories.ProductContainer.ProductVariant;
using Qrve.Application.Interfaces.Repositories.UserContainer.User;
using Qrve.Application.Interfaces.Services.BusinessContainer.Business;
using Qrve.Application.Interfaces.Services.BusinessContainer.BusinessUser;
using Qrve.Application.Interfaces.Services.ProductContainer.Category;
using Qrve.Application.Interfaces.Services.ProductContainer.Product;
using Qrve.Application.Interfaces.Services.UserContainer.Auth;
using Qrve.Application.Interfaces.Services.UserContainer.User;
using Qrve.Infrastructure.Persistence;
using Qrve.Infrastructure.Persistence.Repositories.BusinessContainer.Business;
using Qrve.Infrastructure.Persistence.Repositories.BusinessContainer.BusinessUsers;
using Qrve.Infrastructure.Persistence.Repositories.Common;
using Qrve.Infrastructure.Persistence.Repositories.ProductContainer.Category;
using Qrve.Infrastructure.Persistence.Repositories.ProductContainer.Product;
using Qrve.Infrastructure.Persistence.Repositories.ProductContainer.ProductContent;
using Qrve.Infrastructure.Persistence.Repositories.UserContainer.User;
using Qrve.Infrastructure.Services.BusinessContainer.Business;
using Qrve.Infrastructure.Services.BusinessContainer.BusinessUser;
using Qrve.Infrastructure.Services.ProductContainer.Category;
using Qrve.Infrastructure.Services.ProductContainer.Product;
using Qrve.Infrastructure.Services.UserContainer.Auth;
using Qrve.Infrastructure.Services.UserContainer.User;

namespace Qrve.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IActiveUser, ActiveUser>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IBusinessesRepository, BusinessesRepository>();
        services.AddScoped<IBusinessUsersRepository, BusinessUsersRepository>();
        services.AddScoped<IBusinessService, BusinessService>();
        services.AddScoped<IBusinessUserService, BusinessUsersService>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductRepository, ProductRepository >();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductContentsRepository, ProductContentsRepository>();
        services.AddScoped<IProductLikesRepository, ProductLikesRepository>();
        services.AddScoped<IProductOptionsRepository, ProductOptionsRepository>();
        services.AddScoped<IProductVariantsRepository, ProductVariantsRepository>();

        return services;
    }
}
