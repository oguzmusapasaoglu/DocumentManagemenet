using DocumentManagemenet.Core.Common.Base;

namespace DocumentManagemenet.Domains.Authentication.DomainServices.Models;

public class UserLoginRequestModel
{
    public string Email { get; set; }
    public string Password { get; set; }
}
public class UserLoginResponseModel : BaseModel
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}

public class UserLoginInfoModel : BaseModel
{
    public string UserRole { get; set; }
    public int UserRoleValue { get; set; }
    public string NameSurname { get; set; }
    public string Email { get; set; }
    public int ApprovalStatusValue { get; set; }
}
public class UserPasswordChangeModel
{
    public string UserId { get; set; }
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
    public string NewPasswordRepeat { get; set; }
}
public class RefreshTokenResponseModel
{
    public string AccessToken { get; set; }
    public DateTime AccessTokenExpiresAt { get; set; }
    public string RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiresAt { get; set; }
}
