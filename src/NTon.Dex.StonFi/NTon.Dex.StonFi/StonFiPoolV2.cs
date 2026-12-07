using System.Text;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Dex.StonFi.TLB;
using NTon.Dex.StonFi.Utils;
using NTon.Jetton;
using NTon.Jetton.Dex;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.Dex.StonFi;

public class StonFiPoolV2 : JettonMaster, IDexPoolContract
{
    /// <summary>
    /// True if transfer_notification operations are locked (swap, provide_lp).
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Address of the Router.
    /// </summary>
    public MsgAddress RouterAddress { get; private set; } = MsgAddress.None;

    /// <summary>
    /// Total supply of LP tokens.
    /// </summary>
    public new Coins TotalSupply { get => base.TotalSupply; private set => base.TotalSupply = value; }

    /// <summary>
    /// Amount of the first token (in basic token units).
    /// </summary>
    public Coins Reserve0 { get; private set; } = Coins.Zero;

    /// <summary>
    /// Amount of the second token (in basic token units).
    /// </summary>
    public Coins Reserve1 { get; private set; } = Coins.Zero;

    /// <summary>
    /// Address of the first Jetton token.
    /// </summary>
    public MsgAddress Token0WalletAddress { get; private set; } = MsgAddress.None;

    /// <summary>
    /// Address of the second Jetton token.
    /// </summary>
    public MsgAddress Token1WalletAddress { get; private set; } = MsgAddress.None;

    /// <summary>
    /// Liquidity pool fee value.
    /// </summary>
    public ushort LpFee { get; private set; }

    /// <summary>
    /// Protocol fee.
    /// </summary>
    public ushort ProtocolFee { get; private set; }

    /// <summary>
    /// Address for receiving protocol fees.
    /// </summary>
    public MsgAddress ProtocolFeeAddress { get; private set; } = MsgAddress.None;

    /// <summary>
    /// Amount of collected protocol fees of the first token (in basic token units).
    /// </summary>
    public Coins CollectedToken0ProtocolFee { get; private set; } = Coins.Zero;

    /// <summary>
    /// Amount of collected protocol fees of the second token (in basic token units).
    /// </summary>
    public Coins CollectedToken1ProtocolFee { get; private set; } = Coins.Zero;

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public StonFiPoolV2(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public StonFiPoolV2(IWallet wallet, IAddress address) : base(wallet, address) { }

    /// <summary>
    /// Returns PoolData structure containing current state of the pool.
    /// Typed pools may return additional arguments if present.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="PoolV2Data"/> class.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.ston.fi/developer-section/api-reference-v2/pool#get_pool_data"/>
    public async Task<PoolV2Data> GetPoolData(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_pool_data", cancellationToken: cancellationToken).ConfigureAwait(false);
        PoolV2Data data = stack.LoadVmStackSchema<PoolV2Data>();

        IsLocked = data.IsLocked;
        RouterAddress = data.RouterAddress;
        TotalSupply = data.TotalSupply;
        Reserve0 = data.Reserve0;
        Reserve1 = data.Reserve1;
        Token0WalletAddress = data.Token0WalletAddress;
        Token1WalletAddress = data.Token1WalletAddress;
        LpFee = data.LpFee;
        ProtocolFee = data.ProtocolFee;
        ProtocolFeeAddress = data.ProtocolFeeAddress;
        CollectedToken0ProtocolFee = data.CollectedToken0ProtocolFee;
        CollectedToken1ProtocolFee = data.CollectedToken1ProtocolFee;

        return data;
    }

    /// <summary>
    /// Returns the lp account address of a user.
    /// </summary>
    /// <param name="ownerAddress">Address of a user.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the lp account address of the user.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.ston.fi/developer-section/api-reference-v2/pool#get_lp_account_address"/>
    public async Task<IAddress> GetLpAccountAddress(IAddress ownerAddress, CancellationToken cancellationToken = default)
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(new MsgAddressStd(ownerAddress));

        VmStack stack = await RunGetMethod(
            "get_lp_account_address",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadTLBSchema<MsgAddressStd>();
    }

    /// <summary>
    /// Get Pool type, equals to <see cref="RouterV2Data.DexType"/>.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the pool type.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.ston.fi/developer-section/api-reference-v2/pool#get_pool_type"/>
    public async Task<string> GetPoolType(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_pool_type", cancellationToken: cancellationToken).ConfigureAwait(false);

        return stack.LoadString(Encoding.ASCII);
    }
    public ITradesStream GetTradesStream()
    {
        return new TradesPoolStream(
            GetAccountStream(),
            (MsgAddressStd)Token0WalletAddress,
            (MsgAddressStd)Token1WalletAddress
        );
    }
    async Task<(Coins, Coins)> IDexPoolContract.GetReserves(CancellationToken cancellationToken)
    {
        PoolV2Data data = await GetPoolData(cancellationToken).ConfigureAwait(false);

        return (data.Reserve0, data.Reserve1);
    }
}