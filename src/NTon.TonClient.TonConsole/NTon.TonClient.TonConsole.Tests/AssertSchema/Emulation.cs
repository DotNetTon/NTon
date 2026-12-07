using NTon.Base.TLB.Messages;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void DecodedMessage(DecodedMessage schema)
    {
        AccountAddress(schema.Destination);
        Assert.Equal("v3R2", schema.DestinationWalletVersion);
        ExtInMsgDecoded(schema.ExtInMsgDecoded);
    }
    public static void ExtInMsgDecoded(ExtInMsgDecoded? schema)
    {
        Assert.NotNull(schema);
        DecodedWalletV3(schema.Value.WalletV3);
        DecodedWalletV4(schema.Value.WalletV4);
        DecodedWalletV5(schema.Value.WalletV5);
        DecodedWalletHighloadV2(schema.Value.WalletHighloadV2);
    }
    public static void DecodedWalletV3(DecodedWalletV3? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(1U, schema.Value.SubWalletId);
        Assert.Equal(1U, schema.Value.ValidUntil);
        Assert.Equal(1U, schema.Value.SeqNo);
        Assert.Single(schema.Value.RawMessages);
        DecodedRawMessage(schema.Value.RawMessages[0]);
    }
    public static void DecodedWalletV4(DecodedWalletV4? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(1U, schema.Value.SubWalletId);
        Assert.Equal(1U, schema.Value.ValidUntil);
        Assert.Equal(1U, schema.Value.SeqNo);
        Assert.Equal(1U, schema.Value.OpCode);
        Assert.Single(schema.Value.RawMessages);
        DecodedRawMessage(schema.Value.RawMessages[0]);
    }
    public static void DecodedWalletV5(DecodedWalletV5? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(1U, schema.Value.ValidUntil);
        Assert.Single(schema.Value.RawMessages);
        DecodedRawMessage(schema.Value.RawMessages[0]);
    }
    public static void DecodedWalletHighloadV2(DecodedWalletHighloadV2? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(1U, schema.Value.SubWalletId);
        Assert.Equal(34254528475294857UL, schema.Value.BoundedQueryId);
        Assert.Single(schema.Value.RawMessages);
        DecodedRawMessage(schema.Value.RawMessages[0]);
    }
    public static void DecodedRawMessage(DecodedRawMessage schema)
    {
        RawMessage(schema.Message);
        Assert.Equal(MessageMode.IgnoreAnyErrors, schema.Mode);
    }
    public static void RawMessage(RawMessage schema)
    {
        Assert.Equal(Boc, schema.Boc);
        Assert.Equal("nft_transfer", schema.DecodedOpCodeName);
        Assert.Equal(0xDEADBEAF, schema.OpCode);
        Assert.NotNull(schema.DecodedBody);
        AssertDecodedBody(schema.DecodedBody);
    }
}