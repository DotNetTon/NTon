using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TonNode.SignatureSet;

namespace NTon.TonNode.Consensus.TL;

[TLSchema("consensus.dataToSign session_id:int256 data:bytes = consensus.DataToSign")]
public record DataToSign :
    TLSchema<DataToSign>,
    ISlimSerializableTLSchema<DataToSign, ISignatureSetSimplex>,
    IDeserializableTLSchema
{
    public static int PayloadSize => 84;

    [JsonPropertyName("session_id")]
    public Hash SessionId { get; init; } = Hash.Zero;

    [JsonPropertyName("data")]
    public ByteArray Data { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public DataToSign() { }

    /// <inheritdoc/>
    public DataToSign(ref TLReader reader)
    {
        SessionId = new(ref reader);
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + SessionId.GetPayloadSize(false) + Data.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(SessionId, false);
        writer.WriteSchema(Data, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DataToSign(ref reader);
    public static void Serialize(ISignatureSetSimplex signatureSet, ref TLWriter writer)
    {
        writer.Write(OpCode);
        writer.WriteSchema(signatureSet.SessionId, false);
        TLWriter innerWriter = writer.TLArrayAsWriter(44); // length of FinalizeVote or NotarizeVote structure

        // write FinalizeVote or NotarizeVote structure
        innerWriter.Write(signatureSet.Final ? FinalizeVote.OpCode : NotarizeVote.OpCode);

        // write CandidateId structure - parameter of FinalizeVote or NotarizeVote structure
        innerWriter.Write(CandidateId.OpCode);
        innerWriter.Write(signatureSet.Slot);
        innerWriter.WriteSchema(signatureSet.GetCandidateHash(), false);
        innerWriter.EndWrite();
    }
}