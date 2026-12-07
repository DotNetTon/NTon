using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using NTon.Adnl.Overlay.TL;

namespace NTon.Adnl.Overlay;

public class FixedListSource : IOverlayPeersSource
{
    private readonly List<OverlayNodeV1> _nodesList = [];
    private int _index;
    public bool TryGetNextPeer([NotNullWhen(true)] out IOverlayNode? overlayNode)
    {
        if (_index >= _nodesList.Count)
        {
            overlayNode = null;

            return false;
        }

        overlayNode = _nodesList[_index++];

        return true;
    }
    public async ValueTask Init()
    {
        const string staticNodesFileName = "static_nodes.json";

        if (File.Exists(staticNodesFileName))
        {
            byte[] fileData = await File.ReadAllBytesAsync(staticNodesFileName).ConfigureAwait(false);
            List<OverlayNodeV1>? staticNodes = JsonSerializer.Deserialize<List<OverlayNodeV1>>(fileData);

            if (staticNodes is not null)
                _nodesList.AddRange(staticNodes);
        }
    }
    public async ValueTask DiscoverPeers()
    {
        await Task.Delay(5000).ConfigureAwait(false);

        _index = 0;
    }
    public void PostNodes(IOverlayNodes overlayNodes) { }
}