namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Traces service provides access to low-level transaction traces on the TON blockchain.
/// This service enables retrieval of detailed information about individual transactions,
/// including input and output data, gas usage, and execution status.
/// Traces are essential for debugging and analyzing blockchain interactions,
/// as they provide a detailed view of the transaction lifecycle.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/traces"/>
public class TracesApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "traces";

    /// <summary>
    /// Get the trace by trace ID or hash of any transaction in trace.
    /// </summary>
    /// <param name="traceId">The trace ID or transaction hash.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the trace.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Traces-getTrace"/>
    public Task<Trace> Trace(Hash traceId, CancellationToken cancellationToken = default)
        => GetJsonAsync<Trace>(traceId.ToString(), cancellationToken: cancellationToken);

    /// <summary>
    /// Emulate sending message to blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="EmulateMessageToTraceRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the emulated trace.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Traces-emulateMessageToTrace"/>
    public Task<Trace> EmulateMessageToTrace(
        EmulateMessageToTraceRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return PostJsonAsync<Trace>(
            request.GetData().ToUrlParams("emulate"),
            new BoCBodyRequest { BoC = request.BoC },
            cancellationToken: cancellationToken
        );
    }
}