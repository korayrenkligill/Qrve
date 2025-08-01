using Qrve.Domain.Enums.BusinessUsers;
using Qrve.Domain.Model.UserContainer;

namespace Qrve.Domain.Model.BusinessContainer;
public class BusinessUsers : BaseModel
{
    public string BusinessId { get; set; } = default!;
    public Businesses Business { get; set; } = default!;
    public string UserId { get; set; } = default!;
    public Users User { get; set; } = default!;

    public BusinessUserType Role { get; set; } = BusinessUserType.User;
}
