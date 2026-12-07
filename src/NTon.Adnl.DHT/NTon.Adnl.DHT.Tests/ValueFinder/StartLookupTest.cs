namespace NTon.Adnl.DHT.Tests.ValueFinder;

public class StartLookupTest : DhtValueFinderBaseTest
{
    [Fact]
    public async Task DoubleStart()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );

        valueFinder.StartLookup();
        var ex = Assert.Throws<InvalidOperationException>(valueFinder.StartLookup);
        Assert.Equal("The process of searching the DHT value started already.", ex.Message);
    }

    [Fact]
    public async Task DisposeWithoutStart()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task StartAfterDispose()
    {
        DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );

        await valueFinder.DisposeAsync();
        Assert.Throws<ObjectDisposedException>(valueFinder.StartLookup);
    }

    [Fact]
    public async Task EmptyClientsList()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );

        Clients[0].Object.Dispose();

        var ex = Assert.Throws<DhtException>(valueFinder.StartLookup);
        Assert.Equal("Clients list is empty.", ex.Message);
    }
}