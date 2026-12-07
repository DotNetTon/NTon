using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.Crypto;

public class AdnlEd25519KeyPair : Ed25519KeyPair
{
    /// <inheritdoc cref="Ed25519KeyPair.PublicKey"/>
    public new PubED25519 PublicKey { get; }

    /// <inheritdoc cref="Ed25519KeyPair.PublicKey"/>
    public new PkED25519 PrivateKey { get; }

    /// <inheritdoc/>
    public AdnlEd25519KeyPair()
    {
        PublicKey = new() { Key = new(base.PublicKey) };
        PrivateKey = new() { Key = new(base.PrivateKey) };
    }

    /// <inheritdoc/>
    public AdnlEd25519KeyPair(ReadOnlySpan<byte> privateKey) : base(privateKey)
    {
        PublicKey = new() { Key = new(base.PublicKey) };
        PrivateKey = new() { Key = new(base.PrivateKey) };
    }
    public void TransformWithSharedKey(
        Span<byte> data,
        ReadOnlySpan<byte> otherPublicKey,
        ReadOnlySpan<byte> checksum
    )
    {
        Span<byte> sharedSecret = stackalloc byte[KeySize];
        CalculateAgreement(otherPublicKey, sharedSecret);

        BatchAesCounter.TransformWithSharedKey(data, sharedSecret, checksum);
    }
    public AesCounter CreateAesCounter(ReadOnlySpan<byte> otherPublicKey, ReadOnlySpan<byte> checksum)
    {
        Span<byte> sharedSecret = stackalloc byte[KeySize];
        CalculateAgreement(otherPublicKey, sharedSecret);

        return AesCounter.CreateFromSharedKey(sharedSecret, checksum);
    }
}