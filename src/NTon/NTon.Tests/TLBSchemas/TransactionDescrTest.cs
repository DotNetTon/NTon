using NTon.Base.TLB.Transactions;
using NTon.TLB;
using NTon.TLB.Cells;
using Xunit.Sdk;

namespace NTon.Tests.TLBSchemas;

public class TransactionDescrTest
{
    /*[Fact]
    public void DetectType()
    {
        CellSlice slice = new(new byte[] { 0b00000000 });
        Assert.Equal(TransactionDescrType.Ordinary, TransactionDescr.DetectType(ref slice));
        Assert.Equal(4, slice.BitsAvailable);

        slice = new(new byte[] { 0b00010000 });
        Assert.Equal(TransactionDescrType.Storage, TransactionDescr.DetectType(ref slice));
        Assert.Equal(4, slice.BitsAvailable);

        slice = new(new byte[] { 0b00100000 });
        Assert.Equal(TransactionDescrType.TickTock, TransactionDescr.DetectType(ref slice));
        Assert.Equal(5, slice.BitsAvailable);

        slice = new(new byte[] { 0b01000000 });
        Assert.Equal(TransactionDescrType.SplitPrepare, TransactionDescr.DetectType(ref slice));
        Assert.Equal(4, slice.BitsAvailable);

        slice = new(new byte[] { 0b01010000 });
        Assert.Equal(TransactionDescrType.SplitInstall, TransactionDescr.DetectType(ref slice));
        Assert.Equal(4, slice.BitsAvailable);

        slice = new(new byte[] { 0b01100000 });
        Assert.Equal(TransactionDescrType.MergePrepare, TransactionDescr.DetectType(ref slice));
        Assert.Equal(4, slice.BitsAvailable);

        slice = new(new byte[] { 0b01110000 });
        Assert.Equal(TransactionDescrType.MergeInstall, TransactionDescr.DetectType(ref slice));
        Assert.Equal(4, slice.BitsAvailable);

        slice = new(new byte[] { 0b11110000 });
        Assert.Throws<CellSliceException>(() => TransactionDescr.DetectType(ref slice));
    }*/

    [Fact]
    public void DeserializeAccStatusChange()
    {
        CellSlice slice = Cell.BeginParse([0b00000000]);
        AccStatusChange reason = slice.LoadAccStatusChange();
        Assert.Equal(AccStatusChange.Unchanged, reason);
        Assert.Equal(7, slice.BitsAvailable);

        slice = Cell.BeginParse([0b10000000]);
        reason = slice.LoadAccStatusChange();
        Assert.Equal(AccStatusChange.Frozen, reason);
        Assert.Equal(6, slice.BitsAvailable);

        slice = Cell.BeginParse([0b11000000]);
        reason = slice.LoadAccStatusChange();
        Assert.Equal(AccStatusChange.Deleted, reason);
        Assert.Equal(6, slice.BitsAvailable);
    }

    [Fact]
    public void DeserializeComputeSkipReason()
    {
        CellSlice slice = Cell.BeginParse([0b00000000]);
        ComputeSkipReason reason = slice.LoadComputeSkipReason();
        Assert.Equal(ComputeSkipReason.NoState, reason);
        Assert.Equal(6, slice.BitsAvailable);

        slice = Cell.BeginParse([0b01000000]);
        reason = slice.LoadComputeSkipReason();
        Assert.Equal(ComputeSkipReason.BadState, reason);
        Assert.Equal(6, slice.BitsAvailable);

        slice = Cell.BeginParse([0b10000000]);
        reason = slice.LoadComputeSkipReason();
        Assert.Equal(ComputeSkipReason.NoGas, reason);
        Assert.Equal(6, slice.BitsAvailable);

        slice = Cell.BeginParse([0b11000000]);
        reason = slice.LoadComputeSkipReason();
        Assert.Equal(ComputeSkipReason.Suspended, reason);
        Assert.Equal(5, slice.BitsAvailable);

        slice = Cell.BeginParse([0b11100000]);

        try
        {
            slice.LoadComputeSkipReason();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException) { }
    }
}