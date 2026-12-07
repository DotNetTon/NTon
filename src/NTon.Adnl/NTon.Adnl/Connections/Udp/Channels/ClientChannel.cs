using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.Connections.Udp;

public class ClientChannel : AdnlUdpChannel
{
    public const int ChecksumPosition = Hash.BytesSize;
    public const int PacketHeaderSize = Hash.BytesSize * 2;

    /// <summary>
    /// Our <see cref="IPubCipherKey.Key">public key</see>, which is used for this channel.
    /// </summary>
    public Hash OurChannelKey { get; }

    /// <summary>
    /// The partner's <see cref="IPubCipherKey.Key">public key</see> that he uses for this channel.
    /// </summary>
    public Hash PeerChannelKey { get; }

    /// <summary>
    /// The public key that is used to encrypt our data to send to a peer.
    /// </summary>
    internal PubAES EncryptKey { get; }

    /// <summary>
    /// The public key that is used to decrypt data from a peer.
    /// </summary>
    internal PubAES DecryptKey { get; }
    protected override int PacketDataPosition => PacketHeaderSize;

    /// <summary>
    /// Initialize a channel.
    /// </summary>
    /// <param name="ourPublicKey">The public key of our <see cref="IAdnlNode">node</see>.</param>
    /// <param name="peerPublicKey">The public key of the peer <see cref="IAdnlNode">node</see>.</param>
    /// <param name="keys">Our channel key pair.</param>
    /// <param name="peerChannelPublicKey"><inheritdoc cref="PeerChannelKey" path="/summary"/></param>
    public ClientChannel(
        IPubCipherKey ourPublicKey,
        IPubCipherKey peerPublicKey,
        AdnlEd25519KeyPair keys,
        Hash peerChannelPublicKey
    )
    {
        OurChannelKey = keys.PublicKey.Key;
        PeerChannelKey = peerChannelPublicKey;

        byte[] buffer = new byte[Ed25519KeyPair.KeySize * 2];
        ReadOnlyMemory<byte> sharedKey = buffer.AsMemory(0, Ed25519KeyPair.KeySize);
        ReadOnlyMemory<byte> reversedSharedKey = buffer.AsMemory(Ed25519KeyPair.KeySize);
        Span<byte> sharedKeySpan = buffer.AsSpan(0, Ed25519KeyPair.KeySize);
        Span<byte> reversedSharedKeySpan = buffer.AsSpan(Ed25519KeyPair.KeySize);

        keys.CalculateAgreement(peerChannelPublicKey.AsSpan(), sharedKeySpan);
        sharedKeySpan.CopyTo(reversedSharedKeySpan);
        reversedSharedKeySpan.Reverse();

        int compareResult = ourPublicKey.GetHash().CompareTo(peerPublicKey.GetHash());

        if (compareResult > 0)
        {
            EncryptKey = new() { Key = new(sharedKey) };
            DecryptKey = new() { Key = new(reversedSharedKey) };
        }
        else if (compareResult < 0)
        {
            EncryptKey = new() { Key = new(reversedSharedKey) };
            DecryptKey = new() { Key = new(sharedKey) };
        }
        else
        {
            EncryptKey = DecryptKey = new() { Key = new(sharedKey) };
        }
    }

    /// <summary>
    /// <para>Gets the ID of the channel to identify incoming channel packets.</para>
    /// <para>It's an ID of a header of an incoming UDP packet.</para>
    /// </summary>
    /// <returns>The ID of the channel.</returns>
    public override Hash GetChannelKey() => DecryptKey.GetHash();
    protected override void InternalSerializePacket(Span<byte> buffer, Span<byte> packetData)
    {
        Span<byte> checksum = stackalloc byte[Hash.BytesSize];

        SHA256.HashData(packetData, checksum);
        EncryptKey.GetHash().AsSpan().CopyTo(buffer);
        checksum.CopyTo(buffer[ChecksumPosition..]);
        BatchAesCounter.TransformWithSharedKey(packetData, EncryptKey.Key.AsSpan(), checksum);
    }
    protected override Span<byte> InternalDeserializePacket(Span<byte> buffer)
    {
        TLReader reader = new(buffer) { Position = Hash.BytesSize };
        ReadOnlySpan<byte> checksum = reader.ReadBytes(Hash.BytesSize);
        Span<byte> packetData = buffer[PacketHeaderSize..];
        Span<byte> sharedKey = stackalloc byte[Ed25519KeyPair.KeySize];

        BatchAesCounter.TransformWithSharedKey(packetData, DecryptKey.Key.AsSpan(), checksum);
        SHA256.HashData(packetData, sharedKey);

        if (!sharedKey.SequenceEqual(checksum))
            throw new TLReaderException($"Invalid checksum of a channel {nameof(PacketContents)} data.", ref reader);

        return packetData;
    }
}