using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Transactions;
using NTon.TL;
using NTon.TLB.Cells.Bag;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.transactionList " +
    "ids:(vector tonNode.blockIdExt) " +
    "transactions:bytes " +
    "= liteServer.TransactionList"
)]
public record TransactionList : TLSchema<TransactionList>, ILiteServerResponse
{
    public required IReadOnlyList<TonNodeBlockIdExt> Ids { get; init; }
    public required ReadOnlyMemory<Transaction> Transactions { get; init; }

    /// <inheritdoc/>
    public TransactionList() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public TransactionList(ref TLReader reader)
    {
        Ids = reader.ReadSchemas<TonNodeBlockIdExt>().AsReadOnly();

        ReadOnlySpan<byte> bytes = reader.ReadTLArray();
        Transaction[] transactions;

        if (bytes.Length > 0)
        {
            BoC boc = new(bytes);
            transactions = new Transaction[boc.RootCells.Count];

            for (int i = 0; i < boc.RootCells.Count; i++)
                transactions[i] = boc.RootCells[i].Load<Transaction>();
        }
        else
        {
            transactions = [];
        }

        Transactions = transactions;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TransactionList(ref reader);
}