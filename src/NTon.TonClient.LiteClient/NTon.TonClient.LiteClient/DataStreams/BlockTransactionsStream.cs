using NTon.Base.TLB.Transactions;
using NTon.TonClient.DataStreams;
using NTon.TonClient.LiteClient.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.DataStreams;

public class BlockTransactionsStream : IDataStream
{
    public ILiteClient Client { get; }
    ITonClient IDataStream.Client => Client;
    public bool Started => _blocksStream.Started;

    public delegate void NewTransactionsEvent(IBlockIdExt blockId, IReadOnlyList<Transaction> transactions);
    public event NewTransactionsEvent OnNewTransactions = delegate { };
    public event IDataStream.ErrorEvent OnError = delegate { };

    private readonly BlocksStream _blocksStream;
    private bool _isDisposed;
    public BlockTransactionsStream(ILiteClient client)
    {
        Client = client;
        _blocksStream = new(client);
        _blocksStream.OnBlock += OnNewBlock;
        _blocksStream.OnError += OnError;
    }
    public Task StartAsync(CancellationToken cancellationToken = default)
        => _blocksStream.StartAsync(cancellationToken);
    public Task StopAsync(CancellationToken cancellationToken = default)
        => _blocksStream.StopAsync(cancellationToken);
    protected virtual async void OnNewBlock(IBlockIdExt blockIdExt)
    {
        try
        {
            BlockTransactionsExt blockTransactions = await Client.ListBlockTransactionsExt(new()
            {
                Mode = ListBlockTransactionsExtMode.None,
                Id = (TonNodeBlockIdExt)blockIdExt,
                Count = int.MaxValue
            }).ConfigureAwait(false);

            OnNewTransactions(blockTransactions.Id, blockTransactions.Transactions);
        }
        catch (Exception ex)
        {
            OnError(ex);
        }
    }
    public async ValueTask DisposeAsync()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        await StopAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }
}