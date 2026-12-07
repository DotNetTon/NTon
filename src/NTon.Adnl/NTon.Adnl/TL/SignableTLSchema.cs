using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.TL;

/// <summary>
/// Represents a signable TL schema.
/// </summary>
/// <inheritdoc cref="TLSchema{TSelf}"/>
public abstract record SignableTLSchema<TSelf> : TLSchema<TSelf>, ISignableTLSchema
    where TSelf : SignableTLSchema<TSelf>
{
    [JsonPropertyName("id")]
    public virtual required IPublicKey Id { get; init; }

    [JsonPropertyName("signature")]
    public Ed25519Signature Signature { get => _signature; init => _signature = value; }

    private readonly Lock _syncRoot = new();
    private Ed25519Signature _signature = Ed25519Signature.Empty;

    /// <inheritdoc/>
    protected SignableTLSchema() { }

    /// <inheritdoc/>
    protected SignableTLSchema(SignableTLSchema<TSelf> original) : base(original)
    {
        _syncRoot = new();
        _signature = original.Signature;
        Id = original.Id;
    }

#pragma warning disable IDE0060 // Remove unused parameter
    /// <inheritdoc/>
    protected SignableTLSchema(ref TLReader reader) { }
#pragma warning restore IDE0060 // Remove unused parameter

    public virtual void Sign(Ed25519KeyPair keyPair) => Sign(keyPair, this);
    public virtual bool VerifySign()
    {
        if (Id is not IPubCipherKey publicKey)
        {
            throw new Ed25519Exception(
                $"The property '{nameof(Id)}' of a schema '{GetType().Name}' has type {Id.GetType().Name}. " +
                $"Should be assigned by '{nameof(IPubCipherKey)}'."
            );
        }

        return VerifySign(publicKey, this);
    }

    /// <summary>
    /// Signs a signable TL schema with a specified key pair.
    /// </summary>
    /// <param name="keyPair">The key pair that will be used for signing.</param>
    /// <param name="schema">The schema that will be signed.</param>
    /// <inheritdoc cref="Ed25519KeyPair.Sign(ReadOnlySpan{byte})" path="/exception"/>
    private static void Sign(Ed25519KeyPair keyPair, SignableTLSchema<TSelf> schema)
    {
        lock (schema._syncRoot)
        {
            schema._signature = Ed25519Signature.Empty;

            int payloadSize = schema.GetPayloadSize(true);
            Span<byte> buffer = stackalloc byte[payloadSize];
            schema.ToBytes(buffer, true);
            schema._signature = keyPair.Sign(buffer);
        }
    }

    /// <inheritdoc cref="VerifySign(ReadOnlySpan{byte}, SignableTLSchema{TSelf})"/>
    /// <param name="publicKey">The public key.</param>
    private static bool VerifySign(IPubCipherKey publicKey, SignableTLSchema<TSelf> schema)
        => VerifySign(publicKey.AsSpan(), schema);

    /// <summary>
    /// Verifies a signature of a TL schema using a specified public key.
    /// </summary>
    /// <param name="publicKey">The public key bytes.</param>
    /// <param name="schema">The signable TL schema for which the signature will be verified.</param>
    /// <returns><see cref="bool">true</see> if the signature of the TL schema is valid; otherwise <see cref="bool">false</see>.</returns>
    /// <exception cref="Ed25519Exception"/>
    /// <inheritdoc cref="Ed25519KeyPair.VerifySign(ReadOnlySpan{byte}, Ed25519Signature)" path="/exception"/>
    private static bool VerifySign(ReadOnlySpan<byte> publicKey, SignableTLSchema<TSelf> schema)
    {
        lock (schema._syncRoot)
        {
            (Ed25519Signature originSignature, schema._signature) = (schema._signature, Ed25519Signature.Empty);

            if (originSignature.IsEmpty)
                throw new Ed25519Exception($"Schema '{schema.GetType().Name}' doesn't have a signature.");

            try
            {
                int payloadSize = schema.GetPayloadSize(true);
                Span<byte> buffer = stackalloc byte[payloadSize];
                schema.ToBytes(buffer, true);

                return Ed25519KeyPair.VerifySign(publicKey, buffer, originSignature);
            }
            finally
            {
                schema._signature = originSignature;
            }
        }
    }
}