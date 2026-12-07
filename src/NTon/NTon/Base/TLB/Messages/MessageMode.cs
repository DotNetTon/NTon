namespace NTon.Base.TLB.Messages;

/// <summary>
/// The send message mode.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/smart-contracts/messages#message-modes"/>
[Flags]
public enum MessageMode : byte
{
    /// <summary>
    /// Ordinary message.
    /// </summary>
    Ordinary = 0,

    /// <summary>
    /// Carry all the remaining value of the inbound message in addition to the value initially indicated in the new message.
    /// </summary>
    CarryAllTheRemainingValue = 64,

    /// <summary>
    /// Carry all the remaining balance of the current smart contract instead of the value originally indicated in the message.
    /// </summary>
    CarryAllTheRemainingBalance = 128,

    /// <summary>
    /// Pay transfer fees separately from the message value.
    /// </summary>
    PayTransferFeesSeparately = 1,

    /// <summary>
    /// Ignore any errors arising while processing this message during the action phase.
    /// </summary>
    IgnoreAnyErrors = 2,

    /// <summary>
    /// In the case of action fail - bounce transaction. No effect if <see cref="IgnoreAnyErrors"/> is used.
    /// </summary>
    BounceTransaction = 16,

    /// <summary>
    /// Current account must be destroyed if its resulting balance is zero (often used with Mode <see cref="CarryAllTheRemainingBalance"/>)
    /// </summary>
    DestroyAccount = 32
}