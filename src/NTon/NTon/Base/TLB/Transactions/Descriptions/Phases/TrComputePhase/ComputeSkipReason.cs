using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// A reason for skipping the compute phase.
/// </summary>
[TLBSchema("cskip_no_state$00 = ComputeSkipReason")]
[TLBSchema("cskip_bad_state$01 = ComputeSkipReason")]
[TLBSchema("cskip_no_gas$10 = ComputeSkipReason")]
[TLBSchema("cskip_suspended$110 = ComputeSkipReason")]
public enum ComputeSkipReason : byte
{
    /// <summary>
    /// The absence of a state (i.e., smart-contract code and data) in both the account (non-existing, uninitialized, or frozen) and the message.
    /// </summary>
    NoState = 0b00,

    /// <summary>
    /// An invalid state passed in the message (i.e., the state's hash differs from the expected value) to a frozen or uninitialized account.
    /// </summary>
    BadState = 0b01,

    /// <summary>
    /// The absence of funds to buy gas. 
    /// </summary>
    NoGas = 0b10,
    Suspended = 0b110,
}
public static class ComputeSkipReasonSliceExtension
{
    public static ComputeSkipReason LoadComputeSkipReason(this ref CellSlice slice)
    {
        bool flag1 = slice.LoadBit();
        bool flag2 = slice.LoadBit();

        if (!flag1)
        {
            return !flag2
                ? ComputeSkipReason.NoState
                : ComputeSkipReason.BadState;
        }

        if (!flag2)
            return ComputeSkipReason.NoGas;

        if (slice.LoadBit())
            throw OpCodeTLBSchemaExtensions.OpCodeInvalidException([
                0b00,
                0b01,
                0b10,
                0b110
            ], 0b111, ref slice);

        return ComputeSkipReason.Suspended;
    }
    public static void StoreComputeSkipReason(this ref CellBuilder builder, ComputeSkipReason value)
    {
        int bitsCount = 2;

        if (value == ComputeSkipReason.Suspended)
            bitsCount = 3;

        builder.StoreUInt8((byte)value, bitsCount);
    }
}