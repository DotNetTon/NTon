using NTon.Contracts;

namespace NTon.Wallets;

/// <summary>
/// Represents a parameters to deploy a <see cref="ISmartContract">smart contract</see> via a <see cref="IWallet">wallet</see>.
/// </summary>
public record SmartContractDeploy : WalletTransfer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SmartContractDeploy"/> class.
    /// </summary>
    /// <param name="contract">The smart contract to deploy.</param>
    public SmartContractDeploy(ISmartContract contract) : base(contract.Address)
    {
        StateInit = contract.DeployStateInit;
        Data = contract.GetDeployBody();
    }
}