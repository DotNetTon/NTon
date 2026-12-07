using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// Exposes a blockchain configuration.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config"/>
public interface IBlockchainConfig
{
    /// <summary>ConfigParam 0.</summary>
    ConfigAddress ConfigAddress { get; }

    /// <summary>ConfigParam 1.</summary>
    ElectorAddress ElectorAddress { get; }

    /// <summary>ConfigParam 2.</summary>
    MinterAddress MinterAddress { get; }

    /// <summary>ConfigParam 3.</summary>
    FeeCollectorAddress FeeCollectorAddress { get; }

    /// <summary>ConfigParam 4.</summary>
    DNSRootAddress DnsRootAddress { get; }

    /// <summary>ConfigParam 5.</summary>
    BurningConfig BurningConfig { get; }

    /// <summary>ConfigParam 6.</summary>
    MintPrice MintPrice { get; }

    /// <summary>ConfigParam 7.</summary>
    ExtraVolumes ExtraVolumes { get; }

    /// <summary>ConfigParam 8.</summary>
    GlobalVersion GlobalVersion { get; }

    /// <summary>ConfigParam 9.</summary>
    MandatoryParams MandatoryParams { get; }

    /// <summary>ConfigParam 10.</summary>
    CriticalParams CriticalParams { get; }

    /// <summary>ConfigParam 11.</summary>
    ConfigVotingSetup ConfigVotingSetup { get; }

    /// <summary>ConfigParam 12.</summary>
    Workchains Workchains { get; }

    /// <summary>ConfigParam 13.</summary>
    ComplaintPricing ComplaintPricing { get; }

    /// <summary>ConfigParam 14.</summary>
    BlockCreateFees BlockCreateFees { get; }

    /// <summary>ConfigParam 15.</summary>
    Elections Elections { get; }

    /// <summary>ConfigParam 16.</summary>
    ValidatorsLimits ValidatorsLimits { get; }

    /// <summary>ConfigParam 17.</summary>
    StakeLimits StakeLimits { get; }

    /// <summary>ConfigParam 18.</summary>
    ConfigStoragePrices ConfigStoragePrices { get; }

    /// <summary>ConfigParam 19.</summary>
    GlobalId GlobalId { get; }

    /// <summary>ConfigParam 20.</summary>
    ConfigMcGasPrices ConfigMcGasPrices { get; }

    /// <summary>ConfigParam 21.</summary>
    ConfigGasPrices ConfigGasPrices { get; }

    /// <summary>ConfigParam 22.</summary>
    ConfigMcBlockLimits ConfigMcBlockLimits { get; }

    /// <summary>ConfigParam 23.</summary>
    ConfigBlockLimits ConfigBlockLimits { get; }

    /// <summary>ConfigParam 24.</summary>
    ConfigMcFwdPrices ConfigMcFwdPrices { get; }

    /// <summary>ConfigParam 25.</summary>
    ConfigFwdPrices ConfigFwdPrices { get; }

    /// <summary>ConfigParam 28.</summary>
    ConfigCatchain ConfigCatchain { get; }

    /// <summary>ConfigParam 29.</summary>
    ConfigConsensus ConfigConsensus { get; }

    /// <summary>ConfigParam 30.</summary>
    ConfigSimplex ConfigSimplex { get; }

    /// <summary>ConfigParam 31.</summary>
    FundamentalSmcAddr FundamentalSmcAddr { get; }

    /// <summary>ConfigParam 32.</summary>
    PrevValidators PrevValidators { get; }

    /// <summary>ConfigParam 33.</summary>
    PrevTempValidators PrevTempValidators { get; }

    /// <summary>ConfigParam 34.</summary>
    CurrentValidators CurrentValidators { get; }

    /// <summary>ConfigParam 35.</summary>
    CurrentTempValidators CurrentTempValidators { get; }

    /// <summary>ConfigParam 36.</summary>
    NextValidators NextValidators { get; }

    /// <summary>ConfigParam 37.</summary>
    NextTempValidators NextTempValidators { get; }

    /// <summary>ConfigParam 40.</summary>
    ConfigMisbehaviourPunishment ConfigMisbehaviourPunishment { get; }

    /// <summary>ConfigParam 43.</summary>
    ConfigSizeLimits ConfigSizeLimits { get; }

    /// <summary>ConfigParam 44.</summary>
    SuspendedAddressList SuspendedAddressList { get; }

    /// <summary>ConfigParam 45.</summary>
    PrecompiledContracts PrecompiledContracts { get; }

    /// <summary>ConfigParam 71.</summary>
    ETHBridge EthereumBridge { get; }

    /// <summary>ConfigParam 72.</summary>
    BNBBridge BinanceSmartChainBridge { get; }

    /// <summary>ConfigParam 73.</summary>
    PolygonBridge PolygonBridge { get; }

    /// <summary>ConfigParam 79.</summary>
    ETHJettonBridgeParams ETHJettonBridgeParams { get; }

    /// <summary>ConfigParam 81.</summary>
    BNBJettonBridgeParams BNBJettonBridgeParams { get; }

    /// <summary>ConfigParam 82.</summary>
    PolygonJettonBridgeParams PolygonJettonBridgeParams { get; }
    ITLBSchema GetParam(int configId);
    T GetParam<T>()
        where T : IConfigParam;
}