using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.getRandomPeers peers:overlay.nodes = overlay.Nodes")]
public record GetRandomPeersV1 : TLSchema<GetRandomPeersV1>, IOverlayTLSchema, IDeserializableTLSchema
{
    /// <summary>
    /// The empty list of peers.
    /// </summary>
    public static GetRandomPeersV1 Empty { get; } = new() { Peers = OverlayNodesV1.Empty };

    /// <summary>
    /// The list of known peers, including himself.
    /// </summary>
    [JsonPropertyName("peers")]
    public required OverlayNodesV1 Peers { get; init; }

    /// <inheritdoc/>
    public GetRandomPeersV1() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetRandomPeersV1(ref TLReader reader) => Peers = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Peers.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Peers, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetRandomPeersV1(ref reader);
}