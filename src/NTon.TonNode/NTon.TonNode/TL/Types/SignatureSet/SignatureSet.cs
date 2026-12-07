using System.Text.Json.Serialization;
using NTon.Base.TLB.Crypto;
using NTon.TL;
using NTon.TonNode.SignatureSet;

namespace NTon.TonNode.TL;

public abstract record SignatureSet<T> : TLSchema<T>, ITLSignatureSet
    where T : SignatureSet<T>
{
    [JsonPropertyName("cc_seqno")]
    public uint CatchainSeqNo { get; init; }

    [JsonPropertyName("validator_set_hash")]
    public uint ValidatorSetHash { get; init; }

    [JsonPropertyName("signatures")]
    public required IReadOnlyList<BlockSignature> Signatures { get; init; }
    IReadOnlyList<ICryptoSignaturePair> ISignatureSet.Signatures => Signatures;

    /// <inheritdoc/>
    protected SignatureSet() { }

#pragma warning disable IDE0060 // Remove unused parameter
    /// <inheritdoc/>
    protected SignatureSet(ref TLReader reader) : base(ref reader) { }
#pragma warning restore IDE0060 // Remove unused parameter
}