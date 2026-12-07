using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient;

/// <summary>
/// Represents a Lite client hook.
/// </summary>
public abstract class LiteClientHook : ILiteClientHook
{
    public abstract Task<TResponse?> HookRequest<TResponse>(
        ILiteServerRequest<TResponse> request,
        IQueryPrefix? prefix = null,
        CancellationToken cancellationToken = default
    ) where TResponse : ILiteServerResponse;
}