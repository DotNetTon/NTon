using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient.Tests.Queries;

public partial class QueriesTest
{
    [Fact]
    public Task ListBlockTransactionsExt()
    {
        return Task.WhenAll([
            ListBlockTransactionsExtNone(),
            ListBlockTransactionsExtWantProof(),
            ListBlockTransactionsExtReverseOrder(),
            ListBlockTransactionsExtAfter(),
            ListBlockTransactionsExtAll()
        ]);
    }
    private static async Task ListBlockTransactionsExtNone()
    {
        BlockTransactionsExt blockTransactions = await _client.ListBlockTransactionsExt(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsExtMode.None
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.Null(blockTransactions.Proof);
        Assert.Equal(2, blockTransactions.Transactions.Count);
    }
    private static async Task ListBlockTransactionsExtWantProof()
    {
        BlockTransactionsExt blockTransactions = await _client.ListBlockTransactionsExt(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsExtMode.WantProof
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.NotNull(blockTransactions.Proof);
    }
    private static async Task ListBlockTransactionsExtReverseOrder()
    {
        BlockTransactionsExt blockTransactions = await _client.ListBlockTransactionsExt(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsExtMode.ReverseOrder
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.Null(blockTransactions.Proof);

        Assert.Equal(Hash.FromBase64("Y6NjVqOHOS+DEN/9l83Ctf/oRRJVB7yupgsCIF9p2r8="), blockTransactions.Transactions[0].GetHash());
        Assert.Equal(Hash.FromBase64("UOK6A862WbNWLYqVtyFrPmiDhCNqIqtgtZ4b5Z6kQpI="), blockTransactions.Transactions[1].GetHash());
    }
    private static async Task ListBlockTransactionsExtAfter()
    {
        BlockTransactionsExt blockTransactions = await _client.ListBlockTransactionsExt(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsExtMode.After,
            After = new()
            {
                Account = Hash.FromBase64("QX6itjgSuVtegkH7Ao0Zt7IomY5c91HQOKEQaLwBbNs="),
                Lt = 47084698000001
            }
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.Null(blockTransactions.Proof);

        Assert.Equal(Hash.FromBase64("e8vvH1stsWzS/EFAEVLd51XM1eDLGPPeT3vF0Av3dqA="), blockTransactions.Transactions[0].GetHash());
        Assert.Equal(Hash.FromBase64("dNZPkoHSYbBj8cOtHfujO8hj2bRtXCDQLLrckDYE0x8="), blockTransactions.Transactions[1].GetHash());
    }
    private static async Task ListBlockTransactionsExtAll()
    {
        BlockTransactionsExt blockTransactions = await _client.ListBlockTransactionsExt(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode =
                ListBlockTransactionsExtMode.After |
                ListBlockTransactionsExtMode.ReverseOrder |
                ListBlockTransactionsExtMode.WantProof,
            After = new()
            {
                Account = Hash.FromBase64("UOK6A862WbNWLYqVtyFrPmiDhCNqIqtgtZ4b5Z6kQpI="),
                Lt = 47084698000001
            }
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.NotNull(blockTransactions.Proof);
        Assert.Equal(2, blockTransactions.Transactions.Count);
    }
}