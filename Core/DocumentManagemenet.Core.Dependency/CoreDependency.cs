using DocumentManagemenet.Core.Common.Extensions.Extensions;
using DocumentManagemenet.Core.Common.Extensions.Interfaces;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentManagemenet.Core.Dependency;

public static class CoreDependency
{
    public static void CoreDependencyRegister(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ISystemEmailSenderExtensions, SystemEmailSenderExtensions>();
        services.AddHttpContextAccessor();
    }
}
