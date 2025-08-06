using Qrve.Application.DTOs.BusinessContainer.BusinessUser;
using Qrve.Application.Interfaces.Common;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.Business;
using Qrve.Application.Interfaces.Repositories.BusinessContainer.BusinessUsers;
using Qrve.Application.Interfaces.Services.BusinessContainer.BusinessUser;
using Qrve.Application.Wrappers;
using Qrve.Domain.Enums.BusinessUsers;
using Qrve.Domain.Model;
using Qrve.Domain.Model.BusinessContainer;
using Qrve.Domain.Model.UserContainer;

namespace Qrve.Infrastructure.Services.BusinessContainer.BusinessUser
{
    public class BusinessUsersService : IBusinessUserService
    {
        private readonly IUnitOfWork _uow;
        private readonly IBusinessUsersRepository _bur;
        private readonly IBusinessesRepository _bu;
        private readonly IActiveUser _activeUser;
        public BusinessUsersService(IUnitOfWork uow, IBusinessUsersRepository bur, IBusinessesRepository bu, IActiveUser activeUser)
        {
            _uow = uow;
            _bur = bur;
            _bu = bu;
            _activeUser = activeUser;
        }

        public async Task<Response<List<BusinessUserResponseDto>>> GetAllBusinessUsers()
        {
            var businesses = await _bur.GetAllAsync();

            var responseList = businesses.Select(x => new BusinessUserResponseDto
            {
                Id = x.Id,
                Role = x.Role,
                CreatedDate = x.CreatedDate,
                User = new UserHolderDto
                {
                    Id = x.User.Id,
                    FullName = x.User.FullName
                },
                Business = new BusinessHolderDto
                {
                    Id = x.Business.Id,
                    Name = x.Business.Name,
                    Slug = x.Business.Slug,
                    LogoUrl = x.Business.LogoUrl,
                    Type = x.Business.Type

                }
            }).ToList();

            return Response<List<BusinessUserResponseDto>>.Success(responseList, "Çalışanlar başarıyla listelendi");
        }
        public async Task<Response<BusinessUserResponseDto>> GetBusinessUser(string id)
        {
            var businesses = await _bur.GetByIdAsync(id);
            if (businesses == null)
                return Response<BusinessUserResponseDto>.Fail("Çalışan bulunamadı!");

            var response = new BusinessUserResponseDto
            {
                Id = businesses.Id,
                Role = businesses.Role,
                CreatedDate = businesses.CreatedDate,
                User = new UserHolderDto
                {
                    Id = businesses.User.Id,
                    FullName = businesses.User.FullName
                },
                Business = new BusinessHolderDto
                {
                    Id = businesses.Business.Id,
                    Name = businesses.Business.Name,
                    Slug = businesses.Business.Slug,
                    LogoUrl = businesses.Business.LogoUrl,
                    Type = businesses.Business.Type
                }
            };

            return Response<BusinessUserResponseDto>.Success(response, "Çalışan başarıyla listelendi");
        }

        public async Task<Response> CreateBusinessUser(CreateBusinessUserDto dto)
        {
            var currentUserId = _activeUser.UserId;

            var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(dto.BusinessId, currentUserId);

            if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
                return Response.Fail("Bu işlem için yetkiniz yok.");

            var business = await _bu.GetByIdAsync(dto.BusinessId);
            if (business == null)
                return Response.Fail("İşletme bulunamadı.");

            var exists = await _bur.GetByBusinessIdAndUserIdAsync(dto.BusinessId, dto.UserId);
            if (exists != null)
                return Response.Fail("Bu kullanıcı zaten işletmede kayıtlı.");

            var businessUser = new BusinessUsers
            {
                BusinessId = dto.BusinessId,
                UserId = dto.UserId,
                Role = dto.Role
            };

            await _bur.AddAsync(businessUser);
            await _uow.SaveChangesAsync();

            return Response.Success("Çalışan başarıyla eklendi.");
        }
        public async Task<Response> UpdateBusinessUser(UpdateBusinessUserDto dto)
        {
            var currentUserId = _activeUser.UserId;

            var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(dto.BusinessId, currentUserId);

            if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
                return Response.Fail("Bu işlem için yetkiniz yok.");

            var business = await _bu.GetByIdAsync(dto.BusinessId);
            if (business == null)
                return Response.Fail("İşletme bulunamadı.");

            var exists = await _bur.GetByBusinessIdAndUserIdAsync(dto.BusinessId, dto.UserId);
            if (exists == null)
                return Response.Fail("Bu kullanıcı işletmede kayıtlı değil.");

            if (dto.Role.HasValue)
                exists.Role = dto.Role.Value;

            await _bur.UpdateAsync(exists);
            await _uow.SaveChangesAsync();
            return Response.Success("Çalışan rolü başarıyla güncellendi");

        }
        public async Task<Response> DeleteBusinessUser(string businessUserId)
        {
            var currentUserId = _activeUser.UserId;

            var targetBusinessUser = await _bur.GetByIdAsync(businessUserId);
            if (targetBusinessUser == null)
                return Response.Fail("Çalışan ilişkisi bulunamadı.");

            var currentBusinessUser = await _bur.GetByBusinessIdAndUserIdAsync(targetBusinessUser.BusinessId, currentUserId);
            if (currentBusinessUser == null || currentBusinessUser.Role != BusinessUserType.Owner)
                return Response.Fail("Bu işlem için yetkiniz yok.");

            if (targetBusinessUser.UserId == currentUserId)
                return Response.Fail("Kendi kaydınızı silemezsiniz.");

            await _bur.DeleteAsync(targetBusinessUser);
            await _uow.SaveChangesAsync();

            return Response.Success("Çalışan işletmeden kaldırıldı.");
        }

        public async Task<Response<List<BusinessUserResponseDto>>> GetByBusinessId(string id)
        {
            var businesses = await _bur.GetByBusinessIdAsync(id);

            var responseList = businesses.Select(x => new BusinessUserResponseDto
            {
                Id = x.Id,
                Role = x.Role,
                CreatedDate = x.CreatedDate,
                User = new UserHolderDto
                {
                    Id = x.User.Id,
                    FullName = x.User.FullName
                },
                Business = new BusinessHolderDto
                {
                    Id = x.Business.Id,
                    Name = x.Business.Name,
                    Slug = x.Business.Slug,
                    LogoUrl = x.Business.LogoUrl,
                    Type = x.Business.Type
                }
            }).ToList();

            return Response<List<BusinessUserResponseDto>>.Success(responseList, "Çalışanlar başarıyla listelendi");
        }
        public async Task<Response<List<BusinessUserResponseDto>>> GetByUserId(string id)
        {
            var businesses = await _bur.GetByUserIdAsync(id);

            var responseList = businesses.Select(x => new BusinessUserResponseDto
            {
                Id = x.Id,
                Role = x.Role,
                CreatedDate = x.CreatedDate,
                User = new UserHolderDto
                {
                    Id = x.User.Id,
                    FullName = x.User.FullName
                },
                Business = new BusinessHolderDto
                {
                    Id = x.Business.Id,
                    Name = x.Business.Name,
                    Slug = x.Business.Slug,
                    LogoUrl = x.Business.LogoUrl,
                    Type = x.Business.Type
                }
            }).ToList();

            return Response<List<BusinessUserResponseDto>>.Success(responseList, "Kullanıcının çalıştığı yerler başarıyla listelendi");
        }

        public async Task<Response<List<DetailedBusinessListDto>>> GetActiveUserDetailedBusiness()
        {
            var userId = _activeUser.UserId;
            if(userId == null) 
                return Response<List<DetailedBusinessListDto>>.Fail("Aktif kullanıcı bulunamadı.");

            var businesses = await _bur.GetByUserIdAsync(userId);

            var responseList = businesses.Select(x => new DetailedBusinessListDto
            {
                Id = x.Business.Id,
                Name = x.Business.Name,
                Description = x.Business.Description,
                Slug = x.Business.Slug,
                LogoUrl = x.Business.LogoUrl,
                Type = x.Business.Type,
                CreatedDate = x.Business.CreatedDate,
                Role = x.Role
            }).ToList();

            return Response<List<DetailedBusinessListDto>>.Success(responseList, "Kullanıcının çalıştığı yerler başarıyla listelendi");
        }

        public async Task<Response<BusinessUserResponseDto>> GetActiveUserBusiness(string businessId)
        {
            var userId = _activeUser.UserId;
            if (userId == null)
                return Response<BusinessUserResponseDto>.Fail("Aktif kullanıcı bulunamadı.");
            var businessUser = await _bur.GetByBusinessIdAndUserIdAsync(businessId, userId);
            if (businessUser == null)
                return Response<BusinessUserResponseDto>.Fail("Kullanıcının çalıştığı işletme bulunamadı.");
            var response = new BusinessUserResponseDto
            {
                Id = businessUser.Id,
                Role = businessUser.Role,
                CreatedDate = businessUser.CreatedDate,
                User = new UserHolderDto
                {
                    Id = businessUser.User.Id,
                    FullName = businessUser.User.FullName
                },
                Business = new BusinessHolderDto
                {
                    Id = businessUser.Business.Id,
                    Name = businessUser.Business.Name,
                    Slug = businessUser.Business.Slug,
                    LogoUrl = businessUser.Business.LogoUrl,
                    Type = businessUser.Business.Type
                }
            };
            return Response<BusinessUserResponseDto>.Success(response, "Kullanıcının çalıştığı işletme başarıyla listelendi");
        }
    }
}
