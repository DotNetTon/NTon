using NTon.Utils;

namespace NTon.Adnl.Queries;

public class QueryTask<T> : IQueryTask
    where T : IDeserializableTLSchema
{
    public Hash Id { get; }
    public ITLSchema Data { get; }
    public Task<T> Task => _tcs.Task;

    private readonly QueryManager _queryManager;
    private readonly TaskCompletionSource<T> _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal QueryTask(QueryManager queryManager, Hash queryId, ITLSchema data)
    {
        _queryManager = queryManager;
        Id = queryId;
        Data = data;

        if (!_queryManager.TryAddQuery(this))
        {
            AdnlException exception = new(
                $"The query '{Id.ToString(BytesEncoding.Base64)}' already exists in the queries list."
            );

            _tcs.SetException(exception);

            throw exception;
        }
    }
    public void TryComplete(ITLSchema responseData)
    {
        if (_tcs.TrySetResult((T)responseData))
            Remove();
    }
    public void TryComplete(ReadOnlySpan<byte> responseData)
    {
        T response = TLSchemaMap.DeserializeSchema<T>(responseData);

        if (_tcs.TrySetResult(response))
            Remove();
    }
    public void TryFail(Exception exception)
    {
        if (_tcs.TrySetException(exception))
            Remove();
    }
    public void TryCancel(CancellationToken cancellationToken = default)
    {
        if (_tcs.TrySetCanceled(cancellationToken))
            Remove();
    }
    private void Remove() => _queryManager.RemoveQuery(Id, out _);
}