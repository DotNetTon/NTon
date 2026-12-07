using NTon.TonClient.TonCenter.V2;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonCenter.Tests;

public static partial class AssertSchema
{
    public static void BlockRaw(IBlockIdExt? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new TonNodeBlockIdExt
        {
            Workchain = Workchain.Masterchain,
            SeqNo = 30699640,
            Shard = 1L << 63,
            RootHash = EventId,
            FileHash = EventId
        }, schema);
    }
    public static void InitStateRaw(ZeroStateIdExt schema)
    {
        Assert.Equal(new ZeroStateIdExt
        {
            Workchain = Workchain.Masterchain,
            RootHash = EventId,
            FileHash = EventId
        }, schema);
    }
    public static void MasterchainInfo(TonCenterMasterchainInfo schema)
    {
        BlockRaw(schema.Last);
        Assert.Equal(EventId, schema.StateRootHash);
        InitStateRaw(schema.Init);
    }

    public static void BlockSignatures(TonCenterBlockSignatures schema)
    {
        BlockRaw(schema.Id);
        Assert.Single(schema.Signatures);
        Assert.Equal(EventId, schema.Signatures[0].NodeIdShort);
        Assert.Equal(Signature, schema.Signatures[0].Signature);
        Assert.Equal(EventId, schema.SessionId);
        Assert.Equal(123, schema.Slot);
        Assert.Equal(Boc.Span, schema.Candidate.Span);
    }
    public static void LastTransactionId(TransactionIdent schema)
    {
        Assert.Equal(123456789U, schema.Lt);
        Assert.Equal(EventId, schema.Hash);
    }
}