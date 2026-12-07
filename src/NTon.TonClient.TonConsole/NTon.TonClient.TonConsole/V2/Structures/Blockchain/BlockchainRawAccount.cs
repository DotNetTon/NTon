using System.Text.Json.Serialization;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.VarInteger;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The low-level information about an account.
/// </summary>
/// <remarks>Schema name: #/components/schemas/BlockchainRawAccount</remarks>
public readonly record struct BlockchainRawAccount
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("balance")]
    public Grams Balance { get; init; }

    /// <summary>
    /// The <see cref="StateInit.Code"/> of account.
    /// </summary>
    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("code")]
    public ByteArray Code { get; init; }

    /// <summary>
    /// The <see cref="StateInit.Data"/> of account.
    /// </summary>
    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("data")]
    public ByteArray Data { get; init; }

    /// <inheritdoc cref="ExtraCurrencyCollection"/>
    [JsonPropertyName("extra_balance")]
    public Dictionary<uint, VarUInt32>? ExtraBalance { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("frozen_hash")]
    public Hash? FrozenHash { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("last_transaction_hash")]
    public Hash? LastTransactionHash { get; init; }

    [JsonPropertyName("last_transaction_lt")]
    public ulong LastTransactionLt { get; init; }

    [JsonPropertyName("libraries")]
    public IReadOnlyList<TonApiLibrary>? Libraries { get; init; }

    [JsonPropertyName("status")]
    public TonApiAccountStatus Status { get; init; }

    [JsonPropertyName("storage")]
    public AccountStorageInfo Storage { get; init; }
    public Account ToNativeAccount()
    {
        if (Status == TonApiAccountStatus.Nonexist)
            return Account.None;

        return new AccountExist
        {
            Addr = new MsgAddressStd(Address),
            Storage = new()
            {
                Balance = GetCurrencyCollection(),
                State = Status switch
                {
                    TonApiAccountStatus.Frozen => new AccountFrozen
                    {
                        StateHash = FrozenHash!,
                    },
                    TonApiAccountStatus.Active => new AccountActive
                    {
                        StateInit = new()
                        {
                            Code = Cell.FromBoC(Code.Span),
                            Data = Cell.FromBoC(Data.Span)
                        }
                    },
                    TonApiAccountStatus.Uninit => AccountUninit.Instance,
                    _ => throw new NotImplementedException(Status.ToString())
                },
                LastTransactionLt = LastTransactionLt
            },
            StorageStat = new()
            {
                DuePayment = Storage.DuePayment,
                LastPaid = Storage.LastPaid,
                Used = new()
                {
                    Bits = Storage.UsedBits,
                    Cells = Storage.UsedCells
                },
                StorageExtra = null!
            }
        };
    }
    private CurrencyCollection GetCurrencyCollection()
    {
        CurrencyCollection currencyCollection = new() { Grams = Balance };

        if (ExtraBalance is not null)
        {
            foreach (KeyValuePair<uint, VarUInt32> row in ExtraBalance)
                currencyCollection.Other.Add(row.Key, row.Value);
        }

        return currencyCollection;
    }
}