using System.Collections.Frozen;

namespace NTon.Jetton;

public static class KnownJettonWallets
{
    public static IReadOnlyDictionary<Hash, string> All => Hashes;

    private static readonly FrozenDictionary<Hash, string> Hashes = new Dictionary<Hash, string>
    {
        { Hash.FromBase64("vrBoPr64kn/p/I7AoYvH3ReJlomCWhIeq0bFo6hg0M4="), "JettonWallet V1" },
        { Hash.FromBase64("jSjqQht36AX+pSrPM1KWSZ8Drsjp/SHdtfJWSqZcSN4="), "JettonWallet V2" },
        { Hash.FromBase64("iUaPAseOVwgC45l5yFFvw43wfqdqSDV+BTbyuns+43s="), "JettonGovernedWallet" },
        { Hash.FromBase64("CFfN2Jx0hEFQys01zQIL75Fny+Es0zDfuMd5wU1rFVI="), "StonFiLPWallet" },
        { Hash.FromBase64("ngbKMOUIptn7IRZ8u49mOZ7dEZCwsB4LvRTFRsyXpys="), "jUSDWallet" },
    }.ToFrozenDictionary();
    public static bool Contains(Hash walletCodeHash) => Hashes.ContainsKey(walletCodeHash);
}