namespace NTon.Adnl.Queries;

public interface IQueryTask
{
    Hash Id { get; }
    ITLSchema Data { get; }
    void TryComplete(ITLSchema response);
    void TryComplete(ReadOnlySpan<byte> responseData);
    void TryFail(Exception exception);
    void TryCancel(CancellationToken cancellationToken = default);
}