using BenchmarkDotNet.Attributes;
using NTon.Base.TLB.Blocks;
using NTon.TLB;
using NTon.TLB.Cells.Bag;

namespace NTon.Benchmark;

[MemoryDiagnoser]
public class BlockDeserializeBenchmark
{
    private static readonly BoC Boc;
    static BlockDeserializeBenchmark() => Boc = new(Properties.Resources.BlockBoc); // 696 KB

    [Benchmark]
    public void WithoutContext()
    {
        Boc.RootCells[0].Load<Block>();
    }

    [Benchmark]
    public void WithContext()
    {
        Boc.RootCells[0].Load<Block>(new CellSliceContext());
    }
}
/*
| Method         | Mean     | Error    | StdDev   | Gen0      | Gen1      | Gen2    | Allocated |
|--------------- |---------:|---------:|---------:|----------:|----------:|--------:|----------:|
| WithoutContext | 10.90 ms | 0.217 ms | 0.612 ms | 1062.5000 | 1015.6250 | 31.2500 |   6.16 MB |
| WithContext    | 10.89 ms | 0.125 ms | 0.110 ms |  703.1250 |  640.6250 |       - |   4.04 MB |
*/