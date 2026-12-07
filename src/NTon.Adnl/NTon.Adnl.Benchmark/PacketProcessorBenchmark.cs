using System.Security.Cryptography;
using System.Threading.Channels;
using System.Threading.Tasks.Dataflow;
using BenchmarkDotNet.Attributes;

namespace NTon.Adnl.Benchmark;

[MemoryDiagnoser]
public class PacketProcessorBenchmark
{
    public const int Concurrent = 4;
    public const int CountValues = 2000;

    [Benchmark]
    public Task ActionBlock()
    {
        ActionBlock<int> actionBlock = new(ProcessAsync, new ExecutionDataflowBlockOptions
        {
            BoundedCapacity = -1,
            MaxDegreeOfParallelism = Concurrent,
            MaxMessagesPerTask = 1,
            TaskScheduler = TaskScheduler.Default
        });

        for (int i = 0; i < CountValues; i++)
            actionBlock.Post(i);

        actionBlock.Complete();

        return actionBlock.Completion;
    }

    [Benchmark]
    public async Task Channel()
    {
        Channel<int> channel = System.Threading.Channels.Channel.CreateUnbounded<int>(new UnboundedChannelOptions
        {
            AllowSynchronousContinuations = false,
            SingleWriter = true,
            SingleReader = false
        });
        Task[] workerTasks = new Task[Concurrent];

        for (int i = 0; i < Concurrent; i++)
            workerTasks[i] = ChannelWorker(channel.Reader);

        ChannelWriter<int> writer = channel.Writer;

        for (int i = 0; i < CountValues; i++)
            writer.TryWrite(i);

        writer.Complete();

        await channel.Reader.Completion.ConfigureAwait(false);
        await Task.WhenAll(workerTasks).ConfigureAwait(false);
    }
    private static async Task ChannelWorker(ChannelReader<int> reader)
    {
        while (await reader.WaitToReadAsync())
        {
            if (reader.TryRead(out int value))
                await ProcessAsync(value).ConfigureAwait(false);
        }
    }
    private static Task ProcessAsync(int _) => Task.Factory.StartNew(Process);
    private static void Process()
    {
        Span<byte> buffer = stackalloc byte[1024];
        Span<byte> hash = stackalloc byte[32];

        for (int i = 0; i < CountValues; i++)
        {
            RandomNumberGenerator.Fill(buffer);
            SHA256.HashData(buffer, hash);
        }
    }
}