using System.Security.Cryptography;
using BenchmarkDotNet.Attributes;
using NTon.Adnl.Crypto;

namespace NTon.Adnl.Benchmark;

[MemoryDiagnoser]
public class AesCounterBenchmark
{
    private readonly static byte[] _key = Convert.FromHexString("000102030405060708090A0B0C0D0E0F101112131415161718191A1B1C1D1E1F");
    private readonly static byte[] _iv = Convert.FromHexString("000102030405060708090A0B0C0D0E0F");
    private readonly static byte[] _smallData = RandomNumberGenerator.GetBytes(36);
    private readonly static byte[] _bigData = RandomNumberGenerator.GetBytes(1024);
    private readonly static AesCounter _counter = new(_key, _iv);

    [Benchmark]
    public void SmallData() => _counter.Transform(_smallData);

    [Benchmark]
    public void BigData() => _counter.Transform(_bigData);

    [Benchmark]
    public void BatchSmallData() => BatchAesCounter.Transform(_smallData, _key, _iv);

    [Benchmark]
    public void BatchBigData() => BatchAesCounter.Transform(_smallData, _key, _iv);
}