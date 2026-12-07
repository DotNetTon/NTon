using System.Buffers;
using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using NTon.Crypto;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon;

/// <summary>
/// Represents a raw and user-friendly address of a smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/learn/overviews/addresses#raw-and-user-friendly-addresses"/>
[AddressJsonConverter<Address>]
public record Address : IAddress, IDeserializableTLBSchema<Address>
{
    /// <summary>
    /// The number of bytes that needed to store the address in the user-friendly format.
    /// </summary>
    public const int FriendlyBytesSize = 36;

    /// <summary>
    /// The number of chars that needed to store the address in the user-friendly format.
    /// </summary>
    public const int FriendlyBase64Size = 48;
    internal const char RawSeparator = ':';
    public static Address Zero { get; } = new();
    public Workchain Workchain { get; init; }
    Hash IAddress.Address { get => Hash; init => Hash = value; }
    public Hash Hash { get; init; } = Hash.Zero;

    /// <summary>
    /// Denotes a bounceable or non-bounceable address type.
    /// </summary>
    /// <seealso href="https://docs.ton.org/learn/overviews/addresses#bounceable-vs-non-bounceable-addresses"/>
    public bool Bounceable { get; set; } = true;

    /// <summary>
    /// Denotes an address type used for testnet purposes only.
    /// </summary>
    public bool TestNet { get; set; }

    internal static readonly char[,] Base64Replace = new[,] {
        { '-', '+' },
        { '_', '/' }
    };

    /// <summary>
    /// Initialize the zero address.
    /// </summary>
    public Address() { }

    /// <summary>
    /// Initialize the new address from another address.
    /// </summary>
    /// <param name="address">Another smart contract address.</param>
    public Address(IAddress address)
    {
        Workchain = address.Workchain;
        Hash = address.Address;
    }

    /// <summary>
    /// Initialize the new address from a custom hash and workchain.
    /// </summary>
    /// <param name="hash">The hash of the address.</param>
    /// <param name="workchain">The workchain of the address.</param>
    public Address(Hash hash, Workchain workchain = Workchain.Basechain)
    {
        Hash = hash;
        Workchain = workchain;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Address"/> class from data from the <see cref="CellSlice"/>.
    /// <para>Will be load 4 bytes of integer (<see cref="NTon.Workchain"/>) and 32 bytes (<see cref="Hash"/>).</para>
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <exception cref="CellSliceException"/>
    public Address(ref CellSlice slice)
    {
        Workchain = (Workchain)slice.LoadInt32();
        Hash = new(ref slice);
    }
    public virtual int GetPayloadSize() => 288;

    /// <summary>
    /// Converts a raw or user-friendly string representation of a smart contract address to the <see cref="Address"/> object.
    /// </summary>
    /// <param name="stringAddress">The raw or user-friendly string representation of a smart contract address.</param>
    /// <returns>The object <see cref="Address"/> representing the specified smart contract address.</returns>
    /// <exception cref="AddressFormatException"/>
    public static Address FromString(string stringAddress)
    {
        ReadOnlySpan<char> span = stringAddress.AsSpan();

        // 69 is the maximum number of characters in a "raw" address for workchain = sbyte.MinValue.
        // The same address in base64 encoding will be shorter.
        if (!span.IsEmpty && span.Length <= 69)
        {
            int splitIndex = span.IndexOf(RawSeparator);
            int bytesWritten;

            if (splitIndex >= 0)
            {
                if (!sbyte.TryParse(span[..splitIndex], out sbyte workchain))
                    throw new AddressFormatException("Workchain ID is invalid.", stringAddress);

                ReadOnlySpan<char> hex = span[(splitIndex + 1)..];
                byte[] hash = new byte[Hash.BytesSize];

                if (
                    Convert.FromHexString(hex, hash, out _, out bytesWritten) != OperationStatus.Done ||
                    bytesWritten != Hash.BytesSize
                )
                {
                    throw new AddressFormatException("Hex encoding is invalid.", stringAddress);
                }

                Hash address = new Hash(hash, false);

                return new(address, (Workchain)workchain);
            }

            byte[] bytes = new byte[FriendlyBytesSize];
            Span<char> chars = stackalloc char[stringAddress.Length];

            stringAddress.CopyTo(chars);
            chars.Replace(Base64Replace[0, 0], Base64Replace[0, 1]);
            chars.Replace(Base64Replace[1, 0], Base64Replace[1, 1]);

            if (!Convert.TryFromBase64Chars(chars, bytes, out bytesWritten) || bytesWritten != FriendlyBytesSize)
                throw new AddressFormatException("Base64 encoding is invalid.", stringAddress);

            return FromFriendlyBytes(bytes);
        }

        throw new AddressFormatException("Unknown address format.", stringAddress);
    }
    public static Address FromFriendlyBytes(ReadOnlyMemory<byte> bytes, bool copy = false)
    {
        if (bytes.Length != FriendlyBytesSize)
        {
            throw new AddressFormatException(
                $"Must have {FriendlyBytesSize} bytes. Actual is {bytes.Length}.",
                Convert.ToBase64String(bytes.Span)
            );
        }

        ReadOnlySpan<byte> bytesSpan = bytes.Span;
        ushort checksum = BinaryPrimitives.ReadUInt16BigEndian(bytesSpan[^2..]);

        if (checksum != Crc16.ComputeChecksum(bytesSpan[..^2]))
            throw new AddressFormatException("Invalid address checksum.", Convert.ToBase64String(bytes.Span));

        byte tag = bytesSpan[0];
        Hash address = new(bytes.Slice(2, Hash.BytesSize), copy);
        Workchain workchain = (Workchain)(sbyte)bytesSpan[1];

        return new(address, workchain)
        {
            Bounceable = (tag & 0b1000000) == 0,
            TestNet = (tag & 0b10000000) > 0
        };
    }

    /// <summary>
    /// Tries to convert a raw or user-friendly string representation of a smart contract address to the <see cref="Address"/> object.
    /// </summary>
    /// <param name="stringAddress">The raw or user-friendly string representation of a smart contract address.</param>
    /// <param name="address">The object <see cref="Address"/> representing the specified smart contract address.</param>
    /// <returns><see cref="bool">true</see> if <paramref name="stringAddress"/> is converted to an object <see cref="Address"/>; otherwise, <see cref="bool">false</see>.</returns>
    public static bool TryParse(string stringAddress, [NotNullWhen(true)] out Address? address)
    {
        address = null;

        try
        {
            address = FromString(stringAddress);

            return true;
        }
        catch { /* ignore */ }

        return false;
    }
    public static Address Deserialize(ref CellSlice slice) => new(ref slice);

    /// <summary>
    /// Creates a random address.
    /// </summary>
    /// <param name="workchain">The workchain of an address.</param>
    /// <returns>A random address.</returns>
    public static Address CreateRandom(Workchain workchain = Workchain.Basechain) => new(Hash.CreateRandom(), workchain);
    public virtual void Serialize(ref CellBuilder builder)
    {
        builder.StoreInt32((int)Workchain);
        builder.StoreSchema(Hash);
    }
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public bool AddressEquals(IAddress? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return other.Workchain == Workchain && other.Address.Equals(Hash);
    }
    public override string ToString() => this.ToRawString();

    /// <summary>
    /// Returns the string that represents the address.
    /// </summary>
    /// <param name="format">The format of the address in which it will be represented.</param>
    /// <returns>A string that represents the address.</returns>
    public string ToString(AddressFormat format)
    {
        return format switch
        {
            AddressFormat.Raw => this.ToRawString(),
            AddressFormat.Friendly => this.ToFriendlyString(Bounceable, TestNet),
            _ => throw new NotSupportedException(format.ToString())
        };
    }
}