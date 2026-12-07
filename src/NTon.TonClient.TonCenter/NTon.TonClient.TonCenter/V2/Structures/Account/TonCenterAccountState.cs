using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using NTon.Base.TLB.AccountInfo;

namespace NTon.TonClient.TonCenter.V2;

/// <inheritdoc cref="AccountStatus"/>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TonCenterAccountState
{
    /// <inheritdoc cref="AccountStatus.Uninit"/>
    [EnumMember(Value = "uninitialized")]
    Uninit,

    /// <inheritdoc cref="AccountStatus.Frozen"/>
    [EnumMember(Value = "frozen")]
    Frozen,

    /// <inheritdoc cref="AccountStatus.Active"/>
    [EnumMember(Value = "active")]
    Active,

    /// <inheritdoc cref="AccountStatus.Nonexist"/>
    [EnumMember(Value = "nonexist")]
    Nonexist
}