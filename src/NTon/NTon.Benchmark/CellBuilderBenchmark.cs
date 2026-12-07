using System.Security.Cryptography;
using BenchmarkDotNet.Attributes;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Benchmark;

[MemoryDiagnoser]
public class CellBuilderBenchmark
{
    private static readonly byte[] Data = RandomNumberGenerator.GetBytes(Cell.MaxBytesCount);

    [Benchmark]
    public void Aligned()
    {
        CellBuilder builder = Cell.BeginCell();

        builder.StoreBytes(Data);
    }

    [Benchmark]
    public void Shifted()
    {
        CellBuilder builder = Cell.BeginCell();

        builder.StoreBit(true);
        builder.StoreBytes(Data);
    }
}
/*
| Method  | Mean      | Error    | StdDev   | Gen0   | Allocated |
|-------- |----------:|---------:|---------:|-------:|----------:|
| Aligned |  37.93 ns | 0.516 ns | 0.457 ns | 0.0663 |     208 B |
| Shifted | 169.99 ns | 3.383 ns | 4.517 ns | 0.0663 |     208 B |
*/
