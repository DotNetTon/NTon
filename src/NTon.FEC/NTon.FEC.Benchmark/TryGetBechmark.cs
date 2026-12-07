using System.Buffers.Binary;
using System.Collections.Concurrent;
using BenchmarkDotNet.Attributes;
using NTon.FEC.Benchmark.Mocks;

namespace NTon.FEC.Benchmark;

[MemoryDiagnoser]
public class TryGetBechmark
{
    private const int IterationsCount = 100;

    private static readonly TransfersCollectionMock Collection = new();
    private static readonly ConcurrentDictionary<Hash, FecReceiverMock> Dict = new();
    private static readonly Hash[] Keys = new Hash[IterationsCount];
    static TryGetBechmark()
    {
        for (int i = 0; i < IterationsCount; i++)
        {
            Hash key = GetKey(i);

            Keys[i] = key;
            Collection.GetOrAdd(key, key, out _);
            Dict.GetOrAdd(key, Collection.ValueFactory(key));
        }
    }

    [Benchmark]
    public void TransfersCollection()
    {
        for (int i = 0; i < IterationsCount; i++)
            Collection.TryGetValue(Keys[i], out _);
    }

    [Benchmark]
    public void ConcurrentDictionary()
    {
        for (int i = 0; i < IterationsCount; i++)
            Dict.TryGetValue(Keys[i], out _);
    }
    private static Hash GetKey(int bucketIndex)
    {
        byte[] hashBytes = new byte[Hash.BytesSize];
        BinaryPrimitives.WriteInt32LittleEndian(hashBytes, bucketIndex);

        return new(hashBytes, false);
    }
}