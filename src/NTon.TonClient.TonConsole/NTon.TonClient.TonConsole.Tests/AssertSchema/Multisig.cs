using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void Multisig(Multisig schema)
    {
        Assert.Equal(Address, schema.Address);
        Assert.Equal(1U, schema.SeqNo);
        Assert.Equal(1073741824, schema.Threshold);
        Assert.Single(schema.Signers);
        Assert.Equal(Address, schema.Signers[0]);
        Assert.Single(schema.Proposers);
        Assert.Equal(Address, schema.Proposers[0]);
        Assert.Single(schema.Orders);
        MultisigOrder(schema.Orders[0]);
    }
    public static void MultisigOrder(MultisigOrder schema)
    {
        Assert.Equal(Address, schema.Address);
        Assert.Equal(1U, schema.OrderSeqNo);
        Assert.Equal(1073741824, schema.Threshold);
        Assert.False(schema.SentForExecution);
        Assert.Single(schema.Signers);
        Assert.Equal(Address, schema.Signers[0]);
        Assert.Equal(1073741824, schema.ApprovalsNum);
        Assert.Equal(1073741824U, schema.ExpirationDate);
        Assert.Equal(1073741824U, schema.CreationDate);
        Assert.Single(schema.SignedBy);
        Assert.Equal(Address, schema.SignedBy[0]);
        Risk(schema.Risk);
    }
    public static void Risk(Risk schema)
    {
        Assert.True(schema.TransferAllRemainingBalance);
        Assert.Equal(new Grams(500), schema.Ton);
        Assert.Single(schema.Jettons);
        JettonQuantity(schema.Jettons[0]);
        Assert.Single(schema.Nfts);
        NftItem(schema.Nfts[0]);
    }
}