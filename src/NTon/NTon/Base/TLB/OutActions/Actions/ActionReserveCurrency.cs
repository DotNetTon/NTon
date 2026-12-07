using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Base.TLB.OutActions;

[TLBSchema(0x36E6B809, "action_reserve_currency#36e6b809 mode:(## 8) currency:CurrencyCollection = OutAction")]
public record ActionReserveCurrency :
    OpCodeTLBSchema<ActionReserveCurrency>,
    IOutAction,
    IDeserializableTLBSchema<ActionReserveCurrency>
{
    public MessageMode Mode { get; init; }
    public CurrencyCollection Currency { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    public ActionReserveCurrency() { }

    /// <inheritdoc/>
    internal ActionReserveCurrency(ref CellSlice slice)
    {
        Mode = (MessageMode)slice.LoadUInt8();
        Currency = slice.Load<CurrencyCollection>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt8((byte)Mode);
        builder.StoreSchema(Currency);
    }
    public static ActionReserveCurrency Deserialize(ref CellSlice slice) => new(ref slice);
}