using NTon;
using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Text;
using NTon.Contracts;
using NTon.Jetton;
using NTon.Jetton.TLB;
using NTon.TLB;
using NTon.TonClient.DataStreams;
using NTon.TonClient.TonCenter.V2;
using NTon.TonClient.TonStream.V1;

TonStreamClient tonClient = new(NetworkType.Main);
tonClient.Streaming.OnError += Console.WriteLine;

// The address of JettonMaster of the USDT
Address usdtJettonMasterAddress = Address.FromString("EQCxE6mUtQJKFnGfaROTKOt1lZbDiiX1kCixRv7Nw2Id_sDs");

// The address of Binance deposit wallet v3r2
Address binanceWalletAddress = Address.FromString("UQD5mxRgCuRNLxKxeOjG6r14iSroLF5FtomPnet-sgP5xI-e");
SmartContract binanceWallet = new(tonClient, binanceWalletAddress, AccountStatus.Active);

// The address of Binance JettonWallet for USDT jetton
IAddress jettonWalletAddress;

// The number of decimals for USDT jetton
int decimals;

// For programmatically retrieving the address of Binance JettonWallet for USDT jetton,
// change the value of this variable to 'true'
bool requestJettonWalletAddress = false;

if (requestJettonWalletAddress)
{
    Console.WriteLine("Retrieving the address of Binance JettonWallet for USDT");

    TonCenterClient tonCenterClient = new(NetworkType.Main);
    JettonMaster jettonMaster = await JettonMaster.InitAsync(tonCenterClient, usdtJettonMasterAddress).ConfigureAwait(false);
    jettonWalletAddress = await jettonMaster.GetWalletAddress(binanceWalletAddress).ConfigureAwait(false);
    decimals = jettonMaster.Decimals;

    Console.WriteLine($"The JettonWallet address retrieved - {jettonWalletAddress.ToString(AddressFormat.Friendly)}");
}
else
{
    jettonWalletAddress = Address.FromString("EQCM7pu2eD2mJQU3hbyqOpnUSVUsWgWY2FnTXGVdU8uU4Ddb");
    decimals = 6;
}

await using IAccountStream accountStream = binanceWallet.GetAccountStream();
accountStream.OnAccountTransaction += transaction =>
{
    if (
        transaction.InMessage is not { Info: IntMsgInfo intMsgInfo } ||
        intMsgInfo.Bounced ||
        intMsgInfo.Source is not MsgAddressStd msgSourceAddress
    )
    {
        return;
    }

    Console.WriteLine($"Received transaction {transaction.GetHash()}");

    Any any = (Any)transaction.InMessage.Body;

    try
    {
        if (any.TryCast(out IOpCodeTLBSchema? schema))
        {
            if (schema is JettonTransferNotify jettonTransferNotify)
            {
                if (msgSourceAddress.AddressEquals(jettonWalletAddress))
                {
                    if (jettonTransferNotify.Sender is not MsgAddressStd msgAddressStd)
                    {
                        Console.WriteLine("Invalid sender's address");
                        Console.WriteLine(jettonTransferNotify.Sender);
                    }
                    else
                    {
                        string comment = string.Empty;

                        if (jettonTransferNotify.ForwardPayload.TryCastTo(out TextComment? jettonJextComment))
                            comment = jettonJextComment.Text;

                        jettonTransferNotify.Amount.Decimals = decimals;

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(
                            "Receivied {0} USDT from {1} with message \"{2}\"",
                            jettonTransferNotify.Amount.ToString(CoinsFormat.Coin),
                            msgAddressStd.ToString(AddressFormat.Friendly),
                            comment
                        );
                    }
                }
                else
                {
                    Console.WriteLine("Receivied unknown jettons");
                }
            }
            else if(schema is TextComment textComment)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine(
                    "Receivied {0} TON from {1} with message \"{2}\"",
                    intMsgInfo.Value.Grams.ToString(CoinsFormat.Coin),
                    msgSourceAddress.ToString(AddressFormat.Friendly),
                    textComment.Text
                );
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Transaction has unhandled schema {schema.GetType().Name}");
            }
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(
                "Receivied {0} TON from {1} without message",
                intMsgInfo.Value.Grams.ToString(CoinsFormat.Coin),
                msgSourceAddress.ToString(AddressFormat.Friendly)
            );
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(ex);
    }

    Console.WriteLine();
    Console.ResetColor();
};

await accountStream.StartAsync();

Console.WriteLine("Waiting transactions...");
Console.WriteLine("To stop the app, press any key.");
Console.WriteLine();
Console.ReadKey();