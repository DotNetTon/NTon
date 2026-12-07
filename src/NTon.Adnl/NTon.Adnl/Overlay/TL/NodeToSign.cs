namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.node.toSign id:adnl.id.short overlay:int256 version:int = overlay.node.ToSign")]
public record NodeToSign :
    TLSchema<NodeToSign>,
    ISlimSerializableTLSchema<NodeToSign, OverlayNodeV1>,
    IDeserializableTLSchema
{
    public static int PayloadSize => 72;
    public Hash Id { get; init; } = Hash.Zero;
    public Hash Overlay { get; init; } = Hash.Zero;
    public int Version { get; init; }

    /// <inheritdoc/>
    public NodeToSign() { }

    /// <inheritdoc/>
    public NodeToSign(OverlayNodeV1 overlayNode)
    {
        Id = overlayNode.Id.GetHash();
        Overlay = overlayNode.Overlay;
        Version = overlayNode.Version;
    }

    /// <inheritdoc/>
    public NodeToSign(ref TLReader reader)
    {
        Id = new(ref reader);
        Overlay = new(ref reader);
        Version = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 68;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(Overlay, false);
        writer.Write(Version);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new NodeToSign(ref reader);
    public static void Serialize(OverlayNodeV1 overlayNode, ref TLWriter writer)
    {
        writer.Write(OpCode);
        writer.WriteSchema(overlayNode.Id.GetHash(), false);
        writer.WriteSchema(overlayNode.Overlay, false);
        writer.Write(overlayNode.Version);
    }
}