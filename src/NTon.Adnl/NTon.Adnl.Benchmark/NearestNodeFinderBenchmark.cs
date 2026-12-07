using BenchmarkDotNet.Attributes;
using NTon.Adnl.Connections.Udp;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Benchmark;

/*
| Method    | Mean       | Error     | StdDev    | Gen0    | Gen1    | Allocated |
|---------- |-----------:|----------:|----------:|--------:|--------:|----------:|
| SmallList |   7.483 us | 0.1039 us | 0.0868 us |  1.6098 |       - |   4.95 KB |
| BigList   | 374.195 us | 4.1766 us | 3.9068 us | 45.4102 | 10.2539 | 144.53 KB |

| Method    | Mean       | Error     | StdDev    | Gen0    | Gen1    | Allocated |
|---------- |-----------:|----------:|----------:|--------:|--------:|----------:|
| SmallList |   7.896 us | 0.1313 us | 0.1229 us |  1.6022 |       - |   4.95 KB |
| BigList   | 384.690 us | 7.3460 us | 6.8715 us | 45.4102 | 10.2539 | 144.53 KB |
*/
[MemoryDiagnoser]
public class NearestNodeFinderBenchmark
{
    private const int MaxCount = 6;
    private static readonly SortedList<Hash, PubED25519> _smallList = new(32);
    private static readonly SortedList<Hash, PubED25519> _bigList = new(1024);
    static NearestNodeFinderBenchmark()
    {
        static void FillList(ref SortedList<Hash, PubED25519> list)
        {
            for (int i = 0, count = list.Capacity; i < count; i++)
            {
                PubED25519 publicKeyObj = new() { Key = Hash.CreateRandom() };
                list.Add(publicKeyObj.GetHash(), publicKeyObj);
            }
        }

        FillList(ref _smallList);
        FillList(ref _bigList);
    }

    [Benchmark]
    public List<PubED25519> SmallList()
    {
        NearestNodeFinder<PubED25519, PubED25519> nodeFinder = new(_smallList, Hash.CreateRandom(), x => x);

        return nodeFinder.GetList(MaxCount);
    }

    [Benchmark]
    public List<PubED25519> BigList()
    {
        NearestNodeFinder<PubED25519, PubED25519> nodeFinder = new(_bigList, Hash.CreateRandom(), x => x);

        return nodeFinder.GetList(MaxCount);
    }
}