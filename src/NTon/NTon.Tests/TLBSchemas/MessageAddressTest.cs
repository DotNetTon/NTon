using NTon.Base.TLB.Messages;
using NTon.TLB;
using NTon.TLB.Cells;
using Xunit.Sdk;

namespace NTon.Tests.TLBSchemas;

public class MessageAddressTest
{
    [Fact]
    public void None()
    {
        byte[] data = [0b00100000];
        int bitsCount = 2;
        CellSlice slice = Cell.BeginParse(data, bitsCount: bitsCount);

        // load from parent class MsgAddressExt
        MsgAddressNone address = Assert.IsType<MsgAddressNone>(slice.Load<MsgAddressExt>());
        Assert.Equal(slice.Payload, address.ToCell().Payload.Span);
        Assert.Equal(bitsCount, address.GetPayloadSize());

        // load from parent class MsgAddress
        slice = Cell.BeginParse(data, bitsCount: bitsCount);
        Assert.Equal(address, slice.Load<MsgAddress>());

        // load from self-class MsgAddressNone
        slice = Cell.BeginParse(data, bitsCount: bitsCount);
        Assert.Equal(address, slice.Load<MsgAddressNone>());

        // set wrong payload
        data[0] = 0xE0;
        slice = Cell.BeginParse(data, bitsCount: bitsCount);

        try
        {
            // failed to load from parent class MsgAddressExt
            slice.Load<MsgAddressExt>();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException) { }

        try
        {
            // failed to load from self-class MsgAddressNone
            slice.Load<MsgAddressNone>();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException) { }
    }

    [Fact]
    public void External()
    {
        byte[] data = Convert.FromHexString("60066666666666666666666666666666666666666666666666666666666666666670");
        int bitsCount = 267;
        CellSlice slice = Cell.BeginParse(data, bitsCount: bitsCount);

        // load from parent class MsgAddressExt
        MsgAddressExternal address = Assert.IsType<MsgAddressExternal>(slice.Load<MsgAddressExt>());
        Assert.Equal("3333333333333333333333333333333333333333333333333333333333333333", address.Address.ToString());
        Assert.Equal(256, address.AddressLength);
        Assert.Equal(slice.Payload, address.ToCell().Payload.Span);
        Assert.Equal(bitsCount, address.GetPayloadSize());

        // load from parent class MsgAddress
        slice = Cell.BeginParse(data, bitsCount: bitsCount);
        Assert.Equal(address, slice.Load<MsgAddress>());

        // load from self-class MsgAddressExternal
        slice = Cell.BeginParse(data, bitsCount: bitsCount);
        Assert.Equal(address, slice.Load<MsgAddressExternal>());

        // empty address
        slice = Cell.BeginParse([0x40, 0x10], bitsCount: 11);
        address = slice.Load<MsgAddressExternal>();
        Assert.Equal(ByteArray.Empty, address.Address);
        Assert.Equal(0, address.AddressLength);
        Assert.Equal(slice.Payload, address.ToCell().Payload.Span);
        Assert.Equal(slice.BitsLength, address.GetPayloadSize());

        // set wrong payload
        data[0] = 0xFF;
        slice = Cell.BeginParse(data, bitsCount: bitsCount);

        try
        {
            // failed to load from parent class MsgAddressExt
            slice.Load<MsgAddressExt>();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException) { }

        try
        {
            // failed to load from self-class MsgAddressExternal
            slice.Load<MsgAddressExternal>();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException) { }

        // check constraints
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _ = new MsgAddressExternal { AddressLength = -1 }
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _ = new MsgAddressExternal { AddressLength = MsgAddressExternal.MaxLength + 1 }
        ); 
    }

    [Fact]
    public void Std()
    {
        byte[] data = Convert.FromHexString("9FE66666666666666666666666666666666666666666666666666666666666666670");
        int bitsCount = 267;
        CellSlice slice = Cell.BeginParse(data, bitsCount: bitsCount);

        // load from parent class MsgAddressInt
        MsgAddressStd address = Assert.IsType<MsgAddressStd>(slice.Load<MsgAddressInt>());
        Assert.Null(address.Anycast);
        Assert.Equal(Workchain.Masterchain, address.Workchain);
        Assert.Equal(Hash.FromHex("3333333333333333333333333333333333333333333333333333333333333333"), address.Address);
        Assert.Equal(slice.Payload, address.ToCell().Payload.Span);
        Assert.Equal(bitsCount, address.GetPayloadSize());

        // load from parent class MsgAddress
        slice = Cell.BeginParse(data, bitsCount: bitsCount);
        Assert.Equal(address, slice.Load<MsgAddress>());

        // load from self-class MsgAddressStd
        slice = Cell.BeginParse(data, bitsCount: bitsCount);
        Assert.Equal(address, slice.Load<MsgAddressStd>());

        // set wrong payload
        data[0] = 0x00;
        slice = Cell.BeginParse(data, bitsCount: bitsCount);

        try
        {
            // failed to load from parent class MsgAddressInt
            slice.Load<MsgAddressInt>();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException) { }

        try
        {
            // failed to load from self-class MsgAddressStd
            slice.Load<MsgAddressStd>();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException) { }
    }

    [Fact]
    public void Var()
    {
        byte[] data = Convert.FromHexString("D00FFFFFFFF33333333333333333333333333333333333333333333333333333333333333338");
        int bitsCount = 300;
        CellSlice slice = Cell.BeginParse(data, bitsCount: bitsCount);

        // load from parent class MsgAddressInt
        MsgAddressVar address = Assert.IsType<MsgAddressVar>(slice.Load<MsgAddressInt>());
        Assert.Null(address.Anycast);
        Assert.Equal(Workchain.Masterchain, address.Workchain);
        Assert.Equal(ByteArray.FromHex("3333333333333333333333333333333333333333333333333333333333333333"), address.Address);
        Assert.Equal(data, address.ToCell().Payload);
        Assert.Equal(slice.Payload, address.ToCell().Payload.Span);

        // load from parent class MsgAddress
        slice = Cell.BeginParse(data, bitsCount: bitsCount);
        Assert.Equal(address, slice.Load<MsgAddress>());

        // load from self-class MsgAddressVar
        slice = Cell.BeginParse(data, bitsCount: bitsCount);
        Assert.Equal(address, slice.Load<MsgAddressVar>());

        // empty address
        slice = Cell.BeginParse([0xC0, 0x0F, 0xFF, 0xFF, 0xFF, 0xF8], bitsCount: 44);
        address = slice.Load<MsgAddressVar>();
        Assert.Null(address.Anycast);
        Assert.Equal(Workchain.Masterchain, address.Workchain);
        Assert.Equal(ByteArray.Empty, address.Address);
        Assert.Equal(0, address.AddressLength);
        Assert.Equal(slice.Payload, address.ToCell().Payload.Span);
        Assert.Equal(slice.BitsLength, address.GetPayloadSize());

        // set wrong payload
        data[0] = 0x0F;
        slice = Cell.BeginParse(data, bitsCount: bitsCount);

        try
        {
            // failed to load from parent class MsgAddressInt
            slice.Load<MsgAddressInt>();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException) { }

        try
        {
            // failed to load from self-class MsgAddressVar
            slice.Load<MsgAddressVar>();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException) { }

        // check constraints
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new MsgAddressVar { AddressLength = -1 }
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new MsgAddressVar { AddressLength = MsgAddressVar.MaxLength + 1 }
        );
    }
}