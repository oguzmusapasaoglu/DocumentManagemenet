using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using DocumentManagemenet.Core.Common.Configuration;
using DocumentManagemenet.Core.Logging.Helper;
using DocumentManagemenet.Core.Security.Cache.Abractions;
using DocumentManagemenet.Core.Security.Interfaces;
using DocumentManagemenet.Core.Security.Models;
using DocumentManagemenet.Core.Security.Other;

using System.IdentityModel.Tokens.Jwt;

namespace DocumentManagemenet.Core.Security.Services;

public sealed class TokenValidationService : ITokenValidationService
{
    private readonly ITokenSessionCache _sessionCache;
    private readonly ILogger<TokenValidationService> _logger;
    private readonly RsaKeyProvider _keys;
    private readonly JwtConfigModel _jwtConfig;
    private static readonly JwtSecurityTokenHandler Handler = new();

    public TokenValidationService(ITokenSessionCache sessionCache, ILogger<TokenValidationService> logger, RsaKeyProvider keyProvider)
    {
        _sessionCache = sessionCache;
        _logger = logger;
        _keys = keyProvider;
        _jwtConfig = ConfigurationHelper.GetConfig<JwtConfigModel>(JwtConfigModel.SectionName);
    }

    /// <summary>
    /// OPAQUE-FIRST token validation
    /// 1. Redis session lookup
    /// 2. Session TTL check
    /// 3. JWT signature & issuer validation
    /// </summary>
    public async Task<string> ValidateToken(HttpRequest request, string tokenHeaderKey = "authorization")
    {
        var accessToken = GetCurrentToken(request, tokenHeaderKey);
        if (string.IsNullOrEmpty(accessToken))
            return ExceptionMessages.DataNotFound;

        // 🔐 OPAQUE FIRST — Redis authority
        var session = await _sessionCache.GetByAccessTokenAsync(accessToken);
        if (session is null)
            return ExceptionMessages.TokenException;

        // ⏱ Session expiration kontrolü
        var now = DateTime.UtcNow;
        if (session.AccessTokenExpiresAt <= now)
            return ExceptionMessages.AccessTokenExpiredError;

        // 🔏 JWT sadece kriptografik doğrulama
        return ValidateJwtToken(accessToken);
    }

    public string GetCurrentToken(HttpRequest request, string tokenHeaderKey = "authorization")
    {
        var header = request.Headers[tokenHeaderKey].ToString();

        if (header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return header.Substring(7).Trim();

        return string.Empty;
    }
    public async Task<UserSecurityContext?> ValidateAndResolveAsync(HttpRequest request, string tokenHeaderKey = "authorization")
    {
        try
        {
            var accessToken = GetCurrentToken(request, tokenHeaderKey);
            if (string.IsNullOrEmpty(accessToken))
                return null;

            // 🔐 OPAQUE FIRST — Redis authority
            var session = await _sessionCache.GetByAccessTokenAsync(accessToken);
            if (session is null)
                return null;

            var now = DateTime.UtcNow;
            if (session.AccessTokenExpiresAt <= now)
                return null;

            // 🔏 JWT kriptografik doğrulama
            var jwtResult = ValidateJwtToken(accessToken);
            if (!string.IsNullOrEmpty(jwtResult))
                return null;

            return new UserSecurityContext
            {
                SessionId = session.SessionId,
                UserId = session.UserId,
                UserEmail = session.UserEmail,
                UserRoleData = ((UserRoleEnum)session.UserRoleValue).ToString(),
                UserRoleValue = session.UserRoleValue
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ValidateAndResolveAsync failed");
            return null;
        }
    }


    #region Privates
    private string ValidateJwtToken(string token)
    {
        try
        {
            Handler.ValidateToken(token, GetValidationParams(), out _);
            return string.Empty;
        }
        catch (SecurityTokenExpiredException)
        {
            return ExceptionMessages.AccessTokenExpiredError;
        }
        catch (SecurityTokenException)
        {
            return ExceptionMessages.TokenValidationFailed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "JWT validation failed");
            return ExceptionMessages.ProcessFailedResult;
        }
    }

    private TokenValidationParameters GetValidationParams() =>
        new()
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _keys.PublicKey,

            ValidateIssuer = true,
            ValidIssuer = _jwtConfig.Issuer,

            ValidateAudience = true,
            ValidAudience = _jwtConfig.Audience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2)
        };
    #endregion
}
