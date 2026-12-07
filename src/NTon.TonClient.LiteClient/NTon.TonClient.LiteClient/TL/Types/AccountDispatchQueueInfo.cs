using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.accountDispatchQueueInfo " +
    "addr:int256 " +
    "size:long " +
    "min_lt:long " +
    "max_lt:long " +
    "= liteServer.AccountDispatchQueueInfo"
)]
public record AccountDispatchQueueInfo : TLSchema<AccountDispatchQueueInfo>, IDeserializableTLSchema
{
    public Hash Address { get; init; } = Hash.Zero;
    public long Size { get; init; }
    public long MinLt { get; init; }
    public long MaxLt { get; init; }

    /// <inheritdoc/>
    public AccountDispatchQueueInfo() { }

    /// <inheritdoc/>
    public AccountDispatchQueueInfo(ref TLReader reader)
    {
        Address = new(ref reader);
        Size = reader.ReadInt64();
        MinLt = reader.ReadInt64();
        MaxLt = reader.ReadInt64();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Address.GetPayloadSize(false) + 24;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Address, false);
        writer.Write(Size);
        writer.Write(MinLt);
        writer.Write(MaxLt);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AccountDispatchQueueInfo(ref reader);
}