using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using NTon.Base.TLB;
using NTon.TLB.Cells.Bag;
using NTon.TonNode.TL;

namespace NTon.TonNode.HttpApi;

public class HttpApiEndpoints
{
    private readonly FullNode _node;
    public HttpApiEndpoints(IEndpointRouteBuilder builder, FullNode fullNode)
    {
        _node = fullNode;

        MapBlocks(builder);
        MapConfig(builder);
    }
    public TonNodeBlockIdExt GetMasterchainInfo(uint? seqno)
    {
        if (!seqno.HasValue)
            return _node.Masterchain.LastBlock;

        if (_node.Masterchain.ProcessedBlocks.TryGetValue(seqno.Value, out BlockData? blockData))
            return blockData.Id;

        throw new HttpApiException("Block not found");
    }
    //public BlockchainConfig GetConfigAll() => _node.BlockchainConfig;
    public BoC GetConfigAllBoc() => _node.BlockchainConfig.ToCell().ToBoC();
    /*public ITLBSchema GetConfigParam(int param)
    {
        return _node.BlockchainConfig.TryGetParam(param, out ITLBSchema? configValue)
            ? configValue
            : throw new HttpApiException("Config parameter not found");
    }*/
    public BoC GetConfigParamBoc(int param)
    {
        return _node.BlockchainConfig.TryGetValue(param, out Ref<Any> configValue)
            ? configValue.Value.ToCell().ToBoC()
            : throw new HttpApiException("Config parameter not found");
    }
    private void MapBlocks(IEndpointRouteBuilder builder)
    {
        RouteGroupBuilder group = CreateRouteGroup(builder, "/api/v1/blocks/");

        group.MapGet("/getMasterchainInfo", GetMasterchainInfo);
    }
    private void MapConfig(IEndpointRouteBuilder builder)
    {
        RouteGroupBuilder group = CreateRouteGroup(builder, "/api/v1/config/");

        //group.MapGet("/getAll", GetConfigAll);
        group.MapGet("/getAll/boc", GetConfigAllBoc);
        //group.MapGet("/getParam", GetConfigParam);
        group.MapGet("/getParam/boc", GetConfigParamBoc);
    }
    private static RouteGroupBuilder CreateRouteGroup(IEndpointRouteBuilder builder, string prefix)
    {
        return builder
            .MapGroup(prefix)
            .AddEndpointFilter<HttpApiResponseFilter>();
    }
}