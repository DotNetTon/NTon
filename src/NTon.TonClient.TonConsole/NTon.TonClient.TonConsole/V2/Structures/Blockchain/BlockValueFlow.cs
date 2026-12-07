using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;

namespace NTon.TonClient.TonConsole.V2;

/// <inheritdoc cref="Block.ValueFlow"/>
/// <remarks>Schema name: #/components/schemas/BlockValueFlow</remarks>
public readonly record struct BlockValueFlow
{
    /// <inheritdoc cref="ValueFlowV2.Burned"/>
    [JsonPropertyName("burned")]
    public BlockCurrencyCollection? Burned { get; init; }

    /// <inheritdoc cref="IValueFlow.Created"/>
    [JsonPropertyName("created")]
    public BlockCurrencyCollection Created { get; init; }

    /// <inheritdoc cref="IValueFlow.Exported"/>
    [JsonPropertyName("exported")]
    public BlockCurrencyCollection Exported { get; init; }

    /// <inheritdoc cref="IValueFlow.FeesCollected"/>
    [JsonPropertyName("fees_collected")]
    public BlockCurrencyCollection FeesCollected { get; init; }

    /// <inheritdoc cref="IValueFlow.FeesImported"/>
    [JsonPropertyName("fees_imported")]
    public BlockCurrencyCollection FeesImported { get; init; }

    /// <inheritdoc cref="IValueFlow.FromPrevBlock"/>
    [JsonPropertyName("from_prev_blk")]
    public BlockCurrencyCollection FromPrevBlk { get; init; }

    /// <inheritdoc cref="IValueFlow.Imported"/>
    [JsonPropertyName("imported")]
    public BlockCurrencyCollection Imported { get; init; }

    /// <inheritdoc cref="IValueFlow.Minted"/>
    [JsonPropertyName("minted")]
    public BlockCurrencyCollection Minted { get; init; }

    /// <inheritdoc cref="IValueFlow.Recovered"/>
    [JsonPropertyName("recovered")]
    public BlockCurrencyCollection Recovered { get; init; }

    /// <inheritdoc cref="IValueFlow.ToNextBlock"/>
    [JsonPropertyName("to_next_blk")]
    public BlockCurrencyCollection ToNextBlk { get; init; }
}