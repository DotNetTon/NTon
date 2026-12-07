using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// Represents the configuration for the cost of sending messages in all other cases.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-24-and-25-message-price"/>
[TLBSchema("config_fwd_prices#_ MsgForwardPrices = ConfigParam 25")]
public record ConfigFwdPrices : TLBSchema, IConfigParam, IDeserializableTLBSchema<ConfigFwdPrices>
{
    public static int Key => 25;
    public required MsgForwardPrices Value { get; init; }

    /// <inheritdoc/>
    public ConfigFwdPrices() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigFwdPrices(ref CellSlice slice) : base(ref slice) => Value = slice.Load<MsgForwardPrices>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static ConfigFwdPrices Deserialize(ref CellSlice slice) => new(ref slice);
}