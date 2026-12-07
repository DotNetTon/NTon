using System.Text;

namespace NTon.Crypto;

public static class Crc16
{
    private const ushort Polynomial = 0x1021;
    public static ushort ComputeChecksum(ReadOnlySpan<byte> bytes)
    {
        ushort crc = 0;

        for (int i = 0; i < bytes.Length; i++)
        {
            crc ^= (ushort)(bytes[i] << 8);

            for (int j = 0; j < 8; j++)
            {
                if ((crc & 0x8000) == 0x8000)
                    crc = (ushort)(crc << 1 ^ Polynomial);
                else
                    crc <<= 1;
            }
        }

        return (ushort)(crc & 0xFFFF);
    }
    public static ushort ComputeChecksum(in string value, Encoding? encoding = null)
    {
        encoding ??= Encoding.UTF8;

        Span<char> chars = stackalloc char[value.Length];

        if (!value.TryCopyTo(chars))
            throw new InvalidOperationException("Can't copy string to chars array");

        int length = encoding.GetByteCount(chars);
        Span<byte> bytes = stackalloc byte[length];

        if (encoding.GetBytes(chars, bytes) != length)
            throw new InvalidOperationException("Count of writed bytes not equals calculated length");

        return ComputeChecksum(bytes);
    }
}