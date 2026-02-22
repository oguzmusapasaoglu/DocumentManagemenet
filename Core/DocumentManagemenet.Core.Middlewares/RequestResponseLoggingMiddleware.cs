using DocumentManagemenet.Core.Middlewares.Helper;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;

using System.Text;

namespace DocumentManagemenet.Core.Middlewares;
public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = ResolveCorrelationId(context);
        context.Items[CorrelationConstants.ContextKey] = correlationId;

        var requestSummary = await BuildRequestSummaryAsync(context.Request, correlationId);
        context.Items[HttpContextLogKeys.RequestSummary] = requestSummary;

        context.Response.Headers[CorrelationConstants.HeaderName] = correlationId;

        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        var start = DateTime.UtcNow;
        await _next(context);
        var end = DateTime.UtcNow;

        _logger.LogInformation(
            "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs}ms | CorrelationId={CorrelationId}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            (end - start).TotalMilliseconds,
            correlationId);

        context.Response.Body = originalBodyStream;
        await responseBody.CopyToAsync(originalBodyStream);
    }

    private static string ResolveCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(CorrelationConstants.HeaderName, out var value)
            && !StringValues.IsNullOrEmpty(value))
        {
            return value!;
        }

        return Guid.NewGuid().ToString("N");
    }

    private static async Task<string> BuildRequestSummaryAsync(HttpRequest request, string correlationId)
    {
        request.EnableBuffering();

        string body = string.Empty;
        if (request.ContentLength > 0 && request.ContentLength < 1024 * 50)
        {
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            body = await reader.ReadToEndAsync();
            request.Body.Position = 0;
        }

        return $"CorrelationId={correlationId} {request.Method} {request.Path}{request.QueryString} Body={body}";
    }
}
