using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter indicates the network version and additional capabilities supported by the validators.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-8-network-version"/>
[TLBSchema("capabilities#c4 version:uint32 capabilities:uint64 = GlobalVersion")]
[TLBSchema("_ GlobalVersion = ConfigParam 8")]
public record GlobalVersion : TLBSchema, IConfigParam, IDeserializableTLBSchema<GlobalVersion>
{
    internal const byte OpCode = 0xC4;
    public static int Key => 8;

    /// <summary>
    /// This field specifies the version.
    /// </summary>
    [JsonPropertyName("version")]
    public uint Version { get; init; }

    /// <summary>
    /// This field is a set of flags that are used to indicate the presence or absence of certain features or capabilities.
    /// </summary>
    [JsonPropertyName("capabilities")]
    public ulong Capabilities { get; init; }

    /// <inheritdoc/>
    public GlobalVersion() { }

    /// <inheritdoc/>
    public GlobalVersion(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        Version = slice.LoadUInt32();
        Capabilities = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 96;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt32(Version);
        builder.StoreUInt64(Capabilities);
    }
    public static GlobalVersion Deserialize(ref CellSlice slice) => new(ref slice);
}