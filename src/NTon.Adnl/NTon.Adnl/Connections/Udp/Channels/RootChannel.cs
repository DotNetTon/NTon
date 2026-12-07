using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.Connections.Udp;

public class RootChannel(AdnlEd25519KeyPair keys, IPubCipherKey peerPublicKey) : AdnlUdpChannel, IDisposable
{
    public const int ChecksumPosition = Hash.BytesSize * 2;
    public const int PacketHeaderSize = Hash.BytesSize * 3;
    public const int MinDeserializeDataSize = Hash.BytesSize * 2 + PacketContents.MinPayloadSize;
    public AdnlEd25519KeyPair Keys { get; } = keys;
    public IPubCipherKey PeerPublicKey { get; } = peerPublicKey;
    protected override int PacketDataPosition => PacketHeaderSize;

    private bool _isDisposed;
    public override Hash GetChannelKey() => Keys.PublicKey.GetHash();
    protected override void InternalSerializePacket(Span<byte> data, Span<byte> packetData)
    {
        Span<byte> checksum = stackalloc byte[Hash.BytesSize];

        SHA256.HashData(packetData, checksum);
        PeerPublicKey.GetHash().AsSpan().CopyTo(data);
        Keys.PublicKey.AsSpan().CopyTo(data[Hash.BytesSize..]);
        checksum.CopyTo(data[ChecksumPosition..]);
        Keys.TransformWithSharedKey(packetData, PeerPublicKey.AsSpan(), checksum);
    }
    protected override Span<byte> InternalDeserializePacket(Span<byte> data)
    {
        TLReader reader = new(data) { Position = Hash.BytesSize };

        if (reader.AvailableLength < MinDeserializeDataSize)
        {
            throw new TLReaderException(
                $"The data is too short to deserialize a {nameof(PacketContents)}. " +
                $"{MinDeserializeDataSize} bytes needed. " +
                $"{reader.AvailableLength} bytes available.",
                ref reader
            );
        }

        ReadOnlySpan<byte> senderPublicKey = reader.ReadBytes(Hash.BytesSize);
        ReadOnlySpan<byte> checksum = reader.ReadBytes(Hash.BytesSize);
        Span<byte> packetData = data[PacketHeaderSize..];
        Span<byte> computedChecksum = stackalloc byte[Ed25519KeyPair.KeySize];

        Keys.TransformWithSharedKey(packetData, senderPublicKey, checksum);
        SHA256.HashData(packetData, computedChecksum);

        if (!computedChecksum.SequenceEqual(checksum))
            throw new TLReaderException($"Invalid checksum of a root {nameof(PacketContents)} data.", ref reader);

        return packetData;
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            Keys.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}