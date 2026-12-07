using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Contains information about credit phase of a transaction execution.
/// <para>In this phase, the balance of the contract with respect to a (possible) incoming message value and collected storage fee are calculated.</para>
/// </summary>
/// <seealso href="https://docs.ton.org/learn/tvm-instructions/tvm-overview#transactions-and-phases"/>
[TLBSchema("tr_phase_credit$_ " +
    "due_fees_collected:(Maybe Grams) " +
    "credit:CurrencyCollection " +
    "= TrCreditPhase"
)]
public record TrCreditPhase : TLBSchema, IDeserializableTLBSchema<TrCreditPhase>
{
    [JsonPropertyName("due_fees_collected")]
    public Grams? DueFeesCollected { get; init; }

    [JsonPropertyName("credit")]
    public CurrencyCollection Credit { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    public TrCreditPhase() { }

    /// <inheritdoc/>
    public TrCreditPhase(ref CellSlice slice) : base(ref slice)
    {
        DueFeesCollected = slice.LoadMaybe<Grams>();
        Credit = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreMaybe(DueFeesCollected);
        builder.StoreSchema(Credit);
    }
    public static TrCreditPhase Deserialize(ref CellSlice slice) => new(ref slice);
}