using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient.Tests.Queries;

public partial class QueriesTest
{
    [Fact]
    public async Task ListBlockTransactions()
    {
        await ListBlockTransactionsNone();
        await ListBlockTransactionsLt();
        await ListBlockTransactionsAccount();
        await ListBlockTransactionsHash();
        await ListBlockTransactionsWantProof();
        await ListBlockTransactionsReverseOrder();
        await ListBlockTransactionsAfter();
        await ListBlockTransactionsAll();
    }
    private static async Task ListBlockTransactionsNone()
    {
        BlockTransactions blockTransactions = await _client.ListBlockTransactions(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsMode.None
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.Null(blockTransactions.Proof);

        for (int i = 0; i < blockTransactions.Ids.Count; i++)
        {
            TransactionId transactionId = blockTransactions.Ids[i];

            Assert.Equal(Hash.Zero, transactionId.Account);
            Assert.Equal(0, transactionId.Lt);
            Assert.Equal(Hash.Zero, transactionId.Hash);
        }
    }
    private static async Task ListBlockTransactionsAccount()
    {
        BlockTransactions blockTransactions = await _client.ListBlockTransactions(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsMode.Account
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.Null(blockTransactions.Proof);

        for (int i = 0; i < blockTransactions.Ids.Count; i++)
        {
            TransactionId transactionId = blockTransactions.Ids[i];

            Assert.Equal(0, transactionId.Lt);
            Assert.Equal(Hash.Zero, transactionId.Hash);
        }

        Assert.Equal(Hash.FromBase64("QX6itjgSuVtegkH7Ao0Zt7IomY5c91HQOKEQaLwBbNs="), blockTransactions.Ids[0].Account);
        Assert.Equal(Hash.FromBase64("Qhdl7MrR2UG3CRkKGinULmdvxHI9RgvtNJvgxh2fnIM="), blockTransactions.Ids[1].Account);
    }
    private static async Task ListBlockTransactionsLt()
    {
        BlockTransactions blockTransactions = await _client.ListBlockTransactions(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsMode.Lt
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.Null(blockTransactions.Proof);

        for (int i = 0; i < blockTransactions.Ids.Count; i++)
        {
            TransactionId transactionId = blockTransactions.Ids[i];

            Assert.Equal(Hash.Zero, transactionId.Account);
            Assert.Equal(Hash.Zero, transactionId.Hash);
        }

        Assert.Equal(47084698000001, blockTransactions.Ids[0].Lt);
        Assert.Equal(47084698000001, blockTransactions.Ids[1].Lt);
    }
    private static async Task ListBlockTransactionsHash()
    {
        BlockTransactions blockTransactions = await _client.ListBlockTransactions(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsMode.Hash
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.Null(blockTransactions.Proof);

        for (int i = 0; i < blockTransactions.Ids.Count; i++)
        {
            TransactionId transactionId = blockTransactions.Ids[i];

            Assert.Equal(Hash.Zero, transactionId.Account);
            Assert.Equal(0, transactionId.Lt);
        }

        Assert.Equal(Hash.FromBase64("BvC7IpBDe7/OxbOmaVhsVAFZZWeIgPIg420GDUnvc8Q="), blockTransactions.Ids[0].Hash);
        Assert.Equal(Hash.FromBase64("e8vvH1stsWzS/EFAEVLd51XM1eDLGPPeT3vF0Av3dqA="), blockTransactions.Ids[1].Hash);
    }
    private static async Task ListBlockTransactionsWantProof()
    {
        BlockTransactions blockTransactions = await _client.ListBlockTransactions(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsMode.WantProof
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.NotNull(blockTransactions.Proof);
    }
    private static async Task ListBlockTransactionsReverseOrder()
    {
        BlockTransactions blockTransactions = await _client.ListBlockTransactions(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsMode.ReverseOrder | ListBlockTransactionsMode.Hash
        });

        Assert.Equal(TestBlock, blockTransactions.Id);
        Assert.Equal(2, blockTransactions.ReqCount);
        Assert.True(blockTransactions.Incomplete);
        Assert.Null(blockTransactions.Proof);

        Assert.Equal(Hash.FromBase64("Y6NjVqOHOS+DEN/9l83Ctf/oRRJVB7yupgsCIF9p2r8="), blockTransactions.Ids[0].Hash);
        Assert.Equal(Hash.FromBase64("UOK6A862WbNWLYqVtyFrPmiDhCNqIqtgtZ4b5Z6kQpI="), blockTransactions.Ids[1].Hash);
    }
    private static async Task ListBlockTransactionsAfter()
    {
        BlockTransactions blockTransactions = await _client.ListBlockTransactions(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode = ListBlockTransactionsMode.After | ListBlockTransactionsMode.Hash,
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

        Assert.Equal(Hash.FromBase64("e8vvH1stsWzS/EFAEVLd51XM1eDLGPPeT3vF0Av3dqA="), blockTransactions.Ids[0].Hash);
        Assert.Equal(Hash.FromBase64("dNZPkoHSYbBj8cOtHfujO8hj2bRtXCDQLLrckDYE0x8="), blockTransactions.Ids[1].Hash);
    }
    private static async Task ListBlockTransactionsAll()
    {
        BlockTransactions blockTransactions = await _client.ListBlockTransactions(new()
        {
            Id = TestBlock,
            Count = 2,
            Mode =
                ListBlockTransactionsMode.Account |
                ListBlockTransactionsMode.Lt |
                ListBlockTransactionsMode.Hash |
                ListBlockTransactionsMode.After |
                ListBlockTransactionsMode.ReverseOrder |
                ListBlockTransactionsMode.WantProof,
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

        for (int i = 0; i < blockTransactions.Ids.Count; i++)
        {
            TransactionId transactionId = blockTransactions.Ids[i];

            Assert.NotEqual(Hash.Zero, transactionId.Account);
            Assert.NotEqual(0, transactionId.Lt);
            Assert.NotEqual(Hash.Zero, transactionId.Hash);
        }
    }
}