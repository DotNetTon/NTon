using NTon.Base.TLB.Config;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.TLB;
using NTon.TonClient.DataStreams;
using NTon.TonClient.LiteClient.DataStreams;
using NTon.TonClient.LiteClient.TL;
using NTon.TonNode.TL;
using NTon.TWM;

namespace NTon.TonClient.LiteClient;

public partial class LiteClient
{
    public async Task<IBlockIdExt> GetLatestMasterchainInfo(CancellationToken cancellationToken = default)
    {
        MasterchainInfo masterchainInfo = await GetMasterchainInfo(cancellationToken: cancellationToken).ConfigureAwait(false);

        return masterchainInfo.Last;
    }
    public Task<IBlockIdExt> GetMasterchainInfo(uint seqNo, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();
    public async Task<ShardAccount> GetShardAccount(IAddress address, CancellationToken cancellationToken = default)
    {
        MasterchainInfo masterchainInfo = await GetMasterchainInfo(cancellationToken: cancellationToken).ConfigureAwait(false);
        AccountState accountState = await GetAccountState(new GetAccountState
        {
            Id = masterchainInfo.Last,
            AccountId = new(address)
        }, cancellationToken: cancellationToken).ConfigureAwait(false);

        return accountState.GetShardAccount();
    }
    public async Task<VmStack> RunSmcMethod(
        IAddress address,
        string method,
        VmStack? @params = null,
        CancellationToken cancellationToken = default
    )
    {
        MasterchainInfo masterchainInfo = await GetMasterchainInfo(cancellationToken: cancellationToken).ConfigureAwait(false);
        RunMethodResult result = await RunSmcMethod(new()
        {
            Id = masterchainInfo.Last,
            Account = new(address),
            Method = method,
            Mode = RunMethodMode.Result,
            Params = @params is not null ? new(@params) : null
        }, cancellationToken: cancellationToken).ConfigureAwait(false);

        ExitCode exitCode = (ExitCode)result.ExitCode;

        if (exitCode != ExitCode.StandardSuccessful && exitCode != ExitCode.AlternativeSuccessful)
            throw new TWMException($"The method '{method}' execution failed with code {result.ExitCode}.", exitCode);

        if (result.Result == null)
            throw new TonClientException($"Received empty response from smart contract {address.ToRawString()}.");

        return result.Result;
    }
    public async Task<Message> SendMessage(Message message, CancellationToken cancellationToken = default)
    {
        SendMsgStatus sendMsgStatus = await SendMessage(
            new SendMessage { Message = new(message) },
            cancellationToken: cancellationToken
        );

        if (sendMsgStatus.Status != 1)
        {
            throw new LiteClientException(
                $"The remote party sent status '{sendMsgStatus.Status}' when sending a message.",
                sendMsgStatus.Status
            );
        }

        return message;
    }
    public async Task<IBlockchainConfig> GetConfigAll(CancellationToken cancellationToken = default)
    {
        MasterchainInfo masterchainInfo = await GetMasterchainInfo(cancellationToken: cancellationToken).ConfigureAwait(false);
        BlockchainConfig config = await GetConfigAll(new GetConfigAll
        {
            Mode = ConfigInfoMode.None,
            Id = masterchainInfo.Last
        }, cancellationToken: cancellationToken).ConfigureAwait(false);

        return config;
    }
    public async Task<T> GetConfigParam<T>(CancellationToken cancellationToken = default)
        where T : IConfigParam, IDeserializableTLBSchema<T>
    {
        MasterchainInfo masterchainInfo = await GetMasterchainInfo(cancellationToken: cancellationToken).ConfigureAwait(false);
        BlockchainConfig config = await GetConfigParams(new GetConfigParams
        {
            Mode = ConfigInfoMode.None,
            Id = masterchainInfo.Last,
            ParamList = [T.Key]
        }, cancellationToken: cancellationToken).ConfigureAwait(false);

        return config.GetParam<T>();
    }
    public IAccountStream GetAccountStream(IAddress address) => new AccountStream(this, address);
    public IMempoolStream GetMempoolStream() => throw new NotImplementedException();
}