using Microsoft.AspNetCore.Http;

using DocumentManagemenet.Core.Security.Models;

namespace DocumentManagemenet.Core.Security.Interfaces;

public interface ITokenValidationService
{
    Task<string> ValidateToken(HttpRequest request, string tokenHeaderKey = "authorization");
    Task<UserSecurityContext?> ValidateAndResolveAsync(HttpRequest request, string tokenHeaderKey = "authorization");
    string GetCurrentToken(HttpRequest request, string tokenHeaderKey = "authorization"); 

}