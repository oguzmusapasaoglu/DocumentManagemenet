using DocumentManagemenet.AuthenticationDomain.Application.Services.Interfaces;
using DocumentManagemenet.Core.Common.Base;
using DocumentManagemenet.Core.Common.Extensions.Interfaces;
using DocumentManagemenet.Core.Common.Extensions.Models;
using DocumentManagemenet.Core.Common.Helper;
using DocumentManagemenet.Core.Logging.Helper;
using DocumentManagemenet.Core.Security.Interfaces;
using DocumentManagemenet.UserDomain.Libraries.Other;
using DocumentManagemenet.UserDomain.Repositories.Abractions;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

using DocumentManagemenet.Domains.Authentication.DomainServices.Models;

namespace DocumentManagemenet.AuthenticationDomain.Application.Services;

public class UserAuthenticationService : IUserAuthenticationService
{
    #region Constructor
    private readonly IUsersRepository _repository;
    private readonly ITokenGeneratorServices _tokenGeneratorServices;
    private readonly ITokenValidationService _tokenValidation;
    private readonly ILogger<UserAuthenticationService> _logger;
    private readonly ISystemEmailSenderExtensions _systemEmailSenderExtensions;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserAuthenticationService(
        IHttpContextAccessor httpContextAccessor,
        ILogger<UserAuthenticationService> logger,
        IUsersRepository repository,
        ITokenGeneratorServices tokenGeneratorServices,
        ITokenValidationService tokenValidation,
        ISystemEmailSenderExtensions systemEmailSenderExtensions)
    {
        _repository = repository;
        _tokenGeneratorServices = tokenGeneratorServices;
        _tokenValidation = tokenValidation;
        _logger = logger;
        _systemEmailSenderExtensions = systemEmailSenderExtensions;
        _httpContextAccessor = httpContextAccessor;
    }
    #endregion

    public async Task<ResponseBase<UserLoginResponseModel>> UserLogin(UserLoginRequestModel request)
    {
        try
        {
            var context = _httpContextAccessor.HttpContext;
            var domain = context.Request.Host;

            var response = await _repository.UserLogin(request.Email);
            if (response is not null)
            {
                var hashPass = PasswordHelper.HashPassword(request.Password);
                if (hashPass != response.PasswordHash || response.ActivationStatus != ActivationStatusEnum.Active.EnumToInt())
                    return ResponseHelper.ErrorResponse<UserLoginResponseModel>(ExceptionMessages.LoginError);

                var tokens = await _tokenGeneratorServices.GenerateToken(response.Id, response.EMail, (int)response.UserRole);

                // Refresh token'ı cookie'ye ekle
                context.Response.Cookies.Append("refreshToken", tokens.RefreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTime.UtcNow.AddDays(7),// Cookie'nin geçerlilik süresi
                    Path = "/",
                    Domain = domain.Host
                });

                return (new UserLoginResponseModel
                {
                    Id = response.Id,
                    ActivationStatus = response.ActivationStatus,
                    AccessToken = tokens.AccessToken,
                    RefreshToken = tokens.RefreshToken
                }).SuccessResponse();
            }
            return ResponseHelper.ErrorResponse<UserLoginResponseModel>(ExceptionMessages.LoginError);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ResponseHelper.ErrorResponse<UserLoginResponseModel>(ExceptionMessages.LoginError);
        }
    }

    public async Task<ResponseBase<RefreshTokenResponseModel>> RefreshToken()
    {
        try
        {
            var context = _httpContextAccessor.HttpContext;
            var httpRequest = context.Request;
            var httpResponse = context.Response;
            var refreshToken = httpRequest.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
                return ResponseHelper.ErrorResponse<RefreshTokenResponseModel>(ExceptionMessages.RefreshTokenNotFoundError);

            var result = await _tokenGeneratorServices.RenewAccessToken(refreshToken);
            if (result.status != ResultEnum.Success)
                return ResponseHelper.ErrorResponse<RefreshTokenResponseModel>(result.messageList.First());

            // Yeni refresh token'ı cookie'ye ekle
            httpResponse.Cookies.Append("refreshToken", result.result.data.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.result.data.RefreshTokenExpiresAt
            });
            return new RefreshTokenResponseModel
            {
                AccessTokenExpiresAt = result.result.data.AccessTokenExpiresAt,
                AccessToken = result.result.data.AccessToken,
                RefreshToken = result.result.data.RefreshToken,
                RefreshTokenExpiresAt = result.result.data.RefreshTokenExpiresAt
            }.SuccessResponse();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ResponseHelper.ErrorResponse<RefreshTokenResponseModel>(ExceptionMessages.LoginError);
        }
    }

    public async Task<(string Message, bool IsSuccess)> UserPasswordReset(string eMail)
    {
        try
        {
            var entity = await _repository.GetByEmailAsync(eMail);
            if (entity == null)
                return (ExceptionMessages.LoginError, false);
            var userPassword = PasswordHelper.GeneratePassword();
            var emailData = new SystemMailSenderModel
            {
                EmailTo = entity.EMail,
                EmailToName = entity.NameSurname, // Assuming the email is used as the name here
                EmailSubject = "Yeni Şifreniz",
                EmailBody = $"Sayın {entity.NameSurname},\n\nŞifreniz sıfırlanmıştır. Yeni şifreniz: {userPassword}.\n\n Şifrenizi giriş yaptıktan sonra değiştirmeniz gerekmektedir."
            };
            _ = _systemEmailSenderExtensions.SendSystemEmail(emailData, CancellationToken.None);
            entity.PasswordHash = PasswordHelper.HashPassword(userPassword);
            entity.ApprovalStatus = ApprovalStatusEnum.WaitingNewPassword;
            var response = await _repository.UpdateOneAsync(entity, CancellationToken.None);
            return response.status == ResultEnum.Success
                ? ("Yeni şifreniz e-posta adresinize gnderilmiştir..", true)
                : (ExceptionMessages.ProcessFailedResult, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return (ExceptionMessages.ProcessFailedResult, false);
        }
    }

    public async Task<(string Message, bool IsSuccess)> UserPasswordChange(UserPasswordChangeModel model)
    {
        try
        {
            var entity = await _repository.GetSingleById(model.UserId);
            if (entity == null)
                return (ExceptionMessages.LoginError, false);
            if (PasswordHelper.HashPassword(model.OldPassword) != entity.PasswordHash)
                return (ExceptionMessages.LoginError, false);
            var userPassword = PasswordHelper.GeneratePassword();
            var emailData = new SystemMailSenderModel
            {
                EmailTo = entity.EMail,
                EmailToName = entity.NameSurname, // Assuming the email is used as the name here
                EmailSubject = "Yeni Şifreniz",
                EmailBody = $"Sayın {entity.NameSurname},\n\nŞifreniz sıfırlanmıştır. Yeni şifreniz: {userPassword}.\n\n Şifrenizi giriş yaptıktan sonra değiştirmeniz gerekmektedir."
            };
            _ = _systemEmailSenderExtensions.SendSystemEmail(emailData, CancellationToken.None);
            entity.PasswordHash = PasswordHelper.HashPassword(userPassword);
            entity.ApprovalStatus = ApprovalStatusEnum.WaitingNewPassword;
            var response = await _repository.UpdateOneAsync(entity, CancellationToken.None);
            return response.status == ResultEnum.Success
                ? ("Yeni şifreniz e-posta adresinize gnderilmiştir..", true)
                : (ExceptionMessages.ProcessFailedResult, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return (ExceptionMessages.ProcessFailedResult, false);
        }
    }

    public async Task<ResponseBase<UserLoginInfoModel>> GetLoggedUserInfo(HttpRequest httpRequest)
    {
        try
        {
            var token = await _tokenValidation.ValidateToken(httpRequest);
            if (token.IsNullOrEmpty())
                return ResponseHelper.ErrorResponse<UserLoginInfoModel>(ExceptionMessages.TokenException);
            var tokenData = await _tokenValidation.ValidateAndResolveAsync(httpRequest);
            if (tokenData.UserId.IsNullOrEmpty())
                return ResponseHelper.ErrorResponse<UserLoginInfoModel>(ExceptionMessages.TokenException);
            var userData = await _repository.GetSingleById(tokenData.UserId);
            if (userData == null)
                return ResponseHelper.ErrorResponse<UserLoginInfoModel>(ExceptionMessages.TokenException);

            return new UserLoginInfoModel
            {
                Id = userData.Id,
                ActivationStatus = userData.ActivationStatus,
                ApprovalStatusValue = (int)userData.ApprovalStatus,
                UserRole = userData.UserRole.ToString(),
                UserRoleValue = (int)userData.UserRole,
                Email = userData.EMail,
                NameSurname = userData.NameSurname
            }.SuccessResponse();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return null;
        }
    }
}
