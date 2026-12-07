using NTon.Logging;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonNode;

public class ShardProcessorDisposer
{
    private readonly ILogger? _logger;
    private readonly TimeSpan _logInterval = TimeSpan.FromSeconds(3);
    private readonly TimerCallback _timerCallback;
    public ShardProcessorDisposer(ILogger? logger = null)
    {
        _logger = logger;
        _timerCallback = OnDisposeDelayed;
    }
    public void DisposeProcessor(ShardProcessor shardProcessor) => _ = DisposeWorker(shardProcessor);
    private async Task DisposeWorker(ShardProcessor shardProcessor)
    {
        try
        {
            await using Timer timer = new(
                _timerCallback,
                shardProcessor,
                _logInterval,
                _logInterval
            );

            await shardProcessor.DisposeAsync().ConfigureAwait(false);
        }
        catch (Exception e)
        {
            _logger?.Error(nameof(ShardProcessorDisposer), e);
        }
    }
    private void OnDisposeDelayed(object? state)
    {
        if (state is not ShardProcessor shardProcessor)
            return;

        ShardId shardId = shardProcessor.ShardId;

        _logger?.Info($"Dispose of shard '{(int)shardId.Workchain}:{shardId.Shard.ToHex()}' delayed.");
    }
}