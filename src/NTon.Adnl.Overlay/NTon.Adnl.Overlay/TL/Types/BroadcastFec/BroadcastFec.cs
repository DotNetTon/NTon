using System.Diagnostics.CodeAnalysis;
using NTon.Base.TL.Keys;
using NTon.FEC.TL;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Represents a structure that defines a data part transmitted via FEC broadcast.
/// </summary>
[TLSchema("overlay.broadcastFec " +
    "src:PublicKey " +
    "certificate:overlay.Certificate " +
    "data_hash:int256 " +
    "data_size:int " +
    "flags:int " +
    "data:bytes " +
    "seqno:int " +
    "fec:fec.Type " +
    "date:int " +
    "signature:bytes " +
    "= overlay.Broadcast"
)]
public record BroadcastFec : OverlayBroadcast<BroadcastFec>, IDeserializableTLSchema
{
    public const int MaxDataSize = 16777216; // 16 << 20;

    /// <summary>
    /// The hash of the all data that transmitting via FEC broadcast.
    /// </summary>
    /// <remarks>
    /// Unique key of the FEC broadcast ID.
    /// </remarks>
    public Hash DataHash { get; init; } = Hash.Zero;

    /// <summary>
    /// The size of the all data that transmitting via broadcast.
    /// </summary>
    /// <remarks>
    /// Unique key of the FEC broadcast ID.
    /// </remarks>
    public int DataSize { get; init; }

    /// <summary>
    /// The sequence number of the FEC broadcast data part.
    /// </summary>
    /// <remarks>
    /// Unique key of the FEC broadcast ID part.
    /// </remarks>
    public int SeqNo { get; init; }

    /// <summary>
    /// The FEC object transmission information of the FEC broadcast.
    /// </summary>
    /// <remarks>
    /// Unique key of the FEC broadcast ID.
    /// </remarks>
    public required IFecType FecType { get; init; }
    public override bool IsFec => true;

    private Hash? _transferId;
    private Hash? _broadcastHash;

    /// <inheritdoc/>
    public BroadcastFec() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    protected BroadcastFec(BroadcastFec original) : base(original)
    {
        DataHash = original.DataHash;
        DataSize = original.DataSize;
        SeqNo = original.SeqNo;
        FecType = original.FecType;
    }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BroadcastFec(ref TLReader reader)
    {
        Source = reader.ReadSchema<IPublicKey>();
        Certificate = reader.ReadSchema<IOverlayCertificate>();
        DataHash = new(ref reader);
        DataSize = reader.ReadInt32();
        Flags = (BroadcastFlag)reader.ReadInt32();
        Data = new(ref reader);
        SeqNo = reader.ReadInt32();
        FecType = reader.ReadSchema<IFecType>();
        Date = reader.ReadInt32();
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return base.GetPayloadSize(withOpCode)
               + Source.GetPayloadSize(true)
               + Certificate.GetPayloadSize(true)
               + DataHash.GetPayloadSize(false)
               + Data.GetPayloadSize(false) +
               + FecType.GetPayloadSize(true)
               + Signature.GetPayloadSize(false)
               + 16;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Source, true);
        writer.WriteSchema(Certificate, true);
        writer.WriteSchema(DataHash, false);
        writer.Write(DataSize);
        writer.Write((int)Flags);
        writer.WriteSchema(Data, false);
        writer.Write(SeqNo);
        writer.WriteSchema(FecType, true);
        writer.Write(Date);
        writer.WriteSchema(Signature, false);
    }

    /// <summary>
    /// Computes a hash of the <see cref="BroadcastFecId"/> structure.
    /// </summary>
    /// <returns>The transfer ID.</returns>
    public Hash GetTransferId()
    {
        Hash? id = _transferId;

        if (id is null)
        {
            id = BroadcastFecId.GetHash(this);
            _transferId = id;
        }

        return id;
    }

    /// <remarks>
    /// To calculate ID, it uses the <see cref="BroadcastFecPartId"/> structure.
    /// </remarks>
    /// <inheritdoc/>
    public override Hash GetBroadcastIdHash()
    {
        Hash? id = _broadcastHash;

        if (id is null)
        {
            id = BroadcastFecPartId.GetHash(this);
            _broadcastHash = id;
        }

        return id;
    }
    public override int GetDataSize() => DataSize;
    public override Hash GetDataHash() => DataHash;
    public virtual bool Equals(BroadcastFec? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return
            DataHash.Equals(other.DataHash) &&
            DataSize == other.DataSize &&
            SeqNo == other.SeqNo &&
            FecType.Equals(other.FecType) &&
            base.Equals(other);
    }
    public override int GetHashCode() => HashCode.Combine(DataHash, DataSize, SeqNo, FecType, base.GetHashCode());
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastFec(ref reader);
}