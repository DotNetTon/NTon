using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Config;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(WorkchainV1), "workchain")]
[JsonDerivedType(typeof(WorkchainV2), "workchain_v2")]
public abstract record WorkchainDescription : TLBSchema, IDeserializableTLBSchema<WorkchainDescription>
{
    /// <summary>
    /// A UNIX timestamp of the moment this workchain was enabled.
    /// </summary>
    [JsonPropertyName("enabled_since")]
    public uint EnabledSince { get; init; }

    /// <summary>
    /// The minimum depth of the split (sharding) of this workchain, supported by validators.
    /// </summary>
    [JsonPropertyName("monitor_min_split")]
    public byte MonitorMinSplit { get; init; }

    /// <summary>
    /// The minimum depth of the split of this workchain, set by the configuration.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("min_split")]
    public byte MinSplit
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MonitorMinSplit, nameof(MaxSplit));

            field = value;
        }
    }

    /// <summary>
    /// The maximum depth of the split of this workchain.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("max_split")]
    public byte MaxSplit
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinSplit, nameof(MaxSplit));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 60, nameof(MaxSplit));

            field = value;
        }
    }

    /// <summary>
    /// Indicating whether this workchain is basic (handles TON coins, smart contracts based on the TON Virtual Machine).
    /// </summary>
    [JsonPropertyName("basic")]
    public bool Basic { get; init; }

    /// <summary>
    /// Indicating whether this workchain is active at the moment.
    /// </summary>
    [JsonPropertyName("active")]
    public bool Active { get; init; }

    /// <summary>
    /// Indicating whether this workchain is accepting messages at the moment.
    /// </summary>
    [JsonPropertyName("accept_msgs")]
    public bool AcceptMsgs { get; init; }

    /// <summary>
    /// Additional flags for the workchain (reserved, currently always 0).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("flags")]
    public ushort Flags
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(value, 0, nameof(Flags));

            field = value;
        }
    }

    /// <summary>
    /// Root hash of the first block of the workchain.
    /// </summary>
    [JsonPropertyName("zerostate_root_hash")]
    public Hash ZeroStateRootHash { get; init; } = Hash.Zero;

    /// <summary>
    /// File hash of the first block of the workchain.
    /// </summary>
    [JsonPropertyName("zerostate_file_hash")]
    public Hash ZeroStateFileHash { get; init; } = Hash.Zero;

    /// <summary>
    /// Version of the workchain.
    /// </summary>
    [JsonPropertyName("version")]
    public uint Version { get; init; }

    /// <summary>
    /// The format of the workchain, which includes 'vm_version' and 'vm_mode' - the virtual machine used there.
    /// </summary>
    [JsonPropertyName("format")]
    public required WorkchainFormat Format { get; init; }

    /// <inheritdoc/>
    internal WorkchainDescription() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal WorkchainDescription(ref CellSlice slice) : base(ref slice)
    {
        EnabledSince = slice.LoadUInt32();
        MonitorMinSplit = slice.LoadUInt8();
        MinSplit = slice.LoadUInt8();
        MaxSplit = slice.LoadUInt8();
        Basic = slice.LoadBit();
        Active = slice.LoadBit();
        AcceptMsgs = slice.LoadBit();
        Flags = slice.LoadUInt16(13);
        ZeroStateRootHash = new(ref slice);
        ZeroStateFileHash = new(ref slice);
        Version = slice.LoadUInt32();
        Format = slice.Load<WorkchainFormat>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(EnabledSince);
        builder.StoreUInt8(MonitorMinSplit);
        builder.StoreUInt8(MinSplit);
        builder.StoreUInt8(MaxSplit);
        builder.StoreBit(Basic);
        builder.StoreBit(Active);
        builder.StoreBit(AcceptMsgs);
        builder.StoreUInt16(Flags, 13);
        builder.StoreSchema(ZeroStateRootHash);
        builder.StoreSchema(ZeroStateFileHash);
        builder.StoreUInt32(Version);
        builder.StoreSchema(Format);
    }
    public static WorkchainDescription Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            WorkchainV1.OpCode => new WorkchainV1(ref slice),
            WorkchainV2.OpCode => new WorkchainV2(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    WorkchainV1.OpCode,
                    WorkchainV2.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}