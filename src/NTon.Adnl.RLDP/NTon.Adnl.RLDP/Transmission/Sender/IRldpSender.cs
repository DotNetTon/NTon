using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.TL;

namespace NTon.Adnl.RLDP;

/// <summary>
/// Exposes a RLDP sender provider.
/// </summary>
public interface IRldpSender : IFecSender
{
    /// <summary>
    /// The version of RLDP protocol that operates this sender.
    /// </summary>
    RldpVersion RldpVersion { get; }
    ITLSchema GetNextMessage();
    ITLSchema GetNextMessage(Memory<byte> dataBuffer);
    void OnConfirm(IRldpConfirm confirm);
    void OnComplete(IRldpComplete complete);
}