using NTon.TLB;

namespace NTon.Base.TLB.AccountInfo;

/// <summary>
/// The address state.
/// </summary>
/// <seealso href="https://docs.ton.org/learn/overviews/addresses#addresses-state"/>
[TLBSchema("acc_state_uninit$00 = AccountStatus")]
[TLBSchema("acc_state_frozen$01 = AccountStatus")]
[TLBSchema("acc_state_active$10 = AccountStatus")]
[TLBSchema("acc_state_nonexist$11 = AccountStatus")]
public enum AccountStatus : byte
{
    /// <summary>
    /// Account is not initialized.
    /// </summary>
    Uninit = 0b00,

    /// <summary>
    /// Account is frozen.
    /// </summary>
    Frozen = 0b01,

    /// <summary>
    /// Account is active.
    /// </summary>
    Active = 0b10,

    /// <summary>
    /// Account does not exist.
    /// </summary>
    Nonexist = 0b11
}