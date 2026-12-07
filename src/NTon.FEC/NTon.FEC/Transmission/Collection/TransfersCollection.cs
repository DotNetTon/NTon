using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace NTon.FEC;

public abstract partial class TransfersCollection<TValue, TArg>
    where TValue : IDisposable
{
    public int Count { get; private set; }

    private readonly int _hashCodeMask;
    private readonly Bucket[] _buckets;
    protected TransfersCollection(int bucketsCount = 32)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(bucketsCount, 1);

        if (!IsPowerOfTwo(bucketsCount))
            throw new ArgumentException("Must be power of two.", nameof(bucketsCount));

        _hashCodeMask = bucketsCount - 1;
        _buckets = new Bucket[bucketsCount];

        for (int i = 0; i < bucketsCount; i++)
            _buckets[i] = new();
    }
    public abstract TValue ValueFactory(TArg argument);
    public abstract DateTime GetExpirationTime(TValue value);
    public bool TryAdd(Hash key, TValue value, DateTime expireAt)
    {
        Bucket bucket = GetBucket(key);

        lock (bucket.SyncRoot)
        {
            if (bucket.FindValue(key) is not null)
                return false;

            InternalAddValue(bucket, key, value, expireAt);

            return true;
        }
    }
    public bool GetOrAdd(Hash key, TArg argument, out TValue value)
    {
        Bucket bucket = GetBucket(key);
        TValue? existValue = bucket.FindValue(key);

        if (existValue is null)
        {
            lock (bucket.SyncRoot)
            {
                existValue = bucket.FindValue(key);

                if (existValue is null)
                {
                    value = ValueFactory(argument);
                    InternalAddValue(bucket, key, value, GetExpirationTime(value));

                    return true;
                }
            }
        }

        value = existValue;

        return false;
    }
    public bool TryGetValue(Hash key, [NotNullWhen(true)] out TValue? value)
    {
        value = GetBucket(key).FindValue(key);

        return value is not null;
    }
    public bool ContainsKey(Hash key) => TryGetValue(key, out _);
    public bool TryRemove(Hash key, [NotNullWhen(true)] out TValue? value)
    {
        Bucket bucket = GetBucket(key);

        lock (bucket.SyncRoot)
        {
            value = bucket.RemoveValue(key);

            if (value is not null)
            {
                Count--;

                return true;
            }

            return false;
        }
    }
    public int RemoveExpired()
    {
        DateTime expireAt = DateTime.UtcNow;
        int removedCount = 0;

        for (int i = 0, count = _buckets.Length; i < count; i++)
        {
            Bucket bucket = _buckets[i];

            lock (bucket.SyncRoot)
                removedCount += bucket.RemoveExpired(expireAt);
        }

        Count -= removedCount;

        return removedCount;
    }
    private void InternalAddValue(Bucket bucket, Hash key, TValue value, DateTime expireAt)
    {
        bucket.AddValue(key, value, expireAt);
        Count++;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetBucketIndex(Hash key) => key.GetHashCode() & _hashCodeMask;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Bucket GetBucket(Hash key) => _buckets[GetBucketIndex(key)];

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsPowerOfTwo(int n) => (n & (n - 1)) == 0;
}