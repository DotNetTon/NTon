using NTon.TonNode.TL;

namespace NTon.TonNode;

public interface IBlockSource : IDisposable
{
    ShardId ShardId { get; }
    event BlockBroadcastReceived OnBlockBroadcastReceived;

    /// <summary>
    /// Requests the next full block data from the network.
    /// </summary>
    /// <remarks>
    /// This method must return a valid <see cref="IDataFullFilled"/>:
    /// <list type="bullet">
    ///     <item>Sequence numbers of <paramref name="blockIdExt"/> and <see cref="IDataFullFilled.Id"/> are equal.</item>
    /// </list>
    /// </remarks>
    /// <param name="blockIdExt">The needed block ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the full block data.</returns>
    Task<IDataFullFilled> RequestNextBlockAsync(
        TonNodeBlockIdExt blockIdExt,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Requests the specified full block data from the network.
    /// </summary>
    /// <remarks>
    /// This method must return a valid <see cref="IDataFullFilled"/>:
    /// <list type="bullet">
    ///     <item><paramref name="blockIdExt"/> equals to <see cref="IDataFullFilled.Id"/>.</item>
    /// </list>
    /// </remarks>
    /// <param name="blockIdExt">The needed block ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the full block data.</returns>
    Task<IDataFullFilled> RequestBlockAsync(
        TonNodeBlockIdExt blockIdExt,
        CancellationToken cancellationToken = default
    );
}