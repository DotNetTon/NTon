using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.DNS.Domain.TLB;
using NTon.TonClient;

namespace NTon.DNS.Domain;

public interface ITelegramUsernameItem : ITonDnsResolver
{
    /// <summary>
    /// Places a bid to the domain's auction.
    /// </summary>
    /// <param name="bidAmount">The size of the bid.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <inheritdoc cref="ITonClient.SendMessage(Message, CancellationToken)" path="/exception"/>
    Task<Message> PlaceBid(Grams bidAmount, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the full domain's name.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the domain's name.</returns>
    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)"/>
    Task<string> GetFullDomain(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the Telegram username.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the domain's name.</returns>
    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)"/>
    Task<string> GetTelemintTokenName(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the auction info for this domain.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the auction info.</returns>
    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)"/>
    Task<TelemintAuctionState> GetTelemintAuctionState(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the auction config for this domain.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the auction info.</returns>
    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)"/>
    Task<TelemintAuctionConfig> GetTelemintAuctionConfig(CancellationToken cancellationToken = default);
}