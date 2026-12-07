using NTon.Base.TLB.Config;
using NTon.TLB;
using NTon.TLB.Cells;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Tests.TLBSchemas;

public abstract class ValidatorSetTest<TSet, TValidator>
    where TSet : ValidatorSet
    where TValidator : ValidatorDescription
{
    protected abstract TSet CreateSet(
        ValidatorDescription[] validators,
        ushort main,
        uint timeSince = 0,
        uint timeUntil = 0
    );
    protected abstract TValidator CreateValidator(Hash publicKey, ulong weight);
    protected abstract Cell CreateSetAsCell(
        IDictionary<TLBUInt16, ValidatorDescription> validators,
        int total,
        int main,
        ulong totalWeight = 0,
        uint timeSince = 0,
        uint timeUntil = 0
    );
    protected abstract Cell CreateValidatorAsCell(Hash publicKey, ulong weight);

    [Fact]
    public void FromList()
    {
        ValidatorDescription[] validators =
        [
            CreateValidator(Hash.CreateRandom(), 1),
            CreateValidator(Hash.CreateRandom(), 3)
        ];
        TSet validatorSet = CreateSet(validators, 1, 123, 456);

        Assert.Equal(2, validatorSet.Total);
        Assert.Equal(4UL, validatorSet.TotalWeight);
        Assert.Equal(validators, validatorSet.List);

        TSet result = Assert.IsType<TSet>(validatorSet.ToCell().Load<ValidatorSet>());

        Assert.Equal(validatorSet.UTimeSince, result.UTimeSince);
        Assert.Equal(validatorSet.UTimeUntil, result.UTimeUntil);
        Assert.Equal(validatorSet.Total, result.Total);
        Assert.Equal(validatorSet.Main, result.Main);
        Assert.Equal(validatorSet.TotalWeight, result.TotalWeight);
        Assert.True(validators.SequenceEqual(result.List));
    }

    [Fact]
    public void FromListWeightOverflow()
    {
        ValidatorDescription[] validators =
        [
            CreateValidator(Hash.CreateRandom(), 1),
            CreateValidator(Hash.CreateRandom(), ulong.MaxValue)
        ];

        Assert.Throws<OverflowException>(() => CreateSet(validators, 1));
    }

    [Fact]
    public void FromListWeightExceeded()
    {
        ValidatorDescription[] validators =
        [
            CreateValidator(Hash.CreateRandom(), 1),
            CreateValidator(Hash.CreateRandom(), ulong.MaxValue - 1)
        ];
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => CreateSet(validators, 1)
        );

        Assert.Equal(nameof(ValidatorSet.TotalWeight), ex.ParamName);
    }

    [Fact]
    public void WrongTotal()
    {
        Dictionary<TLBUInt16, ValidatorDescription> validators = new()
        {
            { 0, CreateValidator(Hash.CreateRandom(), 1) },
            { 1, CreateValidator(Hash.CreateRandom(), 1) }
        };
        Cell cell = CreateSetAsCell(validators, 10, 1);

        CellSliceException ex = Assert.Throws<CellSliceException>(() => cell.Load<ValidatorSet>());
        Assert.Equal(
            $"The property '{nameof(ValidatorSet.Total)}' isn't equals to number of validators.",
            ex.Message
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void WrongMain(ushort main)
    {
        Dictionary<TLBUInt16, ValidatorDescription> validators = new()
        {
            { 0, CreateValidator(Hash.CreateRandom(), 1) },
            { 1, CreateValidator(Hash.CreateRandom(), 1) }
        };
        Cell cell = CreateSetAsCell(validators, validators.Count, main);

        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => cell.Load<ValidatorSet>());
        Assert.Equal(nameof(ValidatorSet.Main), ex.ParamName);
    }

    [Fact]
    public void WrongHashMapKeys()
    {
        Dictionary<TLBUInt16, ValidatorDescription> validators = new()
        {
            { 0, CreateValidator(Hash.CreateRandom(), 1) },
            { 2, CreateValidator(Hash.CreateRandom(), 1) }
        };
        Cell cell = CreateSetAsCell(validators, validators.Count, 1);

        CellSliceException ex = Assert.Throws<CellSliceException>(() => cell.Load<ValidatorSet>());
        Assert.Equal("The hashmap keys of the validators are not sequential.", ex.Message);
    }

    [Fact]
    public void DuplicatePublicKeys()
    {
        Hash duplicate = Hash.CreateRandom();
        Dictionary<TLBUInt16, ValidatorDescription> validators = new()
        {
            { 0, CreateValidator(duplicate, 1) },
            { 1, CreateValidator(duplicate, 1) }
        };
        Cell cell = CreateSetAsCell(validators, validators.Count, 1);

        CellSliceException ex = Assert.Throws<CellSliceException>(() => cell.Load<ValidatorSet>());
        Assert.Equal($"Found duplicate '{duplicate}' in unique list.", ex.Message);
    }

    [Fact]
    public void TotalWeightOverflow()
    {
        Dictionary<TLBUInt16, ValidatorDescription> validators = new()
        {
            { 0, CreateValidator(Hash.CreateRandom(), 1) },
            { 1, CreateValidator(Hash.CreateRandom(), ulong.MaxValue) }
        };
        Cell cell = CreateSetAsCell(validators, validators.Count, 1);

        Assert.Throws<OverflowException>(() => cell.Load<ValidatorSet>());
    }

    [Fact]
    public void TotalWeightExceeded()
    {
        Dictionary<TLBUInt16, ValidatorDescription> validators = new()
        {
            { 0, CreateValidator(Hash.CreateRandom(), 1) },
            { 1, CreateValidator(Hash.CreateRandom(), ulong.MaxValue - 1) }
        };
        Cell cell = CreateSetAsCell(validators, validators.Count, 1, ulong.MaxValue);

        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => cell.Load<ValidatorSet>());
        Assert.Equal(nameof(ValidatorSet.TotalWeight), ex.ParamName);
    }

    [Fact]
    public void WrongValidatorDescriptionWeight()
    {
        Cell cell = CreateValidatorAsCell(Hash.CreateRandom(), 0);

        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => cell.Load<ValidatorDescription>());
        Assert.Equal(nameof(ValidatorDescription.Weight), ex.ParamName);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 1, 1)]
    [InlineData(2, 1, 1)]
    [InlineData(4, 1, 1)]
    [InlineData(5, 1, 1)]
    public void AtWeight(ulong weightPos, int index, ulong cumulativeWeight)
    {
        ValidatorDescription[] validators =
        [
            CreateValidator(Hash.CreateRandom(), 1),
            CreateValidator(Hash.CreateRandom(), 3)
        ];
        TSet validatorSet = CreateSet(validators, 1, 123, 456);

        Assert.Equal(validators[index], validatorSet.AtWeight(weightPos, out ulong weight));
        Assert.Equal(cumulativeWeight, weight);

        validatorSet = Assert.IsType<TSet>(validatorSet.ToCell().Load<ValidatorSet>());

        Assert.Equal(validators[index], validatorSet.AtWeight(weightPos, out weight));
        Assert.Equal(cumulativeWeight, weight);
    }
}