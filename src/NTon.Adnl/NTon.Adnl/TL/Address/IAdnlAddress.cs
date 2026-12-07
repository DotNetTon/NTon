using NTon.TL.Json;

namespace NTon.Adnl.TL;

/// <summary>
/// Exposes an ADNL address TL schema.
/// </summary>
[JsonPolymorphicSchema<IAdnlAddress>]
public interface IAdnlAddress : IDeserializableTLSchema, IJsonPolymorphicSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == Reverse.OpCode)
            return Reverse.Instance;

        if (opCode == Tunnel.OpCode)
            return new Tunnel(ref reader);

        if (opCode == Udp6Address.OpCode)
            return new Udp6Address(ref reader);

        if (opCode == UdpAddress.OpCode)
            return new UdpAddress(ref reader);

        if (opCode == QuicAddress.OpCode)
            return new QuicAddress(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                Reverse.OpCode,
                Tunnel.OpCode,
                Udp6Address.OpCode,
                UdpAddress.OpCode,
                QuicAddress.OpCode
            ],
            opCode,
            ref reader
        );
    }
    static Type IJsonPolymorphicSchema.ResolveType(string type)
    {
        if (type == Reverse.MetaData.Type)
            return typeof(Reverse);

        if (type == Tunnel.MetaData.Type)
            return typeof(Tunnel);

        if (type == Udp6Address.MetaData.Type)
            return typeof(Udp6Address);

        if (type == UdpAddress.MetaData.Type)
            return typeof(UdpAddress);

        if (type == QuicAddress.MetaData.Type)
            return typeof(QuicAddress);

        throw new PolymorphicSchemaJsonException(
            [
                Reverse.MetaData.Type,
                Tunnel.MetaData.Type,
                Udp6Address.MetaData.Type,
                UdpAddress.MetaData.Type,
                QuicAddress.MetaData.Type
            ],
            type
        );
    }
}