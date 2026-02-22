namespace DocumentManagemenet.Core.Security.Models;

public sealed class UserSecurityContext
{
    public string UserId { get; init; } = default!;
    public string UserEmail { get; init; } = default!;
    public int UserRoleValue { get; init; } = default!;
    public string UserRoleData { get; init; } = default!;
    public string SessionId { get; init; } = default!;
}