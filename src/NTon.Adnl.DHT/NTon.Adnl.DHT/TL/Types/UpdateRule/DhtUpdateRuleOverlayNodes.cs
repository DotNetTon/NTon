using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents a TL structure that indicates a DHT value can be updated by overlay rule.
/// </summary>
[TLSchema("dht.updateRule.overlayNodes = dht.UpdateRule")]
public record DhtUpdateRuleOverlayNodes : TLSchema<DhtUpdateRuleOverlayNodes>, IDhtUpdateRule
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static DhtUpdateRuleOverlayNodes Instance { get; } = new();
    public bool CheckValue(ref DhtValue value)
    {
        if (value.Id is not PubOverlay)
            return false;

        if (!value.Id.Equals(value.KeyDescription.Id))
            return false;

        if (!value.Signature.IsEmpty || !value.KeyDescription.Signature.IsEmpty)
            return false;

        IReadOnlyList<OverlayNodeV1> nodes = value.GetDataAsSchema<OverlayNodesV1>().List;
        Hash overlayIdHash = value.Id.GetHash();
        OverlayNodesList<OverlayNodeV1> list = new(OverlayNodesV1.MaxNodesCount);
        int window = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() - IOverlayNode.MaxTTL;

        for (int i = 0; i < nodes.Count; i++)
        {
            OverlayNodeV1 node = nodes[i];

            if (node.Version < window)
                continue;

            if (!node.Overlay.Equals(overlayIdHash))
                continue;

            try
            {
                if (!node.VerifySign())
                    continue;

                list.Add(node);
            }
            catch { }
        }

        if (list.Count <= 0)
            return false;

        if (!list.UnorderedEquals(nodes))
            value = new(value.KeyDescription, new OverlayNodesV1(list), IOverlayNode.MaxTTL);

        return true;

    }
    public bool UpdateValue(DhtValue existValue, ref DhtValue newValue)
    {
        IReadOnlyList<OverlayNodeV1> existNodes = existValue.GetDataAsSchema<OverlayNodesV1>().List;
        IReadOnlyList<OverlayNodeV1> newNodes = newValue.GetDataAsSchema<OverlayNodesV1>().List;
        OverlayNodesList<OverlayNodeV1> list = new(OverlayNodesV1.MaxNodesCount);

        for (int i = 0; i < existNodes.Count; i++)
            list.Add(existNodes[i]);

        for (int i = 0; i < newNodes.Count; i++)
            list.Add(newNodes[i]);

        if (list.Count > 0 && !list.UnorderedEquals(existNodes))
        {
            if (!list.UnorderedEquals(newNodes))
                newValue = new(existValue.KeyDescription, new OverlayNodesV1(list), DhtValue.MaxTTL);

            return true;
        }

        return false;
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}