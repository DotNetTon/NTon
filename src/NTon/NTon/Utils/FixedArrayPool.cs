using System.Buffers;
using System.Diagnostics;
using NTon.Logging;

namespace NTon.Utils;

/// <inheritdoc/>
/// <remarks>
/// This pool don't use buckets and "minimum length" like an <see cref="ArrayPool{T}.Shared"/>.
/// This class use a single bucket with specified length of an array.
/// </remarks>
public class FixedArrayPool<T> : ArrayPool<T>
{
    /// <summary>
    /// The length of an array instance stored in the pool.
    /// </summary>
    public int ArraySize { get; }

    /// <summary>
    /// The maximum number of array instances stored in the pool.
    /// </summary>
    public int PoolSize { get; }

    /// <summary>
    /// The number of array instances available for rent.
    /// </summary>
    public int AvailableCount => _top + 1;
    private readonly ILogger? _logger;
    private readonly T[][] _pool;
    private readonly int _maxTop;
    private int _top;
    private SpinLock _spinLock = new(Debugger.IsAttached); // do not make this readonly; it's a mutable struct

    /// <summary>
    /// Creates a new instance of the <see cref="FixedArrayPool{T}"/> class.
    /// </summary>
    /// <param name="arraySize">The length of an array instance that will be stored in the pool.</param>
    /// <param name="poolSize">The maximum number of array instances that will be stored in the pool.</param>
    /// <param name="logger">The logger.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public FixedArrayPool(int arraySize, int poolSize, ILogger? logger = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(arraySize);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(poolSize);

        ArraySize = arraySize;
        PoolSize = poolSize;
        _logger = logger;
        _pool = new T[poolSize][];
        _maxTop = _top = poolSize - 1;

        for (int i = 0; i < poolSize; i++)
            _pool[i] = new T[arraySize];
    }

    /// <inheritdoc/>
    public override T[] Rent(int minimumLength)
    {
        if (minimumLength > ArraySize)
        {
            _logger?.Info(
                $"Requested array with size '{minimumLength}'." +
                $"It's larger than pool array size '{ArraySize}'."
            );

            return new T[minimumLength];
        }

        bool lockTaken = false;

        try
        {
            _spinLock.Enter(ref lockTaken);

            // Take from stack if available (LIFO for better cache locality)
            if (_top >= 0)
                return _pool[_top--];
        }
        finally
        {
            if (lockTaken)
                _spinLock.Exit();
        }

        // Pool is empty - create NEW array on demand.
        // This array will NOT be added to pool if pool is full (see Return).
        _logger?.Info("Pool is empty.");

        return new T[ArraySize];
    }

    /// <inheritdoc/>
    public override void Return(T[] array, bool clearArray = false)
    {
        if (array.Length != ArraySize)
            return;

        // Required for reference types to prevent memory leaks.
        // Optional for value types (security/cleanliness).
        if (clearArray)
            Array.Clear(array);

        bool lockTaken = false;

        try
        {
            _spinLock.Enter(ref lockTaken);

            if (_top < _maxTop)
            {
                // Add to pool only if there's free space
                _pool[++_top] = array;

                return;
            }
        }
        finally
        {
            if (lockTaken)
                _spinLock.Exit();
        }

        // If pool is full - array is NOT stored.
        // Arrays created during spikes will be GC'd (see Rent).
        _logger?.Info("Pool is full.");
    }
}