using DocumentManagemenet.Core.Common.Interfaces;
using DocumentManagemenet.UserDomain.Libraries.Models;

namespace DocumentManagemenet.UserDomain.Application.Services.Abractions;

public interface IUsersService : ICreateOrUpdateServices<UsersModel, UsersCreateOrUpdateModel>,
    IQuerryServices<UsersModel, UsersFilterModel>, ISingleData<UsersModel, UsersFilterModel>
{
}