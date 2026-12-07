using System.Security.Cryptography;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.TL;

/// <summary>
/// Represents the optimized version of <see cref="PacketContents"/>.
/// </summary>
public readonly ref struct PacketContentsSlim
{
    private const int RandTLSize = 8;
    private const int FlagsPos = 12;
    private const int SignatureTLSize = 68; // TLArray.GetSize(Ed25519Signature.BytesSize)

    /// <inheritdoc cref="PacketContents.From"/>
    public IPublicKey? From { get; init; }

    /// <inheritdoc cref="PacketContents.FromShort"/>
    public IdShort? FromShort { get; init; }

    /// <inheritdoc cref="PacketContents.Message"/>
    public IAdnlMessage? Message
    {
        get;
        init
        {
            if (value is not null && Messages is not null)
            {
                throw new ArgumentException(
                    $"Can't set property '{nameof(Message)}' if property '{nameof(Messages)}' is not null.",
                    nameof(Message)
                );
            }

            field = value;
        }
    }

    /// <inheritdoc cref="PacketContents.Messages"/>
    public IReadOnlyList<IAdnlMessage>? Messages
    {
        get;
        init
        {
            if (value is not null && Message is not null)
            {
                throw new ArgumentException(
                    $"Can't set property '{nameof(Messages)}' if property '{nameof(Message)}' is not null.",
                    nameof(Messages)
                );
            }

            field = value;
        }
    }

    /// <inheritdoc cref="PacketContents.Addresses"/>
    public AddressList? Addresses { get; init; }

    /// <inheritdoc cref="PacketContents.PriorityAddresses"/>
    public AddressList? PriorityAddresses { get; init; }

    /// <inheritdoc cref="PacketContents.SeqNo"/>
    public ulong? SeqNo { get; init; }

    /// <inheritdoc cref="PacketContents.ConfirmSeqNo"/>
    public ulong? ConfirmSeqNo { get; init; }

    /// <inheritdoc cref="PacketContents.RecvAddrListVersion"/>
    public int? RecvAddrListVersion { get; init; }

    /// <inheritdoc cref="PacketContents.RecvPriorityAddrListVersion"/>
    public int? RecvPriorityAddrListVersion { get; init; }

    /// <inheritdoc cref="PacketContents.ReinitDate"/>
    public int? ReinitDate { get; init; }

    /// <inheritdoc cref="PacketContents.DstReinitDate"/>
    public int? DstReinitDate { get; init; }

    /// <inheritdoc cref="PacketContents.Signature"/>
    public ReadOnlySpan<byte> Signature { get; }

    /// <summary>
    /// If present, this TL schema will be signed in <see cref="Serialize(Span{byte})"/> method.
    /// </summary>
    public Ed25519KeyPair? SignKeyPair { get; init; }
    public int PayloadSize =>
        24 + // opcode + flags + rand1 + rand2
        ITLSchema.GetPayloadSize(From, true) +
        ITLSchema.GetPayloadSize(FromShort, false) +
        ITLSchema.GetPayloadSize(Message, true) +
        ITLSchema.GetPayloadSize(Messages, true) +
        ITLSchema.GetPayloadSize(Addresses, false) +
        ITLSchema.GetPayloadSize(PriorityAddresses, false) +
        ITLSchema.GetPayloadSize(SeqNo, 8) +
        ITLSchema.GetPayloadSize(ConfirmSeqNo, 8) +
        ITLSchema.GetPayloadSize(RecvAddrListVersion, 4) +
        ITLSchema.GetPayloadSize(RecvPriorityAddrListVersion, 4) +
        ITLSchema.GetPayloadSize(ReinitDate ?? DstReinitDate, 8) +
        (SignKeyPair is not null ? SignatureTLSize : 0);

    private readonly Span<byte> _packetData;
    private readonly int _signatureFlagPos;
    private readonly int _signaturePos;
    private readonly int _rand2Pos;
    public PacketContentsSlim(Span<byte> packetData)
    {
        TLReader reader = new(packetData);
        uint opCode = reader.ReadUInt32();

        if (opCode != PacketContents.OpCode)
            throw TLSchemaExtensions.OpCodeInvalidException(PacketContents.OpCode, opCode, ref reader);

        reader.ReadTLArray(); // rand1
        _signatureFlagPos = reader.Position + 1;
        int flags = reader.ReadInt32();

        if ((flags & 1) > 0)
            From = reader.ReadSchema<IPublicKey>();

        if ((flags & 2) > 0)
            FromShort = new(ref reader);

        if ((flags & 4) > 0)
            Message = reader.ReadSchema<IAdnlMessage>();

        if ((flags & 8) > 0)
            Messages = reader.ReadSchemas<IAdnlMessage>().AsReadOnly();

        if ((flags & 16) > 0)
            Addresses = new(ref reader);

        if ((flags & 32) > 0)
            PriorityAddresses = new(ref reader);

        if ((flags & 64) > 0)
            SeqNo = reader.ReadUInt64();

        if ((flags & 128) > 0)
            ConfirmSeqNo = reader.ReadUInt64();

        if ((flags & 256) > 0)
            RecvAddrListVersion = reader.ReadInt32();

        if ((flags & 512) > 0)
            RecvPriorityAddrListVersion = reader.ReadInt32();

        if ((flags & 1024) > 0)
        {
            ReinitDate = reader.ReadInt32();
            DstReinitDate = reader.ReadInt32();
        }

        if ((flags & 2048) > 0)
        {
            _signaturePos = reader.Position;
            Signature = reader.ReadTLArray();
        }

        int rand2Pos = reader.Position;
        reader.ReadTLArray();
        reader.EndRead();
        _rand2Pos = rand2Pos;
        _packetData = packetData;
    }

    /// <summary>
    /// Serializes this TL schema to specified buffer.
    /// </summary>
    /// <remarks>
    /// If property <see cref="SignKeyPair"/> is not null, the TL schema will be signed in this method.
    /// </remarks>
    /// <param name="destination">The buffer to receive serialized TL schema.</param>
    /// <inheritdoc cref="ITLSchema.Serialize(ref TLWriter, bool)" path="/exception"/>
    public void Serialize(Span<byte> destination)
    {
        TLWriter writer = new(destination);
        int flags = 0;

        writer.Write(PacketContents.OpCode);
        RandomNumberGenerator.Fill(writer.AllocateTLArray(PacketContents.RandSize1)); // write rand1
        writer.Position += 4; // skip write flags. write it at the end

        if (From is not null)
        {
            writer.WriteSchema(From, true);
            flags |= 1;
        }

        if (FromShort is not null)
        {
            writer.WriteSchema(FromShort, false);
            flags |= 2;
        }

        if (Message is not null)
        {
            writer.WriteSchema(Message, true);
            flags |= 4;
        }

        if (Messages is not null)
        {
            writer.WriteSchemas(Messages, true);
            flags |= 8;
        }

        if (Addresses is not null)
        {
            writer.WriteSchema(Addresses, false);
            flags |= 16;
        }

        if (PriorityAddresses is not null)
        {
            writer.WriteSchema(PriorityAddresses, false);
            flags |= 32;
        }

        if (SeqNo.HasValue)
        {
            writer.Write(SeqNo.Value);
            flags |= 64;
        }

        if (ConfirmSeqNo.HasValue)
        {
            writer.Write(ConfirmSeqNo.Value);
            flags |= 128;
        }

        if (RecvAddrListVersion.HasValue)
        {
            writer.Write(RecvAddrListVersion.Value);
            flags |= 256;
        }

        if (RecvPriorityAddrListVersion.HasValue)
        {
            writer.Write(RecvPriorityAddrListVersion.Value);
            flags |= 512;
        }

        if (ReinitDate.HasValue || DstReinitDate.HasValue)
        {
            writer.Write(ReinitDate ?? 0);
            writer.Write(DstReinitDate ?? 0);
            flags |= 1024;
        }

        int signaturePos = writer.Position;

        RandomNumberGenerator.Fill(writer.AllocateTLArray(PacketContents.RandSize1)); // write rand2

        int endPos = writer.Position;
        writer.Position = FlagsPos;
        writer.Write(flags);

        if (SignKeyPair is not null)
        {
            Span<byte> signature = stackalloc byte[Ed25519Signature.BytesSize];

            SignKeyPair.Sign(destination[..endPos], signature); // sign data without signature in packet data
            destination.Slice(signaturePos, RandTLSize).CopyTo(destination[^RandTLSize..]); // move rand2 to rand2 area
            writer.Position = signaturePos; // set position to start of signature area
            signature.CopyTo(writer.AllocateTLArray(Ed25519Signature.BytesSize)); // write sign to sing area
            destination[FlagsPos + 1] |= 0b1000; // enable signature flag
            writer.Position += RandTLSize; // emulate write rand2
        }
        else
        {
            writer.Position = endPos;
        }

        writer.EndWrite();
    }

    /// <remarks>
    /// <u>This method works correctly only one time.</u>
    /// </remarks>
    /// <inheritdoc cref="PacketContents.VerifySign(ReadOnlySpan{byte})"/>
    public bool VerifySign(ReadOnlySpan<byte> publicKey)
    {
        if (Signature.Length != Ed25519Signature.BytesSize)
            return false;

        Span<byte> signature = stackalloc byte[Ed25519Signature.BytesSize];

        Signature.CopyTo(signature); // backup signature to stackalloc
        _packetData[_rand2Pos..].CopyTo(_packetData[_signaturePos..]); // move rand2 to signature area
        _packetData[_signatureFlagPos] &= 0b11110111; // disable signature flag

        return Ed25519KeyPair.VerifySign(
            publicKey,
            _packetData[..^SignatureTLSize], // verify data without signature in packet data
            signature
        );
    }

    /// <remarks>
    /// <u>This method works correctly only one time.</u>
    /// </remarks>
    /// <inheritdoc cref="PacketContents.VerifySign(ReadOnlySpan{byte})"/>
    public bool VerifySign(IPubCipherKey publicKey) => VerifySign(publicKey.AsSpan());
    public PacketContents ToFull()
    {
        return new()
        {
            From = From,
            FromShort = FromShort,
            Message = Message,
            Messages = Messages,
            Addresses = Addresses,
            PriorityAddresses = PriorityAddresses,
            SeqNo = SeqNo,
            ConfirmSeqNo = ConfirmSeqNo,
            RecvAddrListVersion = RecvAddrListVersion,
            RecvPriorityAddrListVersion = RecvPriorityAddrListVersion,
            ReinitDate = ReinitDate,
            DstReinitDate = DstReinitDate,
            Signature = Signature.Length > 0 ? new(Signature) : null
        };
    }
}