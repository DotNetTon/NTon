using System.Runtime.Serialization;

namespace NTon.DNS;

/// <summary>
/// A DNS record type.
/// </summary>
public enum DnsRecordType
{
    /// <summary>
    /// All DNS entries.
    /// </summary>
    [EnumMember(Value = "all")]
    All,

    /// <summary>
    /// The next DNS resolver.
    /// </summary>
    [EnumMember(Value = "dns_next_resolver")]
    NextResolver,

    /// <summary>
    /// The TON Wallet.
    /// </summary>
    [EnumMember(Value = "wallet")]
    Wallet,

    /// <summary>
    /// The TON Site.
    /// </summary>
    [EnumMember(Value = "site")]
    Site,

    /// <summary>
    /// The TON Storage.
    /// </summary>
    [EnumMember(Value = "storage")]
    Storage
}