using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

public interface IOverlayMessage : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;

    /// <summary>
    /// The hash of the <see cref="Base.TL.Keys.PubOverlay"/> object.
    /// </summary>
    [JsonPropertyName("overlay")]
    Hash Overlay { get; }

    /// <summary>
    /// The data of this message.
    /// </summary>
    [JsonPropertyName("data")]
    ITLSchema Data { get; init; }
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == OverlayMessage.OpCode)
            return new OverlayMessage(ref reader);

        if (opCode == OverlayMessageWithExtra.OpCode)
            return new OverlayMessageWithExtra(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                OverlayQuery.OpCode,
                OverlayMessageWithExtra.OpCode
            ],
            opCode,
            ref reader
        );
    }
}