using NTon.TLB.Cells;
using NTon.TonClient.TonConsole.V2;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void BlockRaw(IBlockIdExt? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new TonApiBlockIdExt
        {
            Workchain = Workchain.Masterchain,
            SeqNo = 30699640,
            Shard = 1L << 63,
            RootHash = EventId,
            FileHash = EventId
        }, schema);
    }
    public static void InitStateRaw(TonApiZeroStateIdExt schema)
    {
        Assert.Equal(new TonApiZeroStateIdExt
        {
            Workchain = Workchain.Masterchain,
            RootHash = EventId,
            FileHash = EventId
        }, schema);
    }
    public static void MasterchainInfo(TonApiMasterchainInfo schema)
    {
        BlockRaw(schema.Last);
        Assert.Equal(EventId, schema.StateRootHash);
        InitStateRaw(schema.Init);
    }
    public static void MasterchainInfoExt(TonApiMasterchainInfoExt schema)
    {
        Assert.Equal(MasterchainInfoExtMode.None, schema.Mode);
        Assert.Equal(257, schema.Version);
        Assert.Equal(7, schema.Capabilities);
        BlockRaw(schema.Last);
        Assert.Equal(1740328373, schema.LastUtime);
        Assert.Equal(1740328373, schema.Now);
        Assert.Equal(EventId, schema.StateRootHash);
        InitStateRaw(schema.Init);
    }
    public static void BlockchainBlockState(BlockchainBlockState schema)
    {
        BlockRaw(schema.Id);
        Assert.Equal(EventId, schema.RootHash);
        Assert.Equal(EventId, schema.FileHash);
        Assert.True(schema.Data.RootCells[0].Equals(Cell.Empty));
    }
    public static void BlockchainBlockHeader(TonApiBlockHeader schema)
    {
        BlockRaw(schema.Id);
        Assert.Equal(BlockHeaderMode.Mode1, schema.Mode);
        Assert.True(schema.HeaderProof.RootCells[0].Equals(Cell.Empty));
    }
    public static void RawAccountState(RawAccountState schema)
    {
        BlockRaw(schema.Id);
        BlockRaw(schema.ShardBlock);
        Assert.True(schema.Proof.RootCells[0].Equals(Cell.Empty));
        Assert.True(schema.ShardProof.RootCells[0].Equals(Cell.Empty));
        Assert.NotNull(schema.State);
        Assert.True(schema.State.RootCells[0].Equals(Cell.Empty));
    }
    public static void ShardInfo(TonApiShardInfo schema)
    {
        BlockRaw(schema.Id);
        BlockRaw(schema.ShardBlock);
        Assert.True(schema.ShardProof.RootCells[0].Equals(Cell.Empty));
        Assert.True(schema.ShardDescr.RootCells[0].Equals(Cell.Empty));
    }
    public static void ShardsInfo(TonApiShardsInfo schema)
    {
        BlockRaw(schema.Id);
        Assert.True(schema.Proof.RootCells[0].Equals(Cell.Empty));
        Assert.True(schema.Data.RootCells[0].Equals(Cell.Empty));
    }
    public static void AccountTransactions(TonApiAccountTransactions schema)
    {
        Assert.Single(schema.Ids);
        BlockRaw(schema.Ids[0]);
        Assert.True(schema.Transactions.RootCells[0].Equals(Cell.Empty));
    }
    public static void ListBlockTransactions(TonApiBlockTransaction schema)
    {
        BlockRaw(schema.Id);
        Assert.Equal(100U, schema.ReqCount);
        Assert.True(schema.Incomplete);
        Assert.True(schema.Proof.RootCells[0].Equals(Cell.Empty));
        Assert.Single(schema.Ids);
    }
    public static void TransactionId(TonApiTransactionId schema)
    {
        Assert.Equal(ListBlockTransactionsMode.Account, schema.Mode);
        Assert.Equal(Address, schema.Account);
        Assert.Equal(9007199254740991UL, schema.Lt);
        Assert.Equal(EventId, schema.Hash);
    }
    public static void BlockProof(TonApiBlockProof schema)
    {
        Assert.True(schema.Complete);
        BlockRaw(schema.From);
        BlockRaw(schema.To);
        Assert.Single(schema.Steps);
        BlockProofBlockLinkBack(schema.Steps[0].BlockLinkBack);
        BlockProofBlockLinkForward(schema.Steps[0].BlockLinkForward);
    }
    public static void BlockProofBlockLinkBack(TonApiBlockProof.BlockLinkBack schema)
    {
        Assert.False(schema.ToKeyBlock);
        BlockRaw(schema.From);
        BlockRaw(schema.To);
        Assert.True(schema.DestProof.RootCells[0].Equals(Cell.Empty));
        Assert.True(schema.Proof.RootCells[0].Equals(Cell.Empty));
        Assert.True(schema.StateProof.RootCells[0].Equals(Cell.Empty));
    }
    public static void BlockProofBlockLinkForward(TonApiBlockProof.BlockLinkForward schema)
    {
        Assert.False(schema.ToKeyBlock);
        BlockRaw(schema.From);
        BlockRaw(schema.To);
        Assert.True(schema.DestProof.RootCells[0].Equals(Cell.Empty));
        Assert.True(schema.ConfigProof.RootCells[0].Equals(Cell.Empty));
        Assert.Equal(1073741824U, schema.Signatures.ValidatorSetHash);
        Assert.Equal(1073741824U, schema.Signatures.CatchainSeqNo);
        Assert.Single(schema.Signatures.Signatures);
        Assert.Equal(EventId, schema.Signatures.Signatures[0].NodeIdShort);
        Assert.Equal(Signature, schema.Signatures.Signatures[0].Signature);
    }
    public static void ConfigAll(TonApiConfigAll schema)
    {
        BlockRaw(schema.Id);
        Assert.Equal(ConfigInfoMode.None, schema.Mode);
        Assert.True(schema.StateProof.RootCells[0].Equals(Cell.Empty));
        Assert.True(schema.ConfigProof.RootCells[0].Equals(Cell.Empty));
    }
    public static void ShardBlockProof(TonApiShardBlockProof schema)
    {
        BlockRaw(schema.MasterchainId);
        Assert.Single(schema.Links);
        Assert.True(schema.Links[0].Proof.RootCells[0].Equals(Cell.Empty));
        BlockRaw(schema.Links[0].Id);
    }
    public static void OutMsgQueueSizes(TonApiOutMsgQueueSizes schema)
    {
        Assert.Equal(1, schema.ExtMsgQueueSizeLimit);
        Assert.Single(schema.Shards);
        Assert.Equal(100, schema.Shards[0].Size);
        BlockRaw(schema.Shards[0].Id);
    }
}