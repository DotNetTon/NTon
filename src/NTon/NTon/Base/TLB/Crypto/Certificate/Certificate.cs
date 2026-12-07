using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Crypto;

[TLBSchema("certificate#4 temp_key:SigPubKey valid_since:uint32 valid_until:uint32 = Certificate")]
public record Certificate : TLBSchema, IDeserializableTLBSchema<Certificate>
{
    internal const byte OpCode = 0x4;

    [JsonPropertyName("temp_key")]
    public required SigPubKey TempKey { get; init; }

    [JsonPropertyName("valid_since")]
    public uint ValidSince { get; init; }

    [JsonPropertyName("valid_until")]
    public uint ValidUntil { get; init; }

    /// <inheritdoc/>
    public Certificate() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public Certificate(ref CellSlice slice) : base(ref slice)
    {
        TempKey = new(ref slice);
        ValidSince = slice.LoadUInt32();
        ValidUntil = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 68 + TempKey.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(TempKey);
        builder.StoreUInt32(ValidSince);
        builder.StoreUInt32(ValidUntil);
    }
    public static Certificate Deserialize(ref CellSlice slice) => new(ref slice);
}