using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("!merkle_proof#03 {X:Type} virtual_hash:bits256 depth:uint16 virtual_root:^X = MERKLE_PROOF X")]
public record MerkleProof<T> : TLBSchema, IDeserializableTLBSchema<MerkleProof<T>>
    where T : IDeserializableTLBSchema<T>
{
    [JsonPropertyName("virtual_hash")]
    public Hash VirtualHash { get; init; } = Hash.Zero;

    [JsonPropertyName("depth")]
    public ushort Depth { get; init; }

    [JsonPropertyName("virtual_root")]
    public required T VirtualRoot { get; init; }

    /// <inheritdoc/>
    public MerkleProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MerkleProof(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode((byte)CellType.MerkleProof, slice.LoadUInt8(), ref slice);

        VirtualHash = new(ref slice);
        Depth = slice.LoadUInt16();
        VirtualRoot = slice.LoadRef<T>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(VirtualHash);
        builder.StoreUInt16(Depth);
        builder.StoreRefSchema(VirtualRoot);
    }
    public static MerkleProof<T> Deserialize(ref CellSlice slice) => new(ref slice);
}