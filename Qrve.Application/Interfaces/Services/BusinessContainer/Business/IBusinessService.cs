using Qrve.Application.DTOs.BusinessContainer.Business;
using Qrve.Application.Wrappers;
using Qrve.Domain.Enums.Businesses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qrve.Application.Interfaces.Services.BusinessContainer.Business;
public interface IBusinessService
{
    Task<Response<List<BusinessResponseDto>>> GetAllBusiness();
    Task<Response<BusinessResponseDto>> GetBusiness(string id);
    Task<Response> CreateBusiness(CreateBusinessDto dto);
    Task<Response> UpdateBusiness(UpdateBusinessDto dto);
    Task<Response> DeleteBusiness(string id);
    Task<Response<BusinessResponseDto>> GetBySlug(string slug);
    Task<Response<List<BusinessResponseDto>>> GetByType(BusinessType type);


}
