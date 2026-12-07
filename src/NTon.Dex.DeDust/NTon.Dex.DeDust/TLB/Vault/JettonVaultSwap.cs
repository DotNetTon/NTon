using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0xE3A0D482, "swap#e3a0d482 _:SwapStep swap_params:^SwapParams = ForwardPayload")]
public record JettonVaultSwap : OpCodeTLBSchema<JettonVaultSwap>, IDeserializableTLBSchema<JettonVaultSwap>
{
    /// <inheritdoc cref="SwapStep"/>
    public required SwapStep Step { get; init; }

    /// <inheritdoc cref="SwapParams"/>
    public required SwapParams Params { get; init; }

    /// <inheritdoc/>
    public JettonVaultSwap() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public JettonVaultSwap(ref CellSlice slice) : base(ref slice)
    {
        Step = new(ref slice);
        Params = slice.LoadRef<SwapParams>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreSchema(Step);
        builder.StoreRefSchema(Params);
    }
    public static JettonVaultSwap Deserialize(ref CellSlice slice) => new(ref slice);
}