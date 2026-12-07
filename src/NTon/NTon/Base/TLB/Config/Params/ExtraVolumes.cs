using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter stores the volume of each of the additional currencies in circulation.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-7-extra-currency-volume"/>
[TLBSchema("_ to_mint:ExtraCurrencyCollection = ConfigParam 7")]
public record ExtraVolumes : TLBSchema, IConfigParam, IDeserializableTLBSchema<ExtraVolumes>
{
    public static int Key => 7;

    [JsonPropertyName("to_mint")]
    public required ExtraCurrencyCollection ToMint { get; init; }

    /// <inheritdoc/>
    public ExtraVolumes() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ExtraVolumes(ref CellSlice slice) : base(ref slice) => ToMint = slice.Load<ExtraCurrencyCollection>();
    public override int GetPayloadSize() => ToMint.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(ToMint);
    public static ExtraVolumes Deserialize(ref CellSlice slice) => new(ref slice);
}