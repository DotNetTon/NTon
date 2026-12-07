using NTon.Adnl.DHT.TL;
using NTon.Utils;

namespace NTon.Adnl.DHT.Tests.ValueFinder;

public abstract class DhtValueFinderBaseTest : AdnlDhtBaseTest
{
    protected Hash KeyHash { get; }
    protected int A => 1;
    protected DhtValue ExceptedResult { get; private set; } = null!;
    protected DhtUpdateRuleMock UpdateRule { get; } = new();
    protected DhtValueFinderBaseTest()
    {
        KeyHash = SelfNodeKey.GetHash();
        UpdateRule.OnCheckValue = true;

        CreateClients(A);
    }
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        ExceptedResult = DhtServer.DataBase.Values.First();
    }
    internal DhtValueFinder CreateValueFinder(
        FindValueParams? @params = null,
        IDhtUpdateRule? updateRule = null,
        CancellationToken cancellationToken = default
    )
    {
        @params ??= new() { A = A };
        DhtValueFinder valueFinder = new(DhtServer, KeyHash, @params.Value, updateRule, cancellationToken);

        Assert.Equal(KeyHash, valueFinder.Request.Key);
        Assert.Equal(@params.Value.K, valueFinder.Request.K);
        Assert.Equal(0, valueFinder.CountTasks);
        Assert.Equal(0, valueFinder.QueueSize);
        Assert.Empty(valueFinder.AskedNodes);
        Assert.Equal(2500, valueFinder.ResponseTimeout.TotalMilliseconds);

        return valueFinder;
    }
    internal void AssertFindValueAll(DhtValueFinder valueFinder)
    {
        for (int i = 0; i < Clients.Count; i++)
            AssertExecuteQuery<IDhtValueResult>(i, valueFinder.Request);
    }
    internal async Task AssertValueNotFound(DhtValueFinder valueFinder)
    {
        DhtException ex = await Assert.ThrowsAsync<DhtException>(() => valueFinder.Completion);
        Assert.Equal(
            $"Value '{KeyHash.ToString(BytesEncoding.Base64)}' not found.",
            ex.Message
        );
    }
    protected override ValueTask DisposeAsyncCore()
    {
        UpdateRule.VerifyNoOtherCalls();

        return ValueTask.CompletedTask;
    }
}