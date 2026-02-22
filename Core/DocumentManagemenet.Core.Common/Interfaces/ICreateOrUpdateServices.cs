using Microsoft.AspNetCore.JsonPatch;

using DocumentManagemenet.Core.Common.Base;

namespace DocumentManagemenet.Core.Common.Interfaces;
public interface ICreateOrUpdateServices<TResponse, TRequest>
    where TRequest : class
    where TResponse : BaseModel
{
    Task<ResponseBase<TResponse>> CreateOrUpdate(TRequest rData, CancellationToken cancellationToken, string? id = null);
    Task<ResponseBase<TResponse>> UpdateWithPatch(string id, CancellationToken cancellationToken, JsonPatchDocument<TResponse> rData);
}