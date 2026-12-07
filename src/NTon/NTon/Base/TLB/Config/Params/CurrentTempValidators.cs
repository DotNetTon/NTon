using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// Lists of validators from the previous (32), current (34), and next (36) rounds.
/// Parameter 36 is set from the end of the elections until the start of the round.
/// </summary>
[TLBSchema("_ cur_temp_validators:ValidatorSet = ConfigParam 35")]
public record CurrentTempValidators : TLBSchema, IConfigParam, IDeserializableTLBSchema<CurrentTempValidators>
{
    public static int Key => 35;
    public required ValidatorSet Value { get; init; }

    /// <inheritdoc/>
    public CurrentTempValidators() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CurrentTempValidators(ref CellSlice slice) : base(ref slice) => Value = slice.Load<ValidatorSet>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static CurrentTempValidators Deserialize(ref CellSlice slice) => new(ref slice);
}