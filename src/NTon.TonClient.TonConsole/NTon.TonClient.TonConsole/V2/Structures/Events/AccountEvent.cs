using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An event is built on top of a trace which is a series of transactions caused by one inbound message.
/// TonAPI looks for known patterns inside the trace and splits the trace into actions,
/// where a single action represents a meaningful high-level operation like a Jetton Transfer or an NFT Purchase.
/// Actions are expected to be shown to users.
/// It is advised not to build any logic on top of actions because actions can be changed at any time.
/// </summary>
/// <remarks>Schema name: #/components/schemas/AccountEvent</remarks>
public readonly record struct AccountEvent
{
    [JsonPropertyName("account")]
    public TonApiAccountAddress Account { get; init; }

    [JsonPropertyName("actions")]
    public IReadOnlyList<TonApiAction> Actions { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("event_id")]
    public Hash EventId { get; init; }

    [JsonPropertyName("extra")]
    public long Extra { get; init; }

    /// <summary>
    /// Event is not finished yet. Transactions still happening.
    /// </summary>
    [JsonPropertyName("in_progress")]
    public bool InProgress { get; init; }

    [JsonPropertyName("is_scam")]
    public bool IsScam { get; init; }

    [JsonPropertyName("lt")]
    public ulong Lt { get; init; }

    [JsonPropertyName("timestamp")]
    public uint Timestamp { get; init; }
}