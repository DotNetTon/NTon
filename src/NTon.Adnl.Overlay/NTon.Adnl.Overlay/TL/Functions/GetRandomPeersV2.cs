using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.getRandomPeersV2 peers:overlay.nodesV2 = overlay.NodesV2")]
public record GetRandomPeersV2 : TLSchema<GetRandomPeersV2>, IOverlayTLSchema, IDeserializableTLSchema
{
    /// <summary>
    /// The empty list of peers.
    /// </summary>
    public static GetRandomPeersV2 Empty { get; } = new() { Peers = OverlayNodesV2.Empty };

    /// <summary>
    /// The list of known peers, including himself.
    /// </summary>
    [JsonPropertyName("peers")]
    public required OverlayNodesV2 Peers { get; init; }

    /// <inheritdoc/>
    public GetRandomPeersV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetRandomPeersV2(ref TLReader reader) => Peers = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Peers.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Peers, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetRandomPeersV2(ref reader);
}