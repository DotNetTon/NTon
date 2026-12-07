using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter defines the structure of the configuration for punishment for improper behavior (non-validation).
/// In the absence of the parameter, the default fine size is 101 Toncoin.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-40-misbehavior-punishment"/>
[TLBSchema("_ MisbehaviourPunishmentConfig = ConfigParam 40")]
public record ConfigMisbehaviourPunishment :
    TLBSchema,
    IConfigParam,
    IDeserializableTLBSchema<ConfigMisbehaviourPunishment>
{
    public static int Key => 40;
    public required MisbehaviourPunishment Value { get; init; }

    /// <inheritdoc/>
    public ConfigMisbehaviourPunishment() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigMisbehaviourPunishment(ref CellSlice slice) : base(ref slice) => Value = new(ref slice);
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static ConfigMisbehaviourPunishment Deserialize(ref CellSlice slice) => new(ref slice);
}