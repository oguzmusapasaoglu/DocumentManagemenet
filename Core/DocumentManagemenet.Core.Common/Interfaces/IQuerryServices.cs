using DocumentManagemenet.Core.Common.Base;

namespace DocumentManagemenet.Core.Common.Interfaces;

public interface IQuerryServices<TResponse, TFilter>
    where TResponse : BaseModel
{
    Task<ResponseBase<IEnumerable<TResponse>>> GetDataByFilter(TFilter request);
}
public interface ISingleData<TResponse, TRequest>
    where TResponse : BaseModel
    where TRequest : class
{
    Task<ResponseBase<TResponse>> GetSingleDataByFilter(TRequest request);
    Task<ResponseBase<TResponse>> GetSingleDataById(string id);
}