using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getDispatchQueueMessages " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "addr:int256 " +
    "after_lt:long " +
    "max_messages:int " +
    "want_proof:mode.0?true " +
    "one_account:mode.1?true " +
    "messages_boc:mode.2?true " +
    "= liteServer.DispatchQueueMessages"
)]
public record GetDispatchQueueMessages : TLSchema<GetDispatchQueueMessages>, ILiteServerRequest<DispatchQueueMessages>
{
    /// <summary>
    /// The request mode.
    /// </summary>
    public DispatchQueueMessagesMode Mode { get; init; }

    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }
    public Hash Address { get; init; } = Hash.Zero;
    public long AfterLt { get; init; }
    public int MaxMessages { get; init; }

    /// <inheritdoc/>
    public GetDispatchQueueMessages() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetDispatchQueueMessages(ref TLReader reader)
    {
        Mode = (DispatchQueueMessagesMode)reader.ReadUInt32();
        Id = new(ref reader);
        Address = new(ref reader);
        AfterLt = reader.ReadInt64();
        MaxMessages = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            Address.GetPayloadSize(false) +
            16;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(Address, false);
        writer.Write(AfterLt);
        writer.Write(MaxMessages);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetDispatchQueueMessages(ref reader);
}