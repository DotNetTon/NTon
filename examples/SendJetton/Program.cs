using NTon;
using NTon.Base.TLB.Currency;
using NTon.Jetton;
using NTon.TonClient.TonCenter.V2;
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

Console.WriteLine($"Initializing {nameof(JettonWallet)}");

JettonWallet jettonWallet = await JettonWallet.InitAsync(walletV4R2, jettonMaster);

Console.WriteLine($"{nameof(JettonWallet)} initialized");
Console.WriteLine($"Jetton wallet address: {jettonWallet.Address.ToString(AddressFormat.Friendly)}");
Console.WriteLine($"Balance: {jettonWallet.JettonBalance.ToString(CoinsFormat.Coin)} USDT");

Coins valueToSend = Coins.FromCoins(1M, jettonMaster.Decimals);

if (jettonWallet.JettonBalance > valueToSend)
{
    Console.WriteLine("Sending USDTs to himself...");

    await jettonWallet.Transfer(walletV4R2.Address, valueToSend);

    Console.WriteLine("Message sent");
}
else
{
    Console.WriteLine("Not enough USDT to send");
}

Console.WriteLine("To stop the app, press any key.");
Console.WriteLine();
Console.ReadKey();