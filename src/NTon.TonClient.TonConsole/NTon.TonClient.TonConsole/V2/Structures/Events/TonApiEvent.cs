using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An event.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Event</remarks>
public readonly record struct TonApiEvent
{
    [JsonPropertyName("actions")]
    public IReadOnlyList<TonApiAction> Actions { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("event_id")]
    public Hash EventId { get; init; }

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

    [JsonPropertyName("value_flow")]
    public IReadOnlyList<ActionValueFlow> ValueFlow { get; init; }
}