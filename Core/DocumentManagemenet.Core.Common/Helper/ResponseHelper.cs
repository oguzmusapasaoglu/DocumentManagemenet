using DocumentManagemenet.Core.Common.Base;

namespace DocumentManagemenet.Core.Common.Helper;

public static class ResponseHelper
{
    public static ResponseBase<TResult> ErrorResponse<TResult>(string errorMessage, ResultEnum resultType = ResultEnum.Error)
        where TResult : class
    {
        var response = new ResponseBase<TResult>(errorMessage)
        {
            status = resultType,
            result = null,
        };
        return response;
    }
    public static ResponseBase<TResult> ErrorResponse<TResult>(List<string> errorMessages, ResultEnum resultType = ResultEnum.Warning)
    where TResult : class
    {
        var response = new ResponseBase<TResult>
        {
            messageList = errorMessages,
            status = resultType,
            result = null,
        };
        return response;
    }
    public static ResponseBase<TResult> SuccessResponse<TResult>(this TResult data, ResultEnum resultType = ResultEnum.Success)
        where TResult : class
    {
        var response = new ResponseBase<TResult>
        {
            status = resultType,
            result = new Response<TResult>
            {
                data = data
            }
        };
        return response;
    }
    public static ResponseBase<TResult> SuccessResponse<TResult>(this TResult data, PaginationResponse _paginationResponse, ResultEnum resultType = ResultEnum.Success)
        where TResult : class
    {
        var response = new ResponseBase<TResult>
        {
            status = resultType,
            result = new Response<TResult>
            {
                paginationResponse = _paginationResponse,
                data = data
            }
        };
        return response;
    }
    public static ResponseBase<TResult> SuccessResponse<TResult>(ResultEnum resultType = ResultEnum.Success)
        where TResult : class
    {
        var response = new ResponseBase<TResult>();
        response.status = resultType;
        return response;
    }
    public static PaginationResponse PaginationResponse<TResponse>(ref IEnumerable<TResponse> data, PaginationRequest paginationRequest)
    {
        var pagination = new PaginationResponse(data.Count(), paginationRequest.pageSize, paginationRequest.pageNumber);
        data = data.Skip((int)((paginationRequest.pageNumber - 1) * paginationRequest.pageSize)!).Take((int)paginationRequest.pageSize!);
        return pagination;
    }
    public static PaginationResponse PaginationResponse<TResponse>(ref IQueryable<TResponse> data, PaginationRequest paginationRequest)
    {
        var pageSize = paginationRequest.pageSize.IsNotNullOrLessOrEqToZero()
            ? paginationRequest.pageSize : 20;
        var pageNumber = paginationRequest.pageNumber.IsNotNullOrLessOrEqToZero()
                    ? paginationRequest.pageNumber : 1;

        var pagination = new PaginationResponse(data.Count(), pageSize, pageNumber);
        data = data.Skip((int)((paginationRequest.pageNumber - 1) * paginationRequest.pageSize)!).Take((int)paginationRequest.pageSize!);
        return pagination;
    }
}