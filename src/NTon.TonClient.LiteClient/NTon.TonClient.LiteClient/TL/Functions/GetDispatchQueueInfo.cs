using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonClient.LiteClient.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient;

[TLSchema("liteServer.getDispatchQueueInfo " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "after_addr:mode.1?int256 " +
    "max_accounts:int " +
    "want_proof:mode.0?true " +
    "= liteServer.DispatchQueueInfo"
)]
public record GetDispatchQueueInfo : TLSchema<GetDispatchQueueInfo>, ILiteServerRequest<DispatchQueueInfo>
{
    /// <summary>
    /// The request mode.
    /// </summary>
    public DispatchQueueInfoMode Mode { get; init; }

    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }
    public Hash? AfterAddress { get; init; }
    public int MaxAccounts { get; init; }

    /// <inheritdoc/>
    public GetDispatchQueueInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetDispatchQueueInfo(ref TLReader reader)
    {
        Mode = (DispatchQueueInfoMode)reader.ReadUInt32();
        Id = new(ref reader);

        if ((Mode & DispatchQueueInfoMode.AfterAddress) != 0)
            AfterAddress = new(ref reader);

        MaxAccounts = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            8 +
            ((Mode & DispatchQueueInfoMode.AfterAddress) != 0 ? Hash.BytesSize : 0);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);

        if ((Mode & DispatchQueueInfoMode.AfterAddress) != 0)
        {
            if (AfterAddress == null)
                throw new TLWriterException($"Need to pass the parament {nameof(AfterAddress)}.", ref writer);

            AfterAddress.Serialize(ref writer, false);
        }

        writer.Write(MaxAccounts);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetDispatchQueueInfo(ref reader);
}