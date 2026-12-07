namespace NTon.TonClient.TonConsole.V2;

public readonly record struct ChartPoint
{
    public uint Time { get; init; }
    public decimal Price { get; init; }
}