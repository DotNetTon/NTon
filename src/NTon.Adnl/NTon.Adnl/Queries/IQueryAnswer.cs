using NTon.TL.Lazy;

namespace NTon.Adnl.Queries;

public interface IQueryAnswer : ITLSchema
{
    /// <summary>
    /// The <see cref="IQueryRequest.QueryId">query ID</see>.
    /// </summary>
    Hash QueryId { get; }

    /// <summary>
    /// The data of the answer.
    /// </summary>
    public LazyTLSchema Data { get; }
}