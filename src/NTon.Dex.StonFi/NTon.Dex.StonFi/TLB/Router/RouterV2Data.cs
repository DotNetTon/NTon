using System.Text;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.TLB.Cells;

namespace NTon.Dex.StonFi.TLB;

/// <summary>
/// The structure containing current state of the <see cref="StonFiRouterV2"/>.
/// </summary>
public record RouterV2Data : VmStackSchema, IDeserializableVmStackSchema<RouterV2Data>
{
    /// <summary>
    /// Router id.
    /// </summary>
    public uint Id { get; init; }

    /// <summary>
    /// Router type
    /// </summary>
    public string DexType { get; init; } = string.Empty;

    /// <summary>
    /// True if transfer_notification operations are locked (swap, provide_lp).
    /// </summary>
    public bool IsLocked { get; init; }

    /// <summary>
    /// Address of contract's admin account.
    /// </summary>
    public MsgAddress AdminAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// A structure describing state of contract's code & admin upgrade;
    /// zero values indicate that no upgrade is pending.
    /// </summary>
    public Cell TempUpgrade { get; init; } = Cell.Empty;

    /// <summary>
    /// Code of the Router's liquidity pool contract.
    /// </summary>
    public Cell PoolCode { get; init; } = Cell.Empty;

    /// <summary>
    /// Code of lp wallet contract.
    /// </summary>
    public Cell JettonLpWalletCode { get; init; } = Cell.Empty;

    /// <summary>
    /// Code of lp account contract.
    /// </summary>
    public Cell LpAccountCode { get; init; } = Cell.Empty;

    /// <summary>
    /// Code of lp account contract.
    /// </summary>
    public Cell VaultCode { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public RouterV2Data() { }

    /// <inheritdoc/>
    public RouterV2Data(ref VmStackReader reader) : base(ref reader)
    {
        Id = reader.LoadInteger<uint>();
        DexType = reader.LoadString(Encoding.ASCII);
        IsLocked = reader.LoadBool();
        AdminAddress = reader.LoadTLBSchema<MsgAddress>();
        TempUpgrade = reader.LoadRef();
        PoolCode = reader.LoadRef();
        JettonLpWalletCode = reader.LoadRef();
        LpAccountCode = reader.LoadRef();
        VaultCode = reader.LoadRef();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreInteger(Id);
        writer.StoreString(DexType, Encoding.ASCII);
        writer.StoreBool(IsLocked);
        writer.StoreCellSlice(AdminAddress);
        writer.StoreCell(TempUpgrade);
        writer.StoreCell(PoolCode);
        writer.StoreCell(JettonLpWalletCode);
        writer.StoreCell(LpAccountCode);
        writer.StoreCell(VaultCode);
    }
    public static RouterV2Data Deserialize(ref VmStackReader reader) => new(ref reader);
}