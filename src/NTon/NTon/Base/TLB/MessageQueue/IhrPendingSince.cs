using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("ihr_pending$_ import_lt:uint64 = IhrPendingSince")]
public record IhrPendingSince : TLBSchema, IDeserializableTLBSchema<IhrPendingSince>
{
    public ulong ImportLt { get; init; }

    /// <inheritdoc/>
    public IhrPendingSince() { }

    /// <inheritdoc/>
    public IhrPendingSince(ref CellSlice slice) : base(ref slice) => ImportLt = slice.LoadUInt64();
    public override int GetPayloadSize() => 64;
    public override void Serialize(ref CellBuilder builder) => builder.StoreUInt64(ImportLt);
    public static IhrPendingSince Deserialize(ref CellSlice slice) => new(ref slice);
}