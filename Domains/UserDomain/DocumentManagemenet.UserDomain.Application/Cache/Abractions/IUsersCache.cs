using DocumentManagemenet.Core.Infrastructure.Cache.Abstractions;
using DocumentManagemenet.UserDomain.Libraries.Models;

namespace DocumentManagemenet.UserDomain.Application.Cache.Abractions;

public interface IUsersCache : IBaseCacheService<UsersModel>
{
}