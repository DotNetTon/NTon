using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The TON API service status.
/// </summary>
/// <remarks>Schema name: #/components/schemas/ServiceStatus</remarks>
public readonly record struct ServiceStatus
{
    [JsonPropertyName("indexing_latency")]
    public int IndexingLatency { get; init; }

    [JsonPropertyName("last_known_masterchain_seqno")]
    public uint LastKnownMasterchainSeqNo { get; init; }

    [JsonPropertyName("rest_online")]
    public bool RestOnline { get; init; }
}