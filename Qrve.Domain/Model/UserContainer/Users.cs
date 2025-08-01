namespace Qrve.Domain.Model.UserContainer;
public class Users : BaseModel
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
}
