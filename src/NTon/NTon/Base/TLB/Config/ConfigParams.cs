using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("_ config_addr:bits256 config:^(Hashmap 32 ^Cell) = ConfigParams")]
public record ConfigParams : TLBSchema, IDeserializableTLBSchema<ConfigParams>
{
    [JsonPropertyName("config_addr")]
    public required ConfigAddress ConfigAddress { get; init; }

    [JsonPropertyName("config")]
    public required BlockchainConfig Config { get; init; }

    /// <inheritdoc/>
    public ConfigParams() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigParams(ref CellSlice slice) : base(ref slice)
    {
        ConfigAddress = new(ref slice);
        Config = slice.LoadRef<BlockchainConfig>();
    }
    public override int GetPayloadSize() => Hash.BitsSize;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(ConfigAddress);
        builder.StoreSchema(Config);
    }
    public static ConfigParams Deserialize(ref CellSlice slice) => new(ref slice);
}