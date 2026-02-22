using DocumentManagemenet.Core.Infrastructure.Mongo.Abstractions;
using DocumentManagemenet.UserDomain.Libraries.Entities;

namespace DocumentManagemenet.UserDomain.Repositories.Abractions;

public interface IUsersRepository : IMongoRepository<UsersEntity>
{
    Task<UsersEntity?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UsersEntity> UserLogin(string email);
}