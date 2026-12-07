using System.Security.Cryptography;

namespace NTon.Adnl.Crypto;

public class AesCounter : IDisposable
{
    public const int KeySize = 32;
    public const int IvSize = 16;

    private readonly Aes _aes;
    private readonly byte[] _counter;
    private readonly byte[] _remainingCounter = new byte[IvSize];
    private int _remainingCounterIndex = IvSize;
    private bool _isDisposed = false;
    public AesCounter(ReadOnlyMemory<byte> key, ReadOnlyMemory<byte> iv) : this(key.ToArray(), iv.ToArray()) { }
    public AesCounter(ReadOnlySpan<byte> key, ReadOnlySpan<byte> iv) : this(key.ToArray(), iv.ToArray()) { }
    public AesCounter(byte[] key, byte[] iv)
    {
        if (key.Length != KeySize)
            throw new ArgumentException($"Bytes have size {key.Length}. Needed {KeySize})", nameof(key));

        if (iv.Length != IvSize)
            throw new ArgumentException($"Bytes have size {iv.Length}. Needed {IvSize})", nameof(iv));

        _aes = Aes.Create();
        _aes.Key = key;
        _aes.Mode = CipherMode.ECB;
        _aes.Padding = PaddingMode.None;
        _counter = iv;
    }
    public static AesCounter CreateFromSharedKey(ReadOnlySpan<byte> sharedKey, ReadOnlySpan<byte> checksum)
    {
        byte[] key = new byte[KeySize];
        byte[] iv = new byte[IvSize];

        sharedKey[..16].CopyTo(key);
        checksum.Slice(16, 16).CopyTo(key.AsSpan(16));
        checksum[..4].CopyTo(iv);
        sharedKey.Slice(20, 12).CopyTo(iv.AsSpan(4));

        return new(key, iv);
    }
    public void Transform(Span<byte> bytes)
    {
        for (int i = 0; i < bytes.Length; i++)
        {
            if (_remainingCounterIndex == IvSize)
            {
                EncryptCounter();
                IncrementCounter();
                _remainingCounterIndex = 0;
            }

            bytes[i] = (byte)(bytes[i] ^ _remainingCounter[_remainingCounterIndex++]);
        }
    }
    private void EncryptCounter() => _aes.EncryptEcb(_counter, _remainingCounter, PaddingMode.None);
    private void IncrementCounter()
    {
        for (int i = IvSize - 1; i >= 0; i--)
        {
            if (_counter[i] == 255)
            {
                _counter[i] = 0;
            }
            else
            {
                _counter[i]++;

                break;
            }
        }
    }
    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        _aes.Dispose();
        GC.SuppressFinalize(this);
    }
}