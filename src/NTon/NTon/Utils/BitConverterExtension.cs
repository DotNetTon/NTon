using System.Text;
using NTon.Utils;

namespace NTon;

public static class BitConverterExtension
{
    public static void ShowBytes(this ReadOnlyMemory<byte> bytes, bool base64 = false)
        => ShowBytes(bytes.ToArray(), base64);
    public static void ShowBytes(this Span<byte> bytes, bool base64 = false)
        => ShowBytes(bytes.ToArray(), base64);
    public static void ShowBytes(this ReadOnlySpan<byte> bytes, bool base64 = false)
        => ShowBytes(bytes.ToArray(), base64);
    public static void ShowBytes(this ArraySegment<byte> bytes, bool base64 = false)
        => ShowBytes(bytes.ToArray(), base64);
    public static void ShowBytes(this byte[] bytes, bool base64 = false)
    {
        if (base64)
            Console.WriteLine(Convert.ToBase64String(bytes));
        else
            Console.WriteLine(Convert.ToHexString(bytes));
    }
    public static void ShowBits(this ReadOnlyMemory<byte> bytes, bool addBrackets = true)
        => ShowBits(bytes.ToArray(), addBrackets);
    public static void ShowBits(this Span<byte> bytes, bool addBrackets = true)
        => ShowBits(bytes.ToArray(), addBrackets);
    public static void ShowBits(this ReadOnlySpan<byte> bytes, bool addBrackets = true)
        => ShowBits(bytes.ToArray(), addBrackets);
    public static void ShowBits(this ArraySegment<byte> bytes, bool addBrackets = true)
        => ShowBits(bytes.ToArray(), addBrackets);
    public static void ShowBits(this byte[] bytes, bool addBrackets = true)
    {
        StringBuilder sb = new();

        for (int i = 0; i < bytes.Length; i++)
        {
            if (addBrackets)
                sb.Append('[');

            string value = Convert.ToString(bytes[i], 2);

            for (int q = value.Length; q < BitsHelper.BitsInByte; q++)
                sb.Append('0');

            sb.Append(value);

            if (addBrackets)
                sb.Append(']');
        }

        Console.WriteLine(sb.ToString());
    }
}