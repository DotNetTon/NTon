using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using Org.BouncyCastle.Math.EC.Rfc7748;
using Ed25519Core = Org.BouncyCastle.Math.EC.Rfc8032.Ed25519;

namespace NTon.Crypto.Ed25519;

/// <summary>
/// Represents an ED25519 key pair.
/// </summary>
public class Ed25519KeyPair : IDisposable
{
    public const int KeySize = 32;

    /// <summary>
    /// The public key of this key pair.
    /// </summary>
    public ReadOnlyMemory<byte> PublicKey { get; }

    /// <summary>
    /// The public key of this key pair.
    /// </summary>
    public ReadOnlyMemory<byte> PrivateKey { get; }

    private static readonly BigInteger P = BigInteger.Parse(
        "7FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFED",
        NumberStyles.HexNumber
    );
    private static readonly BigInteger PPlusOne = P + 1;
    private static readonly BigInteger Exponent = P - 2;
    private readonly Ed25519Core.PublicPoint _publicKeyPoint;
    private readonly byte[] _privateKey;
    private readonly byte[] _x25519PrivateKey;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the class with a random key pair.
    /// </summary>
    public Ed25519KeyPair() : this(RandomNumberGenerator.GetBytes(KeySize)) { }

    /// <summary>
    /// Initializes a new instance of the class with a specified private key.
    /// </summary>
    /// <param name="privateKey">The private key.</param>
    /// <exception cref="InvalidOperationException"/>
    public Ed25519KeyPair(ReadOnlySpan<byte> privateKey)
    {
        if (privateKey.Length != KeySize)
        {
            throw new ArgumentException(
                $"Must have {KeySize} bytes. Was {privateKey.Length} bytes.",
                nameof(privateKey)
            );
        }

        byte[] publicKey = new byte[KeySize];

        Ed25519Core.PublicPoint publicKeyPoint = Ed25519Core.GeneratePublicKey(privateKey);
        Ed25519Core.EncodePublicPoint(publicKeyPoint, publicKey);

        PublicKey = publicKey;
        PrivateKey = _privateKey = [.. privateKey];
        _publicKeyPoint = publicKeyPoint;
        _x25519PrivateKey = Ed25519PrivateKeyToX25519(privateKey);
    }

    /// <inheritdoc cref="Sign(ReadOnlySpan{byte}, Span{byte})"/>
    /// <returns>The signature.</returns>
    public Ed25519Signature Sign(ReadOnlySpan<byte> data)
    {
        byte[] signature = new byte[Ed25519Signature.BytesSize];
        Sign(data, signature);

        return new(signature, false);
    }

    /// <summary>
    /// Signs data using the private key of this key pair.
    /// </summary>
    /// <param name="data">The data to sign.</param>
    /// <param name="destination">The buffer to receive signature bytes.</param>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="InvalidOperationException"/>
    public void Sign(ReadOnlySpan<byte> data, Span<byte> destination)
        => Ed25519Core.Sign(PrivateKey.Span, PublicKey.Span, data, destination);

    /// <inheritdoc cref="VerifySign(ReadOnlySpan{byte}, Ed25519Signature)"/>
    public bool VerifySign(ReadOnlySpan<byte> data, ReadOnlySpan<byte> signature)
        => VerifySign(_publicKeyPoint, data, signature);

    /// <summary>
    /// Verifies a signature of data using the public key of this key pair.
    /// </summary>
    /// <inheritdoc cref="VerifySign(ReadOnlySpan{byte}, ReadOnlySpan{byte}, ReadOnlySpan{byte})"/>
    public bool VerifySign(ReadOnlySpan<byte> data, Ed25519Signature signature)
        => VerifySign(_publicKeyPoint, data, signature.AsSpan());

    /// <inheritdoc cref="VerifySign(ReadOnlySpan{byte}, ReadOnlySpan{byte}, ReadOnlySpan{byte})"/>
    public static bool VerifySign(
        ReadOnlySpan<byte> publicKey,
        ReadOnlySpan<byte> data,
        Ed25519Signature signature
    ) => VerifySign(publicKey, data, signature.AsSpan());

    /// <inheritdoc cref="VerifySign(Ed25519Core.PublicPoint, ReadOnlySpan{byte}, ReadOnlySpan{byte})"/>
    /// <inheritdoc cref="GetPublicPoint(ReadOnlySpan{byte})"/>
    public static bool VerifySign(
        ReadOnlySpan<byte> publicKey,
        ReadOnlySpan<byte> data,
        ReadOnlySpan<byte> signature
    ) => VerifySign(GetPublicPoint(publicKey), data, signature);

    /// <inheritdoc cref="VerifySign(Ed25519Core.PublicPoint, ReadOnlySpan{byte}, ReadOnlySpan{byte})"/>
    public static bool VerifySign(
        Ed25519Core.PublicPoint publicKeyPoint,
        ReadOnlySpan<byte> data,
        Ed25519Signature signature
    ) => VerifySign(publicKeyPoint, data, signature.AsSpan());

    /// <summary>
    /// Verifies a signature of data using a specified public key.
    /// </summary>
    /// <param name="publicKeyPoint">A public point created based on the signer's public key. (See <see cref="GetPublicPoint(ReadOnlySpan{byte})"/>).</param>
    /// <param name="data">The signed data.</param>
    /// <param name="signature">The signature of the data.</param>
    /// <returns><see cref="bool">true</see> if the signature is valid; otherwise <see cref="bool">false</see>.</returns>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="InvalidOperationException"/>
    public static bool VerifySign(
        Ed25519Core.PublicPoint publicKeyPoint,
        ReadOnlySpan<byte> data,
        ReadOnlySpan<byte> signature
    ) => Ed25519Core.Verify(signature, publicKeyPoint, data);

    /// <summary>
    /// Creates the public key point from the specified public key.
    /// </summary>
    /// <param name="publicKey">The public key.</param>
    /// <returns>The public key point.</returns>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="Ed25519Exception"/>
    public static Ed25519Core.PublicPoint GetPublicPoint(ReadOnlySpan<byte> publicKey)
    {
        Ed25519Core.PublicPoint publicKeyPoint = Ed25519Core.ValidatePublicKeyPartialExport(publicKey)
            ?? throw new Ed25519Exception($"Invalid public key '{Convert.ToBase64String(publicKey)}'.");

        return publicKeyPoint;
    }

    /// <inheritdoc cref="CalculateAgreement(ReadOnlySpan{byte}, Span{byte})"/>
    /// <returns>The shared secret key.</returns>
    public byte[] CalculateAgreement(ReadOnlySpan<byte> otherPublicKey)
    {
        byte[] sharedSecret = new byte[X25519.PointSize];
        CalculateAgreement(otherPublicKey, sharedSecret);

        return sharedSecret;
    }

    /// <summary>
    /// Calculates a shared secret key (agreement) between
    /// the public key of the remote party and the private key of this key pair.
    /// </summary>
    /// <param name="otherPublicKey">The ED25519 public key of the remote party.</param>
    /// <param name="destination">The buffer to receive the shared secret key.</param>
    /// <exception cref="Ed25519Exception"/>
    /// <exception cref="ArgumentException"/>
    public void CalculateAgreement(ReadOnlySpan<byte> otherPublicKey, Span<byte> destination)
    {
        if (otherPublicKey.Length != KeySize)
        {
            throw new ArgumentException(
                $"Must have {KeySize} bytes. Was {otherPublicKey.Length} bytes.",
                nameof(otherPublicKey)
            );
        }

        if (destination.Length != X25519.PointSize)
        {
            throw new ArgumentException(
                $"Must have {X25519.PointSize} bytes. Was {destination.Length} bytes.",
                nameof(destination)
            );
        }

        Span<byte> uPublic = stackalloc byte[KeySize];
        Ed25519PublicKeyToX25519(otherPublicKey, uPublic);

        if (!X25519.CalculateAgreement(_x25519PrivateKey, uPublic, destination))
            throw new Ed25519Exception("Can't calculate shared secret.");
    }

    /// <summary>
    /// Derives a deterministic child private key from the private key of this key pair using HKDF-SHA256.
    /// </summary>
    /// <param name="deriveInfo">
    /// Context information used as the HKDF 'info' parameter. 
    /// This should be unique for each derived key (e.g., user ID, purpose, or domain separator). 
    /// Different info values produce different, cryptographically independent keys.
    /// </param>
    /// <returns>A 32-byte derived private key suitable for Ed25519.</returns>
    public byte[] DerivePrivateKey(Span<byte> deriveInfo)
    {
        byte[] derivedKey = new byte[KeySize];

        HKDF.DeriveKey(
            HashAlgorithmName.SHA256,
            PrivateKey.Span,
            derivedKey,
            default,
            deriveInfo
        );

        return derivedKey;
    }

    /// <summary>
    /// Converts a ED25519 private key to a X25519 private key.
    /// </summary>
    /// <param name="privateKey">The ED25519 private key.</param>
    /// <returns>The X25519 private key.</returns>
    private static byte[] Ed25519PrivateKeyToX25519(ReadOnlySpan<byte> privateKey)
    {
        Span<byte> hash = stackalloc byte[SHA512.HashSizeInBytes];
        SHA512.HashData(privateKey, hash);

        hash[0] &= 248;
        hash[^1] &= 127;
        hash[^1] |= 64;

        return [.. hash[..KeySize]];
    }

    /// <summary>
    /// Converts a ED25519 public key to a X25519 public key.
    /// </summary>
    /// <param name="publicKey">The ED25519 public key.</param>
    /// <param name="destination">The buffer to receive the X25519 public key.</param>
    /// <exception cref="Ed25519Exception"/>
    private static void Ed25519PublicKeyToX25519(ReadOnlySpan<byte> publicKey, Span<byte> destination)
    {
        Span<byte> yBytes = stackalloc byte[KeySize];
        publicKey.CopyTo(yBytes);
        yBytes[31] &= 0x7F;

        BigInteger y = new(yBytes, true);
        BigInteger yPlus1 = (y + BigInteger.One) % P;
        BigInteger oneMinusY = (PPlusOne - y) % P;
        BigInteger inv = BigInteger.ModPow(oneMinusY, Exponent, P);
        BigInteger u = yPlus1 * inv % P;

        if (!u.TryWriteBytes(destination, out _, true))
        {
            throw new Ed25519Exception(
                $"Can't write U to destination array. U = {Convert.ToHexString(u.ToByteArray())}."
            );
        }
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            if (disposing)
            {
                CryptographicOperations.ZeroMemory(_privateKey);
                CryptographicOperations.ZeroMemory(_x25519PrivateKey);
            }
        }
    }
}