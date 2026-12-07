namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Events service provides access to high-level actions that occur on the TON blockchain.
/// These actions are derived from traces, which represent a series of transactions caused by a single inbound message.
/// Events are meaningful operations such as Jetton transfers, NFT purchases, and other user interactions.
/// By using the Events service, you can retrieve detailed information about user activities on the TON blockchain.
/// <para><u>Can't be used for building logic, as the structure of events can change at any time.</u></para>
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/events"/>
public class EventsApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "events";

    /// <summary>
    /// Get an event either by event ID or a hash of any transaction in a trace.
    /// An event is built on top of a trace which is a series of transactions caused by one inbound message.
    /// TonAPI looks for known patterns inside the trace and splits the trace into actions,
    /// where a single action represents a meaningful high-level operation like a Jetton Transfer or an NFT Purchase.
    /// Actions are expected to be shown to users.
    /// It is advised not to build any logic on top of actions because actions can be changed at any time.
    /// </summary>
    /// <param name="request"><inheritdoc cref="EventRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the event.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Events-getEvent"/>
    public Task<TonApiEvent> Event(EventRequest request, CancellationToken cancellationToken = default)
    {
        return GetJsonAsync<TonApiEvent>(
            request.EventId.ToString(),
            headers: request.GetHeaders(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Emulate sending message to blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="EmulateMessageToEventRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the emulated event.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Events-emulateMessageToEvent"/>
    public Task<TonApiEvent> EmulateMessageToEvent(
        EmulateMessageToEventRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return PostJsonAsync<TonApiEvent>(
            request.GetData().ToUrlParams("emulate"),
            new BoCBodyRequest { BoC = request.BoC },
            request.GetHeaders(),
            cancellationToken: cancellationToken
        );
    }
}