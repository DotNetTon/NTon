using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

public interface IDexPayload : IDeserializableTLBSchema<IDexPayload>
{
    /// <summary>
    /// Address of the other Router token wallet.
    /// </summary>
    MsgAddress OtherTokenWallet { get; }

    /// <summary>
    /// Address where refund will be sent if swap fails.
    /// </summary>
    MsgAddress RefundAddress { get; }

    /// <summary>
    /// Address where TON <see cref="Excesses"/> will be sent.
    /// </summary>
    MsgAddress ExcessesAddress { get; }

    /// <summary>
    /// Timestamp of execution deadline for this tx.
    /// </summary>
    ulong TxDeadline { get; }
    static IDexPayload IDeserializableTLBSchema<IDexPayload>.Deserialize(ref CellSlice slice)
    {
        uint opCode = slice.PreloadUInt32();

        return opCode switch
        {
            RouterV2Swap.OpCode => new RouterV2Swap(ref slice),
            CrossSwap.OpCode => new CrossSwap(ref slice),
            RouterV2ProvideLiquidity.OpCode => new RouterV2ProvideLiquidity(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    RouterV2Swap.OpCode,
                    CrossSwap.OpCode,
                    RouterV2ProvideLiquidity.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}