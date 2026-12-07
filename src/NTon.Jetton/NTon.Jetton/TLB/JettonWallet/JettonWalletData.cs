using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.TLB.Cells;

namespace NTon.Jetton.TLB;

/// <summary>
/// A Jetton wallet data.
/// </summary>
public record JettonWalletData : VmStackSchema, IDeserializableVmStackSchema<JettonWalletData>
{
    /// <summary>
    /// The amount of Jettons on the wallet.
    /// </summary>
    public Coins Balance { get; init; } = Coins.Zero;

    /// <summary>
    /// The address of smart contract which control this Jetton wallet smart contract.
    /// </summary>
    public MsgAddress OwnerAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// The address of the Jetton master smart contract.
    /// </summary>
    public MsgAddress JettonMasterAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// The code of this Jetton wallet smart contract.
    /// </summary>
    public Cell JettonWalletCode { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public JettonWalletData() { }

    /// <inheritdoc/>
    public JettonWalletData(ref VmStackReader reader) : base(ref reader)
    {
        Balance = reader.LoadCoins();
        OwnerAddress = reader.LoadTLBSchema<MsgAddressInt>();
        JettonMasterAddress = reader.LoadTLBSchema<MsgAddressInt>();
        JettonWalletCode = reader.LoadRef();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCoins(Balance);
        writer.StoreCellSlice(OwnerAddress);
        writer.StoreCellSlice(JettonMasterAddress);
        writer.StoreCell(JettonWalletCode);
    }
    public static JettonWalletData Deserialize(ref VmStackReader reader) => new(ref reader);
}