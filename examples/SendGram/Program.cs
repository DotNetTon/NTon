using NTon;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Text;
using NTon.TonClient.TonCenter.V2;
using NTon.Wallets;
using NTon.Wallets.V4;

//string[] passPhrase = ["insert", "your", "24", "word", "passphrase"];
string[] passPhrase = "dirt, diary, antique, nature, car, skull, master, assume, ability, identify, escape, settle, party, flash, angle, grit, february, lobster, mask, object, topic, left, decorate, deal".Split(", ");
Mnemonic mnemonic = new(passPhrase);
TonCenterClient tonClient = new(NetworkType.Test);

Console.WriteLine($"Initializing {nameof(WalletV4R2)}");

WalletV4R2 walletV4R2 = await WalletV4R2.InitAsync(new()
{
    Client = tonClient,
    KeyPair = mnemonic.KeyPair,
});

Console.WriteLine($"{nameof(WalletV4R2)} initialized");
Console.WriteLine($"Wallet address: {walletV4R2.Address.ToString(AddressFormat.Friendly)}");
Console.WriteLine($"Balance: {walletV4R2.Balance.ToString(CoinsFormat.Coin)} TON");

Grams valueToSend = Grams.FromCoins(0.001M);

if (walletV4R2.Balance > valueToSend)
{
    Console.WriteLine("Sending GRAMs to himself...");

    await walletV4R2.Transfer(new WalletTransfer(walletV4R2.Address)
    {
        Amount = valueToSend,
        Data = new TextComment("Hello, World!")
    });

    Console.WriteLine("Message sent");
}
else
{
    Console.WriteLine("Not enough TON to send");
}

Console.WriteLine("To stop the app, press any key.");
Console.WriteLine();
Console.ReadKey();