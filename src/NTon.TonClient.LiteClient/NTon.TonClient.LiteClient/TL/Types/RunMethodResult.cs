using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Stack;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.runMethodResult " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "shardblk:tonNode.blockIdExt " +
    "shard_proof:mode.0?bytes " +
    "proof:mode.0?bytes " +
    "state_proof:mode.1?bytes " +
    "init_c7:mode.3?bytes " +
    "lib_extras:mode.4?bytes " +
    "exit_code:int " +
    "result:mode.2?bytes " +
    "= liteServer.RunMethodResult"
)]
public record RunMethodResult : TLSchema<RunMethodResult>, ILiteServerResponse
{
    public RunMethodMode Mode { get; init; }
    public required TonNodeBlockIdExt Id { get; init; }
    public required TonNodeBlockIdExt ShardBlock { get; init; }
    public required MerkleShardProof? ShardProof { get; init; }
    public MerkleBlockProof? Proof { get; init; }
    public MerkleProof<Account>? StateProof { get; init; }
    public VmValueTuple? InitC7 { get; init; }
    public ByteArray LibExtras { get; init; } = ByteArray.Empty;
    public int ExitCode { get; init; }
    public VmStack? Result { get; init; }

    /// <inheritdoc/>
    public RunMethodResult() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public RunMethodResult(ref TLReader reader)
    {
        Mode = (RunMethodMode)reader.ReadUInt32();
        Id = new(ref reader);
        ShardBlock = new(ref reader);

        if ((Mode & RunMethodMode.ShardProof) != 0)
        {
            ShardProof = new(new BoC(reader.ReadTLArray()));
            Proof = new(Cell.FromBoC(reader.ReadTLArray()));
        }

        if ((Mode & RunMethodMode.StateProof) != 0)
            StateProof = new(Cell.FromBoC(reader.ReadTLArray()));

        if ((Mode & RunMethodMode.InitC7) != 0)
            InitC7 = (VmValueTuple)Cell.FromBoC(reader.ReadTLArray()).Load<IVmStackValue>();

        if ((Mode & RunMethodMode.LibExtras) != 0)
            LibExtras = new(ref reader);
        else
            LibExtras = ByteArray.Empty;

        ExitCode = reader.ReadInt32();

        if ((Mode & RunMethodMode.Result) != 0)
        {
            ReadOnlySpan<byte> bytes = reader.ReadTLArray();

            if (bytes.Length > 0)
                Result = Cell.FromBoC(bytes).Load<VmStack>();
        }
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new RunMethodResult(ref reader);
}