using System.Text.Json.Serialization;
using NTon.Base.TLB.AccountInfo;

namespace NTon.TonClient.TonConsole.V2;

/// <inheritdoc cref="AccountStatus"/>
/// <remarks>Schema name: #/components/schemas/AccountStatus</remarks>
[JsonConverter(typeof(JsonStringEnumConverter<TonApiAccountStatus>))]
public enum TonApiAccountStatus
{
    /// <inheritdoc cref="AccountStatus.Uninit"/>
    Uninit = 0b00,

    /// <inheritdoc cref="AccountStatus.Frozen"/>
    Frozen = 0b01,

    /// <inheritdoc cref="AccountStatus.Active"/>
    Active = 0b10,

    /// <inheritdoc cref="AccountStatus.Nonexist"/>
    Nonexist = 0b11
}