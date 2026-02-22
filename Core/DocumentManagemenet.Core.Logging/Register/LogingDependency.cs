using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Serilog;
using Serilog.Events;
using Serilog.Sinks.Graylog;
using Serilog.Sinks.Graylog.Core.Transport;

using System.Reflection;

namespace DocumentManagemenet.Core.Logging.Register;

public static class LogingDependency
{
    public static void LogingDependencyRegister(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var options = new GraylogConfigModel();
        configuration.GetSection("Logging:Graylog").Bind(options);

        var environment =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environments.Production;

        var isExcludedEnv =
            options.ExcludedEnvironments?
                .Any(e => e.Equals(environment, StringComparison.OrdinalIgnoreCase))
            ?? false;

        var loggerConfig = new LoggerConfiguration()
            .MinimumLevel.Is(ParseLevel(options.MinimumLevel))
            .Enrich.FromLogContext()
            .Enrich.WithEnvironmentName()
            .Enrich.WithThreadId();

        // Namespace override'lar
        foreach (var ov in options.Overrides)
            loggerConfig.MinimumLevel.Override(ov.Key, ParseLevel(ov.Value));

        // Static properties
        foreach (var prop in options.StaticProperties)
            loggerConfig.Enrich.WithProperty(prop.Key, prop.Value);

        // Service adı
        var serviceName =
            options.Service
            ?? Assembly.GetEntryAssembly()?.GetName().Name
            ?? "UnknownService";

        loggerConfig.Enrich.WithProperty("Service", serviceName);

        // Sink seçimi
        if (options.Enabled && !isExcludedEnv)
        {
            loggerConfig.WriteTo.Graylog(new GraylogSinkOptions
            {
                HostnameOrAddress = options.Host,
                Port = options.Port,
                TransportType = ParseTransport(options.Transport)
            });
        }
        else
        {
            // Dev ortamında en azından console
            loggerConfig.WriteTo.Console();
        }

        Log.Logger = loggerConfig.CreateLogger();

        services.AddLogging(lb =>
        {
            lb.ClearProviders();
            lb.AddSerilog(Log.Logger, dispose: true);
        });
    }

    private static LogEventLevel ParseLevel(string level)
        => Enum.TryParse<LogEventLevel>(level, true, out var l)
            ? l
            : LogEventLevel.Information;

    private static TransportType ParseTransport(string transport)
        => transport.ToLowerInvariant() switch
        {
            "tcp" => TransportType.Tcp,
            "http" => TransportType.Http,
            _ => TransportType.Udp
        };
}