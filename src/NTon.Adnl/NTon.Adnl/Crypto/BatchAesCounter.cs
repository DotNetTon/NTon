using System.Buffers;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;

namespace NTon.Adnl.Crypto;

public static class BatchAesCounter
{
    public static void TransformWithSharedKey(
        Span<byte> data,
        ReadOnlySpan<byte> sharedKey,
        ReadOnlySpan<byte> checksum
    )
    {
        byte[] key = new byte[AesCounter.KeySize];
        Span<byte> counter = stackalloc byte[AesCounter.IvSize];

        sharedKey[..16].CopyTo(key);
        checksum.Slice(16, 16).CopyTo(key.AsSpan(16));
        checksum[..4].CopyTo(counter);
        sharedKey.Slice(20, 12).CopyTo(counter[4..]);

        InternalTransform(data, key, counter);
    }
    public static void Transform(Span<byte> data, ReadOnlySpan<byte> key, ReadOnlySpan<byte> iv)
    {
        if (key.Length != AesCounter.KeySize)
            throw new ArgumentException($"Bytes have size {key.Length}. Needed {AesCounter.KeySize})", nameof(key));

        if (iv.Length != AesCounter.IvSize)
            throw new ArgumentException($"Bytes have size {iv.Length}. Needed {AesCounter.IvSize})", nameof(iv));

        Span<byte> counter = stackalloc byte[AesCounter.IvSize];
        iv.CopyTo(counter);

        InternalTransform(data, key.ToArray(), counter);
    }
    public static void InternalTransform(Span<byte> data, byte[] key, Span<byte> counter)
    {
        using var aes = System.Security.Cryptography.Aes.Create();
        aes.Key = key;
        aes.Mode = CipherMode.ECB;
        aes.Padding = PaddingMode.None;

        int keyStreamSize = (data.Length + AesCounter.IvSize - 1) & ~(AesCounter.IvSize - 1);
        byte[] buffer = ArrayPool<byte>.Shared.Rent(keyStreamSize);
        Span<byte> keyStream = buffer.AsSpan(0, keyStreamSize);

        try
        {
            int i = 0;

            while (i < keyStream.Length)
            {
                Span<byte> block = keyStream.Slice(i, AesCounter.IvSize);

                i += AesCounter.IvSize;
                counter.CopyTo(block);
                IncrementCounter(counter);
            }

            aes.EncryptEcb(keyStream, keyStream, PaddingMode.None);
            XorWithSimd(data, keyStream);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(keyStream);
            CryptographicOperations.ZeroMemory(counter);
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
    private static void IncrementCounter(Span<byte> counter)
    {
        for (int i = AesCounter.IvSize - 1; i >= 0; i--)
        {
            if (++counter[i] != 0)
                break;
        }
    }
    private static unsafe void XorWithSimd(Span<byte> data, ReadOnlySpan<byte> keyStream)
    {
        int i = 0;
        int length = Math.Min(data.Length, keyStream.Length);

        // AVX512 - 64 bytes
        if (Avx512F.IsSupported && length >= 64)
        {
            fixed (byte* dataPtr = data)
            fixed (byte* keyStreamPtr = keyStream)
            {
                while (i + 64 <= length)
                {
                    Vector512<byte> dataVec = Avx512F.LoadVector512(dataPtr + i);
                    Vector512<byte> keyVec = Avx512F.LoadVector512(keyStreamPtr + i);
                    Vector512<byte> result = Avx512F.Xor(dataVec, keyVec);

                    Avx512F.Store(dataPtr + i, result);
                    i += 64;
                }
            }
        }

        // AVX2 - 32 bytes
        if (Avx2.IsSupported && length >= 32)
        {
            fixed (byte* dataPtr = data)
            fixed (byte* keyStreamPtr = keyStream)
            {
                while (i + 32 <= length)
                {
                    Vector256<byte> dataVec = Avx.LoadVector256(dataPtr + i);
                    Vector256<byte> keyVec = Avx.LoadVector256(keyStreamPtr + i);
                    Vector256<byte> result = Avx2.Xor(dataVec, keyVec);

                    Avx.Store(dataPtr + i, result);
                    i += 32;
                }
            }
        }

        // SSE2 - 16 bytes
        if (Sse2.IsSupported && i + 16 <= length)
        {
            fixed (byte* dataPtr = data)
            fixed (byte* keyStreamPtr = keyStream)
            {
                while (i + 16 <= length)
                {
                    Vector128<byte> dataVec = Sse2.LoadVector128(dataPtr + i);
                    Vector128<byte> keyVec = Sse2.LoadVector128(keyStreamPtr + i);
                    Vector128<byte> result = Sse2.Xor(dataVec, keyVec);

                    Sse2.Store(dataPtr + i, result);
                    i += 16;
                }
            }
        }

        int vectorSize = Vector<byte>.Count;

        if (vectorSize > 1 && i + vectorSize <= length)
        {
            while (i + vectorSize <= length)
            {
                Vector<byte> dataVec = new(data.Slice(i, vectorSize));
                Vector<byte> keyVec = new(keyStream.Slice(i, vectorSize));
                Vector<byte> result = Vector.Xor(dataVec, keyVec);

                result.CopyTo(data.Slice(i, vectorSize));
                i += vectorSize;
            }
        }

        for (; i < length; i++)
            data[i] ^= keyStream[i];
    }
}