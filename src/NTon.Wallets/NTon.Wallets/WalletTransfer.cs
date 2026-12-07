using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Contracts;
using NTon.TLB;

namespace NTon.Wallets;

/// <summary>
/// Represents a parameters to make a transfer from a <see cref="IWallet">wallet</see>.
/// </summary>
/// <param name="Address">The destination address.</param>
public record WalletTransfer(IAddress Address) : IWalletTransfer
{
    public IAddress Address { get; } = Address;
    public Grams Amount { get; init; } = Grams.Zero;
    public MessageMode Mode { get; init; } = MessageMode.PayTransferFeesSeparately | MessageMode.IgnoreAnyErrors;
    public virtual StateInit? StateInit { get; init; }
    public virtual ITLBSchema? Data { get; init; }
    public bool IhrDisabled { get; init; } = true;
    public bool Bounce { get; init; } = true;

    /// <summary>
    /// Initializes a new instance of the <see cref="WalletTransfer"/> class with the <see cref="ISmartContract.Address">address</see> of a specified smart contract.
    /// </summary>
    /// <param name="smartContract"></param>
    public WalletTransfer(ISmartContract smartContract) : this(smartContract.Address) { }
    public virtual MessageRelaxed CreateMessage(uint createdAt = 0)
    {
        return new()
        {
            Info = new IntMsgInfoRelaxed
            {
                IhrDisabled = IhrDisabled,
                Bounce = Bounce,
                Destination = new MsgAddressStd(Address),
                Value = new CurrencyCollection { Grams = Amount },
                CreatedAt = createdAt
            },
            Init = StateInit,
            Body = Data ?? Any.Empty
        };
    }
}