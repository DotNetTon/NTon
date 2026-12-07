using NTon.Adnl.Connections.Quic;

namespace NTon.Adnl.Tests.Quic;

public class ValueTaskSourceTest
{
    private readonly ValueTaskSource _vts = new();

    [Fact]
    public void Initialize()
    {
        Assert.True(_vts.TryInitialize(out ValueTask valueTask, TestContext.Current.CancellationToken));
        Assert.False(valueTask.IsCompleted);
        Assert.False(_vts.IsCompleted);
    }

    [Fact]
    public void DuplicateInitialize()
    {
        Initialize();

        Assert.False(_vts.TryInitialize(out ValueTask valueTask, TestContext.Current.CancellationToken));
        Assert.False(valueTask.IsCompleted);
        Assert.False(_vts.IsCompleted);
    }

    [Fact]
    public async Task TrySetResult()
    {
        Assert.True(_vts.TryInitialize(out ValueTask valueTask, TestContext.Current.CancellationToken));
        Assert.True(_vts.TrySetResult());
        Assert.True(_vts.IsCompleted);

        await valueTask;
    }

    [Fact]
    public async Task TrySetException()
    {
        Exception ex = new(nameof(Exception));

        Assert.True(_vts.TryInitialize(out ValueTask valueTask, TestContext.Current.CancellationToken));
        Assert.True(_vts.TrySetException(ex));
        Assert.True(_vts.IsCompleted);

        Assert.Equal(ex, await Assert.ThrowsAsync<Exception>(async () => await valueTask));
    }

    [Fact]
    public async Task TrySetCanceled()
    {
        Assert.True(_vts.TryInitialize(out ValueTask valueTask, TestContext.Current.CancellationToken));
        Assert.True(_vts.TrySetCanceled(TestContext.Current.CancellationToken));
        Assert.True(_vts.IsCompleted);

        OperationCanceledException ex = await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await valueTask
        );
        Assert.Equal(TestContext.Current.CancellationToken, ex.CancellationToken);
    }

    [Fact]
    public async Task DuplicateComplete()
    {
        Assert.True(_vts.TryInitialize(out ValueTask valueTask, TestContext.Current.CancellationToken));
        Assert.True(_vts.TrySetResult());
        Assert.True(_vts.IsCompleted);

        Assert.False(_vts.TrySetResult());
        Assert.False(_vts.TrySetException(new(nameof(Exception))));
        Assert.False(_vts.TrySetCanceled(TestContext.Current.CancellationToken));

        await valueTask;
    }

    [Fact]
    public void InitializeAfterComplete()
    {
        Assert.True(_vts.TrySetResult());
        Assert.True(_vts.IsCompleted);
        Assert.True(_vts.TryInitialize(out ValueTask valueTask, TestContext.Current.CancellationToken));
        Assert.True(valueTask.IsCompleted);
    }

    [Fact]
    public async Task CancelAfterInitialize()
    {
        using CancellationTokenSource cts = new();

        Assert.True(_vts.TryInitialize(out ValueTask valueTask, cts.Token));
        await cts.CancelAsync();

        OperationCanceledException ex = await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await valueTask
        );
        Assert.Equal(cts.Token, ex.CancellationToken);
    }

    [Fact]
    public void CancelBeforeInitialize()
    {
        using CancellationTokenSource cts = new();

        cts.Cancel();

        OperationCanceledException ex = Assert.Throws<OperationCanceledException>(
            () => _vts.TryInitialize(out _, cts.Token)
        );
        Assert.Equal(cts.Token, ex.CancellationToken);
    }
}