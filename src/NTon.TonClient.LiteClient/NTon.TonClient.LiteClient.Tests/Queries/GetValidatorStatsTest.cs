using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient.Tests.Queries;

public partial class QueriesTest
{
    [Fact]
    public async Task GetValidatorStats()
    {
        ValidatorStatsMode mode = ValidatorStatsMode.None;
        int limit = 2;
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        ValidatorStats validatorStats = await _client.GetValidatorStats(new()
        {
            Mode = mode,
            Id = info.Last,
            Limit = limit
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(mode, validatorStats.Mode);
        Assert.Equal(info.Last, validatorStats.Id);
        Assert.Equal(limit, validatorStats.Count);
        Assert.False(validatorStats.Complete);
        Assert.NotNull(validatorStats.StateProof);
        Assert.NotNull(validatorStats.DataProof);

        mode = ValidatorStatsMode.StartAfter;
        validatorStats = await _client.GetValidatorStats(new()
        {
            Mode = mode,
            Id = info.Last,
            Limit = limit,
            StartAfter = Hash.Zero
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(mode, validatorStats.Mode);
        Assert.Equal(info.Last, validatorStats.Id);
        Assert.Equal(limit, validatorStats.Count);
        Assert.False(validatorStats.Complete);
        Assert.NotNull(validatorStats.StateProof);
        Assert.NotNull(validatorStats.DataProof);

        mode = ValidatorStatsMode.ModifiedAfter;
        validatorStats = await _client.GetValidatorStats(new()
        {
            Mode = mode,
            Id = info.Last,
            Limit = limit,
            ModifiedAfter = 1
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(mode, validatorStats.Mode);
        Assert.Equal(info.Last, validatorStats.Id);
        Assert.Equal(limit, validatorStats.Count);
        Assert.False(validatorStats.Complete);
        Assert.NotNull(validatorStats.StateProof);
        Assert.NotNull(validatorStats.DataProof);

        mode = ValidatorStatsMode.StartAfter | ValidatorStatsMode.ModifiedAfter;
        validatorStats = await _client.GetValidatorStats(new()
        {
            Mode = mode,
            Id = info.Last,
            Limit = limit,
            StartAfter = Hash.Zero,
            ModifiedAfter = 1
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(mode, validatorStats.Mode);
        Assert.Equal(info.Last, validatorStats.Id);
        Assert.Equal(limit, validatorStats.Count);
        Assert.False(validatorStats.Complete);
        Assert.NotNull(validatorStats.StateProof);
        Assert.NotNull(validatorStats.DataProof);
    }
}