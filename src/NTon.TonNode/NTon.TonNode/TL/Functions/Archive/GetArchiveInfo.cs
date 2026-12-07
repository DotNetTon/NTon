using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.getArchiveInfo masterchain_seqno:int = tonNode.ArchiveInfo")]
public record GetArchiveInfo : TLSchema<GetArchiveInfo>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("masterchain_seqno")]
    public int MasterchainSeqNo { get; init; }

    /// <inheritdoc/>
    public GetArchiveInfo() { }

    /// <inheritdoc/>
    public GetArchiveInfo(ref TLReader reader) => MasterchainSeqNo = reader.ReadInt32();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(MasterchainSeqNo);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetArchiveInfo(ref reader);
}