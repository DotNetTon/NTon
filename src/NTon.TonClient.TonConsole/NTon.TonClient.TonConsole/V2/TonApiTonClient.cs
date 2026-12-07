using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.Proofs;
using NTon.TLB;
using NTon.TonClient.DataStreams;
using NTon.TonClient.TonConsole.V2.DataStreams;
using NTon.TonNode.TL;
using NTon.TWM;

namespace NTon.TonClient.TonConsole.V2;

public partial class TonApiClient
{
    public async Task<IBlockIdExt> GetLatestMasterchainInfo(CancellationToken cancellationToken = default)
        => await Blockchain.MasterchainHead(cancellationToken).ConfigureAwait(false);
    public async Task<IBlockIdExt> GetMasterchainInfo(uint seqNo, CancellationToken cancellationToken = default)
    {
        return await Blockchain.Block(
            new TonNodeBlockId
            {
                Workchain = Workchain.Masterchain,
                Shard = 1L << 63,
                SeqNo = seqNo
            },
            cancellationToken
        ).ConfigureAwait(false);
    }
    public async Task<ShardAccount> GetShardAccount(IAddress address, CancellationToken cancellationToken = default)
    {
        RawAccountState result = await LiteServer.AccountState(new()
        {
            Address = address
        }, cancellationToken).ConfigureAwait(false);
        MerkleShardProof proof = new MerkleShardProof(result.Proof);
        Account account = result.State is not null ? result.State.RootCells[0].Load<Account>() : Account.None;

        if (
            account is AccountNone ||
            !proof.ShardStateProof.Data.ShardAccounts.TryGetValue(address.Address, out ShardAccount? shardAccount)
        )
        {
            return new() { Account = account };
        }

        return new ShardAccount
        {
            Account = account,
            LastTransactionHash = shardAccount.LastTransactionHash,
            LastTransactionLt = shardAccount.LastTransactionLt
        };
    }
    public async Task<VmStack> RunSmcMethod(IAddress address, string method, VmStack? @params = null, CancellationToken cancellationToken = default)
    {
        MethodExecutionResult result = await Blockchain.ExecGetMethod(new()
        {
            Address = address,
            MethodName = method,
            ArgsStack = @params
        }, cancellationToken).ConfigureAwait(false);

        if (!result.Success)
        {
            throw new TWMException(
                $"The method '{method}' execution failed with code {result.ExitCode}.",
                (ExitCode)result.ExitCode
            );
        }

        return result.AsStack();
    }
    public async Task<Message> SendMessage(Message message, CancellationToken cancellationToken = default)
    {
        await Blockchain.SendMessage(
            new BatchBoc { Message = message },
            cancellationToken
        ).ConfigureAwait(false);

        return message;
    }
    public async Task<IBlockchainConfig> GetConfigAll(CancellationToken cancellationToken = default)
    {
        ConfigParams configParams = await Blockchain.Config(cancellationToken).ConfigureAwait(false);

        return configParams.Config;
    }
    public async Task<T> GetConfigParam<T>(CancellationToken cancellationToken = default)
        where T : IConfigParam, IDeserializableTLBSchema<T>
    {
        ConfigParams configParams = await Blockchain.Config(cancellationToken).ConfigureAwait(false);

        return configParams.Config.GetParam<T>();
    }
    public IAccountStream GetAccountStream(IAddress address) => new TonApiAccountStream(this, address);
    public IMempoolStream GetMempoolStream() => new TonApiMempoolStream(this);
}