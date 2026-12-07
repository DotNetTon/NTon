using NTon.Base.TLB.Messages;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The Emulation methods offers tools for simulating the behavior of messages within the blockchain before they are actually sent.
/// This service is particularly useful for developers and users who wish to test and verify the potential outcomes of their actions without committing them to the blockchain.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/emulation"/>
public class EmulationApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "";

    /// <summary>
    /// Decode a given message. Only external incoming messages can be decoded currently.
    /// </summary>
    /// <param name="boc">The <see cref="BoC">BoC</see> with raw <see cref="IMessage">message</see>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the decoded message.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Emulation-decodeMessage"/>
    public Task<DecodedMessage> DecodeMessage(BoC boc, CancellationToken cancellationToken = default)
    {
        return RestClient.PostJsonAsync<DecodedMessage>(
            $"message/decode",
            new BoCBodyRequest { BoC = boc },
            cancellationToken: cancellationToken
        );
    }

    /// <inheritdoc cref="DecodeMessage(BoC, CancellationToken)"/>
    /// <param name="message">The message to decode.</param>
    public Task<DecodedMessage> DecodeMessage(IMessage message, CancellationToken cancellationToken = default)
        => DecodeMessage(message.ToCell().ToBoC(), cancellationToken);

    /// <summary>
    /// Emulate sending message to blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="EmulateMessageToEventRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the emulated event.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Emulation-emulateMessageToEvent"/>
    public Task<TonApiEvent> MessageToEvent(
        EmulateMessageToEventRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return RestClient.PostJsonAsync<TonApiEvent>(
            request.GetData().ToUrlParams("events/emulate"),
            new BoCBodyRequest { BoC = request.BoC },
            request.GetHeaders(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Emulate sending message to blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="EmulateMessageToTraceRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the emulated trace.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Emulation-emulateMessageToTrace"/>
    public Task<Trace> MessageToTrace(
        EmulateMessageToTraceRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return RestClient.PostJsonAsync<Trace>(
            request.GetData().ToUrlParams("traces/emulate"),
            new BoCBodyRequest { BoC = request.BoC },
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Emulate sending message to blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="EmulateMessageToWalletRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the emulated message.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Emulation-emulateMessageToWallet"/>
    public Task<MessageConsequences> MessageToWallet(
        EmulateMessageToWalletRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return RestClient.PostJsonAsync<MessageConsequences>(
            "wallet/emulate",
            request.Data,
            request.GetHeaders(),
            cancellationToken
        );
    }

    /// <summary>
    /// Emulate sending message to blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="EmulateMessageToAccountEventRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the emulated message to account.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Emulation-emulateMessageToAccountEvent"/>
    public Task<AccountEvent> MessageToAccountEvent(
        EmulateMessageToAccountEventRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return RestClient.PostJsonAsync<AccountEvent>(
            request.GetData().ToUrlParams($"accounts/{request.Address.ToFriendlyString()}/events/emulate"),
            new BoCBodyRequest { BoC = request.BoC },
            request.GetHeaders(),
            cancellationToken
        );
    }
}