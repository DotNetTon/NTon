namespace NTon.Wallets.V5;

/// <summary>
/// Represents an options to create a <see cref="WalletV5"/> object.
/// </summary>
public record WalletV5Options : WalletCreationOptions
{
    public override uint WalletId { get; init; } = WalletV5.DefaultId;

    /// <summary>
    /// If <see cref="bool">true</see>, a wallet smart contract will be created from a <see cref="Cells.LibraryCell">library</see>;
    /// otherwise, from the origin smart contract code.
    /// </summary>
    public bool UseLibrary { get; set; }
}