using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.getBroadcastList list:overlay.broadcastList = overlay.BroadcastList")]
public record GetBroadcastList : TLSchema<GetBroadcastList>, IOverlayTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("list")]
    public required BroadcastList List { get; init; }

    /// <inheritdoc/>
    public GetBroadcastList() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetBroadcastList(ref TLReader reader) => List = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + List.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(List, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetBroadcastList(ref reader);
}