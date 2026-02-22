using DocumentManagemenet.Core.Common.Base;
using DocumentManagemenet.Core.Common.Helper;
using DocumentManagemenet.Core.Logging.Helper;
using DocumentManagemenet.Core.Security.Interfaces;
using DocumentManagemenet.Core.Security.Other;
using DocumentManagemenet.UserDomain.Application.Cache.Abractions;
using DocumentManagemenet.UserDomain.Application.Services.Abractions;
using DocumentManagemenet.UserDomain.Libraries.Entities;
using DocumentManagemenet.UserDomain.Libraries.Models;
using DocumentManagemenet.UserDomain.Repositories.Abractions;

using Mapster;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;

namespace DocumentManagemenet.UserDomain.Application.Services;

public class UsersService : IUsersService
{
    #region Constructor    
    private readonly IUsersRepository _repository;
    private readonly IUsersCache _cache;
    private readonly ITokenValidationService _tokenValidation;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsersService(
        IHttpContextAccessor httpContextAccessor,
        ITokenValidationService tokenValidation,
        IUsersCache cache,
        IUsersRepository repository)
    {
        _httpContextAccessor = httpContextAccessor;
        _repository = repository;
        _cache = cache;
        _tokenValidation = tokenValidation;
    }
    #endregion

    #region Public Methods
    public async Task<ResponseBase<UsersModel>> CreateOrUpdate(UsersCreateOrUpdateModel rData, CancellationToken cancellationToken, string? id = null)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.ProcessFailedResult);

        var tokenData = await _tokenValidation.ValidateAndResolveAsync(httpContext.Request);
        if (tokenData is null)
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.TokenException);

        if (tokenData.UserRoleValue != (int)UserRoleEnum.Admin)
            if (id != null && string.Equals(id, tokenData.UserId, StringComparison.OrdinalIgnoreCase))
                return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.UnauthorizedAccess);

        if (!await _repository.DataValidationAsync(new UsersEntity { Title = rData.Title }, id))
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataIsInUse);

        var entity = rData.Adapt<UsersEntity>();
        if (id.IsNotNullOrEmpty())
            entity.Id = id;

        var result = id.IsNotNullOrEmpty()
            ? await _repository.UpdateOneAsync(entity, cancellationToken)
            : await _repository.InsertOneAsync(entity, cancellationToken);
        if (result.status != ResultEnum.Success)
            return result.messageList.Any()
                ? ResponseHelper.ErrorResponse<UsersModel>(result.messageList)
                : ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.ProcessFailedResult);
        await _cache.RefreshAsync();
        return result.result.data
              .Adapt<UsersModel>()
              .SuccessResponse();
    }

    public async Task<ResponseBase<UsersModel>> UpdateWithPatch(string id, CancellationToken cancellationToken, JsonPatchDocument<UsersModel> request)
    {
        // Validation
        if (id.IsNullOrEmpty())
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        var entity = await _repository.GetSingleById(id, cancellationToken);
        if (entity == null)
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        // Apply patch
        var model = entity.Adapt<UsersModel>();
        request.ApplyTo(model);
        model.Adapt(entity); // Map back to entity

        // Save - validation repository'de yapılıyor
        var result = await _repository.UpdateOneAsync(entity, cancellationToken);
        if (result.status != ResultEnum.Success)
            return ResponseHelper.ErrorResponse<UsersModel>(result.messageList);

        // Success
        await _cache.RefreshAsync();
        return model.SuccessResponse();
    }

    public async Task<ResponseBase<IEnumerable<UsersModel>>> GetDataByFilter(UsersFilterModel request)
    {
        var filter = GetPredicate(request);
        var returnData = await _cache.GetByFilterAsync(filter);

        if (returnData.DataIsNullOrEmpty())
            return ResponseHelper.ErrorResponse<IEnumerable<UsersModel>>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        if (request.paginationRequest is null)
            return returnData.AsEnumerable().SuccessResponse();

        var pagination = ResponseHelper.PaginationResponse(ref returnData, request.paginationRequest);
        return returnData.AsEnumerable().SuccessResponse(pagination);
    }

    public async Task<ResponseBase<UsersModel>> GetSingleDataByFilter(UsersFilterModel request)
    {
        var filter = GetPredicate(request);
        var returnData = await _cache.GetSingleByFilterAsync(filter);
        return returnData is null
           ? ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning)
           : returnData.SuccessResponse();
    }

    public async Task<ResponseBase<UsersModel>> GetSingleDataById(string id)
    {
        var returnData = await _cache.GetByIdAsync(id);
        return returnData is null
            ? ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning)
            : returnData.SuccessResponse();
    }
    #endregion

    #region Private Methods
    private Func<UsersModel, bool> GetPredicate(UsersFilterModel request)
    {
        var predicate = PredicateBuilderHelper.True<UsersModel>();
        if (request.Title.IsNotNullOrEmpty())
            predicate = predicate.And(q => q.Title.Contains(request.Title));

        if (request.NameSurname.IsNotNullOrEmpty())
            predicate = predicate.And(c => c.NameSurname.Contains(request.NameSurname));

        if (request.GsmNo.IsNotNullOrEmpty())
            predicate = predicate.And(c => c.GsmNo == request.GsmNo);

        if (request.EMail.IsNotNullOrEmpty())
            predicate = predicate.And(c => c.EMail == request.EMail);

        if (request.UserRoleValue.HasValue)
            predicate = predicate.And(c => c.UserRole == (UserRoleEnum)request.UserRoleValue);

        return predicate.Compile();
    }
    #endregion
}