using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Contains information about bounce phase of a transaction execution.
/// <para>In this phase, the <see cref="Bounce">bounce message</see> is formed for the transactions initiated by an incoming message.</para>
/// </summary>
/// <seealso href="https://docs.ton.org/develop/smart-contracts/guidelines/non-bouncable-messages"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(TrBouncePhaseNegFunds), "tr_phase_bounce_negfunds")]
[JsonDerivedType(typeof(TrBouncePhaseNoFunds), "tr_phase_bounce_nofunds")]
[JsonDerivedType(typeof(TrBouncePhaseOk), "tr_phase_bounce_ok")]
public abstract record TrBouncePhase : TLBSchema, IDeserializableTLBSchema<TrBouncePhase>
{
    /// <inheritdoc/>
    internal TrBouncePhase() { }

    /// <inheritdoc/>
    internal TrBouncePhase(ref CellSlice slice) : base(ref slice) { }
    public static TrBouncePhase Deserialize(ref CellSlice slice)
    {
        if (!slice.LoadBit())
        {
            return !slice.LoadBit()
                ? TrBouncePhaseNegFunds.Instance
                : new TrBouncePhaseNoFunds(ref slice);
        }

        return new TrBouncePhaseOk(ref slice);
    }
}