using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.node.toSignEx id:adnl.id.short overlay:int256 flags:int version:int = overlay.node.ToSign")]
public record NodeToSignEx :
    TLSchema<NodeToSignEx>,
    ISlimSerializableTLSchema<NodeToSignEx, OverlayNodeV2>,
    IDeserializableTLSchema
{
    public static int PayloadSize => 76;
    public Hash Id { get; init; } = Hash.Zero;
    public Hash Overlay { get; init; } = Hash.Zero;
    public int Flags { get; init; }
    public int Version { get; init; }

    /// <inheritdoc/>
    public NodeToSignEx() { }

    /// <inheritdoc/>
    public NodeToSignEx(OverlayNodeV2 overlayNode)
    {
        Id = overlayNode.Id.GetHash();
        Overlay = overlayNode.Overlay;
        Flags = overlayNode.Flags;
        Version = overlayNode.Version;
    }

    /// <inheritdoc/>
    public NodeToSignEx(ref TLReader reader)
    {
        Id = new(ref reader);
        Overlay = new(ref reader);
        Flags = reader.ReadInt32();
        Version = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 72;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(Overlay, false);
        writer.Write(Flags);
        writer.Write(Version);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new NodeToSignEx(ref reader);
    public static void Serialize(OverlayNodeV2 overlayNode, ref TLWriter writer)
    {
        writer.Write(OpCode);
        writer.WriteSchema(overlayNode.Id.GetHash(), false);
        writer.WriteSchema(overlayNode.Overlay, false);
        writer.Write(overlayNode.Flags);
        writer.Write(overlayNode.Version);
    }
}