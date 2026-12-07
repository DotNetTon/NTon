using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// Lists of validators from the previous (32), current (34), and next (36) rounds.
/// Parameter 36 is set from the end of the elections until the start of the round.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-32-34-and-36-validator-lists"/>
[TLBSchema("_ cur_validators:ValidatorSet = ConfigParam 34")]
public record CurrentValidators : TLBSchema, IConfigParam, IDeserializableTLBSchema<CurrentValidators>
{
    public static int Key => 34;
    public required ValidatorSet Value { get; init; }

    /// <inheritdoc/>
    public CurrentValidators() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CurrentValidators(ref CellSlice slice) : base(ref slice) => Value = slice.Load<ValidatorSet>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static CurrentValidators Deserialize(ref CellSlice slice) => new(ref slice);
}