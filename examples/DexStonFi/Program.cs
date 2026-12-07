using NTon;
using NTon.Base.TLB.Currency;
using NTon.Dex.StonFi;
using NTon.Jetton;
using NTon.Jetton.Dex;
using NTon.TonClient.TonCenter.V2;
using NTon.Utils;
using NTon.Wallets;
using NTon.Wallets.V4;

//string[] passPhrase = ["insert", "your", "24", "word", "passphrase"];
string[] passPhrase = "dirt, diary, antique, nature, car, skull, master, assume, ability, identify, escape, settle, party, flash, angle, grit, february, lobster, mask, object, topic, left, decorate, deal".Split(", ");
Mnemonic mnemonic = new(passPhrase);
TonCenterClient tonClient = new(NetworkType.Main, "provide API key");

Console.WriteLine($"Initializing {nameof(WalletV4R2)}");

WalletV4R2 walletV4R2 = await WalletV4R2.InitAsync(new()
{
    Client = tonClient,
    KeyPair = mnemonic.KeyPair,
});

Console.WriteLine($"{nameof(WalletV4R2)} initialized");
Console.WriteLine($"Wallet address: {walletV4R2.Address.ToString(AddressFormat.Friendly)}");
Console.WriteLine($"Balance: {walletV4R2.Balance.ToString(CoinsFormat.Coin)} TON");

// The address of JettonMaster of the USDT
Address usdtJettonMasterAddress = Address.FromString("EQCxE6mUtQJKFnGfaROTKOt1lZbDiiX1kCixRv7Nw2Id_sDs");

// The address of StonFi router for the GRAM/USDT
Address stonFiRouterAddress = Address.FromString("EQCS4UEa5UaJLzOyyKieqQOQ2P9M-7kXpkO5HnP3Bv250cN3");

Console.WriteLine($"Initializing {nameof(JettonMaster)}");

JettonMaster jettonMaster = await JettonMaster.InitAsync(tonClient, usdtJettonMasterAddress);

Console.WriteLine($"Initializing {nameof(StonFiExchangeProvider)}");

StonFiExchangeProvider exchangeProvider = await StonFiExchangeProvider.InitAsync(
    walletV4R2,
    stonFiRouterAddress,
    jettonMaster
);

Console.WriteLine($"StonFi pool address {exchangeProvider.Pool.Address.ToString(AddressFormat.Friendly)}");

Console.WriteLine("Swapping Grams");

try
{
    await exchangeProvider.SwapAsset0(new DexSwapParams
    {
        Amount = Grams.FromCoins(1),
        MinimumOut = Grams.FromCoins(0.9M),
        QueryId = QueryIdGenerator.GetUInt64(),
        TxTimeout = TimeSpan.FromSeconds(30)
    });

    Console.WriteLine("Swap message sent");
}
catch (Exception e)
{
    Console.WriteLine($"Failed to swap Grams. Error: {e.Message}");
}

Console.WriteLine("Swapping USDT");

try
{
    await exchangeProvider.SwapAsset1(new DexSwapParams
    {
        Amount = Coins.FromCoins(1, jettonMaster.Decimals),
        MinimumOut = Coins.FromCoins(0.9M, jettonMaster.Decimals),
        QueryId = QueryIdGenerator.GetUInt64(),
        TxTimeout = TimeSpan.FromSeconds(30)
    });

    Console.WriteLine("Swap message sent");
}
catch (Exception e)
{
    Console.WriteLine($"Failed to swap USDT. Error: {e.Message}");
}

Console.WriteLine($"Initializing {nameof(StonFiLiquidityProvider)}");

StonFiLiquidityProvider liquidityProvider = await StonFiLiquidityProvider.InitAsync(
    exchangeProvider.Wallet,
    stonFiRouterAddress,
    jettonMaster
);

Console.WriteLine("Depositing liquidity");

try
{
    await liquidityProvider.DepositLiquidity(
        Grams.FromCoins(1),
        Coins.FromCoins(1, jettonMaster.Decimals)
    );

    Console.WriteLine("Deposit liquidity message sent");
}
catch (Exception e)
{
    Console.WriteLine($"Failed to deposit liquidity. Error: {e.Message}");
}