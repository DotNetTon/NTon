using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Base.TLB.TokenData;
using NTon.TLB.Cells;

namespace NTon.Jetton.TLB;

/// <summary>
/// A Jetton master data.
/// </summary>
public record JettonMasterData : VmStackSchema, IDeserializableVmStackSchema<JettonMasterData>
{
    /// <summary>
    /// The total number of issues Jettons.
    /// </summary>
    public Coins TotalSupply { get; init; } = Coins.Zero;

    /// <summary>
    /// The flag which indicates whether number of jettons can increase.
    /// </summary>
    public bool Mintable { get; init; }

    /// <summary>
    /// The address of smart contract which control this Jetton master smart contract.
    /// </summary>
    public MsgAddress AdminAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// The data in accordance to <see href="https://github.com/ton-blockchain/TEPs/blob/master/text/0064-token-data-standard.md">Token Data Standard</see>.
    /// </summary>
    public required TokenMetadata Content { get; init; }

    /// <summary>
    /// The code of the Jetton wallet smart contract for this Jetton.
    /// </summary>
    public Cell JettonWalletCode { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public JettonMasterData() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public JettonMasterData(ref VmStackReader reader) : base(ref reader)
    {
        TotalSupply = reader.LoadCoins();
        Mintable = reader.LoadBool();
        AdminAddress = reader.LoadTLBSchema<MsgAddress>();
        Content = reader.LoadRef().Load<TokenMetadata>();
        JettonWalletCode = reader.LoadRef();
    }
    public static JettonMasterData Deserialize(ref VmStackReader reader) => new(ref reader);
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCoins(TotalSupply);
        writer.StoreBool(Mintable);
        writer.StoreCellSlice(AdminAddress);
        writer.StoreCell(Content);
        writer.StoreCell(JettonWalletCode);
    }
}