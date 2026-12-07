using System.Buffers.Binary;
using K4os.Compression.LZ4;
using NTon.Adnl.Overlay.TL;
using NTon.TL;
using NTon.TLB;
using NTon.TLB.Cells.Bag;

namespace NTon.TonNode;

public static class TLDataCompressor
{
    private static readonly byte[] Buffer = new byte[BroadcastFec.MaxDataSize];
    private static readonly Lock BufferLock = new();
    public static T DeserializeSchema<T>(ReadOnlySpan<byte> compressedData)
        where T : IDeserializableTLSchema
    {
        lock (BufferLock)
        {
            int written = LZ4Codec.Decode(compressedData, Buffer);

            if (written < 0)
            {
                throw new InvalidOperationException(
                    $"The size of the decompressed data exceeds the allowed size ({Buffer.Length})."
                );
            }

            return TLSchemaMap.DeserializeSchema<T>(Buffer.AsSpan(0, written));
        }
    }
    public static T DeserializeTLBSchema<T>(ReadOnlySpan<byte> compressedData)
        where T : IDeserializableTLBSchema<T>
    {
        CompressionAlgorithm algorithm = (CompressionAlgorithm)compressedData[0];

        if (algorithm == CompressionAlgorithm.ImprovedStructureLZ4WithState)
            throw new NotImplementedException(nameof(CompressionAlgorithm.ImprovedStructureLZ4WithState));

        int decompressedSize = BinaryPrimitives.ReadInt32BigEndian(compressedData[1..]);

        if (decompressedSize > BroadcastFec.MaxDataSize)
            throw new Exception("BOC decompression failed: invalid decompressed size");

        lock (BufferLock)
        {
            int written = LZ4Codec.Decode(compressedData[5..], Buffer);

            if (decompressedSize != written)
                throw new Exception("BOC decompression failed: decompressed size mismatch");

            ArraySegment<byte> data = new(Buffer, 0, written);

            return CompressedBoC.Decompress(data)[0].Load<T>();
        }
    }
}