using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.accountState " +
    "id:tonNode.blockIdExt " +
    "shardblk:tonNode.blockIdExt " +
    "shard_proof:bytes " +
    "proof:bytes " +
    "state:bytes " +
    "= liteServer.AccountState"
)]
public record AccountState : TLSchema<AccountState>, ILiteServerResponse
{
    /// <summary>
    /// The block ID, as of which the account data returned.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }

    /// <summary>
    /// The shard block ID, as of which the account data returned.
    /// </summary>
    public required TonNodeBlockIdExt ShardBlock { get; init; }
    public MerkleShardProof? ShardProof { get; init; }
    public required MerkleShardProof Proof { get; init; }
    public required Account Account { get; init; }

    /// <inheritdoc/>
    public AccountState() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AccountState(ref TLReader reader)
    {
        Id = new(ref reader);
        ShardBlock = new(ref reader);

        ReadOnlySpan<byte> bytes = reader.ReadTLArray();

        if (bytes.Length > 0)
            ShardProof = new(new BoC(bytes));

        Proof = new(new BoC(reader.ReadTLArray()));
        Account = Account.None;

        bytes = reader.ReadTLArray();

        if (bytes.Length > 0)
            Account = Cell.FromBoC(bytes).Load<Account>();
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public ShardAccount GetShardAccount()
    {
        if (
            Account is not AccountExist { Addr: MsgAddressStd address } ||
            !Proof.ShardStateProof.Data.ShardAccounts.TryGetValue(address.Address, out ShardAccount? shardAccount)
        )
        {
            return new() { Account = Account };
        }

        return shardAccount with { Account = Account };
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AccountState(ref reader);
}