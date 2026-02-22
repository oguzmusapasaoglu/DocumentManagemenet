using Microsoft.Extensions.DependencyInjection;

namespace DocumentManagemenet.Core.Dependency;

public static class SwaggerDependency
{
    public static IServiceCollection AddSwaggerDependency(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Heimdall Project API",
                Version = "v1"
            });

            // ileride: security definition, oauth, bearer vs
        });

        return services;
    }
}
