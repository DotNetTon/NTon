using System.Text.Json.Serialization;
using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.TonConsole.V2;

/// <inheritdoc cref="TrBouncePhase"/>
/// <remarks>Schema name: #/components/schemas/BouncePhaseType</remarks>
[JsonConverter(typeof(JsonStringEnumConverter<BouncePhaseType>))]
public enum BouncePhaseType
{
    /// <inheritdoc cref="TrBouncePhaseNegFunds"/>
    [JsonStringEnumMemberName("TrPhaseBounceNegfunds")]
    TrPhaseBounceNegFunds,

    /// <inheritdoc cref="TrBouncePhaseNoFunds"/>
    [JsonStringEnumMemberName("TrPhaseBounceNofunds")]
    TrPhaseBounceNoFunds,

    /// <inheritdoc cref="TrBouncePhaseOk"/>
    [JsonStringEnumMemberName("TrPhaseBounceOk")]
    TrPhaseBounceOk,
}