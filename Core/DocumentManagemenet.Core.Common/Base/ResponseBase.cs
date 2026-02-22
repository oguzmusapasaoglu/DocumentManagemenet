using DocumentManagemenet.Core.Common.Helper;

namespace DocumentManagemenet.Core.Common.Base;
public class ResponseBase<TResponse> where TResponse : class
{
    public ResponseBase()
    {

    }
    public ResponseBase(string message)
    {
        messageList.Add(message);
    }
    public ResultEnum status { get; set; }
    public List<string> messageList { get; set; } = new();
    public Response<TResponse>? result { get; set; } = null;
}

public class Response<TResponse>
{
    public PaginationResponse? paginationResponse { get; set; } = null;
    public TResponse? data { get; set; }
}
