using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.VarInteger;
using NTon.TLB.Cells;

namespace NTon.Wallets.Tests;

public class WalletTransferTest
{
    private readonly Address _address = Address.CreateRandom();

    [Fact]
    public void DefaultParams()
    {
        WalletTransfer walletTransfer = new(_address);

        Assert.Equal(_address, walletTransfer.Address);
        Assert.Equal(Grams.Zero, walletTransfer.Amount);
        Assert.Equal(MessageMode.PayTransferFeesSeparately | MessageMode.IgnoreAnyErrors, walletTransfer.Mode);
        Assert.Null(walletTransfer.StateInit);
        Assert.Null(walletTransfer.Data);
        Assert.True(walletTransfer.IhrDisabled);
        Assert.True(walletTransfer.Bounce);

        MessageRelaxed message = walletTransfer.CreateMessage();

        Assert.Null(message.Init);
        Assert.Equal(Any.Empty, message.Body);
        IntMsgInfoRelaxed info = Assert.IsType<IntMsgInfoRelaxed>(message.Info);
        Assert.True(info.IhrDisabled);
        Assert.True(info.Bounce);
        Assert.False(info.Bounced);
        Assert.Equal(MsgAddress.None, info.Source);
        Assert.IsType<MsgAddressStd>(info.Destination);
        Assert.Equal(new MsgAddressStd(_address), info.Destination);
        Assert.Equal(Grams.Zero, info.Value.Grams);
        Assert.Empty(info.Value.Other);
        Assert.Equal(VarUInt16.Zero, info.ExtraFlags);
        Assert.Equal(Grams.Zero, info.FwdFee);
    }

    [Fact]
    public void OtherParams()
    {
        WalletTransfer walletTransfer = new(_address)
        {
            Amount = Grams.FromCoins(1),
            Mode = MessageMode.DestroyAccount,
            StateInit = new() { Code = Cell.Empty },
            Data = Grams.FromCoins(111),
            IhrDisabled = false,
            Bounce = false
        };

        MessageRelaxed message = walletTransfer.CreateMessage();

        Assert.NotNull(message.Init);
        Assert.Equal(walletTransfer.StateInit, message.Init);
        Assert.Equal(walletTransfer.Data, message.Body);
        IntMsgInfoRelaxed info = Assert.IsType<IntMsgInfoRelaxed>(message.Info);
        Assert.False(info.IhrDisabled);
        Assert.False(info.Bounce);
        Assert.False(info.Bounced);
        Assert.Equal(MsgAddress.None, info.Source);
        Assert.IsType<MsgAddressStd>(info.Destination);
        Assert.Equal(new MsgAddressStd(_address), info.Destination);
        Assert.Equal(walletTransfer.Amount, info.Value.Grams);
        Assert.Empty(info.Value.Other);
        Assert.Equal(VarUInt16.Zero, info.ExtraFlags);
        Assert.Equal(Grams.Zero, info.FwdFee);
    }
}