using NTon.Base.TLB.Config;
using NTon.Base.TLB.Crypto;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Cells;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Tests.TLBSchemas;

public class ValidatorSetV1Test : ValidatorSetTest<ValidatorSetV1, ValidatorDescriptionV1>
{
    protected override ValidatorSetV1 CreateSet(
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
    protected override ValidatorDescriptionV1 CreateValidator(Hash publicKey, ulong weight)
        => new() { PublicKey = new() { PubKey = publicKey }, Weight = weight };
    protected override Cell CreateSetAsCell(
        IDictionary<TLBUInt16, ValidatorDescription> validators,
        int total,
        int main,
        ulong totalWeight = 0,
        uint timeSince = 0,
        uint timeUntil = 0
    )
    {
        HashMap<TLBUInt16, ValidatorDescription> hashMap = new(validators, TLBUInt16.BitsCount);
        CellBuilder builder = Cell.BeginCell();
        builder.StoreUInt8(ValidatorSetV1.OpCode);
        builder.StoreUInt32(timeSince);
        builder.StoreUInt32(timeUntil);
        builder.StoreUInt16((ushort)total);
        builder.StoreUInt16((ushort)main);
        builder.StoreSchema(hashMap);

        return builder.EndCell();
    }
    protected override Cell CreateValidatorAsCell(Hash publicKey, ulong weight)
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreUInt8(ValidatorDescriptionV1.OpCode);
        builder.StoreUInt32(SigPubKey.OpCode);
        builder.StoreSchema(publicKey);
        builder.StoreUInt64(weight);

        return builder.EndCell();
    }

    [Fact]
    public void EmptyList()
    {
        Dictionary<TLBUInt16, ValidatorDescription> validators = new();

        CellBuilderException ex = Assert.Throws<CellBuilderException>(() => CreateSetAsCell(validators, 1, 1));
        Assert.Equal("Can't serialize empty hashmap.", ex.Message);
    }
}