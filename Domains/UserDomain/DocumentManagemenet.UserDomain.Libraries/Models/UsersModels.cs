using DocumentManagemenet.Core.Common.Base;
using DocumentManagemenet.Core.Security.Other;
using DocumentManagemenet.UserDomain.Libraries.Other;

namespace DocumentManagemenet.UserDomain.Libraries.Models;

public class UsersModel : ExtendBaseModel
{
    public string Title { get; set; }  // İş unvanı
    public string NameSurname { get; set; }
    public string GsmNo { get; set; }
    public string EMail { get; set; }
    public UserRoleEnum UserRole { get; set; }
    public ApprovalStatusEnum ApprovalStatus { get; set; }
}
public class UsersCreateOrUpdateModel
{
    public string Title { get; set; }  // İş unvanı
    public string NameSurname { get; set; }
    public string GsmNo { get; set; }
    public string EMail { get; set; }
    public int UserRoleValue { get; set; }
}
public class UsersFilterModel : BaseFilterModel
{
    public string? Title { get; set; } = null;
    public string? NameSurname { get; set; } = null;
    public string? GsmNo { get; set; } = null;
    public string? EMail { get; set; } = null;
    public int? UserRoleValue { get; set; } = null;
}