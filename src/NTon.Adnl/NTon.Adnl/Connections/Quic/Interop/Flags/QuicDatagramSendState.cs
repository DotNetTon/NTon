namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The latest state for the sent datagram.
/// </summary>
public enum QuicDatagramSendState
{
    Unknown,                        // Not yet sent.
    Sent,                           // Sent and awaiting acknowledgment
    LostSuspect,                    // Suspected as lost, but still tracked
    LostDiscarded,                  // Lost and not longer being tracked
    Acknowledged,                   // Acknowledged
    AcknowledgedSpurious,           // Acknowledged after being suspected lost
    Canceled,                       // Canceled before send
}