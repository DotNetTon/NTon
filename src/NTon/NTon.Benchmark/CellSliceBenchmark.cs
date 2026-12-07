using System.Security.Cryptography;
using BenchmarkDotNet.Attributes;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Benchmark;

[MemoryDiagnoser]
public class CellSliceBenchmark
{
    private static readonly Cell Cell;
    static CellSliceBenchmark()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(Cell.PayloadSizeNeeded);
        bytes[^1] = 0xFF;

        Cell = new(bytes, bitsCount: Cell.MaxBitsCount);
    }

    [Benchmark]
    public void Aligned()
    {
        Span<byte> buffer = stackalloc byte[Cell.MaxBytesCount];
        CellSlice slice = Cell.BeginParse();

        slice.PreloadBytesTo(buffer);
    }

    [Benchmark]
    public void Shifted()
    {
        Span<byte> buffer = stackalloc byte[Cell.MaxBytesCount];
        CellSlice slice = Cell.BeginParse();

        slice.LoadBit();
        slice.PreloadBytesTo(buffer);
    }
}
/*
| Method  | Mean     | Error    | StdDev   | Allocated |
|-------- |---------:|---------:|---------:|----------:|
| Aligned | 22.32 ns | 0.463 ns | 0.496 ns |         - |
| Shifted | 78.20 ns | 0.818 ns | 0.765 ns |         - |
*/