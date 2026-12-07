using NTon.Adnl.Queries;

namespace NTon.Adnl.Tests.Queries;

public class MultiQueryCompletionTest
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidCountTasks(int countTasks)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new MultiQueryCompletion<int>(countTasks));
        Assert.Equal(
            $"countTasks ('{countTasks}') must be a non-negative and non-zero value. (Parameter 'countTasks')" +
            Environment.NewLine +
            $"Actual value was {countTasks}.",
            ex.Message
        );
    }

    [Fact]
    public async Task SuccessExecute()
    {
        MultiQueryCompletion<int> completion = new(3);
        TaskCompletionSource<int> tcs1 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<int> tcs2 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<int> tcs3 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<int> task = completion.WaitCompletionAsync();
        int result = 1;

        completion.TrackTask(tcs1.Task);
        completion.TrackTask(tcs2.Task);
        completion.TrackTask(tcs3.Task);

        Assert.Equal(3, completion.CountTasks);
        Assert.False(task.IsCompleted);
        Assert.False(completion.SuccessCompletion.IsCompleted);
        Assert.False(completion.FailCompletion.IsCompleted);

        tcs1.SetCanceled(CancellationToken.None);
        tcs2.SetException(new Exception());
        tcs3.SetResult(result);

        Assert.Equal(result, await task);
        Assert.True(task.IsCompleted);
        Assert.True(completion.SuccessCompletion.IsCompleted);
        Assert.False(completion.FailCompletion.IsCompleted);
    }

    [Fact]
    public async Task CancelExecute()
    {
        MultiQueryCompletion<int> completion = new(2);
        TaskCompletionSource<int> tcs1 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<int> tcs2 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<int> task = completion.WaitCompletionAsync();

        completion.TrackTask(tcs1.Task);
        completion.TrackTask(tcs2.Task);

        Assert.Equal(2, completion.CountTasks);
        Assert.False(task.IsCompleted);
        Assert.False(completion.SuccessCompletion.IsCompleted);
        Assert.False(completion.FailCompletion.IsCompleted);

        tcs1.SetCanceled(CancellationToken.None);
        tcs2.SetCanceled(CancellationToken.None);

        await Assert.ThrowsAsync<TaskCanceledException>(() => task);

        Assert.True(task.IsCompleted);
        Assert.False(completion.SuccessCompletion.IsCompleted);
        Assert.True(completion.FailCompletion.IsCompleted);
    }

    [Fact]
    public async Task FailedExecute()
    {
        MultiQueryCompletion<int> completion = new(2);
        TaskCompletionSource<int> tcs1 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<int> tcs2 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<int> task = completion.WaitCompletionAsync();
        string errorText = "Exception";

        completion.TrackTask(tcs1.Task);
        completion.TrackTask(tcs2.Task);

        Assert.Equal(2, completion.CountTasks);
        Assert.False(task.IsCompleted);
        Assert.False(completion.SuccessCompletion.IsCompleted);
        Assert.False(completion.FailCompletion.IsCompleted);

        tcs1.SetException(new Exception(errorText));
        tcs2.SetException(new Exception(errorText));

        var ex = await Assert.ThrowsAsync<Exception>(() => task);

        Assert.Equal(errorText, ex.Message);
        Assert.True(task.IsCompleted);
        Assert.False(completion.SuccessCompletion.IsCompleted);
        Assert.True(completion.FailCompletion.IsCompleted);
    }

    [Fact]
    public async Task VerifyResult()
    {
        int result = 2;
        MultiQueryCompletion<int> completion = new(2, v => v == result);
        TaskCompletionSource<int> tcs1 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<int> tcs2 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<int> task = completion.WaitCompletionAsync();

        completion.TrackTask(tcs1.Task);
        completion.TrackTask(tcs2.Task);

        Assert.Equal(2, completion.CountTasks);
        Assert.False(task.IsCompleted);
        Assert.False(completion.SuccessCompletion.IsCompleted);
        Assert.False(completion.FailCompletion.IsCompleted);

        tcs1.SetResult(1);
        tcs2.SetResult(result);

        Assert.Equal(result, await task);
        Assert.True(task.IsCompleted);
        Assert.True(completion.SuccessCompletion.IsCompleted);
        Assert.False(completion.FailCompletion.IsCompleted);
    }

    [Fact]
    public async Task ReturnNotVerifiedResult()
    {
        int wrongResult = 1;
        int result = 2;
        MultiQueryCompletion<int> completion = new(2, v => v == result);
        TaskCompletionSource<int> tcs1 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<int> tcs2 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<int> task = completion.WaitCompletionAsync();

        completion.TrackTask(tcs1.Task);
        completion.TrackTask(tcs2.Task);

        Assert.Equal(2, completion.CountTasks);
        Assert.False(task.IsCompleted);
        Assert.False(completion.SuccessCompletion.IsCompleted);
        Assert.False(completion.FailCompletion.IsCompleted);

        tcs1.SetException(new Exception());
        tcs2.SetResult(wrongResult);

        Assert.Equal(wrongResult, await task);
        Assert.True(task.IsCompleted);
        Assert.True(completion.SuccessCompletion.IsCompleted);
        Assert.False(completion.FailCompletion.IsCompleted);
    }
}