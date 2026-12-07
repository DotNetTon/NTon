using NTon.Base.TLB;
using NTon.Base.TLB.Config;
using Int32 = NTon.Base.TLB.Integers.Int32;

namespace NTon.Tests.TLBSchemas;

public class BlockchainConfigTest
{
    private static readonly ConfigAddress ConfigAddress = new(Hash.CreateRandom());
    private static readonly ElectorAddress ElectorAddress = new(Hash.CreateRandom());
    private static readonly Any UnknowConfig = new(Hash.CreateRandom());
    private static readonly Int32 UnknowConfigKey = -1000;

    [Fact]
    public void Create()
    {
        BlockchainConfig config = new()
        {
            ConfigAddress = ConfigAddress,
            ElectorAddress = ElectorAddress
        };
        config.Add(UnknowConfigKey, UnknowConfig);

        AssertConfig(config);
        AssertConfig(config.ToCell().Load<BlockchainConfig>());
    }

    [Fact]
    public void MergeWith()
    {
        ElectorAddress electorAddressNew = new(Hash.CreateRandom());
        GlobalVersion globalVersion = new();
        Any prunedSchema = null!;
        BlockchainConfig config1 = new()
        {
            ConfigAddress = ConfigAddress,
            ElectorAddress = ElectorAddress
        };
        BlockchainConfig config2 = new()
        {
            ElectorAddress = electorAddressNew,
            GlobalVersion = globalVersion
        };
        config2.Add(ConfigAddress.Key, new Ref<Any>(prunedSchema));
        config2.Add(UnknowConfigKey, UnknowConfig);

        Assert.Equal(2, config1.Count);
        Assert.Equal(4, config2.Count);

        config1.MergeWith(config2);

        Assert.Equal(4, config1.Count);

        // ConfigAddress not changed because in new config it's pruned schema
        Assert.Equal(ConfigAddress, config1.ConfigAddress);
        Assert.Equal(ConfigAddress, config1.GetParam<ConfigAddress>());
        Assert.True(config1.TryGetValue(ConfigAddress.Key, out Ref<Any> value));
        Assert.Equal(ConfigAddress, value.Value.CastTo<ConfigAddress>());

        // ElectorAddress changed
        Assert.Equal(electorAddressNew, config1.ElectorAddress);
        Assert.Equal(electorAddressNew, config1.GetParam<ElectorAddress>());
        Assert.True(config1.TryGetValue(ElectorAddress.Key, out value));
        Assert.Equal(electorAddressNew, value.Value.CastTo<ElectorAddress>());

        // MinterAddress added because it presents in new config
        Assert.Equal(globalVersion, config1.GlobalVersion);
        Assert.Equal(globalVersion, config1.GetParam<GlobalVersion>());
        Assert.True(config1.TryGetValue(GlobalVersion.Key, out value));
        Assert.Equal(globalVersion, value.Value.CastTo<GlobalVersion>());

        // UnknowConfig added because it presents in new config
        Assert.Throws<KeyNotFoundException>(() => config1.GetParam(UnknowConfigKey));
        Assert.True(config1.TryGetValue(UnknowConfigKey, out value));
        Assert.Equal(UnknowConfig, value.Value);
    }

    [Fact]
    public void DefaultParam2()
    {
        BlockchainConfig config = new()
        {
            ConfigAddress = ConfigAddress,
            ElectorAddress = ElectorAddress
        };

        Assert.Equal(2, config.Count);
        Assert.True(ConfigAddress.AddressEquals(config.MinterAddress));
        Assert.Equal(2, config.Count);
    }

    [Fact]
    public void DefaultParam3()
    {
        BlockchainConfig config = new()
        {
            ConfigAddress = ConfigAddress,
            ElectorAddress = ElectorAddress
        };

        Assert.Equal(2, config.Count);
        Assert.True(ElectorAddress.AddressEquals(config.FeeCollectorAddress));
        Assert.Equal(2, config.Count);
    }

    [Fact]
    public void DefaultParam5()
    {
        BlockchainConfig config = new();

        Assert.Empty(config);
        Assert.Equal(BurningConfig.Default, config.BurningConfig);
        Assert.Empty(config);
    }

    [Fact]
    public void DefaultParam30()
    {
        BlockchainConfig config = new();

        Assert.Empty(config);
        Assert.Equal(ConfigSimplex.Default, config.ConfigSimplex);
        Assert.NotNull(ConfigSimplex.Default.Value.Masterchain);
        Assert.NotNull(ConfigSimplex.Default.Value.Shard);
        Assert.IsType<SimplexConfigV2>(ConfigSimplex.Default.Value.Masterchain);
        Assert.IsType<SimplexConfigV2>(ConfigSimplex.Default.Value.Shard);
        Assert.Empty(config);
    }

    [Fact]
    public void DefaultParam43()
    {
        BlockchainConfig config = new();

        Assert.Empty(config);
        Assert.Equal(ConfigSizeLimits.Default, config.ConfigSizeLimits);
        Assert.IsType<SizeLimitsConfigV3>(ConfigSizeLimits.Default.Value);
        Assert.Empty(config);
    }
    private static void AssertConfig(BlockchainConfig blockchainConfig)
    {
        Assert.Equal(3, blockchainConfig.Count);

        Assert.Equal(ConfigAddress, blockchainConfig.ConfigAddress);
        Assert.Equal(ConfigAddress, blockchainConfig.GetParam<ConfigAddress>());
        Assert.True(blockchainConfig.TryGetValue(ConfigAddress.Key, out Ref<Any> value));
        Assert.Equal(ConfigAddress, value.Value.CastTo<ConfigAddress>());

        Assert.Equal(ElectorAddress, blockchainConfig.ElectorAddress);
        Assert.Equal(ElectorAddress, blockchainConfig.GetParam<ElectorAddress>());
        Assert.True(blockchainConfig.TryGetValue(ElectorAddress.Key, out value));
        Assert.Equal(ElectorAddress, value.Value.CastTo<ElectorAddress>());

        Assert.Throws<KeyNotFoundException>(() => blockchainConfig.GlobalVersion);
        Assert.Throws<KeyNotFoundException>(blockchainConfig.GetParam<GlobalVersion>);

        Assert.Throws<KeyNotFoundException>(() => blockchainConfig.GetParam(UnknowConfigKey));
        Assert.True(blockchainConfig.TryGetValue(UnknowConfigKey, out value));
        Assert.Equal(UnknowConfig, value.Value);
    }
}