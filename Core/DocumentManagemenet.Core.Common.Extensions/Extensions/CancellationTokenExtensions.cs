namespace DocumentManagemenet.Core.Common.Extensions.Extensions;

public class CancellationTokenExtensions
{
    public static CancellationToken GetCancellationToken(int timeMs = 100)
    {
        CancellationTokenSource source = new CancellationTokenSource(timeMs);
        CancellationToken cancellationToken = source.Token;
        return cancellationToken;
    }
}
