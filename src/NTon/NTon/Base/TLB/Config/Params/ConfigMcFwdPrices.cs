using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// Represents the configuration for the cost of sending messages in the masterchain of the TON Blockchain.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-24-and-25-message-price"/>
[TLBSchema("config_mc_fwd_prices#_ MsgForwardPrices = ConfigParam 24")]
public record ConfigMcFwdPrices : TLBSchema, IConfigParam, IDeserializableTLBSchema<ConfigMcFwdPrices>
{
    public static int Key => 24;
    public required MsgForwardPrices Value { get; init; }

    /// <inheritdoc/>
    public ConfigMcFwdPrices() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigMcFwdPrices(ref CellSlice slice) : base(ref slice) => Value = slice.Load<MsgForwardPrices>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static ConfigMcFwdPrices Deserialize(ref CellSlice slice) => new(ref slice);
}