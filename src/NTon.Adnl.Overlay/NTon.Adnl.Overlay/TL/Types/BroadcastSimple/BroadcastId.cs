using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcast.id src:int256 data_hash:int256 flags:int = overlay.broadcast.Id")]
public record BroadcastId :
    HashableTLSchema<BroadcastId, BroadcastSimple>,
    ISlimSerializableTLSchema<BroadcastId, BroadcastSimple>,
    IDeserializableTLSchema
{
    public static int PayloadSize => 72;
    public Hash Source { get; init; } = Hash.Zero;
    public Hash DataHash { get; init; } = Hash.Zero;
    public BroadcastFlag Flags { get; init; }

    /// <inheritdoc/>
    public BroadcastId() { }

    /// <inheritdoc/>
    public BroadcastId(BroadcastSimple broadcast)
    {
        Source = !broadcast.AnySenderAllowed ? broadcast.Source.GetHash() : Hash.Zero;
        DataHash = broadcast.GetDataHash();
        Flags = broadcast.Flags;
    }

    /// <inheritdoc/>
    public BroadcastId(ref TLReader reader)
    {
        Source = new(ref reader);
        DataHash = new(ref reader);
        Flags = (BroadcastFlag)reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Source.GetPayloadSize(false) + DataHash.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Source, false);
        writer.WriteSchema(DataHash, false);
        writer.Write((int)Flags);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastId(ref reader);
    public static void Serialize(BroadcastSimple broadcast, ref TLWriter writer)
    {
        Span<byte> source = stackalloc byte[Hash.BytesSize];

        if (!broadcast.AnySenderAllowed)
            broadcast.Source.GetHash(source);

        writer.Write(OpCode);
        writer.Write(source);
        writer.WriteSchema(broadcast.GetDataHash(), false);
        writer.Write((int)broadcast.Flags);
    }
}