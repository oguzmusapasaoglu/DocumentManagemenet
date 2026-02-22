using DocumentManagemenet.Core.Infrastructure.Cache.ConfigModels;
using DocumentManagemenet.Core.Infrastructure.Cache.Abstractions;
using DocumentManagemenet.Core.Infrastructure.Cache.Adapters;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using StackExchange.Redis;

namespace DocumentManagemenet.Core.Infrastructure.Cache.Register;

public static class CacheDependency
{
    public static void CacheDependencyRegister(this IServiceCollection services, IConfiguration configuration)
    {
        // ---------- Redis ----------
        var redisOpts = new RedisCacheConfigModel();
        configuration.GetSection("Cache:Redis").Bind(redisOpts);

        if (redisOpts.Enabled)
        {
            if (string.IsNullOrWhiteSpace(redisOpts.ConnectionString))
                throw new InvalidOperationException("Redis connection string is missing.");

            var redisConfig = new ConfigurationOptions
            {
                AbortOnConnectFail = redisOpts.AbortOnConnectFail,
                ConnectRetry = redisOpts.ConnectRetry,
                ConnectTimeout = redisOpts.ConnectTimeout,
                KeepAlive = redisOpts.KeepAlive
            };

            redisConfig.EndPoints.Add(redisOpts.ConnectionString);

            services.AddSingleton<IConnectionMultiplexer>(
                _ => ConnectionMultiplexer.Connect(redisConfig));

            services.AddScoped<IRedisCacheAdapter, RedisCacheAdapter>();
        }
    }
}