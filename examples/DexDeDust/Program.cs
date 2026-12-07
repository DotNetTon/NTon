using NTon;
using NTon.Base.TLB.Currency;
using NTon.Dex.DeDust;
using NTon.Dex.DeDust.TLB;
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

Console.WriteLine($"Initializing {nameof(JettonMaster)}");

JettonMaster jettonMaster = await JettonMaster.InitAsync(tonClient, usdtJettonMasterAddress);

Console.WriteLine($"Initializing {nameof(DeDustExchangeProvider)}");

DeDustExchangeProvider exchangeProvider = await DeDustExchangeProvider.InitAsync(
    walletV4R2,
    jettonMaster,
    PoolType.Volatile
);

Console.WriteLine($"DeDust vault0 address {exchangeProvider.Vault0.Address.ToString(AddressFormat.Friendly)}");
Console.WriteLine($"DeDust vault1 address {exchangeProvider.Vault1.Address.ToString(AddressFormat.Friendly)}");
Console.WriteLine($"DeDust pool address {exchangeProvider.Pool.Address.ToString(AddressFormat.Friendly)}");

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

Console.WriteLine($"Initializing {nameof(DeDustLiquidityProvider)}");

DeDustLiquidityProvider liquidityProvider = await DeDustLiquidityProvider.InitAsync(
    exchangeProvider.Wallet,
    exchangeProvider.Vault0.Asset,
    exchangeProvider.Vault1.Asset,
    PoolType.Volatile
);

Console.WriteLine("Depositing liquidity");

try
{
    await liquidityProvider.DepositLiquidity(new DepositLiquidityParams
    {
        PoolParams = new PoolParams
        {
            Asset0 = exchangeProvider.Vault0.Asset,
            Asset1 = exchangeProvider.Vault1.Asset,
            PoolType = PoolType.Volatile
        },
        Asset0TargetBalance = Grams.FromCoins(1),
        Asset1TargetBalance = Coins.FromCoins(1, jettonMaster.Decimals),
        MinLpAmount = Coins.FromCoins(1),
    });
    
    Console.WriteLine("Deposit liquidity message sent");
}
catch (Exception e)
{
    Console.WriteLine($"Failed to deposit liquidity. Error: {e.Message}");
}