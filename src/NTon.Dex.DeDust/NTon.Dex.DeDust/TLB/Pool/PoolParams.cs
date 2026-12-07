using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

/// <summary>
/// Parameters of a <see cref="DeDustPool"/>.
/// </summary>
[TLBSchema("pool_params#_ " +
    "pool_type:PoolType " +
    "asset0:Asset " +
    "asset1:Asset " +
    "= PoolParams"
)]
public record PoolParams :
    TLBSchema,
    IDeserializableTLBSchema<PoolParams>,
    IDeserializableVmStackSchema<PoolParams>
{
    /// <summary>
    /// The pool type.
    /// </summary>
    public PoolType PoolType { get; init; }

    /// <summary>
    /// The first asset of a pool.
    /// </summary>
    public required Asset Asset0 { get; init; }

    /// <summary>
    /// The second asset of a pool.
    /// </summary>
    public required Asset Asset1 { get; init; }

    /// <inheritdoc/>
    public PoolParams() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PoolParams(ref CellSlice slice) : base(ref slice)
    {
        PoolType = slice.LoadBit() ? PoolType.Stable : PoolType.Volatile;
        Asset0 = slice.Load<Asset>();
        Asset1 = slice.Load<Asset>();
    }

    /// <inheritdoc cref="VmStackSchema(ref VmStackReader)"/>
    [SetsRequiredMembers]
    public PoolParams(ref VmStackReader reader)
    {
        Asset0 = reader.LoadTLBSchema<Asset>();
        Asset1 = reader.LoadTLBSchema<Asset>();
    }
    public override int GetPayloadSize() => 1 + Asset0.GetPayloadSize() + Asset1.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(PoolType == PoolType.Stable);
        builder.StoreSchema(Asset0);
        builder.StoreSchema(Asset1);
    }
    public void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCellSlice(Asset0);
        writer.StoreCellSlice(Asset1);
    }
    public static PoolParams Deserialize(ref CellSlice slice) => new(ref slice);
    public static PoolParams Deserialize(ref VmStackReader reader) => new(ref reader);
}