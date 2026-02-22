using Microsoft.AspNetCore.Http;

using DocumentManagemenet.Core.Common.Base;

using DocumentManagemenet.Domains.Authentication.DomainServices.Models;

namespace DocumentManagemenet.AuthenticationDomain.Application.Services.Interfaces;

public interface IUserAuthenticationService
{
    Task<ResponseBase<UserLoginResponseModel>> UserLogin(UserLoginRequestModel request);
    Task<ResponseBase<RefreshTokenResponseModel>> RefreshToken();
    Task<(string Message, bool IsSuccess)> UserPasswordReset(string eMail);
    Task<(string Message, bool IsSuccess)> UserPasswordChange(UserPasswordChangeModel model);
    Task<ResponseBase<UserLoginInfoModel>> GetLoggedUserInfo(HttpRequest httpRequest);
}