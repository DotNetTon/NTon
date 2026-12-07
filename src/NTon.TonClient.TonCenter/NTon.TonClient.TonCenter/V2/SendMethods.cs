using NTon.Base.TLB.Messages;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonCenter.V2;

public partial class TonCenterClient
{
    /// <summary>
    /// Send a serialized boc file: fully packed and serialized external message to blockchain.
    /// </summary>
    /// <param name="boc">The <see cref="BoC">BoC</see> with raw <see cref="IMessage">message</see> to send.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the code of sending result.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/send/send_boc_sendBoc_post"/>
    public Task SendBoC(BoC boc, CancellationToken cancellationToken = default)
    {
        return _restClient.PostJsonAsync<SendBocOk>(
            "sendBoc",
            new SendBoCRequest { BoC = boc },
            cancellationToken: cancellationToken
        );
    }
    public async Task<Message> SendMessage(Message message, CancellationToken cancellationToken = default)
    {
        await SendBoC(message.ToCell().ToBoC(), cancellationToken).ConfigureAwait(false);

        return message;
    }
}