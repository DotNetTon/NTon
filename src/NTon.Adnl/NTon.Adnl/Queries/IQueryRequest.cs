using NTon.TL.Lazy;

namespace NTon.Adnl.Queries;

public interface IQueryRequest : ITLSchema
{
    /// <summary>
    /// The query ID.
    /// </summary>
    Hash QueryId { get; }

    /// <summary>
    /// The data of the request.
    /// </summary>
    public LazyTLSchema Data { get; }
}