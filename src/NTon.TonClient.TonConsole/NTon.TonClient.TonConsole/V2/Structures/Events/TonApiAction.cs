using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/Action</remarks>
public readonly record struct TonApiAction
{
    /// <inheritdoc cref="AuctionBidAction"/>
    public AuctionBidAction? AuctionBid { get; init; }

    /// <inheritdoc cref="ContractDeployAction"/>
    public ContractDeployAction? ContractDeploy { get; init; }

    /// <inheritdoc cref="DepositStakeAction"/>
    public DepositStakeAction? DepositStake { get; init; }

    /// <inheritdoc cref="DomainRenewAction"/>
    public DomainRenewAction? DomainRenew { get; init; }

    /// <inheritdoc cref="ElectionsDepositStakeAction"/>
    public ElectionsDepositStakeAction? ElectionsDepositStake { get; init; }

    /// <inheritdoc cref="ElectionsRecoverStakeAction"/>
    public ElectionsRecoverStakeAction? ElectionsRecoverStake { get; init; }

    /// <inheritdoc cref="ExtraCurrencyTransferAction"/>
    public ExtraCurrencyTransferAction? ExtraCurrencyTransfer { get; init; }

    /// <inheritdoc cref="InscriptionMintAction"/>
    public InscriptionMintAction? InscriptionMint { get; init; }

    /// <inheritdoc cref="InscriptionTransferAction"/>
    public InscriptionTransferAction? InscriptionTransfer { get; init; }

    /// <inheritdoc cref="JettonBurnAction"/>
    public JettonBurnAction? JettonBurn { get; init; }

    /// <inheritdoc cref="JettonMintAction"/>
    public JettonMintAction? JettonMint { get; init; }

    /// <inheritdoc cref="JettonSwapAction"/>
    public JettonSwapAction? JettonSwap { get; init; }

    /// <inheritdoc cref="JettonTransferAction"/>
    public JettonTransferAction? JettonTransfer { get; init; }

    /// <inheritdoc cref="NftItemTransferAction"/>
    public NftItemTransferAction? NftItemTransfer { get; init; }

    /// <inheritdoc cref="NftPurchaseAction"/>
    public NftPurchaseAction? NftPurchase { get; init; }

    /// <inheritdoc cref="SmartContractAction"/>
    public SmartContractAction? SmartContractExec { get; init; }

    /// <inheritdoc cref="SubscriptionAction"/>
    public SubscriptionAction? Subscribe { get; init; }

    /// <inheritdoc cref="TonTransferAction"/>
    public TonTransferAction? TonTransfer { get; init; }

    /// <inheritdoc cref="UnSubscriptionAction"/>
    public UnSubscriptionAction? UnSubscribe { get; init; }

    /// <inheritdoc cref="WithdrawStakeAction"/>
    public WithdrawStakeAction? WithdrawStake { get; init; }

    /// <inheritdoc cref="WithdrawStakeRequestAction"/>
    public WithdrawStakeRequestAction? WithdrawStakeRequest { get; init; }

    [JsonConverter(typeof(HexHashListConverter))]
    [JsonPropertyName("base_transactions")]
    public IReadOnlyList<Hash> BaseTransactions { get; init; }

    [JsonPropertyName("simple_preview")]
    public ActionSimplePreview SimplePreview { get; init; }

    [JsonPropertyName("status")]
    public TonApiActionStatus Status { get; init; }

    [JsonPropertyName("type")]
    public TonApiActionType Type { get; init; }
}