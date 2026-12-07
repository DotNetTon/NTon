using System.Text.Json;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.VarInteger;
using NTon.TonClient.TonConsole.V2;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void BlockId(IBlockId? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new TonNodeBlockId
        {
            Workchain = Workchain.Masterchain,
            SeqNo = 4234234,
            Shard = 1L << 63
        }, schema);
    }
    public static void Transaction(TonApiTransaction schema)
    {
        Assert.Equal(EventId, schema.Hash);
        Assert.Equal(25713146000001U, schema.Lt);
        AccountAddress(schema.Account);
        Assert.True(schema.Success);
        Assert.Equal(1645544908U, schema.UTime);
        Assert.Equal(TonApiAccountStatus.Active, schema.OrigStatus);
        Assert.Equal(TonApiAccountStatus.Active, schema.EndStatus);
        Assert.Equal(new Grams(25713146000001), schema.TotalFees);
        Assert.Equal(new Grams(25713146000001), schema.EndBalance);
        Assert.Equal(TonApiTransactionType.TransOrd, schema.TransactionType);
        Assert.Equal(EventId, schema.StateUpdateOld);
        Assert.Equal(EventId, schema.StateUpdateNew);
        Message(schema.InMsg);
        Assert.Single(schema.OutMessages);
        Message(schema.OutMessages[0]);
        BlockId(schema.Block);
        Assert.Equal(EventId, schema.PrevTransHash);
        Assert.Equal(25713146000001U, schema.PrevTransLt);
        ComputePhase(schema.ComputePhase);
        StoragePhase(schema.StoragePhase);
        CreditPhase(schema.CreditPhase);
        ActionPhase(schema.ActionPhase);
        Assert.Equal(BouncePhaseType.TrPhaseBounceOk, schema.BouncePhase);
        Assert.True(schema.Aborted);
        Assert.True(schema.Destroyed);
        Assert.Equal(Boc, schema.Raw);
    }
    public static void Message(TonApiMessage? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(MsgType.IntMsg, schema.Value.MsgType);
        Assert.Equal(25713146000001UL, schema.Value.CreatedLt);
        Assert.True(schema.Value.IhrDisabled);
        Assert.True(schema.Value.Bounce);
        Assert.True(schema.Value.Bounced);
        Assert.Equal(new Grams(60000000), schema.Value.Value);
        Assert.Single(schema.Value.ValueExtra);
        ExtraCurrency(schema.Value.ValueExtra[0]);
        Assert.Equal(new Grams(5681002), schema.Value.FwdFee);
        Assert.Equal(new Grams(5681002), schema.Value.IhrFee);
        AccountAddress(schema.Value.Destination);
        AccountAddress(schema.Value.Source);
        Assert.Equal(new Grams(5681002), schema.Value.ImportFee);
        Assert.Equal(5681002U, schema.Value.CreatedAt);
        Assert.Equal(0xDEADBEAF, schema.Value.OpCode);
        StateInit(schema.Value.StateInit);
        Assert.Equal(EventId, schema.Value.Hash);
        Assert.Equal(Boc, schema.Value.RawBody);
        Assert.Equal("nft_transfer", schema.Value.DecodedOpName);
        Assert.NotNull(schema.Value.DecodedBody);
        AssertDecodedBody(schema.Value.DecodedBody);
    }
    public static void ComputePhase(ComputePhase? schema)
    {
        Assert.Equal(new ComputePhase
        {
            Skipped = true,
            SkipReason = TonApiComputeSkipReason.NoState,
            Success = true,
            GasFees = new Grams(1000),
            GasUsed = new Grams(10000),
            VmSteps = 5U,
            ExitCode = 0,
            ExitCodeDescription = "string"
        }, schema);
    }
    public static void StoragePhase(StoragePhase? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new Grams(25713146000001), schema.Value.FeesCollected);
        Assert.Equal(new Grams(25713146000001), schema.Value.FeesDue);
        Assert.Equal(AccStatusChange.Unchanged, schema.Value.StatusChange);
    }
    public static void CreditPhase(CreditPhase? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new Grams(100), schema.Value.FeesCollected);
        Assert.Equal(new Grams(1000), schema.Value.Credit);
    }
    public static void ActionPhase(ActionPhase? schema)
    {
        Assert.NotNull(schema);
        Assert.True(schema.Value.Success);
        Assert.Equal(5, schema.Value.ResultCode);
        Assert.Equal(5, schema.Value.TotalActions);
        Assert.Equal(5, schema.Value.SkippedActions);
        Assert.Equal(new Grams(1000), schema.Value.FwdFees);
        Assert.Equal(new Grams(1000), schema.Value.TotalFees);
        Assert.Equal("string", schema.Value.ResultCodeDescription);
    }
    public static void StateInit(TonApiStateInit? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(Boc, schema.Value.Boc);
        Assert.Single(schema.Value.Interfaces);
        Assert.Equal("string", schema.Value.Interfaces[0]);
    }
    public static void ReducedBlock(ReducedBlock schema)
    {
        Assert.Equal(Workchain.Masterchain, schema.Workchain);
        Assert.Equal(1L << 63, schema.Shard);
        Assert.Equal(21734019U, schema.SeqNo);
        BlockId(schema.MasterRef);
        Assert.Equal(130, schema.TxQuantity);
        Assert.Equal(2381401100, schema.UTime);
        Assert.Single(schema.ShardsBlocks);
        BlockId(schema.ShardsBlocks[0]);
        Assert.Single(schema.Parent);
        BlockId(schema.Parent[0]);
    }
    public static void BlockchainBlock(BlockchainBlock? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(5, schema.Value.TxQuantity);
        Assert.Equal(Workchain.Masterchain, schema.Value.Workchain);
        Assert.Equal(1L << 63, schema.Value.Shard);
        Assert.Equal(4234234U, schema.Value.SeqNo);
        Assert.Equal(5, schema.Value.TxQuantity);
        Assert.Equal(EventId, schema.Value.RootHash);
        Assert.Equal(EventId, schema.Value.FileHash);
        Assert.Equal(NetworkType.Main, schema.Value.GlobalId);
        Assert.Equal(0, schema.Value.Version);
        Assert.False(schema.Value.AfterMerge);
        Assert.False(schema.Value.BeforeSplit);
        Assert.False(schema.Value.AfterSplit);
        Assert.False(schema.Value.WantSplit);
        Assert.True(schema.Value.WantMerge);
        Assert.False(schema.Value.KeyBlock);
        Assert.Equal(1591474123U, schema.Value.GenUTime);
        Assert.Equal(6826225000000UL, schema.Value.StartLt);
        Assert.Equal(6826225000004UL, schema.Value.EndLt);
        Assert.Equal(0U, schema.Value.VertSeqNo);
        Assert.Equal(69590U, schema.Value.GenCatchainSeqNo);
        Assert.Equal(4234231U, schema.Value.MinRefMcSeqNo);
        Assert.Equal(4233720U, schema.Value.PrevKeyBlockSeqNo);
        Assert.Equal(3U, schema.Value.GenSoftwareVersion);
        Assert.Equal(46U, schema.Value.GenSoftwareCapabilities);
        BlockId(schema.Value.MasterRef);
        Assert.NotNull(schema.Value.PrevRefs);
        Assert.Single(schema.Value.PrevRefs);
        BlockId(schema.Value.PrevRefs[0]);
        Assert.Equal(1, schema.Value.InMsgDescrLength);
        Assert.Equal(0, schema.Value.OutMsgDescrLength);
        Assert.Equal(EventId, schema.Value.RandSeed);
        Assert.Equal(EventId, schema.Value.CreatedBy);
        BlockValueFlow(schema.Value.ValueFlow);
    }
    public static void BlockValueFlow(BlockValueFlow? schema)
    {
        Assert.NotNull(schema);
        BlockValueFlow(schema.Value.Burned);
        BlockValueFlow(schema.Value.FromPrevBlk);
        BlockValueFlow(schema.Value.ToNextBlk);
        BlockValueFlow(schema.Value.Imported);
        BlockValueFlow(schema.Value.Exported);
        BlockValueFlow(schema.Value.FeesCollected);
        BlockValueFlow(schema.Value.FeesImported);
        BlockValueFlow(schema.Value.Recovered);
        BlockValueFlow(schema.Value.Created);
        BlockValueFlow(schema.Value.Minted);
    }
    public static void BlockValueFlow(BlockCurrencyCollection? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new Grams(10000000000), schema.Value.Grams);
        Assert.Single(schema.Value.Other);
        Assert.Equal(new()
        {
            Id = 4294967279,
            Value = (MissingValues.UInt256)10000000000
        }, schema.Value.Other[0]);
    }
    public static void BlockShard(BlockShard schema)
    {
        BlockId(schema.LastKnownBlockId);
        BlockchainBlock(schema.LastKnownBlock);
    }
    public static void Validators(TonApiValidators schema)
    {
        Assert.Equal(123456789U, schema.ElectAt);
        Assert.Equal(123456789U, schema.ElectClose);
        Assert.Equal(new Grams(123456789), schema.MinStake);
        Assert.Equal(new Grams(123456789), schema.TotalStake);
        Assert.Single(schema.Validators);
    }
    public static void Validator(TonApiValidator schema)
    {
        Assert.Equal(Address, schema.Address);
        Assert.Equal(EventId, schema.AdnlAddress);
        Assert.Equal(new Grams(123456789), schema.Stake);
        Assert.Equal(123456789, schema.MaxFactor);
    }
    public static void BlockchainRawAccount(BlockchainRawAccount schema)
    {
        Assert.Equal(Address, schema.Address);
        Assert.Equal(new Grams(123456789), schema.Balance);
        Assert.NotNull(schema.ExtraBalance);
        Assert.Single(schema.ExtraBalance);
        Assert.Equal(new VarUInt32(663333333334), schema.ExtraBalance[239]);
        Assert.Equal(Boc, schema.Code);
        Assert.Equal(Boc, schema.Data);
        Assert.Equal(123456789U, schema.LastTransactionLt);
        Assert.Equal(EventId, schema.LastTransactionHash);
        Assert.Equal(EventId, schema.FrozenHash);
        Assert.Equal(TonApiAccountStatus.Active, schema.Status);
        AccountStorageInfo(schema.Storage);
        Assert.NotNull(schema.Libraries);
        Assert.Single(schema.Libraries);
        Library(schema.Libraries[0]);
    }
    public static void Library(TonApiLibrary schema)
    {
        Assert.True(schema.Public);
        Assert.Equal(Boc, schema.Root);
    }
    public static void AccountStorageInfo(AccountStorageInfo schema)
    {
        Assert.Equal(new AccountStorageInfo
        {
            UsedCells = 567U,
            UsedBits = 567U,
            PublicUsedCells = 567U,
            LastPaid = 1720860269U,
            DuePayment = new Grams(567),
        }, schema);
    }
    public static void BlockchainAccountInspect(BlockchainAccountInspect schema)
    {
        Assert.Equal(Boc, schema.Code);
        Assert.Equal("string", schema.DisassembledCode);
        Assert.Equal(EventId, schema.CodeHash);
        Assert.Single(schema.Methods);
        Method(schema.Methods[0]);
        Assert.Equal(CodeCompiler.FunC, schema.Compiler);
        Source(schema.Source);
    }
    public static void Method(TonApiMethod schema)
    {
        Assert.Equal(new TonApiMethod
        {
            Id = 1234567890,
            Method = "get_something"
        }, schema);
    }
    public static void Source(Source? schema)
    {
        Assert.NotNull(schema);
        Assert.Single(schema.Value.Files);
    }
    public static void SourceFile(SourceFile schema)
    {
        Assert.Equal(new SourceFile
        {
            Name = "string",
            Content = "string",
            IsEntryPoint = false,
            IsStdLib = false,
            IncludeInCommand = false
        }, schema);
    }
    public static void MethodExecutionResult(MethodExecutionResult schema)
    {
        Assert.True(schema.Success);
        Assert.Equal(0, schema.ExitCode);
        Assert.NotNull(schema.Decoded);
        Assert.Equal(3, schema.Stack.Count);
        TvmStackRecordCell(schema.Stack[0]);
        TvmStackRecordNum(schema.Stack[1]);
        TvmStackRecordTuple(schema.Stack[2]);
        AssertExecutionResult(schema.Decoded);
    }
    public static void TvmStackRecordCell(TvmStackRecord schema)
    {
        Assert.Equal(TvmStackRecordType.Cell, schema.Type);
        Assert.NotNull(schema.Cell);
        Assert.True(schema.Cell.ToBytes().AsSpan().SequenceEqual(Boc.Span));
    }
    public static void TvmStackRecordNum(TvmStackRecord schema)
    {
        Assert.Equal(TvmStackRecordType.Num, schema.Type);
        Assert.NotNull(schema.Num);
        Assert.Equal(EventId.ToInt256(), schema.Num);
    }
    public static void TvmStackRecordTuple(TvmStackRecord schema)
    {
        Assert.Equal(TvmStackRecordType.Tuple, schema.Type);
        Assert.NotNull(schema.Tuple);
        Assert.Equal(2, schema.Tuple.Count);
        Assert.Equal(TvmStackRecordType.Null, schema.Tuple[0].Type);
        Assert.Equal(TvmStackRecordType.Nan, schema.Tuple[1].Type);
    }
    private static void AssertDecodedBody(IReadOnlyDictionary<string, object> decodedBody)
    {
        JsonElement key = Assert.IsType<JsonElement>(decodedBody["key"]);
        Assert.Equal(JsonValueKind.String, key.ValueKind);
        Assert.Equal("value", key.Deserialize<string>());
    }
    private static void AssertExecutionResult(IReadOnlyDictionary<string, object> executionResult)
    {
        JsonElement publicKey = Assert.IsType<JsonElement>(executionResult["public_key"]);
        Assert.Equal(JsonValueKind.String, publicKey.ValueKind);
        Assert.Equal("78748", publicKey.Deserialize<string>());
    }
}