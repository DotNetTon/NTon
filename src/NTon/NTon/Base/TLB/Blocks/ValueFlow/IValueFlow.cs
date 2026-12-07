using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// Exposes a structure containing the flow of currency within the block,
/// including fees collected and other transactions involving currency.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/data-formats/tlb/block-layout#value_flowvalueflow"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(ValueFlowV1), "value_flow")]
[JsonDerivedType(typeof(ValueFlowV2), "value_flow_v2")]
public interface IValueFlow : IDeserializableTLBSchema<IValueFlow>
{
    /// <summary>
    /// Represents the flow of currencies from the previous block.
    /// </summary>
    [JsonPropertyName("from_prev_blk")]
    CurrencyCollection FromPrevBlock { get; }

    /// <summary>
    /// Represents the flow of currencies to the next block.
    /// </summary>
    [JsonPropertyName("to_next_blk")]
    CurrencyCollection ToNextBlock { get; }

    /// <summary>
    /// Represents the flow of currencies imported to the block.
    /// </summary>
    [JsonPropertyName("imported")]
    CurrencyCollection Imported { get; }

    /// <summary>
    /// Represents the flow of currencies exported from the block.
    /// </summary>
    [JsonPropertyName("exported")]
    CurrencyCollection Exported { get; }

    /// <summary>
    /// The total amount of fees collected in the block.
    /// </summary>
    [JsonPropertyName("fees_collected")]
    CurrencyCollection FeesCollected { get; }

    /// <summary>
    /// The amount of fees imported into the block.
    /// <para>Non-zero only in masterchain.</para>
    /// </summary>
    [JsonPropertyName("fees_imported")]
    CurrencyCollection FeesImported { get; }

    /// <summary>
    /// The amount of currencies recovered in the block.
    /// <para>Non-zero only in masterchain.</para>
    /// </summary>
    [JsonPropertyName("recovered")]
    CurrencyCollection Recovered { get; }

    /// <summary>
    /// The amount of new currencies created in the block.
    /// <para>Non-zero only in masterchain.</para>
    /// </summary>
    [JsonPropertyName("created")]
    CurrencyCollection Created { get; }

    /// <summary>
    /// The amount of currencies minted in the block.
    /// <para>Non-zero only in masterchain.</para>
    /// </summary>
    [JsonPropertyName("minted")]
    CurrencyCollection Minted { get; }
    static IValueFlow IDeserializableTLBSchema<IValueFlow>.Deserialize(ref CellSlice slice)
    {
        uint schema = slice.PreloadUInt32();

        if (schema == ValueFlowV1.OpCode)
            return new ValueFlowV1(ref slice);

        if (schema == ValueFlowV2.OpCode)
            return new ValueFlowV2(ref slice);

        throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
            [
                ValueFlowV1.OpCode,
                ValueFlowV2.OpCode
            ],
            schema,
            ref slice
        );
    }
}