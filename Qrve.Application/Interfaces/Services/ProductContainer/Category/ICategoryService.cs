using Qrve.Application.DTOs.ProductContainer.Category;
using Qrve.Application.Wrappers;

namespace Qrve.Application.Interfaces.Services.ProductContainer.Category;
public interface ICategoryService 
{
    Task<Response<List<CategoryResponseWithoutProductsDto>>> GetAll();
    Task<Response<List<CategoryResponseWithoutProductsDto>>> GetByBusinessId(string businessId);
    Task<Response<CategoryResponseWithoutProductsDto>> GetById(string id);
    Task<Response> Create(CreateCategoryDto dto);
    Task<Response> Update(UpdateCategoryDto dto);
    Task<Response> Delete(string id);


}