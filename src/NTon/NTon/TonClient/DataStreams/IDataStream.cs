namespace NTon.TonClient.DataStreams;

public interface IDataStream : IAsyncDisposable
{
    ITonClient Client { get; }
    bool Started { get; }

    delegate void ErrorEvent(Exception exception);
    event ErrorEvent OnError;
    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync(CancellationToken cancellationToken = default);
}