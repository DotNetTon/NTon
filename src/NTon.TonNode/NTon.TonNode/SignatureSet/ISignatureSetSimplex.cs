using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TonNode.Consensus.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.SignatureSet;

public interface ISignatureSetSimplex : ISignatureSet
{
    [JsonPropertyName("final")]
    bool Final { get; }

    [JsonPropertyName("session_id")]
    Hash SessionId { get; }

    [JsonPropertyName("slot")]
    int Slot { get; }

    [JsonPropertyName("candidate")]
    ICandidateHashData Candidate { get; }
    Hash GetCandidateHash();
    int ISignatureSet.DataToSignSize => DataToSign.PayloadSize;
    void ISignatureSet.SerializeDataToSign(IBlockIdExt blockIdExt, ref TLWriter writer)
    {
        if (!blockIdExt.Equals(Candidate.Block))
            throw new SignatureSetException("Candidate block ID mismatch.");

        DataToSign.Serialize(this, ref writer);
    }
}