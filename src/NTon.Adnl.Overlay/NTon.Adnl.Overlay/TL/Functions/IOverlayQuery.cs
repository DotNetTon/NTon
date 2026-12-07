using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

public interface IOverlayQuery : IOverlayTLSchema, IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;

    /// <summary>
    /// The hash of the <see cref="PubOverlay"/> object.
    /// </summary>
    [JsonPropertyName("overlay")]
    Hash Overlay { get; }

    /// <summary>
    /// The data of this query.
    /// </summary>
    [JsonPropertyName("data")]
    ITLSchema Data { get; init; }
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == OverlayQuery.OpCode)
            return new OverlayQuery(ref reader);

        if (opCode == OverlayQueryWithExtra.OpCode)
            return new OverlayQueryWithExtra(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                OverlayMessage.OpCode,
                OverlayQueryWithExtra.OpCode
            ],
            opCode,
            ref reader
        );
    }
}