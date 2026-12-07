using System.Text.Json;
using NTon.TonClient.JsonRpc;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Mocks;

public class TonApiWebSocketClientMock : TonApiWebSocketClient
{
    public Task ResponseAwaiter
    {
        get
        {
            _responseTcs = new TaskCompletionSource();

            return _responseTcs.Task;
        }
    }
    public Task ConnectAwaiter
    {
        get
        {
            _connectTcs = new TaskCompletionSource();

            return _connectTcs.Task;
        }
    }
    public Task DisconnectAwaiter
    {
        get
        {
            _disconnectTcs = new TaskCompletionSource();

            return _disconnectTcs.Task;
        }
    }

    private TaskCompletionSource? _responseTcs;
    private TaskCompletionSource? _connectTcs;
    private TaskCompletionSource? _disconnectTcs;
    public TonApiWebSocketClientMock(string? apiKey = null) : base(apiKey) { }
    public TonApiWebSocketClientMock(Uri server, string? apiKey = null) : base(server, apiKey) { }
    public TonApiWebSocketClientMock(NetworkType networkType, string? apiKey = null) : base(networkType, apiKey) { }
    public Task PublicExecuteRequest(
        string method,
        IEnumerable<object>? @params = null,
        CancellationToken cancellationToken = default
    ) => ExecuteRequest(method, @params, cancellationToken);
    public void PostRpcResponse(string response)
        => OnRpcResponse(JsonSerializer.Deserialize<JsonRpcMessage>(response));
    public void PostRpcResponse(JsonRpcMessage response) => OnRpcResponse(response);
    protected override void OnRpcResponse(JsonRpcMessage response)
    {
        base.OnRpcResponse(response);

        Interlocked.Exchange(ref _responseTcs, null)?.TrySetResult();
    }
    protected override async Task AfterConnect()
    {
        await base.AfterConnect().ConfigureAwait(false);

        Interlocked.Exchange(ref _connectTcs, null)?.TrySetResult();
    }
    protected override void RaiseDisconnect()
    {
        base.RaiseDisconnect();

        Interlocked.Exchange(ref _disconnectTcs, null)?.TrySetResult();
    }
}