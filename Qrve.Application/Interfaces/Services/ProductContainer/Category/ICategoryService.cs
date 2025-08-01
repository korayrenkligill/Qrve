using Qrve.Application.DTOs.ProductContainer.Category;
using Qrve.Application.Wrappers;

namespace Qrve.Application.Interfaces.Services.ProductContainer.Category;
public interface ICategoryService 
{
    Task<Response<List<CategoryResponseDto>>> GetAll();
    Task<Response<List<CategoryResponseDto>>> GetByBusinessId(string businessId);
    Task<Response<CategoryResponseDto>> GetById(string id);
    Task<Response> Create(CreateCategoryDto dto);
    Task<Response> Update(UpdateCategoryDto dto);
    Task<Response> Delete(string id);


}