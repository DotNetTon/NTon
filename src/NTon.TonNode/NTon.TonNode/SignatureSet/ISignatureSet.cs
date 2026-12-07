using System.Text.Json.Serialization;
using NTon.Base.TLB.Crypto;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.SignatureSet;

public interface ISignatureSet
{
    [JsonPropertyName("catchain_seqno")]
    uint CatchainSeqNo { get; }

    [JsonPropertyName("validator_set_hash")]
    uint ValidatorSetHash { get; }

    [JsonPropertyName("signatures")]
    IReadOnlyList<ICryptoSignaturePair> Signatures { get; }

    [JsonIgnore]
    int DataToSignSize => throw new NotImplementedException(
        $"Default implementation of '{nameof(ISignatureSet)}.{nameof(DataToSignSize)}' is not supported."
    );
    void SerializeDataToSign(IBlockIdExt blockIdExt, ref TLWriter writer) => throw new NotImplementedException(
        $"Default implementation of '{nameof(ISignatureSet)}.{nameof(SerializeDataToSign)}' is not supported."
    );
}