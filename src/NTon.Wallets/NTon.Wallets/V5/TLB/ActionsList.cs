using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

[TLBSchema("action_list_basic$_ {n:#} actions:^(OutList n) = ActionList n 0")]
[TLBSchema("action_list_extended$_ {m:#} {n:#} action:ExtendedAction prev:^(ActionList n m) = ActionList n (m+1)")]
public record ActionsList : TLBSchema, IDeserializableTLBSchema<ActionsList>
{
    /// <inheritdoc/>
    public ActionsList() { }

    /// <inheritdoc/>
    public ActionsList(ref CellSlice slice) : base(ref slice)
    {
        throw new NotImplementedException();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        throw new NotImplementedException();
    }
    public static ActionsList Deserialize(ref CellSlice slice) => new(ref slice);
}