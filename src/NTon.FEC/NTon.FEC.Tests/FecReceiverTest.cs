using Moq;
using NTon.FEC.Tests.Mocks;

namespace NTon.FEC.Tests;

public class FecReceiverTest : FecTransmitterBaseTest
{
    private readonly FecReceiver _receiver;
    public FecReceiverTest()
    {
        Hash transferId = Hash.CreateRandom();
        int dataSize = 1024;

        _receiver = new FecReceiverMock(transferId, FecProtocol.Object, dataSize);

        Assert.Equal(transferId, _receiver.TransferId);
        Assert.Equal(dataSize, _receiver.DataSize);
        Assert.Equal(0, _receiver.ReceivedCount);
        Assert.Equal(0, _receiver.MaxSeqNo);
        Assert.Equal(0, _receiver.OverloadCount);
        Assert.Equal(0, _receiver.OverloadSeqNo);
        Assert.False(_receiver.IsCompleted);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void InvalidDataSize(int dataSize)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FecReceiverMock(Hash.CreateRandom(), FecProtocol.Object, dataSize)
        );
    }

    [Fact]
    public void BeforeComplete()
    {
        Decoder
            .Setup(x => x.AddSymbol(It.IsAny<int>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<bool>()))
            .Returns(false);

        int[] numbers = new int[10];
        int maxSeqNo = 0;

        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = i;

        Random.Shared.Shuffle(numbers);

        for (int i = 0, count = 1; i < numbers.Length; i++, count++)
        {
            int seqNo = numbers[i];

            if (seqNo > maxSeqNo)
                maxSeqNo = seqNo;

            Assert.False(_receiver.AddSymbol(seqNo, ReadOnlyMemory<byte>.Empty));
            Assert.Equal(count, _receiver.ReceivedCount);
            Assert.Equal(maxSeqNo, _receiver.MaxSeqNo);
            Assert.Equal(0, _receiver.OverloadCount);
            Assert.Equal(0, _receiver.OverloadSeqNo);
            Assert.False(_receiver.IsCompleted);
        }

        Decoder.Verify(
            x => x.AddSymbol(It.IsAny<int>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<bool>()),
            Times.Exactly(numbers.Length)
        );
    }

    [Fact]
    public void AfterComplete()
    {
        Decoder
            .Setup(x => x.AddSymbol(It.IsAny<int>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<bool>()))
            .Returns(true);

        int[] numbers = new int[10];
        int receivedMaxSeqNo = 0;
        int maxSeqNo = 0;

        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = i;

        Random.Shared.Shuffle(numbers);

        for (int i = 0, count = 0; i < numbers.Length; i++, count++)
        {
            int seqNo = numbers[i];

            if (i == 0)
                receivedMaxSeqNo = seqNo;
            else if (seqNo > maxSeqNo)
                maxSeqNo = seqNo;

            Assert.Equal(i == 0, _receiver.AddSymbol(seqNo, ReadOnlyMemory<byte>.Empty));
            Assert.Equal(1, _receiver.ReceivedCount);
            Assert.Equal(receivedMaxSeqNo, _receiver.MaxSeqNo);
            Assert.Equal(count, _receiver.OverloadCount);
            Assert.Equal(maxSeqNo, _receiver.OverloadSeqNo);
            Assert.True(_receiver.IsCompleted);
        }

        Decoder.Verify(
            x => x.AddSymbol(It.IsAny<int>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<bool>()),
            Times.Once()
        );
    }

    [Fact]
    public async Task ConcurrentAddSymbol()
    {
        int seqNo = -1;
        int countTasks = 0;
        Task<bool>? task = null;

        bool AddNextSymbol()
        {
            return _receiver.AddSymbol(Interlocked.Increment(ref seqNo), ReadOnlyMemory<byte>.Empty);
        }

        Decoder
            .Setup(x => x.AddSymbol(It.IsAny<int>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<bool>()))
            .Returns(() =>
            {
                if (Interlocked.Increment(ref countTasks) < 10)
                    task = Task.Run(AddNextSymbol);

#pragma warning disable xUnit1031 // Do not use blocking task operations in test method
                Task.Delay(30).Wait();
#pragma warning restore xUnit1031 // Do not use blocking task operations in test method

                return true;
            });

        Assert.True(AddNextSymbol());
        Assert.NotNull(task);
        Assert.False(await task);
        Assert.Equal(1, countTasks);
    }
}