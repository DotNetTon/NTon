using System.Security.Cryptography;

namespace NTon.Utils;

public static class QueryIdGenerator
{
    public static long GetInt64()
    {
        Span<byte> bytes = stackalloc byte[8];
        RandomNumberGenerator.Fill(bytes);

        return BitConverter.ToInt64(bytes);
    }
    public static ulong GetUInt64()
    {
        Span<byte> bytes = stackalloc byte[8];
        RandomNumberGenerator.Fill(bytes);

        return BitConverter.ToUInt64(bytes);
    }
}