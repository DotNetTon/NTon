using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Query;

/// <summary>
/// Exposes a <see cref="ITLBSchema"/> schema that contains a query ID.
/// </summary>
public interface IQuerySchema
{
    /// <summary>
    /// The query ID is unique identifier used to trace transactions across multiple contracts in a distributed system.
    /// </summary>
    [JsonPropertyName("query_id")]
    ulong QueryId { get; init; }
}