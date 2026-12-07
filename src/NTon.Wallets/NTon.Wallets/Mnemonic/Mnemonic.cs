using System.Security.Cryptography;
using System.Text;
using NTon.Crypto.Ed25519;

namespace NTon.Wallets;

public class Mnemonic : IDisposable
{
    public const string Salt = "TON default seed";
    public const int Iterations = 100000;
    public const int KeyLength = 32;
    public const int WordsCount = 24;
    public IReadOnlyList<string> Words { get; }
    public Ed25519KeyPair KeyPair { get; }

    private static readonly byte[] SaltBytes = Encoding.ASCII.GetBytes(Salt);
    private readonly string[] _words;
    private bool _isDisposed;
    
    /// <summary>
    /// Initializes a new instance of the Mnemonic class (TON) with random words.
    /// </summary>
    public Mnemonic()
    {
        _words = BIP39.GetRandomList(WordsCount);
        Words = _words.AsReadOnly();
        KeyPair = GenerateKeyPair(_words);
    }

    /// <summary>
    /// Initializes a new instance of the Mnemonic class (TON) with specified words.
    /// </summary>
    /// <param name="words">An array of mnemonic words.</param>
    /// <exception cref="ArgumentException">Thrown when the provided mnemonic is invalid.</exception>
    public Mnemonic(ReadOnlySpan<string> words)
    {
        if (words.Length != WordsCount)
            throw new ArgumentException($"Must contain {WordsCount} {nameof(BIP39)} words.", nameof(words));

        for (int i = 0; i < WordsCount; i++)
        {
            if (!BIP39.Words.Contains(words[i]))
                throw new ArgumentException($"Invalid mnemonic phrase word '{words[i]}'.", nameof(words));
        }

        _words = [..words];
        Words = _words.AsReadOnly();
        KeyPair = GenerateKeyPair(words);
    }
    private static Ed25519KeyPair GenerateKeyPair(ReadOnlySpan<string> mnemonic)
    {
        string mnemonicPhrase = string.Join(" ", mnemonic);
        Span<byte> entropy = stackalloc byte[HMACSHA512.HashSizeInBytes];
        Span<byte> keyBytes = stackalloc byte[mnemonicPhrase.Length];
        Span<byte> privateKey = stackalloc byte[KeyLength];

        try
        {
            Encoding.ASCII.GetBytes(mnemonicPhrase, keyBytes);
            HMACSHA512.HashData(keyBytes, [], entropy);
            Rfc2898DeriveBytes.Pbkdf2(
                entropy,
                SaltBytes,
                privateKey,
                Iterations,
                HashAlgorithmName.SHA512
            );

            return new(privateKey);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(entropy);
            CryptographicOperations.ZeroMemory(keyBytes);
            CryptographicOperations.ZeroMemory(privateKey);
        }
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _words.AsSpan().Clear();
            KeyPair.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}