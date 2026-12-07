using System.Net;
using BenchmarkDotNet.Attributes;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.TL;

namespace NTon.Adnl.Benchmark;

[MemoryDiagnoser]
public class PacketContentsBenchmark
{
    private static readonly AdnlEd25519KeyPair _keys = new();
    private static readonly PacketContents _packet = new PacketContents
    {
        From = _keys.PublicKey,
        FromShort = new() { Id = _keys.PublicKey.GetHash() },
        Messages = [AdnlNop.Instance, AdnlNop.Instance],
        Addresses = new()
        {
            Addresses = [new UdpAddress(IPAddress.Loopback, 0)]
        },
        PriorityAddresses = new()
        {
            Addresses = [new UdpAddress(IPAddress.Loopback, 0)]
        },
        SeqNo = 1,
        ConfirmSeqNo = 2,
        RecvAddrListVersion = 3,
        RecvPriorityAddrListVersion = 4,
        ReinitDate = 5,
        DstReinitDate = 6
    }.Sign(_keys);
    private static readonly byte[] _packetData = _packet.ToBytes(true);

    [Benchmark]
    public void SignAndSerializeFull()
    {
        PacketContents packet = _packet with { };
        packet.Sign(_keys);
        packet.ToBytes(true);
    }

    [Benchmark]
    public void SignAndSerializeSlim()
    {
        PacketContentsSlim packet = _packet.ToSlim(_keys);
        byte[] buffer = new byte[packet.PayloadSize];
        packet.Serialize(buffer);
    }

    [Benchmark]
    public void VerifySignFull()
    {
        Span<byte> packetData = stackalloc byte[_packetData.Length];
        _packetData.CopyTo(packetData);

        TLReader reader = new(packetData) { Position = 4 };
        PacketContents packet = new(ref reader);

        if (!packet.VerifySign(_keys.PublicKey))
            throw new Exception("Signature mismatch.");
    }

    [Benchmark]
    public void VerifySignSlim()
    {
        Span<byte> packetData = stackalloc byte[_packetData.Length];
        _packetData.CopyTo(packetData);

        TLReader reader = new(packetData);
        PacketContentsSlim packet = new(packetData);

        if (!packet.VerifySign(_keys.PublicKey))
            throw new Exception("Signature mismatch.");
    }
}