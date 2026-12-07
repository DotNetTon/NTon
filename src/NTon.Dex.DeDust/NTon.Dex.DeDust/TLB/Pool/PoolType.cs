using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema("volatile$0 = PoolType")]
[TLBSchema("stable$1 = PoolType")]
public enum PoolType
{
    Volatile = 0,
    Stable = 1
}