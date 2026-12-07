using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Wallets;

/// <summary>
/// Exposes a parameters to make a transfer from a <see cref="IWallet">wallet</see>.
/// </summary>
public interface IWalletTransfer
{
    /// <summary>
    /// The destination address.
    /// </summary>
    IAddress Address { get; }

    /// <summary>
    /// The amount of TON's to transfer.
    /// </summary>
    Grams Amount { get; init; }

    /// <summary>
    /// Send message mode.
    /// </summary>
    MessageMode Mode { get; init; }

    /// <summary>
    /// The <see cref="Base.TLB.Messages.StateInit">state init</see> for a message being sent.
    /// </summary>
    StateInit? StateInit { get; init; }

    /// <summary>
    /// The <see cref="MessageBase{TMsgInfo}.Body">body</see> for a message being sent.
    /// </summary>
    ITLBSchema? Data { get; init; }

    /// <inheritdoc cref="IntMsgInfoRelaxed.IhrDisabled"/>
    bool IhrDisabled { get; init; }

    /// <inheritdoc cref="IntMsgInfoRelaxed.Bounce"/>
    bool Bounce { get; init; }

    /// <summary>
    /// Creates an internal message based on these transfer parameters.
    /// </summary>
    /// <param name="createdAt">The date of the message creation. This date will be set to the parameter <see cref="CommonMsgInfoRelaxed.CreatedAt"/></param>
    /// <returns>The internal message.</returns>
    MessageRelaxed CreateMessage(uint createdAt = 0);
}