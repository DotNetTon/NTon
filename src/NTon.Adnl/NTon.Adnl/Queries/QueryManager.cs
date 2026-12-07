using System.Diagnostics.CodeAnalysis;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Queries;

public class QueryManager(ILogger? logger = null)
{
    /// <summary>
    /// The number of active queries.
    /// </summary>
    public int Count => _queries.Count;

    private readonly Lock _syncRoot = new();
    private readonly Dictionary<Hash, IQueryTask> _queries = [];
    internal bool TryAddQuery(IQueryTask queryTask)
    {
        lock (_syncRoot)
            return _queries.TryAdd(queryTask.Id, queryTask);
    }
    internal bool RemoveQuery(Hash id, [NotNullWhen(true)] out IQueryTask? queryTask)
    {
        lock (_syncRoot)
        {
            if (_queries.Remove(id, out queryTask))
            {
#if DEBUG
                logger?.Trace($"Query {id.ToString(BytesEncoding.Base64)} removed.");
#endif

                return true;
            }
        }

        return false;
    }
    public QueryTask<T> Create<T>(Hash queryId, ITLSchema data)
        where T : IDeserializableTLSchema
        => new(this, queryId, data);
    public IQueryTask[] GetQueries()
    {
        lock (_syncRoot)
        {
            IQueryTask[] queryTasks = new IQueryTask[_queries.Count];
            int i = 0;

            foreach (IQueryTask queryTask in _queries.Values)
                queryTasks[i++] = queryTask;

            return queryTasks;
        }
    }

    /// <summary>
    /// The callback, which will be called after successful receiving the ADNL query answer.
    /// </summary>
    /// <param name="answer">The received ADNL query answer.</param>
    public void OnAnswerReceived(IQueryAnswer answer)
    {
        if (RemoveQuery(answer.QueryId, out IQueryTask? queryTask))
        {
#if DEBUG
            logger?.Trace($"Query {answer.QueryId.ToString(BytesEncoding.Base64)} executed.");
#endif

            try
            {
                ITLSchema response = answer.Data.Value; // An exception can be thrown in here.
                queryTask.TryComplete(response);
            }
            catch (Exception e)
            {
                queryTask.TryFail(e);
            }
        }
#if DEBUG
        else
        {
            logger?.Trace($"Query {answer.QueryId.ToString(BytesEncoding.Base64)} not found.");
        }
#endif
    }
    public void OnAnswerReceived(Hash queryId, ReadOnlySpan<byte> answerData)
    {
        if (RemoveQuery(queryId, out IQueryTask? queryTask))
        {
#if DEBUG
            logger?.Trace($"Query {queryId.ToString(BytesEncoding.Base64)} executed.");
#endif

            try
            {
                queryTask.TryComplete(answerData);
            }
            catch (Exception e)
            {
                queryTask.TryFail(e);
            }
        }
#if DEBUG
        else
        {
            logger?.Trace($"Query {queryId.ToString(BytesEncoding.Base64)} not found.");
        }
#endif
    }
    public void FailAllQueries(Exception exception)
    {
        lock (_syncRoot)
        {
            foreach (IQueryTask query in _queries.Values)
                query.TryFail(exception);

            _queries.Clear();
        }
    }
}