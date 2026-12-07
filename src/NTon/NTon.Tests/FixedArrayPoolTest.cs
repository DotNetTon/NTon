using NTon.Utils;

namespace NTon.Tests;

public class FixedArrayPoolTest
{
    private readonly FixedArrayPool<byte> _arrayPool = new(128, 4);

    [Fact]
    public void Rent()
    {
        Assert.Equal(_arrayPool.PoolSize, _arrayPool.AvailableCount);

        byte[][] buffer = new byte[_arrayPool.PoolSize][];

        for (int i = 0; i < _arrayPool.PoolSize; i++)
        {
            byte[] array = buffer[i] = _arrayPool.Rent(_arrayPool.ArraySize);

            Assert.Equal(_arrayPool.ArraySize, array.Length);
            Assert.Equal(_arrayPool.PoolSize - i - 1, _arrayPool.AvailableCount);

            for (int q = i - 1; q >= 0; q--)
                Assert.False(ReferenceEquals(array, buffer[q]));
        }

        Assert.Equal(0, _arrayPool.AvailableCount);
    }

    [Fact]
    public void Return()
    {
        byte[][] buffer = new byte[_arrayPool.PoolSize][];

        for (int i = 0; i < _arrayPool.PoolSize; i++)
            buffer[i] = _arrayPool.Rent(_arrayPool.ArraySize);

        Assert.Equal(0, _arrayPool.AvailableCount);

        for (int i = 0; i < _arrayPool.PoolSize; i++)
        {
            _arrayPool.Return(buffer[i]);

            Assert.Equal(i + 1, _arrayPool.AvailableCount);
        }

        Assert.Equal(_arrayPool.PoolSize, _arrayPool.AvailableCount);
        AssertUniqueness();
    }

    [Fact]
    public async Task ConcurrentRent()
    {
        HashSet<byte[]> buffer = new();
        Task[] tasks = new Task[_arrayPool.PoolSize];

        for (int i = 0; i < _arrayPool.PoolSize; i++)
        {
            tasks[i] = Task.Run(async () =>
            {
                await Task.Yield();

                byte[] array = _arrayPool.Rent(_arrayPool.ArraySize);

                lock (buffer)
                    Assert.True(buffer.Add(array));
            }, TestContext.Current.CancellationToken);
        }

        await Task.WhenAll(tasks);

        Assert.Equal(_arrayPool.PoolSize, buffer.Count);
        Assert.Equal(0, _arrayPool.AvailableCount);
    }

    [Fact]
    public async Task ConcurrentReturn()
    {
        byte[][] buffer = new byte[_arrayPool.PoolSize][];
        Task[] tasks = new Task[_arrayPool.PoolSize];

        for (int i = 0; i < _arrayPool.PoolSize; i++)
            buffer[i] = _arrayPool.Rent(_arrayPool.ArraySize);

        Assert.Equal(0, _arrayPool.AvailableCount);

        for (int i = 0; i < _arrayPool.PoolSize; i++)
        {
            byte[] array = buffer[i];

            tasks[i] = Task.Run(async () =>
            {
                await Task.Yield();

                _arrayPool.Return(array);
            }, TestContext.Current.CancellationToken);
        }

        await Task.WhenAll(tasks);

        Assert.Equal(_arrayPool.PoolSize, _arrayPool.AvailableCount);
        AssertUniqueness();
    }

    [Fact]
    public void RentBiggerArray()
    {
        int biggerSize = _arrayPool.ArraySize + 1;
        byte[] array = _arrayPool.Rent(biggerSize);

        Assert.Equal(biggerSize, array.Length);
        Assert.Equal(_arrayPool.PoolSize, _arrayPool.AvailableCount);

        _arrayPool.Return(array);
        Assert.Equal(_arrayPool.PoolSize, _arrayPool.AvailableCount);
    }

    [Fact]
    public void OverRent()
    {
        for (int i = 0; i < _arrayPool.PoolSize; i++)
            _arrayPool.Rent(_arrayPool.ArraySize);

        Assert.Equal(0, _arrayPool.AvailableCount);

        _arrayPool.Rent(_arrayPool.ArraySize);
        Assert.Equal(0, _arrayPool.AvailableCount);
    }

    [Fact]
    public void OverReturn()
    {
        for (int i = 0; i < _arrayPool.PoolSize; i++)
            _arrayPool.Rent(_arrayPool.ArraySize);

        Assert.Equal(0, _arrayPool.AvailableCount);

        for (int i = 0; i < _arrayPool.PoolSize; i++)
            _arrayPool.Return(new byte[_arrayPool.ArraySize]);

        Assert.Equal(_arrayPool.PoolSize, _arrayPool.AvailableCount);

        _arrayPool.Return(new byte[_arrayPool.ArraySize]);
        Assert.Equal(_arrayPool.PoolSize, _arrayPool.AvailableCount);
    }

    [Fact]
    public void ClearArray()
    {
        byte[] clearedArray = new byte[_arrayPool.ArraySize];
        byte[] rentedArray1 = _arrayPool.Rent(_arrayPool.ArraySize);

        rentedArray1.AsSpan().Fill(0xFF);
        _arrayPool.Return(rentedArray1);

        byte[] rentedArray2 = _arrayPool.Rent(_arrayPool.ArraySize);
        Assert.True(ReferenceEquals(rentedArray1, rentedArray2));
        Assert.NotEqual(clearedArray, rentedArray2);

        _arrayPool.Return(rentedArray1, true);

        byte[] rentedArray3 = _arrayPool.Rent(_arrayPool.ArraySize);
        Assert.True(ReferenceEquals(rentedArray1, rentedArray3));
        Assert.Equal(clearedArray, rentedArray3);
    }

    [Fact]
    public void DoNotReturnWrongArrayLength()
    {
        for (int i = 0; i < _arrayPool.PoolSize; i++)
            _arrayPool.Rent(_arrayPool.ArraySize);

        Assert.Equal(0, _arrayPool.AvailableCount);

        _arrayPool.Return(new byte[_arrayPool.ArraySize - 1]);
        Assert.Equal(0, _arrayPool.AvailableCount);

        _arrayPool.Return(new byte[_arrayPool.ArraySize + 1]);
        Assert.Equal(0, _arrayPool.AvailableCount);
    }

    private void AssertUniqueness()
    {
        HashSet<byte[]> buffer = new();

        for (int i = 0; i < _arrayPool.PoolSize; i++)
            buffer.Add(_arrayPool.Rent(_arrayPool.ArraySize));

        foreach (byte[] array in buffer)
            _arrayPool.Return(array);
    }
}