using System.Security.Cryptography;
using BenchmarkDotNet.Attributes;
using NTon.Adnl.Crypto;
using NTon.Adnl.Overlay.TL;
using NTon.FEC.TL;

namespace NTon.Adnl.Overlay.Benchmark;

[MemoryDiagnoser]
public class BroadcastFecTransferIdBenchmark
{
    [Benchmark(Baseline = true)]
    public void GetTransferId() => new BroadcastFecId(BroadcastFecExample.Broadcast).GetHash();

    [Benchmark]
    public void GetTransferIdSlim() => BroadcastFecId.GetHash(BroadcastFecExample.Broadcast);
}

[MemoryDiagnoser]
public class BroadcastFecBroadcastIdBenchmark
{
    [Benchmark(Baseline = true)]
    public void GetBroadcastId() => new BroadcastFecPartId(BroadcastFecExample.Broadcast).GetHash();

    [Benchmark]
    public void GetBroadcastIdSlim() => BroadcastFecPartId.GetHash(BroadcastFecExample.Broadcast);
}

[MemoryDiagnoser]
public class BroadcastFecToSignBenchmark
{
    [Benchmark(Baseline = true)]
    public void BroadcastToSign() => new BroadcastToSign(BroadcastFecExample.Broadcast).GetHash();

    [Benchmark]
    public void BroadcastToSignSlim() => TL.BroadcastToSign.GetHash(BroadcastFecExample.Broadcast);
}

[MemoryDiagnoser]
public class BroadcastFecVerifySignBenchmark
{
    [Benchmark]
    public void VerifySign() => BroadcastFecExample.Broadcast.VerifySign();
}
static class BroadcastFecExample
{
    public static BroadcastFec Broadcast => _broadcastFec with
    {
        FecType = _fecType with { }
    };

    private static readonly AdnlEd25519KeyPair _keys = new();
    private static readonly FecRaptorQ _fecType = new(IFecType.DefaultSymbolSize);
    private static readonly BroadcastFec _broadcastFec;
    static BroadcastFecExample()
    {
        _broadcastFec = new()
        {
            Source = _keys.PublicKey,
            Certificate = OverlayEmptyCertificate.Instance,
            DataHash = Hash.CreateRandom(),
            DataSize = RandomNumberGenerator.GetInt32(IFecType.DefaultSymbolSize),
            Flags = BroadcastFlag.AnySender,
            Data = RandomNumberGenerator.GetBytes(IFecType.DefaultSymbolSize),
            SeqNo = 0,
            FecType = _fecType,
            Date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };
        _broadcastFec.Sign(_keys);

        if (!_broadcastFec.VerifySign())
            throw new Exception("Signature mismatch.");
    }
}