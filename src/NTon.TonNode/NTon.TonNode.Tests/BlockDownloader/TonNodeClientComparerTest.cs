using Moq;

namespace NTon.TonNode.Tests.BlockDownloader;

public class TonNodeClientComparerTest
{
    private static readonly TonNodeClientComparer Comparer = new();
    private readonly List<ITonNodeClient> _list = [];

    [Fact]
    public void OrderByLatency()
    {
        ITonNodeClient client0 = CreateClient(0, 0, 0, TimeSpan.Zero);
        ITonNodeClient client1 = CreateClient(1, 0, 0, TimeSpan.FromSeconds(1));
        ITonNodeClient client2 = CreateClient(1, 0, 0, TimeSpan.FromMilliseconds(1));

        _list.Add(client0);
        _list.Add(client1);
        _list.Add(client2);
        _list.Sort(Comparer);

        Assert.Equal(client0, _list[0]);
        Assert.Equal(client2, _list[1]);
        Assert.Equal(client1, _list[2]);
    }

    [Fact]
    public void SkipWithoutCompletedResponses()
    {
        ITonNodeClient client0 = CreateClient(0, 0, 0, TimeSpan.Zero);
        ITonNodeClient client1 = CreateClient(0, 1, 0, TimeSpan.Zero);
        ITonNodeClient client2 = CreateClient(0, 0, 1, TimeSpan.Zero);
        ITonNodeClient client3 = CreateClient(1, 1, 1, TimeSpan.FromMilliseconds(1));

        _list.Add(client0);
        _list.Add(client1);
        _list.Add(client2);
        _list.Add(client3);
        _list.Sort(Comparer);

        Assert.Equal(client0, _list[0]);
        Assert.Equal(client3, _list[1]);
        Assert.Equal(client1, _list[2]);
        Assert.Equal(client2, _list[3]);
    }
    private static ITonNodeClient CreateClient(int completed, int canceled, int invalid, TimeSpan latency)
    {
        Mock<ITonNodeClient> client = new();
        client.SetupGet(x => x.CompletedResponsesCount).Returns(completed);
        client.SetupGet(x => x.CanceledResponsesCount).Returns(canceled);
        client.SetupGet(x => x.InvalidResponsesCount).Returns(invalid);
        client.SetupGet(x => x.ResponseLatency).Returns(latency);

        return client.Object;
    }
}