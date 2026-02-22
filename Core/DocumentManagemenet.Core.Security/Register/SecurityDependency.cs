using DocumentManagemenet.Core.Security.Cache;
using DocumentManagemenet.Core.Security.Cache.Abractions;
using DocumentManagemenet.Core.Security.Interfaces;
using DocumentManagemenet.Core.Security.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class SecurityDependency
{
    public static void SecurityDependencyRegister(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITokenValidationService, TokenValidationService>();
        services.AddScoped<ITokenGeneratorServices, TokenGeneratorServices>(); 
        services.AddScoped<ITokenSessionCache, TokenSessionCache>();
        services.AddSingleton(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var privateKeyPem = configuration["RsaKeys:PrivateKeyPem"];
            var publicKeyPem = configuration["RsaKeys:PublicKeyPem"];
            return new RsaKeyProvider(privateKeyPem, publicKeyPem);
        });
    }
}
