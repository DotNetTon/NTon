using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("simplex_config_v2#22 " +
    "flags:(## 5) " +
    "protocol_version:(## 2) " +
    "use_quic:Bool " +
    "slots_per_leader_window:(## 32) { slots_per_leader_window >= 1 } " +
    "noncritical_params:(HashmapE 8 uint32) " +
    "= NewConsensusConfig"
)]
public record SimplexConfigV2 : TLBSchema, ISimplexConfig
{
    internal const byte OpCode = 0x22;

    [JsonPropertyName("flags")]
    public byte Flags { get; init; }

    [JsonPropertyName("protocol_version")]
    public byte ProtocolVersion { get; init; }

    [JsonPropertyName("use_quic")]
    public bool UseQuic { get; init; }

    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("slots_per_leader_window")]
    public uint SlotsPerLeaderWindow
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(SlotsPerLeaderWindow));

            field = value;
        }
    }

    /// <inheritdoc cref="SimplexNoncriticalParams" path="/summary"/>
    [JsonPropertyName("noncritical_params")]
    public SimplexNoncriticalParams NoncriticalParams { get; init; } = new();

    /// <inheritdoc/>
    public SimplexConfigV2() { }

    /// <inheritdoc/>
    internal SimplexConfigV2(ref CellSlice slice) : base(ref slice)
    {
        Flags = slice.LoadUInt8(5);
        ProtocolVersion = slice.LoadUInt8(2);
        UseQuic = slice.LoadBit();
        SlotsPerLeaderWindow = slice.LoadUInt32();
        NoncriticalParams = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt8(Flags, 5);
        builder.StoreUInt8(ProtocolVersion, 2);
        builder.StoreBit(UseQuic);
        builder.StoreUInt32(SlotsPerLeaderWindow);
        builder.StoreSchema(NoncriticalParams);
    }
}