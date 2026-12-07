namespace NTon.Adnl.Queries;

/// <summary>
/// Manages completion tracking for multiple concurrent queries, completing when either:
/// <list type="bullet">
///     <item>Any task completes successfully (returns first success).</item>
///     <item>All tasks fail (returns last failure).</item>
/// </list>
/// </summary>
/// <typeparam name="T">The type of the query result.</typeparam>
public class MultiQueryCompletion<T>
{
    /// <summary>
    /// The total number of tasks being tracked.
    /// </summary>
    public int CountTasks { get; }

    /// <summary>
    /// Task that completes successfully when any tracked task succeeds.
    /// </summary>
    public Task<T> SuccessCompletion => _successTcs.Task;

    /// <summary>
    /// Task that completes when all tracked tasks have failed
    /// </summary>
    public Task<T> FailCompletion => _failTcs.Task;

    private readonly TaskCompletionSource<T> _successTcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource<T> _failTcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly Predicate<T> _verifyPredicate;
    private readonly Action<Task<T>> _callback;

    /// <summary>
    /// Counter for number of failed tasks (using Interlocked for thread safety).
    /// </summary>
    private int _countFailedTasks;
    private bool _completed;

    /// <summary>
    /// Initializes a new instance of the <see cref="MultiQueryCompletion{T}"/> class.
    /// </summary>
    /// <param name="countTasks">Total number of tasks to track. Must be positive.</param>
    /// <param name="verifyPredicate">
    /// Optional predicate to validate successful results. 
    /// If specified, a successful task is only considered valid if this predicate returns true.
    /// Invalid results are treated as failures and continue waiting for a valid success or all failures.
    /// Defaults to always returning true if not specified.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="countTasks"/> is zero or negative.</exception>
    public MultiQueryCompletion(int countTasks, Predicate<T>? verifyPredicate = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(countTasks);

        CountTasks = countTasks;
        _verifyPredicate = verifyPredicate ?? (_ => true);
        _callback = OnTaskComplete;
    }

    /// <summary>
    /// Tracks a single task and automatically attaches the completion callback.
    /// </summary>
    /// <param name="task">The task to track.</param>
    public void TrackTask(Task<T> task)
        => task.ContinueWith(_callback, TaskContinuationOptions.ExecuteSynchronously);

    /// <summary>
    /// Waits for completion of the entire operation.
    /// </summary>
    /// <returns>
    /// Returns the result of the first successful task or throws the exception
    /// from the final failure if all tasks fail.
    /// </returns>
    /// <exception cref="Exception">Throws the exception from the final failed task.</exception>
    public async Task<T> WaitCompletionAsync()
    {
        Task<T> completedTask = await Task.WhenAny(SuccessCompletion, FailCompletion).ConfigureAwait(false);

        return await completedTask.ConfigureAwait(false);
    }

    /// <summary>
    /// Callback method to be called when each task completes.
    /// Should be attached via ContinueWith for each tracked task.
    /// </summary>
    /// <param name="task">The completed task.</param>
    private void OnTaskComplete(Task<T> task)
    {
        if (_completed)
            return;

        if (task.IsCompletedSuccessfully)
        {
            T result = task.Result;

            if (_verifyPredicate(result))
            {
                _completed = true;
                _successTcs.TrySetResult(result);

                return;
            }
        }

        if (Interlocked.Increment(ref _countFailedTasks) != CountTasks)
            return;

        _completed = true;

        if (task.IsCompletedSuccessfully)
        {
            _successTcs.TrySetResult(task.Result);
        }
        else if (task.IsCanceled)
        {
            _failTcs.TrySetCanceled();
        }
        else if (task.IsFaulted)
        {
            AggregateException ex = task.Exception;

            _failTcs.TrySetException(ex.InnerException ?? ex);
        }
        else
        {
            _failTcs.TrySetException(new Exception("Unexpected task status"));
        }
    }
}