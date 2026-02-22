using DocumentManagemenet.Core.Middlewares.Helper;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

using System.Text.Json;

namespace DocumentManagemenet.Core.Middlewares;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var correlationId = context.Items.TryGetValue(
                CorrelationConstants.ContextKey, out var cid)
                ? cid
                : context.TraceIdentifier;

            context.Items.TryGetValue(HttpContextLogKeys.RequestSummary, out var requestSummary);

            _logger.LogError(
                ex,
                "Unhandled exception | CorrelationId={CorrelationId} | Request={Request}",
                correlationId,
                requestSummary);

            await WriteErrorResponseAsync(context, correlationId?.ToString());
        }
    }

    private static async Task WriteErrorResponseAsync(
        HttpContext context,
        string? correlationId)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        await JsonSerializer.SerializeAsync(context.Response.Body, new
        {
            StatusCode = 500,
            Message = "Internal Server Error",
            CorrelationId = correlationId
        });
    }
}

