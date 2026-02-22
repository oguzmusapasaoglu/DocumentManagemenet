using Microsoft.Extensions.Configuration;
namespace DocumentManagemenet.Core.Common.Configuration;
public static class ConfigurationHelper
{
    private static IConfiguration _configuration;

    /// <summary>
    /// IConfiguration instance'ını set eder. Genellikle Startup'ta çağrılır.
    /// </summary>
    public static void Initialize(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Sadece appsettings dosyalarından connection string getirir.
    /// </summary>
    public static string GetConnectionString(string keyName)
    {
        return _configuration.GetConnectionString(keyName) ?? string.Empty;
    }

    /// <summary>
    /// Sadece appsettings dosyasından düz string değer getirir.
    /// </summary>
    public static string GetValue(string keyName)
    {
        return _configuration[keyName] ?? string.Empty;
    }

    /// <summary>
    /// Belirli bir section'ı sınıfa deserialize eder.
    /// </summary>
    public static T GetConfig<T>(string sectionName) where T : class
    {
        return _configuration.GetSection(sectionName).Get<T>();
    }

    /// <summary>
    /// Belirli bir section'ı liste olarak çeker.
    /// </summary>
    public static List<T> GetConfigList<T>(string sectionName) where T : class
    {
        return _configuration.GetSection(sectionName).Get<List<T>>();
    }
}