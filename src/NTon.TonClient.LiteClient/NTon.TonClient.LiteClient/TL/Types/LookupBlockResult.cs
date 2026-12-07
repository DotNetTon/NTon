using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.lookupBlockResult " +
    "id:tonNode.blockIdExt " +
    "mode:# " +
    "mc_block_id:tonNode.blockIdExt " +
    "client_mc_state_proof:bytes " +
    "mc_block_proof:bytes " +
    "shard_links:(vector liteServer.shardBlockLink) " +
    "header:bytes " +
    "prev_header:bytes " +
    "= liteServer.LookupBlockResult"
)]
public record LookupBlockResult : TLSchema<LookupBlockResult>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public LookupBlockMode Mode { get; init; }
    public required TonNodeBlockIdExt McBlockId { get; init; }
    public required MerkleBlockProof? ClientMcStateProof { get; init; }
    public MerkleShardStateProof? McBlockProof { get; init; }
    public required IReadOnlyList<ShardBlockLink> ShardLinks { get; init; }
    public required MerkleBlockProof Header { get; init; }
    public MerkleBlockProof? PrevHeader { get; init; }

    /// <inheritdoc/>
    public LookupBlockResult() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public LookupBlockResult(ref TLReader reader)
    {
        Id = new(ref reader);
        Mode = (LookupBlockMode)reader.ReadInt32();
        McBlockId = new(ref reader);

        ReadOnlySpan<byte> bytes = reader.ReadTLArray();

        if (bytes.Length > 0)
            ClientMcStateProof = new(Cell.FromBoC(bytes));

        bytes = reader.ReadTLArray();

        if (bytes.Length > 0)
            McBlockProof = new(Cell.FromBoC(bytes));

        ShardLinks = reader.ReadSchemas<ShardBlockLink>().AsReadOnly();
        Header = new(Cell.FromBoC(reader.ReadTLArray()));

        bytes = reader.ReadTLArray();

        if (bytes.Length > 0)
            PrevHeader = new(Cell.FromBoC(bytes));
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            4 +
            McBlockId.GetPayloadSize(false) +
            /*TLArray.GetSize(ClientMcStateProof.Length) +
            TLArray.GetSize(McBlockProof.Length) +*/
            ITLSchema.GetPayloadSize(ShardLinks, false)/* +
            TLArray.GetSize(Header.Length) +
            TLArray.GetSize(PrevHeader.Length)*/;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write((uint)Mode);
        writer.WriteSchema(McBlockId, false);
        /*.AllocateBytes(ClientMcStateProof)
        .AllocateBytes(McBlockProof)*/
        writer.WriteSchemas(ShardLinks, false);
        /*.AllocateBytes(Header)
        .AllocateBytes(PrevHeader)*/
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new LookupBlockResult(ref reader);
}