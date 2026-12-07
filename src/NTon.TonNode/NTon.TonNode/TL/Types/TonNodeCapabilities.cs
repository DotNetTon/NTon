using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema(0xF5BF60C0, "tonNode.capabilities#f5bf60c0 " +
    "version_major:int " +
    "version_minor:int " +
    "flags:# " +
    "= tonNode.Capabilities"
)]
public record TonNodeCapabilities : TLSchema<TonNodeCapabilities>, IDeserializableTLSchema
{
    [JsonPropertyName("version_major")]
    public int VersionMajor { get; init; }

    [JsonPropertyName("version_minor")]
    public int VersionMinor { get; init; }

    [JsonPropertyName("flags")]
    public uint Flags { get; init; }

    /// <inheritdoc/>
    public TonNodeCapabilities() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public TonNodeCapabilities(ref TLReader reader)
    {
        VersionMajor = reader.ReadInt32();
        VersionMinor = reader.ReadInt32();
        Flags = reader.ReadUInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 12;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(VersionMajor);
        writer.Write(VersionMinor);
        writer.Write(Flags);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TonNodeCapabilities(ref reader);
}