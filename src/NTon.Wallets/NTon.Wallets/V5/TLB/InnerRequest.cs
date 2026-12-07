using NTon.Base.TLB.OutActions;
using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

[TLBSchema("actions$_ " +
    "out_actions:(Maybe ^OutList) " +
    "has_other_actions:(## 1) " +
    "{m:#} " +
    "{n:#} " +
    "other_actions:(ActionList n m) " +
    "= InnerRequest"
)]
public record InnerRequest : TLBSchema, IDeserializableTLBSchema<InnerRequest>
{
    public OutList? OutActions { get; init; }
    public ActionsList? OtherActions { get; init; }

    /// <inheritdoc/>
    public InnerRequest() { }

    /// <inheritdoc/>
    public InnerRequest(ref CellSlice slice) : base(ref slice)
    {
        OutActions = slice.LoadMaybeRef<OutList>();

        if (slice.LoadBit())
            OtherActions = slice.Load<ActionsList>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreMaybeRef(OutActions);

        if (OtherActions is not null)
        {
            builder.StoreBit(true);
            builder.StoreSchema(OtherActions);
        }
        else
        {
            builder.StoreBit(false);
        }
    }
    public static InnerRequest Deserialize(ref CellSlice slice) => new(ref slice);
}