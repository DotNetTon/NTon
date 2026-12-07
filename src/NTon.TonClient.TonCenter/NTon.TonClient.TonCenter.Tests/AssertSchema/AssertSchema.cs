using NTon.Crypto.Ed25519;

namespace NTon.TonClient.TonCenter.Tests;

public static partial class AssertSchema
{
    public static Address Address { get; } = Address.FromString("0:DA6B1B6663A0E4D18CC8574CCD9DB5296E367DD9324706F3BBD9EB1CD2CAF0BF");
    public static Hash EventId { get; } = Hash.FromHex("E8B0E3FEE4A26BD2317AC1F9952FCDC87DC08FDB617656B5202416323337372E");
    public static Ed25519Signature Signature { get; }
        = Ed25519Signature.FromBase64("6LDj/uSia9IxesH5lS/NyH3Aj9thdla1ICQWMjM3Ny7osOP+5KJr0jF6wfmVL83IfcCP22F2VrUgJBYyMzc3Lg==");
    public static ReadOnlyMemory<byte> Boc { get; } = Convert.FromHexString("B5EE9C72010101010002000000");
}