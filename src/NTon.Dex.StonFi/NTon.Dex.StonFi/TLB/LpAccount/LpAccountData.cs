using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;

namespace NTon.Dex.StonFi.TLB;

/// <summary>
/// The structure containing a current state of the <see cref="StonFiLpAccount"/>.
/// </summary>
public record LpAccountData : VmStackSchema, IDeserializableVmStackSchema<LpAccountData>
{
    /// <summary>
    /// Owner's address.
    /// </summary>
    public MsgAddress UserAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Pool's address.
    /// </summary>
    public MsgAddress PoolAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Balance of the first Jetton token (in basic token units).
    /// </summary>
    public Coins Amount0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Balance of the second Jetton token (in basic token units).
    /// </summary>
    public Coins Amount1 { get; init; } = Coins.Zero;

    /// <inheritdoc/>
    public LpAccountData() { }

    /// <inheritdoc/>
    public LpAccountData(ref VmStackReader reader) : base(ref reader)
    {
        UserAddress = reader.LoadTLBSchema<MsgAddress>();
        PoolAddress = reader.LoadTLBSchema<MsgAddress>();
        Amount0 = reader.LoadCoins();
        Amount1 = reader.LoadCoins();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCellSlice(UserAddress);
        writer.StoreCellSlice(PoolAddress);
        writer.StoreCoins(Amount0);
        writer.StoreCoins(Amount1);
    }
    public static LpAccountData Deserialize(ref VmStackReader reader) => new(ref reader);
}