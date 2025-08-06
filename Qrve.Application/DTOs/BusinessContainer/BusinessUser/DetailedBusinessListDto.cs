using Qrve.Domain.Enums.Businesses;
using Qrve.Domain.Enums.BusinessUsers;
using Qrve.Domain.Model.ProductContainer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qrve.Application.DTOs.BusinessContainer.BusinessUser;
public class DetailedBusinessListDto
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string Slug { get; set; } = default!;
    public string? LogoUrl { get; set; }
    public BusinessType Type { get; set; }
    public DateTime CreatedDate { get; set; }
    public BusinessUserType Role { get; set; } = BusinessUserType.User;
}
