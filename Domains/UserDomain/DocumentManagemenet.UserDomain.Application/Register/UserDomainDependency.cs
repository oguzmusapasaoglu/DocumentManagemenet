using FluentValidation;

using Microsoft.Extensions.DependencyInjection;
using DocumentManagemenet.UserDomain.Application.Cache.Abractions;
using DocumentManagemenet.UserDomain.Application.Services.Abractions;
using DocumentManagemenet.UserDomain.Application.Services;
using DocumentManagemenet.UserDomain.Application.Cache;
using DocumentManagemenet.UserDomain.Libraries.Entities;
using DocumentManagemenet.UserDomain.Repositories.Abractions;
using DocumentManagemenet.UserDomain.Repositories.Validators;
using DocumentManagemenet.UserDomain.Repositories.Repositories;

public static class UserDomainDependency
{
    public static void UserDomainRegister(this IServiceCollection services)
    {
        // Users
        services.AddScoped<IValidator<UsersEntity>, UsersValidator>();
        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<IUsersCache, UsersCache>();
        services.AddScoped<IUsersService, UsersService>();
    }
}
