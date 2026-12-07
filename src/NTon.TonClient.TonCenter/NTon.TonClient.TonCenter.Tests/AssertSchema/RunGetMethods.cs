using NTon.Base.TLB.Stack;
using NTon.TLB.Cells;
using NTon.TonClient.TonCenter.V2;

namespace NTon.TonClient.TonCenter.Tests;

public static partial class AssertSchema
{
    public static void RunGetMethodResult(RunGetMethodResult schema)
    {
        Assert.Equal(1234U, schema.GasUsed);
        Assert.Equal(5, schema.Stack.Count);
        Assert.Equal(0, schema.ExitCode);
        TvmStackRecordNum(schema.Stack[0]);
        TvmStackRecordTinyNum(schema.Stack[1]);
        TvmStackRecordCell(schema.Stack[2]);
        TvmStackRecordTuple(schema.Stack[3]);
        TvmStackRecordNull(schema.Stack[4]);
        BlockRaw(schema.BlockId);
        LastTransactionId(schema.LastTransactionId);
    }
    public static void TvmStackRecordNum(ITvmStackRecord schema)
    {
        Assert.Equal(TvmStackRecordType.Num, schema.Type);
        TvmStackNum tvmStackNum = Assert.IsType<TvmStackNum>(schema);

        Assert.Equal(EventId.ToInt256(), tvmStackNum.Value);
    }
    public static void TvmStackRecordTinyNum(ITvmStackRecord schema)
    {
        Assert.Equal(TvmStackRecordType.Num, schema.Type);
        TvmStackNum tvmStackNum = Assert.IsType<TvmStackNum>(schema);

        Assert.Equal(1, tvmStackNum.Value);
    }
    public static void TvmStackRecordCell(ITvmStackRecord schema)
    {
        Assert.Equal(TvmStackRecordType.Cell, schema.Type);
        TvmStackCell tvmStackCell = Assert.IsType<TvmStackCell>(schema);

        Assert.Equal(Cell.Empty, tvmStackCell.Cell);
        Assert.NotNull(tvmStackCell.Object);
        TvmStackRecordCellData(tvmStackCell.Object.Value);
        Assert.Single(tvmStackCell.Object.Value.Refs);
        TvmStackRecordCellData(tvmStackCell.Object.Value.Refs[0]);
        Assert.Empty(tvmStackCell.Object.Value.Refs[0].Refs);
        Assert.IsType<VmValueCell>(tvmStackCell.ToVmStackValue());
    }
    public static void TvmStackRecordCellData(CellObject schema)
    {
        Assert.Equal(Boc, schema.Data.Bytes);
        Assert.Equal(123, schema.Data.Length);
        Assert.False(schema.Special);
    }
    public static void TvmStackRecordTuple(ITvmStackRecord schema)
    {
        Assert.Equal(TvmStackRecordType.List, schema.Type);
        TvmStackTuple tvmStackTuple = Assert.IsType<TvmStackTuple>(schema);

        Assert.Single(tvmStackTuple.Elements);
        TvmStackRecordNum(tvmStackTuple.Elements[0]);
        Assert.IsType<VmValueTuple>(tvmStackTuple.ToVmStackValue());
    }
    public static void TvmStackRecordNull(ITvmStackRecord schema)
    {
        Assert.Equal(TvmStackRecordType.List, schema.Type);
        TvmStackTuple tvmStackTuple = Assert.IsType<TvmStackTuple>(schema);

        Assert.Empty(tvmStackTuple.Elements);
        Assert.IsType<VmValueNull>(tvmStackTuple.ToVmStackValue());
    }
}