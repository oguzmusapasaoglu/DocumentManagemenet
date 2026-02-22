using DocumentManagemenet.Core.Common.Base;
using DocumentManagemenet.Core.Security.Models;

namespace DocumentManagemenet.Core.Security.Interfaces;

public interface ITokenGeneratorServices
{
    Task<RenewAccessTokenModel> GenerateToken(string userId, string userMail, int userRoleValue);
    Task<ResponseBase<RenewAccessTokenModel>> RenewAccessToken(string refreshToken);
}