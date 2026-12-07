using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <inheritdoc cref="Base.TLB.Transactions.AccStatusChange"/>
/// <remarks>Schema name: #/components/schemas/AccStatusChange</remarks>
[JsonConverter(typeof(JsonStringEnumConverter<AccStatusChange>))]
public enum AccStatusChange
{
    /// <inheritdoc cref="Base.TLB.Transactions.AccStatusChange.Unchanged"/>
    [JsonStringEnumMemberName("acst_unchanged")]
    Unchanged,

    /// <inheritdoc cref="Base.TLB.Transactions.AccStatusChange.Frozen"/>
    [JsonStringEnumMemberName("acst_frozen")]
    Frozen,

    /// <inheritdoc cref="Base.TLB.Transactions.AccStatusChange.Deleted"/>
    [JsonStringEnumMemberName("acst_deletedn")]
    Deleted,
}