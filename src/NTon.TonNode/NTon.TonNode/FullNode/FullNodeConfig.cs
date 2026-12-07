using System.Buffers.Binary;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT;
using NTon.Adnl.Overlay;
using NTon.Base.TLB.Config;
using NTon.TonNode.TL;

namespace NTon.TonNode;

public record FullNodeConfig : ShardOverlayConfig
{
    public required ValidatorConfigGlobal ValidatorConfig { get; init; }
    public required IDhtServer DhtServer { get; init; }
    public required BlockchainConfig BlockchainConfig { get; init; }
    public required TonNodeBlockIdExt LastMasterchainId { get; init; }
    public int BlocksBufferSize { get; init; } = 100;
    public ShardOverlayConfig CreateShardConfig(int workchain, long shard)
    {
        Span<byte> deriveInfo = stackalloc byte[12];
        BinaryPrimitives.WriteInt64LittleEndian(deriveInfo, workchain);
        BinaryPrimitives.WriteInt64LittleEndian(deriveInfo[4..], shard);

        return this with
        {
            ServerKeys = new AdnlEd25519KeyPair(ServerKeys.DerivePrivateKey(deriveInfo)),
            EndPoint = EndPoint with
            {
                LocalEndPoint = new(
                    EndPoint.LocalEndPoint.Address,
                    EndPoint.LocalEndPoint.Port + workchain + (int)(shard >> 56)
                )
            }
        };
    }
}