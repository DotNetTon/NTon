using NTon.Base.TLB.Transactions;
using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient;

/// <summary>
/// Инструмент для загрузки транзакций на указанном адресе.
/// Загруженные транзакции будут добавляться в <see cref="Transactions">список транзакций</see>,
/// начиная с <see cref="LastTransaction">последней</see> включительно и
/// заканчивая самой первой (старой) транзакцией включительно.
/// Транзакции загружаются поэтапно с помощью метода <see cref="LoadNext"/>.
/// </summary>
public class TransactionsLoader
{
    public ILiteClient Client { get; }

    /// <summary>
    /// The address.
    /// </summary>
    public IAddress Address { get; }

    /// <summary>
    /// The last (newest) transaction on the address.
    /// </summary>
    public TransactionIdent LastTransaction { get; }

    /// <summary>
    /// Loaded transactions.
    /// </summary>
    public IReadOnlyList<Transaction> Transactions { get; }

    /// <summary>
    /// A value that determines whether there are any transactions that have not yet been loaded.
    /// </summary>
    public bool HasTransactions => _firstLoad || _hasTxs;

    private readonly AccountId _accountId;
    private readonly List<Transaction> _transactions = new(64);
    private TransactionIdent _lastTx;
    private bool _firstLoad = true;
    private bool _hasTxs = true;
    public TransactionsLoader(ILiteClient client, AccountId accountId, TransactionIdent lastTransaction)
    {
        Client = client;
        Address = accountId;
        LastTransaction = lastTransaction;
        Transactions = _transactions.AsReadOnly();
        _accountId = accountId;
        _lastTx = lastTransaction;
    }
    public TransactionsLoader(ILiteClient client, IAddress address, TransactionIdent lastTransaction)
        : this(client, new AccountId(address), lastTransaction) { }

    /// <summary>
    /// Loads next transactions.
    /// <para>
    /// За один раз будет загружено максимальное количество транзакций, который клиент передаст за один запрос.
    /// </para>
    /// </summary>
    /// <returns>A value that determines whether the following transactions have been loaded.</returns>
    public async Task<bool> LoadNext(CancellationToken cancellationToken = default)
    {
        if (!_hasTxs)
            return false;

        TransactionList response = await Client.GetTransactions(new()
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = _lastTx.Hash,
            Lt = _lastTx.Lt
        }, cancellationToken: cancellationToken);
        int count = response.Transactions.Length;

        if (count == 0)
        {
            _hasTxs = false;

            return false;
        }

        if (_firstLoad)
        {
            _transactions.AddRange(response.Transactions.Span);
            _firstLoad = false;
        }
        else
        {
            if (count == 1)
                throw new Exception("The TON client does not return older transactions.");

            _transactions.AddRange(response.Transactions[1..].Span);
        }

        Transaction lastTx = response.Transactions.Span[count - 1];

        _hasTxs = lastTx.PrevTransactionHash != Hash.Zero;

        if (_hasTxs)
            _lastTx = lastTx.Ident;

        return true;
    }

    /// <summary>
    /// Загрузить все транзакции на аккаунте.
    /// </summary>
    /// <returns></returns>
    public async Task LoadAll(CancellationToken cancellationToken = default)
    {
        if (_hasTxs)
            while (await LoadNext(cancellationToken).ConfigureAwait(false)) ;
    }
}