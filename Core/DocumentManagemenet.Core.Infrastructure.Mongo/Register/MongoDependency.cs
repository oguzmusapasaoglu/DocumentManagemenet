using DocumentManagemenet.Core.Infrastructure.Mongo.Configuration;
using DocumentManagemenet.Core.Infrastructure.Mongo.Context;
using DocumentManagemenet.Core.Infrastructure.Mongo.Register;
using DocumentManagemenet.Core.Infrastructure.Mongo.Repositories;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentManagemenet.Core.Infrastructure.Cache.Register;

public static class MongoDependency
{
    public static IServiceCollection AddMongo(
        this IServiceCollection services,
        IConfiguration configuration, string sectionName = "")
    {
        services.Configure<MongoDbConnectionsOptions>(
            configuration.GetSection(sectionName ?? "MongoDbConnections"));

        services.AddSingleton<MongoContext>();
        services.AddHostedService<MongoIndexInitializerHostedService>();

        services.AddScoped(typeof(MongoRepositoryBase<>));

        return services;
    }
}