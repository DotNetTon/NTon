namespace NTon;

/// <summary>
/// Represents the workchain identifiers in the TON blockchain.
/// </summary>
/// <seealso href="https://docs.ton.org/blockchain-basics/core-concepts#workchains-and-shards"/>
public enum Workchain
{
    /// <summary>
    /// The Masterchain <c>-1</c> - the root blockchain of the TON network.
    /// </summary>
    Masterchain = -1,

    /// <summary>
    /// The Basechain <c>0</c> - the primary workchain for user transactions.
    /// </summary>
    Basechain = 0
}