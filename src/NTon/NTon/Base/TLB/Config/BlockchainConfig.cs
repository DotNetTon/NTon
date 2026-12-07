using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBInt32 = NTon.Base.TLB.Integers.Int32;

namespace NTon.Base.TLB.Config;

/// <inheritdoc cref="IBlockchainConfig"/>
public class BlockchainConfig :
    HashMap<TLBInt32, Ref<Any>>,
    IBlockchainConfig,
    IDeserializableTLBSchema<BlockchainConfig>
{
    public ConfigAddress ConfigAddress
    {
        get => GetParamOrDefault(ConfigAddress.Default);
        init => SetParam(value);
    }
    public ElectorAddress ElectorAddress
    {
        get => GetParamOrDefault(ElectorAddress.Default);
        init => SetParam(value);
    }
    public MinterAddress MinterAddress
    {
        get => GetParamOrDefault<MinterAddress>(new(ConfigAddress.Hash));
        init => SetParam(value);
    }
    public FeeCollectorAddress FeeCollectorAddress
    {
        get => GetParamOrDefault<FeeCollectorAddress>(new(ElectorAddress.Hash));
        init => SetParam(value);
    }
    public DNSRootAddress DnsRootAddress { get => GetParam<DNSRootAddress>(); init => SetParam(value); }
    public BurningConfig BurningConfig
    {
        get => GetParamOrDefault(BurningConfig.Default);
        init => SetParam(value);
    }
    public MintPrice MintPrice { get => GetParam<MintPrice>(); init => SetParam(value); }
    public ExtraVolumes ExtraVolumes { get => GetParam<ExtraVolumes>(); init => SetParam(value); }
    public GlobalVersion GlobalVersion { get => GetParam<GlobalVersion>(); init => SetParam(value); }
    public MandatoryParams MandatoryParams { get => GetParam<MandatoryParams>(); init => SetParam(value); }
    public CriticalParams CriticalParams { get => GetParam<CriticalParams>(); init => SetParam(value); }
    public ConfigVotingSetup ConfigVotingSetup { get => GetParam<ConfigVotingSetup>(); init => SetParam(value); }
    public Workchains Workchains { get => GetParam<Workchains>(); init => SetParam(value); }
    public ComplaintPricing ComplaintPricing { get => GetParam<ComplaintPricing>(); init => SetParam(value); }
    public BlockCreateFees BlockCreateFees { get => GetParam<BlockCreateFees>(); init => SetParam(value); }
    public Elections Elections { get => GetParam<Elections>(); init => SetParam(value); }
    public ValidatorsLimits ValidatorsLimits { get => GetParam<ValidatorsLimits>(); init => SetParam(value); }
    public StakeLimits StakeLimits { get => GetParam<StakeLimits>(); init => SetParam(value); }
    public ConfigStoragePrices ConfigStoragePrices { get => GetParam<ConfigStoragePrices>(); init => SetParam(value); }
    public GlobalId GlobalId { get => GetParam<GlobalId>(); init => SetParam(value); }
    public ConfigMcGasPrices ConfigMcGasPrices { get => GetParam<ConfigMcGasPrices>(); init => SetParam(value); }
    public ConfigGasPrices ConfigGasPrices { get => GetParam<ConfigGasPrices>(); init => SetParam(value); }
    public ConfigMcBlockLimits ConfigMcBlockLimits { get => GetParam<ConfigMcBlockLimits>(); init => SetParam(value); }
    public ConfigBlockLimits ConfigBlockLimits { get => GetParam<ConfigBlockLimits>(); init => SetParam(value); }
    public ConfigMcFwdPrices ConfigMcFwdPrices { get => GetParam<ConfigMcFwdPrices>(); init => SetParam(value); }
    public ConfigFwdPrices ConfigFwdPrices { get => GetParam<ConfigFwdPrices>(); init => SetParam(value); }
    public ConfigCatchain ConfigCatchain { get => GetParam<ConfigCatchain>(); init => SetParam(value); }
    public ConfigConsensus ConfigConsensus { get => GetParam<ConfigConsensus>(); init => SetParam(value); }
    public ConfigSimplex ConfigSimplex
    {
        get => GetParamOrDefault(ConfigSimplex.Default);
        init => SetParam(value);
    }
    public FundamentalSmcAddr FundamentalSmcAddr { get => GetParam<FundamentalSmcAddr>(); init => SetParam(value); }
    public PrevValidators PrevValidators { get => GetParam<PrevValidators>(); init => SetParam(value); }
    public PrevTempValidators PrevTempValidators { get => GetParam<PrevTempValidators>(); init => SetParam(value); }
    public CurrentValidators CurrentValidators { get => GetParam<CurrentValidators>(); init => SetParam(value); }
    public CurrentTempValidators CurrentTempValidators { get => GetParam<CurrentTempValidators>(); init => SetParam(value); }
    public NextValidators NextValidators { get => GetParam<NextValidators>(); init => SetParam(value); }
    public NextTempValidators NextTempValidators { get => GetParam<NextTempValidators>(); init => SetParam(value); }
    public ConfigMisbehaviourPunishment ConfigMisbehaviourPunishment { get => GetParam<ConfigMisbehaviourPunishment>(); init => SetParam(value); }
    public ConfigSizeLimits ConfigSizeLimits
    {
        get => GetParamOrDefault(ConfigSizeLimits.Default);
        init => SetParam(value);
    }
    public SuspendedAddressList SuspendedAddressList { get => GetParam<SuspendedAddressList>(); init => SetParam(value); }
    public PrecompiledContracts PrecompiledContracts { get => GetParam<PrecompiledContracts>(); init => SetParam(value); }
    public ETHBridge EthereumBridge { get => GetParam<ETHBridge>(); init => SetParam(value); }
    public BNBBridge BinanceSmartChainBridge { get => GetParam<BNBBridge>(); init => SetParam(value); }
    public PolygonBridge PolygonBridge { get => GetParam<PolygonBridge>(); init => SetParam(value); }
    public ETHJettonBridgeParams ETHJettonBridgeParams { get => GetParam<ETHJettonBridgeParams>(); init => SetParam(value); }
    public BNBJettonBridgeParams BNBJettonBridgeParams { get => GetParam<BNBJettonBridgeParams>(); init => SetParam(value); }
    public PolygonJettonBridgeParams PolygonJettonBridgeParams { get => GetParam<PolygonJettonBridgeParams>(); init => SetParam(value); }

    private readonly Dictionary<int, ITLBSchema> _params = [];

    /// <inheritdoc/>
    public BlockchainConfig() : base(TLBInt32.BitsCount) { }

    /// <inheritdoc/>
    public BlockchainConfig(ref CellSlice slice) : base(ref slice, TLBInt32.BitsCount) => ReadConfig(this);
    public ITLBSchema GetParam(int configId)
    {
        if (!_params.TryGetValue(configId, out ITLBSchema? param))
        {
            throw new KeyNotFoundException(
                $"The config parameter with ID '{configId}' does not exist in the blockchain config."
            );
        }

        return param;
    }
    public T GetParam<T>()
        where T : IConfigParam
        => (T)GetParam(T.Key);
    public bool TryGetParam(int configId, [NotNullWhen(true)] out ITLBSchema? param)
        => _params.TryGetValue(configId, out param);
    public bool TryGetParam<T>([NotNullWhen(true)] out T? param)
        where T : IConfigParam
    {
        if (_params.TryGetValue(T.Key, out ITLBSchema? configParam))
        {
            param = (T)configParam;

            return true;
        }

        param = default;

        return false;
    }
    private T GetParamOrDefault<T>(T defaultValue)
        where T : IConfigParam
    {
        if (_params.TryGetValue(T.Key, out ITLBSchema? param))
            return (T)param;

        return defaultValue;
    }
    private void SetParam<T>(T param)
        where T : IConfigParam
    {
        // TODO: The "param is not null" condition needs to be changed to check for a pruned schema.
        if (param is not null)
        {
            _params.Add(T.Key, param);

            if (!IsReadOnly && !ContainsKey(T.Key))
                Add(T.Key, new Ref<Any>(new Any(param)));
        }
    }
    public void MergeWith(BlockchainConfig config)
    {
        foreach (KeyValuePair<TLBInt32, Ref<Any>> item in config)
        {
            if (item.Value.Value is not null)
                this[item.Key] = item.Value.Value;
        }

        ReadConfig(config);
    }
    private void ReadConfig(HashMap<TLBInt32, Ref<Any>> hashMap)
    {
        ReadParam<ConfigAddress>(hashMap);
        ReadParam<ElectorAddress>(hashMap);
        ReadParam<MinterAddress>(hashMap);
        ReadParam<FeeCollectorAddress>(hashMap);
        ReadParam<DNSRootAddress>(hashMap);
        ReadParam<BurningConfig>(hashMap);
        ReadParam<MintPrice>(hashMap);
        ReadParam<ExtraVolumes>(hashMap);
        ReadParam<GlobalVersion>(hashMap);
        ReadParam<MandatoryParams>(hashMap);
        ReadParam<CriticalParams>(hashMap);
        ReadParam<ConfigVotingSetup>(hashMap);
        ReadParam<Workchains>(hashMap);
        ReadParam<ComplaintPricing>(hashMap);
        ReadParam<BlockCreateFees>(hashMap);
        ReadParam<Elections>(hashMap);
        ReadParam<ValidatorsLimits>(hashMap);
        ReadParam<StakeLimits>(hashMap);
        ReadParam<ConfigStoragePrices>(hashMap);
        ReadParam<GlobalId>(hashMap);
        ReadParam<ConfigMcGasPrices>(hashMap);
        ReadParam<ConfigGasPrices>(hashMap);
        ReadParam<ConfigMcBlockLimits>(hashMap);
        ReadParam<ConfigBlockLimits>(hashMap);
        ReadParam<ConfigMcFwdPrices>(hashMap);
        ReadParam<ConfigFwdPrices>(hashMap);
        ReadParam<ConfigCatchain>(hashMap);
        ReadParam<ConfigConsensus>(hashMap);
        ReadParam<ConfigSimplex>(hashMap);
        ReadParam<FundamentalSmcAddr>(hashMap);
        ReadParam<PrevValidators>(hashMap);
        ReadParam<PrevTempValidators>(hashMap);
        ReadParam<CurrentValidators>(hashMap);
        ReadParam<CurrentTempValidators>(hashMap);
        ReadParam<NextValidators>(hashMap);
        ReadParam<NextTempValidators>(hashMap);
        ReadParam<ConfigMisbehaviourPunishment>(hashMap);
        ReadParam<ConfigSizeLimits>(hashMap);
        ReadParam<SuspendedAddressList>(hashMap);
        ReadParam<PrecompiledContracts>(hashMap);
        ReadParam<ETHBridge>(hashMap);
        ReadParam<BNBBridge>(hashMap);
        ReadParam<PolygonBridge>(hashMap);
        ReadParam<ETHJettonBridgeParams>(hashMap);
        ReadParam<BNBJettonBridgeParams>(hashMap);
        ReadParam<PolygonJettonBridgeParams>(hashMap);
    }
    private void ReadParam<T>(HashMap<TLBInt32, Ref<Any>> hashMap)
        where T : IConfigParam, IDeserializableTLBSchema<T>
    {
        // TODO: The "data.Value is not null" condition needs to be changed to check for a pruned schema.
        if (hashMap.TryGetValue(new(T.Key), out Ref<Any> data) && data.Value is not null)
            _params[T.Key] = data.Value.CastTo<T>();
    }
    public new static BlockchainConfig Deserialize(ref CellSlice slice) => new(ref slice);
}