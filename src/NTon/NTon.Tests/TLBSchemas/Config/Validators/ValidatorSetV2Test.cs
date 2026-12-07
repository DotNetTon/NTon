using NTon.Base.TLB.Config;
using NTon.Base.TLB.Crypto;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Cells;
using UInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Tests.TLBSchemas;

public class ValidatorSetV2Test : ValidatorSetTest<ValidatorSetV2, ValidatorDescriptionV2>
{
    protected override ValidatorSetV2 CreateSet(
        ValidatorDescription[] validators,
        ushort main,
        uint timeSince = 0,
        uint timeUntil = 0
    )
    {
        return new(validators)
        {
            UTimeSince = timeSince,
            UTimeUntil = timeUntil,
            Main = main
        };
    }
    protected override ValidatorDescriptionV2 CreateValidator(Hash publicKey, ulong weight)
        => new() { PublicKey = new() { PubKey = publicKey }, Weight = weight };
    protected override Cell CreateSetAsCell(
        IDictionary<UInt16, ValidatorDescription> validators,
        int total,
        int main,
        ulong totalWeight = 0,
        uint timeSince = 0,
        uint timeUntil = 0
    )
    {
        HashMapE<UInt16, ValidatorDescription> hashMap = new(validators, UInt16.BitsCount);
        CellBuilder builder = Cell.BeginCell();
        builder.StoreUInt8(ValidatorSetV2.OpCode);
        builder.StoreUInt32(timeSince);
        builder.StoreUInt32(timeUntil);
        builder.StoreUInt16((ushort)total);
        builder.StoreUInt16((ushort)main);
        builder.StoreUInt64(totalWeight);
        builder.StoreSchema(hashMap);

        return builder.EndCell();
    }
    protected override Cell CreateValidatorAsCell(Hash publicKey, ulong weight)
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreUInt8(ValidatorDescriptionV2.OpCode);
        builder.StoreUInt32(SigPubKey.OpCode);
        builder.StoreSchema(publicKey);
        builder.StoreUInt64(weight);
        builder.StoreSchema(Hash.CreateRandom());

        return builder.EndCell();
    }

    [Fact]
    public void EmptyList()
    {
        Dictionary<UInt16, ValidatorDescription> validators = new();
        Cell cell = CreateSetAsCell(validators, 1, 1);

        CellSliceException ex = Assert.Throws<CellSliceException>(() => cell.Load<ValidatorSet>());
        Assert.Equal(
            $"The property '{nameof(ValidatorSet.Total)}' isn't equals to number of validators.",
            ex.Message
        );
    }

    [Fact]
    public void WrongTotalWeight()
    {
        Dictionary<UInt16, ValidatorDescription> validators = new()
        {
            { 0, CreateValidator(Hash.CreateRandom(), 1) },
            { 1, CreateValidator(Hash.CreateRandom(), 3) }
        };
        Cell cell = CreateSetAsCell(validators, validators.Count, 1, 3);

        CellSliceException ex = Assert.Throws<CellSliceException>(() => cell.Load<ValidatorSet>());
        Assert.Equal(
            $"The property '{nameof(ValidatorSet.TotalWeight)}' isn't equals to calculated total weight.",
            ex.Message
        );
    }
}