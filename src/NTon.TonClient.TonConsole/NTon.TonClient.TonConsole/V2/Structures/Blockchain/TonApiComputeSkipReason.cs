using System.Text.Json.Serialization;
using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.TonConsole.V2;

/// <inheritdoc cref="ComputeSkipReason"/>
[JsonConverter(typeof(JsonStringEnumConverter<TonApiComputeSkipReason>))]
public enum TonApiComputeSkipReason
{
    /// <inheritdoc cref="ComputeSkipReason.NoState"/>
    [JsonStringEnumMemberName("cskip_no_state")]
    NoState = 0b00,

    /// <inheritdoc cref="ComputeSkipReason.NoState"/>
    [JsonStringEnumMemberName("cskip_bad_state")]
    BadState = 0b01,

    /// <inheritdoc cref="ComputeSkipReason.NoState"/>
    [JsonStringEnumMemberName("cskip_no_gas")]
    NoGas = 0b10,
}