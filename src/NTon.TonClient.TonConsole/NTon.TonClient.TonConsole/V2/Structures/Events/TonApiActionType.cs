using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<TonApiActionType>))]
public enum TonApiActionType
{
    Unknown,
    TonTransfer,
    ExtraCurrencyTransfer,
    JettonTransfer,
    JettonBurn,
    JettonMint,
    NftItemTransfer,
    ContractDeploy,
    Subscribe,
    UnSubscribe,
    AuctionBid,
    NftPurchase,
    DepositStake,
    WithdrawStake,
    WithdrawStakeRequest,
    JettonSwap,
    SmartContractExec,
    ElectionsRecoverStake,
    ElectionsDepositStake,
    DomainRenew,
    InscriptionTransfer,
    InscriptionMint
}