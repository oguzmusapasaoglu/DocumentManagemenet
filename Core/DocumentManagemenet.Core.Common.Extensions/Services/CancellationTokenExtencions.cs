namespace DocumentManagemenet.Core.Common.Extensions.Services;

public class CancellationTokenExtencions
{
    public static CancellationToken GetCancellationToken(int timeMs = 100)
    {
        CancellationTokenSource source = new CancellationTokenSource(timeMs);
        CancellationToken cancellationToken = source.Token;
        return cancellationToken;
    }
}
