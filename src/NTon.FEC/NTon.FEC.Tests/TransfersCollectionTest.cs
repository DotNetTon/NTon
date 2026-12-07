using System.Buffers.Binary;
using Moq;
using NTon.FEC.Tests.Mocks;

namespace NTon.FEC.Tests;

public class TransfersCollectionTest
{
    private const int BucketsCount = 32;

    private readonly Mock<TransfersCollection<IDisposable, Hash>> _collection
        = new(BucketsCount) { CallBase = true };

    [Fact]
    public void BacketsCountConstraint()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TransfersCollectionMock(-2));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TransfersCollectionMock(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TransfersCollectionMock(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TransfersCollectionMock(1));
        Assert.Throws<ArgumentException>(() => new TransfersCollectionMock(3));
    }

    [Fact]
    public void TryAdd()
    {
        Hash key1 = GetKey(1);
        Hash key2 = GetKey(BucketsCount + 1);
        Hash key3 = GetKey(BucketsCount * 2 + 1);
        int bucketIndex1 = _collection.Object.GetBucketIndex(key1);
        int bucketIndex2 = _collection.Object.GetBucketIndex(key2);
        int bucketIndex3 = _collection.Object.GetBucketIndex(key3);
        Mock<IDisposable> value1 = new();
        Mock<IDisposable> value2 = new();
        Mock<IDisposable> value3 = new();

        Assert.Equal(bucketIndex1, bucketIndex2);
        Assert.Equal(bucketIndex2, bucketIndex3);
        Assert.True(_collection.Object.TryAdd(key1, value1.Object, DateTime.UtcNow));
        Assert.True(_collection.Object.TryAdd(key2, value2.Object, DateTime.UtcNow));
        Assert.True(_collection.Object.TryAdd(key3, value3.Object, DateTime.UtcNow));
        Assert.False(_collection.Object.TryAdd(key1, value1.Object, DateTime.UtcNow)); // duplicate
        Assert.False(_collection.Object.TryAdd(key2, value2.Object, DateTime.UtcNow)); // duplicate
        Assert.False(_collection.Object.TryAdd(key3, value3.Object, DateTime.UtcNow)); // duplicate
        Assert.Equal(3, _collection.Object.Count);

        value1.VerifyNoOtherCalls();
        value2.VerifyNoOtherCalls();
        value3.VerifyNoOtherCalls();
        _collection.VerifyNoOtherCalls();
    }

    [Fact]
    public void GetOrAdd()
    {
        Hash key1 = GetKey(1);
        Hash key2 = GetKey(2);
        Mock<IDisposable> value1 = new();
        Mock<IDisposable> value2 = new();

        _collection.Setup(x => x.ValueFactory(key1)).Returns(value1.Object);
        _collection.Setup(x => x.ValueFactory(key2)).Returns(value2.Object);

        Assert.True(_collection.Object.GetOrAdd(key1, key1, out IDisposable addResult1));
        Assert.True(_collection.Object.GetOrAdd(key2, key2, out IDisposable addResult2));

        Assert.Equal(2, _collection.Object.Count);
        Assert.NotEqual(key1, key2);
        Assert.NotEqual(addResult1, addResult2);
        Assert.False(_collection.Object.GetOrAdd(key1, key1, out IDisposable existResult1));
        Assert.False(_collection.Object.GetOrAdd(key2, key2, out IDisposable existResult2));
        Assert.Equal(addResult1, existResult1);
        Assert.Equal(addResult2, existResult2);

        value1.VerifyNoOtherCalls();
        value2.VerifyNoOtherCalls();
        _collection.Verify(x => x.ValueFactory(key1));
        _collection.Verify(x => x.ValueFactory(key2));
        _collection.Verify(x => x.GetExpirationTime(addResult1));
        _collection.Verify(x => x.GetExpirationTime(addResult2));
        _collection.VerifyNoOtherCalls();
    }

    [Fact]
    public void TryGetValue()
    {
        Hash key1 = GetKey(1);
        Hash key2 = GetKey(2);
        Mock<IDisposable> value1 = new();
        Mock<IDisposable> value2 = new();

        Assert.True(_collection.Object.TryAdd(key1, value1.Object, DateTime.UtcNow));
        Assert.True(_collection.Object.TryAdd(key2, value2.Object, DateTime.UtcNow));

        Assert.Equal(2, _collection.Object.Count);
        Assert.True(_collection.Object.TryGetValue(key1, out IDisposable? exist1));
        Assert.Equal(value1.Object, exist1);
        Assert.True(_collection.Object.TryGetValue(key2, out IDisposable? exist2));
        Assert.Equal(value2.Object, exist2);
        Assert.False(_collection.Object.TryGetValue(Hash.CreateRandom(), out IDisposable? exist3));
        Assert.Null(exist3);

        value1.VerifyNoOtherCalls();
        value2.VerifyNoOtherCalls();
    }

    [Fact]
    public void TryRemove()
    {
        Hash key1 = GetKey(1);
        Hash key2 = GetKey(BucketsCount + 1);
        Hash key3 = GetKey(BucketsCount * 2 + 1);
        Mock<IDisposable> value1 = new();
        Mock<IDisposable> value2 = new();
        Mock<IDisposable> value3 = new();
        List<Hash> keys = [key2, key1, key3];
        List<Mock<IDisposable>> values = [value2, value1, value3];

        Assert.Equal(keys.Count, values.Count);

        for (int i = 0; i < values.Count; i++)
            Assert.True(_collection.Object.TryAdd(keys[i], values[i].Object, DateTime.UtcNow));

        for (int i = 0; i < values.Count; i++)
        {
            Hash key = keys[i];
            Mock<IDisposable> value = values[i];
            keys.RemoveAt(i);
            values.RemoveAt(i--);

            Assert.True(_collection.Object.TryRemove(key, out IDisposable? removed));
            Assert.Equal(values.Count, _collection.Object.Count);
            Assert.Equal(value.Object, removed);
            Assert.False(_collection.Object.TryGetValue(key, out _));

            for (int q = 0; q < keys.Count; q++)
                Assert.True(_collection.Object.TryGetValue(keys[q], out _));

            value.VerifyNoOtherCalls();
        }

        Assert.Equal(0, _collection.Object.Count);
    }

    [Fact]
    public void RemoveExpired()
    {
        Hash key1 = GetKey(1);
        Hash key2 = GetKey(2);
        Hash key3 = GetKey(BucketsCount + 1);
        Mock<IDisposable> value1 = new();
        Mock<IDisposable> value2 = new();
        Mock<IDisposable> value3 = new();

        _collection.Setup(x => x.ValueFactory(key1)).Returns(value1.Object);
        _collection.Setup(x => x.ValueFactory(key2)).Returns(value2.Object);
        _collection.Setup(x => x.ValueFactory(key3)).Returns(value3.Object);
        _collection.Setup(x => x.GetExpirationTime(value1.Object)).Returns(DateTime.UtcNow.AddMinutes(1));
        _collection.Setup(x => x.GetExpirationTime(value2.Object)).Returns(DateTime.UtcNow.AddMinutes(-1));
        _collection.Setup(x => x.GetExpirationTime(value3.Object)).Returns(DateTime.UtcNow.AddMinutes(-1));

        _collection.Object.GetOrAdd(key1, key1, out _); // bucket 1
        _collection.Object.GetOrAdd(key2, key2, out _); // bucket 2
        _collection.Object.GetOrAdd(key3, key3, out _); // bucket 1

        Assert.Equal(3, _collection.Object.Count);
        Assert.True(_collection.Object.TryGetValue(key1, out _));
        Assert.True(_collection.Object.TryGetValue(key2, out _));
        Assert.True(_collection.Object.TryGetValue(key3, out _));

        _collection.Object.RemoveExpired();

        Assert.Equal(1, _collection.Object.Count);
        Assert.True(_collection.Object.TryGetValue(key1, out _));
        Assert.False(_collection.Object.TryGetValue(key2, out _));
        Assert.False(_collection.Object.TryGetValue(key3, out _));

        value1.VerifyNoOtherCalls();
        value2.Verify(x => x.Dispose());
        value2.VerifyNoOtherCalls();
        value3.Verify(x => x.Dispose());
        value3.VerifyNoOtherCalls();
        _collection.Verify(x => x.ValueFactory(It.IsAny<Hash>()), Times.Exactly(3));
        _collection.Verify(x => x.GetExpirationTime(It.IsAny<IDisposable>()), Times.Exactly(3));
        _collection.VerifyNoOtherCalls();
    }

    [Fact]
    public void BucketDistribution()
    {
        HashSet<Hash> keys = new(byte.MaxValue);

        for (int i = 0; i < byte.MaxValue; i++)
        {
            Hash key = GetKey(i);
            int bucketIndex = _collection.Object.GetBucketIndex(key);
            keys.Add(key);

            Assert.True(_collection.Object.GetOrAdd(key, key, out _));
            Assert.Equal(i % BucketsCount, bucketIndex);
        }

        Assert.Equal(byte.MaxValue, _collection.Object.Count);
        Assert.Equal(byte.MaxValue, keys.Count);
    }
    private static Hash GetKey(int bucketIndex)
    {
        byte[] hashBytes = new byte[Hash.BytesSize];
        BinaryPrimitives.WriteInt32LittleEndian(hashBytes, bucketIndex);

        return new(hashBytes, false);
    }
}