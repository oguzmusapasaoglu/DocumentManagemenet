namespace DocumentManagemenet.Core.Logging.Register;
public sealed class GraylogConfigModel
{
    public bool Enabled { get; set; } = true;

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 12201;

    public string Transport { get; set; } = "Udp";

    public string? Service { get; set; }

    public string MinimumLevel { get; set; } = "Information";

    public string[]? ExcludedEnvironments { get; set; }

    public Dictionary<string, string> Overrides { get; set; } = new();

    public Dictionary<string, string> StaticProperties { get; set; } = new();
}
