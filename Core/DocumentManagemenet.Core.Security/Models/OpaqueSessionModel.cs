namespace DocumentManagemenet.Core.Security.Models;

public sealed class OpaqueSessionModel
{
    public string SessionId { get; set; }           // opaque token (random / uuid / base64)
    public string UserId { get; set; }
    public int UserRoleValue { get; set; }
    public string UserRoleData { get; set; }
    public string UserEmail { get; set; }

    public DateTime AccessTokenExpiresAt { get; set; }
    public DateTime RefreshTokenExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
