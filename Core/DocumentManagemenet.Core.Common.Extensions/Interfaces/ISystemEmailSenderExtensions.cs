using DocumentManagemenet.Core.Common.Extensions.Models;

namespace DocumentManagemenet.Core.Common.Extensions.Interfaces;

public interface ISystemEmailSenderExtensions
{
    Task<bool> SendSystemEmail(SystemMailSenderModel emailData, CancellationToken ct);
}
