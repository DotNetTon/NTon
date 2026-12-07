using System.Buffers.Binary;
using System.Security.Cryptography;

namespace NTon.Adnl.Connections.Tcp;

/// <summary>
/// Represents an ADNL TCP packet.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/network/adnl-tcp#packet-structure"/>
public class AdnlTcpPacket
{
    /// <summary>
    /// 4 bytes of packet size in little endian.
    /// </summary>
    public const int PacketSize = 4;

    /// <summary>
    /// 32 bytes nonce.
    /// </summary>
    public const int NonceSize = 32;

    /// <summary>
    /// 32 bytes SHA256 checksum from nonce and payload.
    /// </summary>
    public const int CheckSumSize = 32;

    /// <summary>
    /// Size of ADNL packet without payload.
    /// <para><see cref="PacketSize"/> + <see cref="NonceSize"/> + <see cref="CheckSumSize"/>.</para>
    /// </summary>
    public const int EmptyPacketSize = PacketSize + NonceSize + CheckSumSize;

    /// <summary>
    /// Size of nonce and checksum bytes.
    /// <para><see cref="NonceSize"/> + <see cref="CheckSumSize"/>.</para>
    /// </summary>
    public const int NonceAndCheckSumSize = NonceSize + CheckSumSize;

    /// <summary>
    /// Size of the <see cref="Payload">payload</see> bytes.
    /// </summary>
    public int PayloadSize { get; }

    /// <summary>
    /// Size of this packet.
    /// </summary>
    public ArraySegment<byte> Size { get; }

    /// <summary>
    /// Nonce bytes.
    /// </summary>
    public ArraySegment<byte> Nonce { get; }

    /// <summary>
    /// Payload bytes.
    /// </summary>
    public ArraySegment<byte> Payload { get; }

    /// <summary>
    /// Checksum bytes.
    /// </summary>
    public ArraySegment<byte> CheckSum { get; }

    /// <summary>
    /// Nonce and payload bytes.
    /// </summary>
    public ArraySegment<byte> NonceAndPayload { get; }

    /// <summary>
    /// Initialize object.
    /// </summary>
    /// <param name="data">Full packet data (packet size + nonce + payload + checksum).</param>
    /// <param name="payloadSize">Size of payload.</param>
    /// <exception cref="ArgumentException"/>
    public AdnlTcpPacket(ArraySegment<byte> data, int payloadSize)
    {
        if (data.Count < EmptyPacketSize + payloadSize)
            throw new ArgumentException("ADNL packet is broken. Data length is smaller for headers and payload.", nameof(data));

        PayloadSize = payloadSize;
        Size = data[..PacketSize];
        Nonce = data.Slice(PacketSize, NonceSize);
        NonceAndPayload = data.Slice(PacketSize, NonceSize + payloadSize);
        Payload = data.Slice(PacketSize + NonceSize, payloadSize);
        CheckSum = data.Slice(PacketSize + NonceSize + payloadSize, CheckSumSize);
    }

    /// <summary>
    /// Initialize object.
    /// </summary>
    /// <param name="body">Body packet data (nonce + payload + checksum).</param>
    /// <exception cref="ArgumentException"/>
    public AdnlTcpPacket(ArraySegment<byte> body)
    {
        int payloadSize = body.Count - NonceAndCheckSumSize;

        if (payloadSize < 0)
            throw new ArgumentException("ADNL packet is broken. Payload size less then 0.", nameof(body));

        Nonce = body[..NonceSize];
        NonceAndPayload = body[..(NonceSize + payloadSize)];
        Payload = body.Slice(NonceSize, payloadSize);
        CheckSum = body.Slice(NonceSize + payloadSize, CheckSumSize);
    }
    public static int DetectSize(Span<byte> data)
    {
        if (data.Length < PacketSize)
            throw new ArgumentException($"Data length ({data.Length}) less then packet size header ({PacketSize}).", nameof(data));

        int size = BinaryPrimitives.ReadInt32LittleEndian(data);

        if (size < NonceAndCheckSumSize)
            throw new AdnlException($"ADNL packet is broken. Computed size is {size}. Needed >= {NonceAndCheckSumSize}.");

        return size;
    }
    public static AdnlTcpPacket Deserialize(ArraySegment<byte> data)
    {
        int payloadSize = DetectSize(data) - NonceAndCheckSumSize;
        AdnlTcpPacket packet = new(data, payloadSize);

        if (!packet.ValidateCheckSum())
            throw new AdnlException("ADNL packet is broken. Invalid checksum.");

        return packet;
    }
    public void Serialize()
    {
        // write packet size
        BinaryPrimitives.WriteInt32LittleEndian(Size, PayloadSize + NonceAndCheckSumSize);

        // write nonce
        RandomNumberGenerator.Fill(Nonce);

        // calculate hash of nonce and data to buffer and write
        SHA256.HashData(NonceAndPayload, CheckSum);
    }
    public bool ValidateCheckSum()
    {
        Span<byte> hash = stackalloc byte[SHA256.HashSizeInBytes];
        SHA256.HashData(NonceAndPayload, hash);

        return hash.SequenceEqual(CheckSum);
    }
}