using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;

namespace NTon.Dex.StonFi.TLB;

/// <summary>
/// The structure containing current state of the <see cref="StonFiPoolV2"/>.
/// </summary>
public record PoolV2Data : VmStackSchema, IDeserializableVmStackSchema<PoolV2Data>
{
    /// <inheritdoc cref="StonFiPoolV2.IsLocked"/>
    public bool IsLocked { get; init; }

    /// <inheritdoc cref="StonFiPoolV2.RouterAddress"/>
    public MsgAddress RouterAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc cref="StonFiPoolV2.TotalSupply"/>
    public Coins TotalSupply { get; init; } = Coins.Zero;

    /// <inheritdoc cref="StonFiPoolV2.Reserve0"/>
    public Coins Reserve0 { get; init; } = Coins.Zero;

    /// <inheritdoc cref="StonFiPoolV2.Reserve1"/>
    public Coins Reserve1 { get; init; } = Coins.Zero;

    /// <inheritdoc cref="StonFiPoolV2.Token0WalletAddress"/>
    public MsgAddress Token0WalletAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc cref="StonFiPoolV2.Token1WalletAddress"/>
    public MsgAddress Token1WalletAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc cref="StonFiPoolV2.LpFee"/>
    public ushort LpFee { get; init; }

    /// <inheritdoc cref="StonFiPoolV2.ProtocolFee"/>
    public ushort ProtocolFee { get; init; }

    /// <inheritdoc cref="StonFiPoolV2.ProtocolFeeAddress"/>
    public MsgAddress ProtocolFeeAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc cref="StonFiPoolV2.CollectedToken0ProtocolFee"/>
    public Coins CollectedToken0ProtocolFee { get; init; } = Coins.Zero;

    /// <inheritdoc cref="StonFiPoolV2.CollectedToken1ProtocolFee"/>
    public Coins CollectedToken1ProtocolFee { get; init; } = Coins.Zero;

    /// <inheritdoc/>
    public PoolV2Data() { }

    /// <inheritdoc/>
    public PoolV2Data(ref VmStackReader reader) : base(ref reader)
    {
        IsLocked = reader.LoadBool();
        RouterAddress = reader.LoadTLBSchema<MsgAddress>();
        TotalSupply = reader.LoadCoins();
        Reserve0 = reader.LoadCoins();
        Reserve1 = reader.LoadCoins();
        Token0WalletAddress = reader.LoadTLBSchema<MsgAddress>();
        Token1WalletAddress = reader.LoadTLBSchema<MsgAddress>();
        LpFee = reader.LoadInteger<ushort>();
        ProtocolFee = reader.LoadInteger<ushort>();
        ProtocolFeeAddress = reader.LoadTLBSchema<MsgAddress>();
        CollectedToken0ProtocolFee = reader.LoadCoins();
        CollectedToken1ProtocolFee = reader.LoadCoins();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreBool(IsLocked);
        writer.StoreCellSlice(RouterAddress);
        writer.StoreCoins(TotalSupply);
        writer.StoreCoins(Reserve0);
        writer.StoreCoins(Reserve1);
        writer.StoreCellSlice(Token0WalletAddress);
        writer.StoreCellSlice(Token1WalletAddress);
        writer.StoreInteger(LpFee);
        writer.StoreInteger(ProtocolFee);
        writer.StoreCellSlice(ProtocolFeeAddress);
        writer.StoreCoins(CollectedToken0ProtocolFee);
        writer.StoreCoins(CollectedToken1ProtocolFee);
    }
    public static PoolV2Data Deserialize(ref VmStackReader reader) => new(ref reader);
}