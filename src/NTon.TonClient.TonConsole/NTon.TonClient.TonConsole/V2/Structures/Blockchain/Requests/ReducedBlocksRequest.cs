namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="BlockchainApiInterface.ReducedBlocks"/>.
/// </summary>
public readonly record struct ReducedBlocksRequest
{
    public ulong From { get; init; }
    public ulong To { get; init; }
    public UriQueryParams GetData()
    {
        return
        [
            new("from", From.ToString()),
            new("to", To.ToString())
        ];
    }
}