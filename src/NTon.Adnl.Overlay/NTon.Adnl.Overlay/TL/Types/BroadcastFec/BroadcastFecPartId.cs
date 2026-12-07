using System.Security.Cryptography;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Represents a structure that defines the uniqueness of data part transmitted via FEC Broadcast.
/// </summary>
[TLSchema("overlay.broadcastFec.partId " +
    "broadcast_hash:int256 " +
    "data_hash:int256 " +
    "seqno:int " +
    "= overlay.broadcastFec.PartId"
)]
public record BroadcastFecPartId :
    HashableTLSchema<BroadcastFecPartId, BroadcastFec>,
    ISlimSerializableTLSchema<BroadcastFecPartId, BroadcastFec>,
    IDeserializableTLSchema
{
    public static int PayloadSize { get; } = 72;

    /// <summary>
    /// A hash of a <see cref="BroadcastFecId"/> object of a FEC Broadcast.
    /// </summary>
    public Hash BroadcastHash { get; init; } = Hash.Zero;

    /// <summary>
    /// A hash of a data part that transmitted via FEC Broadcast.
    /// </summary>
    public Hash DataHash { get; init; } = Hash.Zero;

    /// <inheritdoc cref="BroadcastFec.SeqNo"/>
    public int SeqNo { get; init; }

    /// <inheritdoc/>
    public BroadcastFecPartId() { }

    /// <inheritdoc/>
    public BroadcastFecPartId(BroadcastFec broadcastFec)
    {
        BroadcastHash = broadcastFec.GetTransferId();
        DataHash = Hash.FromSha256Hash(broadcastFec.Data.Span);
        SeqNo = broadcastFec.SeqNo;
    }

    /// <inheritdoc/>
    public BroadcastFecPartId(ref TLReader reader)
    {
        BroadcastHash = new(ref reader);
        DataHash = new(ref reader);
        SeqNo = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 68;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(BroadcastHash, false);
        writer.WriteSchema(DataHash, false);
        writer.Write(SeqNo);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastFecPartId(ref reader);
    public static void Serialize(BroadcastFec broadcastFec, ref TLWriter writer)
    {
        Span<byte> dataHash = stackalloc byte[Hash.BytesSize];

        SHA256.HashData(broadcastFec.Data.Span, dataHash);
        writer.Write(OpCode);
        writer.WriteSchema(broadcastFec.GetTransferId(), false);
        writer.Write(dataHash);
        writer.Write(broadcastFec.SeqNo);
    }
}