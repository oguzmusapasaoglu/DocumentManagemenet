namespace DocumentManagemenet.Core.Common.Extensions.Helper;

public class EmailConfiguration
{
    public string SenderAddress { get; set; }
    public string SenderName { get; set; }
    public string Host { get; set; }
    public int Port { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public bool EnableImplicitTls { get; set; }
    public bool EnableStartTls { get; set; }
}
