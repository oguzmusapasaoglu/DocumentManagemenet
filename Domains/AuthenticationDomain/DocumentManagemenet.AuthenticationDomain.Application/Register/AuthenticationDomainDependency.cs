using DocumentManagemenet.AuthenticationDomain.Application.Services;
using DocumentManagemenet.AuthenticationDomain.Application.Services.Interfaces;

using Microsoft.Extensions.DependencyInjection;

public static class AuthenticationDomainDependency
{
    public static void AuthenticationDomainRegister(this IServiceCollection services)
    {
        // Users
        services.AddScoped<IUserAuthenticationService, UserAuthenticationService>();
    }
}
