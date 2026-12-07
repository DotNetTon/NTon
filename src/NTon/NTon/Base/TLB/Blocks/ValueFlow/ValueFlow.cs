using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// Represents a structure containing the flow of currency within the block,
/// including fees collected and other transactions involving currency.
/// </summary>
/// <typeparam name="TSelf">The type that overrides this abstract record.</typeparam>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(ValueFlowV1), "value_flow")]
[JsonDerivedType(typeof(ValueFlowV2), "value_flow_v2")]
public abstract record ValueFlow<TSelf> : OpCodeTLBSchema<TSelf>, IValueFlow
    where TSelf : ITLBSchema
{
    [JsonPropertyName("from_prev_blk")]
    public CurrencyCollection FromPrevBlock { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("to_next_blk")]
    public CurrencyCollection ToNextBlock { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("imported")]
    public CurrencyCollection Imported { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("exported")]
    public CurrencyCollection Exported { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("fees_collected")]
    public CurrencyCollection FeesCollected { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("fees_imported")]
    public CurrencyCollection FeesImported { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("recovered")]
    public CurrencyCollection Recovered { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("created")]
    public CurrencyCollection Created { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("minted")]
    public CurrencyCollection Minted { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    internal ValueFlow() { }

    /// <inheritdoc/>
    internal ValueFlow(ref CellSlice slice) : base(ref slice) { }
    public override int GetPayloadSize() =>
        base.GetPayloadSize() +
        FromPrevBlock.GetPayloadSize() +
        ToNextBlock.GetPayloadSize() +
        Imported.GetPayloadSize() +
        Exported.GetPayloadSize() +
        FeesCollected.GetPayloadSize() +
        FeesImported.GetPayloadSize() +
        Recovered.GetPayloadSize() +
        Created.GetPayloadSize() +
        Minted.GetPayloadSize();
}