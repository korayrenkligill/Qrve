public interface IActiveUser
{
    string UserId { get; }
    string? Email { get; }
    string? FullName { get; }
}
