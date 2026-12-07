using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.TLB;

namespace NTon.TonNode.TLB.Blocks;

[TLBSchema("top_block_descr#d5 " +
    "proof_for:BlockIdExt " +
    "signatures:(Maybe ^BlockSignatures) " +
    "len:(## 8) { len >= 1 } { len <= 8 } " +
    "chain:(ProofChain len) " +
    "= TopBlockDescr"
)]
public record BlockDescription : TLBSchema, IDeserializableTLBSchema<BlockDescription>
{
    public const byte OpCode = 0xD5;

    [JsonPropertyName("proof_for")]
    public required BlockIdExt ProofFor { get; init; }

    [JsonPropertyName("signatures")]
    public BlockSignatures? Signatures { get; init; }

    [JsonPropertyName("len")]
    public byte Length
    {
        get;
        private init
        {
            if (value is < 1 or > 8)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Length),
                    value,
                    "Must be between 1 and 8."
                );
            }

            field = value;
        }
    }

    [JsonPropertyName("chain")]
    public required ProofChain Chain
    {
        get;
        init
        {
            Length = (byte)value.Length;
            field = value;
        }
    } = null!;

    /// <inheritdoc/>
    public BlockDescription() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockDescription(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        ProofFor = new(ref slice);
        Signatures = slice.LoadMaybeRef<BlockSignatures>();
        Length = slice.LoadUInt8();
        Chain = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(ProofFor);
        builder.StoreMaybeRef(Signatures);
        builder.StoreUInt8(Length);
        builder.StoreSchema(Chain);
    }
    public static BlockDescription Deserialize(ref CellSlice slice) => new(ref slice);
}