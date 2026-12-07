using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.TL;

namespace NTon.Adnl.RLDP;

/// <summary>
/// Exposes a RLDP receiver provider.
/// </summary>
public interface IRldpReceiver : IFecReceiver
{
    /// <summary>
    /// The version of RLDP protocol that operates this receiver.
    /// </summary>
    RldpVersion RldpVersion { get; }

    /// <param name="part">The RLDP message part.</param>
    /// <param name="response">The response message on the <paramref name="part"/>.</param>
    /// <inheritdoc cref="IFecReceiver.AddSymbol(int, ReadOnlyMemory{byte}, bool)"/>
    bool AddPart(IRldpMessagePart part, out ITLSchema response);
}