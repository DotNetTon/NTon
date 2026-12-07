using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

[TLBSchema("acst_unchanged$0 = AccStatusChange")]
[TLBSchema("acst_frozen$10 = AccStatusChange")]
[TLBSchema("acst_deleted$11 = AccStatusChange")]
public enum AccStatusChange : byte
{
    /// <summary>
    /// x -> x
    /// </summary>
    Unchanged = 0b0,

    /// <summary>
    /// init -> frozen
    /// </summary>
    Frozen = 0b10,

    /// <summary>
    /// frozen -> deleted
    /// </summary>
    Deleted = 0b11,
}
public static class AccStatusChangeSliceExtensions
{
    public static AccStatusChange LoadAccStatusChange(this ref CellSlice slice)
    {
        if (!slice.LoadBit())
            return AccStatusChange.Unchanged;

        return !slice.LoadBit() ? AccStatusChange.Frozen : AccStatusChange.Deleted;
    }
    public static void StoreAccStatusChange(this ref CellBuilder builder, AccStatusChange value)
    {
        if (value == AccStatusChange.Unchanged)
            builder.StoreBit(false);
        else
            builder.StoreUInt8((byte)value, 2);
    }
}