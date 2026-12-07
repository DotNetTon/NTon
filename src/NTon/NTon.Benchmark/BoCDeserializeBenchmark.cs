using BenchmarkDotNet.Attributes;
using NTon.TLB.Cells.Bag;

namespace NTon.Benchmark;

[MemoryDiagnoser]
public class BoCDeserializeBenchmark
{
    private static readonly byte[] Boc;
    static BoCDeserializeBenchmark() => Boc = Properties.Resources.BlockBoc; // 696 KB

    [Benchmark]
    public void Deserialize()
    {
        _ = new BoC(Boc);
    }
}