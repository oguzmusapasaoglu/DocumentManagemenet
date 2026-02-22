using DocumentManagemenet.Core.Infrastructure.Mongo.Attributes;
using DocumentManagemenet.Core.Infrastructure.Mongo.Context;
using DocumentManagemenet.Core.Infrastructure.Mongo.Entities;
using DocumentManagemenet.Core.Infrastructure.Mongo.Indexes;

using Microsoft.Extensions.Hosting;

using System.Reflection;

namespace DocumentManagemenet.Core.Infrastructure.Mongo.Register;

public sealed class MongoIndexInitializerHostedService : IHostedService
{
    private readonly MongoContext _context;

    public MongoIndexInitializerHostedService(MongoContext context)
    {
        _context = context;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var entities = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t =>
                typeof(MongoBaseEntity).IsAssignableFrom(t) &&
                !t.IsAbstract &&
                t.GetCustomAttribute<MongoConnectionAttribute>() != null);

        foreach (var entity in entities)
        {
            MongoIndexBuilder.EnsureIndexes(_context, entity);
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;
}
