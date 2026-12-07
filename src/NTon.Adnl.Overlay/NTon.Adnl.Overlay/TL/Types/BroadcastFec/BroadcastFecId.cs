using NTon.FEC.TL;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Represents a structure that defines the uniqueness of data transmitted via FEC Broadcast.
/// </summary>
[TLSchema("overlay.broadcastFec.id " +
    "src:int256 " +
    "type:int256 " +
    "data_hash:int256 " +
    "size:int " +
    "flags:int " +
    "= overlay.broadcastFec.Id"
)]
public record BroadcastFecId :
    HashableTLSchema<BroadcastFecId, BroadcastFec>,
    ISlimSerializableTLSchema<BroadcastFecId, BroadcastFec>,
    IDeserializableTLSchema
{
    public static int PayloadSize { get; } = 108;

    /// <summary>
    /// A hash of a public key of a source (ADNL node) of a data.
    /// </summary>
    public Hash Source { get; init; } = Hash.Zero;

    /// <summary>
    /// A hash of a <see cref="IFecType"/> schema of a FEC Broadcast object.
    /// </summary>
    public Hash BroadcastType { get; init; } = Hash.Zero;

    /// <inheritdoc cref="BroadcastFec.DataHash"/>
    public Hash DataHash { get; init; } = Hash.Zero;

    /// <inheritdoc cref="BroadcastFec.DataSize"/>
    public int DataSize { get; init; }

    /// <inheritdoc cref="BroadcastFec.Flags"/>
    public BroadcastFlag Flags { get; init; }

    /// <inheritdoc/>
    public BroadcastFecId() { }

    /// <inheritdoc/>
    public BroadcastFecId(BroadcastFec broadcast)
    {
        Source = !broadcast.AnySenderAllowed ? broadcast.Source.GetHash() : Hash.Zero;
        BroadcastType = broadcast.FecType.GetHash();
        DataHash = broadcast.DataHash;
        DataSize = broadcast.DataSize;
        Flags = broadcast.Flags;
    }

    /// <inheritdoc/>
    public BroadcastFecId(ref TLReader reader)
    {
        Source = new(ref reader);
        BroadcastType = new(ref reader);
        DataHash = new(ref reader);
        DataSize = reader.ReadInt32();
        Flags = (BroadcastFlag)reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 104;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Source, false);
        writer.WriteSchema(BroadcastType, false);
        writer.WriteSchema(DataHash, false);
        writer.Write(DataSize);
        writer.Write((int)Flags);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastFecId(ref reader);
    public static void Serialize(BroadcastFec broadcast, ref TLWriter writer)
    {
        Span<byte> source = stackalloc byte[Hash.BytesSize];

        if (!broadcast.AnySenderAllowed)
            broadcast.Source.GetHash(source);

        writer.Write(OpCode);
        writer.Write(source);
        writer.WriteSchema(broadcast.FecType.GetHash(), false);
        writer.WriteSchema(broadcast.DataHash, false);
        writer.Write(broadcast.DataSize);
        writer.Write((int)broadcast.Flags);
    }
}