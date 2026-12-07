using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.DeDust.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.DeDust.Tests.TLBSchemas;

public class SwapTest
{
    private static readonly MsgAddressStd WalletAddress = new()
    {
        Address = Hash.FromHex("1111111111111111111111111111111111111111111111111111111111111111")
    };
    private static readonly MsgAddressStd PoolAddress = new()
    {
        Address = Hash.FromHex("2222222222222222222222222222222222222222222222222222222222222222")
    };

    [Fact]
    public void NativeVaultSwap()
    {
        NativeVaultSwap nativeVaultSwap = new()
        {
            QueryId = 1,
            Amount = Grams.One,
            Step = new()
            {
                Params = new()
                {
                    Kind = false,
                    Limit = 100,
                    Next = new()
                    {
                        Params = new()
                        {
                            Kind = false,
                            Limit = 100,
                            Next = null
                        },
                        PoolAddress = WalletAddress
                    }
                },
                PoolAddress = PoolAddress
            },
            Params = new()
            {
                Deadline = new() { Value = 123456789 },
                RecipientAddr = WalletAddress,
                ReferralAddr = PoolAddress,
                FulfillPayload = Any.Empty,
                RejectPayload = Any.Empty
            }
        };

        Cell cell = nativeVaultSwap.ToCell();
        Hash hash = Hash.FromHex("7C2F7481382A33BE7C85F084E47E016A56D082C1321356FC4427AA3E7C3FA483");

        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(nativeVaultSwap, cell.Load<NativeVaultSwap>());
    }

    [Fact]
    public void JettonVaultSwap()
    {
        JettonVaultSwap jettonVaultSwap = new()
        {
            Step = new()
            {
                Params = new()
                {
                    Kind = false,
                    Limit = 100,
                    Next = new()
                    {
                        Params = new()
                        {
                            Kind = false,
                            Limit = 100,
                            Next = null
                        },
                        PoolAddress = WalletAddress
                    }
                },
                PoolAddress = PoolAddress
            },
            Params = new()
            {
                Deadline = new() { Value = 123456789 },
                RecipientAddr = WalletAddress,
                ReferralAddr = PoolAddress,
                FulfillPayload = Any.Empty,
                RejectPayload = Any.Empty
            }
        };

        Cell cell = jettonVaultSwap.ToCell();
        Hash hash = Hash.FromHex("4592502A819DB9029F9F90ACCC40E8E928E00596EE9C3B314EBCFB140FFC604D");

        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(jettonVaultSwap, cell.Load<JettonVaultSwap>());
    }

    [Fact]
    public void SwapEvent()
    {
        SwapEvent swapEvent = new()
        {
            AssetIn = new JettonAsset(WalletAddress),
            AssetOut = new JettonAsset(PoolAddress),
            AmountIn = Coins.MaxValue - Coins.One,
            AmountOut = Coins.MaxValue,
            SenderAddress = new MsgAddressStd(WalletAddress),
            ReferralAddress = new MsgAddressStd(PoolAddress),
            Reserve0 = Coins.MaxValue - Coins.One,
            Reserve1 = Coins.MaxValue,
        };

        Cell cell = swapEvent.ToCell();
        Hash hash = Hash.FromHex("6313A49C20ED491ED804E2292424C21C2C27D82D1E57FACD685E3CCD6D1BEBBA");

        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(swapEvent, cell.Load<SwapEvent>());
    }
}