using Qrve.Application.DTOs.BusinessContainer.BusinessUser;
using Qrve.Application.Wrappers;
using Qrve.Domain.Model;

namespace Qrve.Application.Interfaces.Services.BusinessContainer.BusinessUser;
public interface IBusinessUserService
{
    Task<Response<List<BusinessUserResponseDto>>> GetAllBusinessUsers();
    Task<Response<BusinessUserResponseDto>> GetBusinessUser(string id);
    Task<Response> CreateBusinessUser(CreateBusinessUserDto dto);
    Task<Response> UpdateBusinessUser(UpdateBusinessUserDto dto);
    Task<Response> DeleteBusinessUser(string id);
    Task<Response<List<BusinessUserResponseDto>>> GetByBusinessId(string id);
    Task<Response<List<BusinessUserResponseDto>>> GetByUserId(string id);
    Task<Response<List<DetailedBusinessListDto>>> GetActiveUserDetailedBusiness();
    Task<Response<BusinessUserResponseDto>> GetActiveUserBusiness(string businessId);
}
