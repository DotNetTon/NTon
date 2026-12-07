namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The structure used to configure the stateless retry feature.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STATELESS_RETRY_CONFIG.html"/>
public unsafe struct QuicStatelessRetryConfig
{
    /// <summary>
    /// The AEAD algorithm used for protecting the retry token.
    /// </summary>
    public QuicAeadAlgorithm Algorithm;

    /// <summary>
    /// The interval to rotate the retry key.
    /// 30,000ms is the default.
    /// A token is valid for twice this interval.
    /// Zero is not allowed.
    /// </summary>
    public uint RotationMs;

    /// <summary>
    /// The length in bytes pointed to by <see cref="Secret"/>.
    /// Must match the key length of the chosen <see cref="Algorithm"/>.
    /// </summary>
    public uint SecretLength;

    /// <summary>
    /// A non-NULL pointer to a buffer containing <see cref="SecretLength"/> bytes of randomness.
    /// Used to generate the keys protecting the retry token.
    /// </summary>
    public byte* Secret;
}