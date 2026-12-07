using NTon.Base.TLB.Currency;
using NativeUInt128 = System.UInt128;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct ValueFlowAmount<T>
    where T : ICoins, IParsableTonInteger<T, NativeUInt128>
{
    public bool IsNegative { get; init; }
    public T Value { get; init; }
}