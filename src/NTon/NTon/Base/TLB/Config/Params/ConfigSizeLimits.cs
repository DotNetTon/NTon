using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter relates to the size limits and other features of accounts and messages.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-43-account-and-message-limits"/>
[TLBSchema("_ SizeLimitsConfig = ConfigParam 43")]
public record ConfigSizeLimits : TLBSchema, IConfigParam, IDeserializableTLBSchema<ConfigSizeLimits>
{
    public static int Key => 43;
    public static ConfigSizeLimits Default { get; } = new() { Value = new SizeLimitsConfigV3() };
    public required SizeLimitsConfig Value { get; init; }

    /// <inheritdoc/>
    public ConfigSizeLimits() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigSizeLimits(ref CellSlice slice) : base(ref slice) => Value = slice.Load<SizeLimitsConfig>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static ConfigSizeLimits Deserialize(ref CellSlice slice) => new(ref slice);
}