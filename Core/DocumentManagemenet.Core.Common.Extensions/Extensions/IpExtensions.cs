using Microsoft.AspNetCore.Http;

namespace DocumentManagemenet.Core.Common.Extensions.Extensions;

public static class IpExtensions
{
    public static string GetRemoteIpAddress(this HttpContext httpContext)
    {
        try
        {
            return httpContext.Connection.RemoteIpAddress?.ToString();
        }
        catch
        {
            return string.Empty;
        }
    }
}
