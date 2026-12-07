using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient;

/// <summary>
/// Exposes a Lite client hook.
/// </summary>
public interface ILiteClientHook
{
    /// <summary>
    /// The handler which executes when Lite client sends a request.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the response on the request. If the response is null it means the hook skipped the request.</returns>
    /// <inheritdoc cref="ILiteClient.ExecuteQueryAsync{TResponse}(ILiteServerRequest{TResponse}, IQueryPrefix?, CancellationToken)"/>
    Task<TResponse?> HookRequest<TResponse>(
        ILiteServerRequest<TResponse> request,
        IQueryPrefix? prefix = null,
        CancellationToken cancellationToken = default
    ) where TResponse : ILiteServerResponse;
}