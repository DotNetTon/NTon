using System.Buffers;
using System.Security.Cryptography;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.TL;

/// <summary>
/// Represents an ADNL UDP packet.
/// </summary>
[TLSchema("adnl.packetContents " +
    "rand1:bytes " +
    "flags:# " +
    "from:flags.0?PublicKey " +
    "from_short:flags.1?adnl.id.short " +
    "message:flags.2?adnl.Message " +
    "messages:flags.3?(vector adnl.Message) " +
    "address:flags.4?adnl.addressList " +
    "priority_address:flags.5?adnl.addressList " +
    "seqno:flags.6?long " +
    "confirm_seqno:flags.7?long " +
    "recv_addr_list_version:flags.8?int " +
    "recv_priority_addr_list_version:flags.9?int " +
    "reinit_date:flags.10?int " +
    "dst_reinit_date:flags.10?int " +
    "signature:flags.11?bytes " +
    "rand2:bytes " +
    "= adnl.PacketContents"
)]
public record PacketContents : TLSchema<PacketContents>, IDeserializableTLSchema
{
    /// <summary>
    /// One of the sizes of the Rand field.
    /// </summary>
    public const int RandSize1 = 7;

    /// <summary>
    /// One of the sizes of the Rand field.
    /// </summary>
    public const int RandSize2 = 15;

    /// <summary>
    /// The minimum size in bytes of this serialized schema (without any parameters).
    /// </summary>
    public const int MinPayloadSize = 16;

    /// <summary>
    /// Random bytes.
    /// </summary>
    /// <exception cref="ArgumentException"/>
    public ByteArray Rand1
    {
        get => _rand1;
        init
        {
            ThrowIfRandSizeInvalid(value.Length, nameof(Rand1));

            _rand1 = value;
        }
    }

    /// <summary>
    /// Bits flag, used to determine the presence of fields further.
    /// </summary>
    public int Flags => _flags;

    /// <summary>
    /// Sender's public key.
    /// </summary>
    public IPublicKey? From
    {
        get;
        init
        {
            field = value;
            _flags = value is null ? (_flags & -2) : (_flags | 1);
        }
    }

    /// <summary>
    /// Sender's ID.
    /// </summary>
    public IdShort? FromShort
    {
        get;
        init
        {
            field = value;
            _flags = value is null ? (_flags & -3) : (_flags | 2);
        }
    }

    /// <summary>
    /// Message (used if there is only one message).
    /// </summary>
    /// <exception cref="ArgumentException"/>
    public IAdnlMessage? Message
    {
        get;
        init
        {
            if (value is null)
            {
                _flags &= -5;
            }
            else
            {
                if (Messages is not null)
                {
                    throw new ArgumentException(
                        $"Can't set property '{nameof(Message)}' if property '{nameof(Messages)}' is not null.",
                        nameof(Message)
                    );
                }

                _flags |= 4;
            }

            field = value;
        }
    }

    /// <summary>
    /// Messages (if there are > 1).
    /// </summary>
    /// <exception cref="ArgumentException"/>
    public IReadOnlyList<IAdnlMessage>? Messages
    {
        get;
        init
        {
            if (value is null)
            {
                _flags &= -9;
            }
            else
            {
                if (Message is not null)
                {
                    throw new ArgumentException(
                        $"Can't set property '{nameof(Messages)}' if property '{nameof(Message)}' is not null.",
                        nameof(Messages)
                    );
                }

                _flags |= 8;
            }

            field = value;
        }
    }

    /// <summary>
    /// List of our addresses.
    /// </summary>
    public AddressList? Addresses
    {
        get;
        init
        {
            field = value;
            _flags = value is null ? (_flags & -17) : (_flags | 16);
        }
    }

    /// <summary>
    /// Priority list of our addresses.
    /// </summary>
    public AddressList? PriorityAddresses
    {
        get;
        init
        {
            field = value;
            _flags = value is null ? (_flags & -33) : (_flags | 32);
        }
    }

    /// <summary>
    /// Packet sequence number.
    /// </summary>
    public ulong? SeqNo
    {
        get;
        init
        {
            field = value;
            _flags = !value.HasValue ? (_flags & -65) : (_flags | 64);
        }
    }

    /// <summary>
    /// Sequence number of the last packet received.
    /// </summary>
    public ulong? ConfirmSeqNo
    {
        get;
        init
        {
            field = value;
            _flags = !value.HasValue ? (_flags & -129) : (_flags | 128);
        }
    }

    /// <summary>
    /// Address version.
    /// </summary>
    public int? RecvAddrListVersion
    {
        get;
        init
        {
            field = value;
            _flags = !value.HasValue ? (_flags & -257) : (_flags | 256);
        }
    }

    /// <summary>
    /// Priority address version.
    /// </summary>
    public int? RecvPriorityAddrListVersion
    {
        get;
        init
        {
            field = value;
            _flags = !value.HasValue ? (_flags & -513) : (_flags | 512);
        }
    }

    /// <summary>
    /// Connection reinitialization date (counter reset).
    /// </summary>
    public int? ReinitDate
    {
        get;
        init
        {
            field = value;
            _flags = !value.HasValue ? (_flags & -1025) : (_flags | 1024);
        }
    }

    /// <summary>
    /// Connection reinitialization date from the last received packet.
    /// </summary>
    public int? DstReinitDate
    {
        get => _dstReinitDate;
        init
        {
            _dstReinitDate = value;
            _flags = !value.HasValue ? (_flags & -1025) : (_flags | 1024);
        }
    }

    /// <summary>
    /// The signature of this packet.
    /// </summary>
    /// <exception cref="ArgumentException"/>
    public Ed25519Signature? Signature
    {
        get;
        set
        {
            if (value is not null)
            {
                if (value.IsEmpty)
                    throw new ArgumentException("Signature is empty.", nameof(Signature));

                _flags |= 2048;
            }
            else
            {
                _flags &= -2049;
            }

            field = value;
        }
    }

    /// <summary>
    /// Random bytes.
    /// </summary>
    /// <exception cref="ArgumentException"/>
    public ByteArray Rand2
    {
        get => _rand2;
        init
        {
            ThrowIfRandSizeInvalid(value.Length, nameof(Rand2));

            _rand2 = value;
        }
    }

    private int _flags;
    private ByteArray _rand1 = ByteArray.Empty;
    private ByteArray _rand2 = ByteArray.Empty;
    private readonly int? _dstReinitDate;

    /// <inheritdoc/>
    public PacketContents() { }

    /// <inheritdoc/>
    public PacketContents(ref TLReader reader)
    {
        _rand1 = new(ref reader);
        _flags = reader.ReadInt32();

        if ((_flags & 1) > 0)
            From = reader.ReadSchema<IPublicKey>();

        if ((_flags & 2) > 0)
            FromShort = new(ref reader);

        if ((_flags & 4) > 0)
            Message = reader.ReadSchema<IAdnlMessage>();

        if ((_flags & 8) > 0)
            Messages = reader.ReadSchemas<IAdnlMessage>().AsReadOnly();

        if ((_flags & 16) > 0)
            Addresses = new(ref reader);

        if ((_flags & 32) > 0)
            PriorityAddresses = new(ref reader);

        if ((_flags & 64) > 0)
            SeqNo = reader.ReadUInt64();

        if ((_flags & 128) > 0)
            ConfirmSeqNo = reader.ReadUInt64();

        if ((_flags & 256) > 0)
            RecvAddrListVersion = reader.ReadInt32();

        if ((_flags & 512) > 0)
            RecvPriorityAddrListVersion = reader.ReadInt32();

        if ((_flags & 1024) > 0)
        {
            ReinitDate = reader.ReadInt32();
            DstReinitDate = reader.ReadInt32();
        }

        if ((_flags & 2048) > 0)
            Signature = new(ref reader);

        _rand2 = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return base.GetPayloadSize(withOpCode) +
               Rand1.GetPayloadSize(false) +
               Rand2.GetPayloadSize(false) +
               4 + // flags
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
               ITLSchema.GetPayloadSize(ReinitDate ?? _dstReinitDate, 8) +
               (Signature?.GetPayloadSize(false) ?? 0);
    }
    public void Serialize(Span<byte> packetData) => ToBytes(packetData, true);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteTLArray(Rand1.Span);
        writer.Write(Flags);

        if (From is not null)
            writer.WriteSchema(From, true);

        if (FromShort is not null)
            writer.WriteSchema(FromShort, false);

        if (Message is not null)
            writer.WriteSchema(Message, true);

        if (Messages is not null)
            writer.WriteSchemas(Messages, true);

        if (Addresses is not null)
            writer.WriteSchema(Addresses, false);

        if (PriorityAddresses is not null)
            writer.WriteSchema(PriorityAddresses, false);

        if (SeqNo.HasValue)
            writer.Write(SeqNo.Value);

        if (ConfirmSeqNo.HasValue)
            writer.Write(ConfirmSeqNo.Value);

        if (RecvAddrListVersion.HasValue)
            writer.Write(RecvAddrListVersion.Value);

        if (RecvPriorityAddrListVersion.HasValue)
            writer.Write(RecvPriorityAddrListVersion.Value);

        if (ReinitDate.HasValue || DstReinitDate.HasValue)
        {
            writer.Write(ReinitDate ?? 0);
            writer.Write(DstReinitDate ?? 0);
        }

        if (Signature is not null)
            writer.WriteSchema(Signature, false);

        writer.WriteTLArray(Rand2.Span);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PacketContents(ref reader);
    public PacketContents GenerateRand()
    {
        _rand1 = new(RandomNumberGenerator.GetBytes(RandSize1));
        _rand2 = new(RandomNumberGenerator.GetBytes(RandSize1));

        return this;
    }

    /// <summary>
    /// Signs this TL schema with a specified key pair.
    /// </summary>
    /// <param name="keyPair">The key pair that will be used for signing.</param>
    /// <inheritdoc cref="Ed25519KeyPair.Sign(ReadOnlySpan{byte})" path="/exception"/>
    public PacketContents Sign(Ed25519KeyPair keyPair)
    {
        if (Signature is not null)
            Signature = null;

        bool withOpCode = true;
        int payloadSize = GetPayloadSize(withOpCode);
        byte[] array = ArrayPool<byte>.Shared.Rent(payloadSize);
        Span<byte> buffer = array.AsSpan(0, payloadSize);

        try
        {
            ToBytes(buffer, withOpCode);

            Signature = keyPair.Sign(buffer);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(array);
        }

        return this;
    }

    /// <summary>
    /// Verifies a signature of this TL schema using a specified public key.
    /// </summary>
    /// <param name="publicKey">The public key bytes.</param>
    /// <returns><see cref="bool">true</see> if the signature of the TL schema is valid; otherwise <see cref="bool">false</see>.</returns>
    /// <inheritdoc cref="Ed25519KeyPair.VerifySign(ReadOnlySpan{byte}, Ed25519Signature)" path="/exception"/>
    public bool VerifySign(ReadOnlySpan<byte> publicKey)
    {
        if (Signature is null)
            return false;

        Ed25519Signature originSignature = Signature;
        Signature = null;

        bool withOpCode = true;
        int payloadSize = GetPayloadSize(withOpCode);
        byte[] array = ArrayPool<byte>.Shared.Rent(payloadSize);
        Span<byte> buffer = array.AsSpan(0, payloadSize);

        try
        {
            ToBytes(buffer, withOpCode);

            return Ed25519KeyPair.VerifySign(publicKey, buffer, originSignature);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(array);

            Signature = originSignature;
        }
    }

    /// <param name="publicKey">The public key.</param>
    /// <inheritdoc cref="VerifySign(ReadOnlySpan{byte})"/>
    public bool VerifySign(IPubCipherKey publicKey) => VerifySign(publicKey.AsSpan());
    public PacketContentsSlim ToSlim(Ed25519KeyPair? signKeyPair = null)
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
            SignKeyPair = Signature is not null ? signKeyPair : null
        };
    }
    private static void ThrowIfRandSizeInvalid(int value, string paramName)
    {
        if (value != RandSize1 && value != RandSize2)
            throw new ArgumentException($"Must have size {RandSize1} or {RandSize2} bytes.", paramName);
    }
}