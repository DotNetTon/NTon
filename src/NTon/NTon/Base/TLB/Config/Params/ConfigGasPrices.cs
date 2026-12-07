using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// These parameters define the cost of computations in the TON network.
/// The complexity of any computation is estimated in gas units.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-20-and-21-gas-prices"/>
[TLBSchema("config_gas_prices#_ GasLimitsPrices = ConfigParam 21")]
public record ConfigGasPrices : TLBSchema, IConfigParam, IDeserializableTLBSchema<ConfigGasPrices>
{
    public static int Key => 21;
    public required GasLimitsPrices Value { get; init; }

    /// <inheritdoc/>
    public ConfigGasPrices() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigGasPrices(ref CellSlice slice) : base(ref slice) => Value = slice.Load<GasLimitsPrices>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static ConfigGasPrices Deserialize(ref CellSlice slice) => new(ref slice);
}