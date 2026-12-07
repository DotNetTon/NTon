using System.Buffers.Binary;
using System.Buffers.Text;
using NTon.Crypto;
using NTon.Utils;

namespace NTon;

public static class AddressExtensions
{
    /// <param name="address">The address for representation.</param>
    extension(IAddress address)
    {
        /// <summary>
        /// Returns the string that represents the address.
        /// </summary>
        /// <param name="format">The format of the address in which it will be represented.</param>
        /// <returns>A string that represents the address.</returns>
        public string ToString(AddressFormat format)
        {
            if (address is Address addressObject)
                return addressObject.ToString(format);

            return format switch
            {
                AddressFormat.Raw => address.ToRawString(),
                AddressFormat.Friendly => address.ToFriendlyString(),
                _ => throw new NotSupportedException(format.ToString())
            };
        }

        /// <summary>
        /// Returns the string that represents the address in the raw format.
        /// </summary>
        /// <returns>A string that represents the address in the raw format.</returns>
        public string ToRawString()
            => $"{(int)address.Workchain}{Address.RawSeparator}{address.Address.ToString(BytesEncoding.Hex)}";

        /// <summary>
        /// Returns a string that represents the address in the user-friendly format.
        /// </summary>
        /// <param name="bounceable">The value of the parameter <see cref="Address.Bounceable"/>.</param>
        /// <param name="testNet">The value of the parameter <see cref="Address.TestNet"/>.</param>
        /// <returns>A string that represents the address in the user-friendly format.</returns>
        public string ToFriendlyString(bool bounceable = true, bool testNet = false)
        {
            Span<byte> buffer = stackalloc byte[Address.FriendlyBytesSize];
            address.ToFriendlyBytes(buffer, bounceable, testNet);

            return Base64Url.EncodeToString(buffer);
        }

        /// <summary>
        /// Returns a byte array that represents the address in the user-friendly format.
        /// </summary>
        /// <inheritdoc cref="ToFriendlyString(IAddress, bool, bool)"/>
        /// <returns>A byte array that represents the address in the user-friendly format.</returns>
        public byte[] ToFriendlyBytes(bool bounceable = true, bool testNet = false)
        {
            byte[] addressBytes = new byte[Address.FriendlyBytesSize];
            address.ToFriendlyBytes(addressBytes, bounceable, testNet);

            return addressBytes;
        }

        /// <summary>
        /// Stores a data that represents the address in the user-friendly format to source destination.
        /// </summary>
        /// <param name="destination">The buffer to store address data.</param>
        /// <inheritdoc cref="ToFriendlyString(IAddress, bool, bool)"/>
        private void ToFriendlyBytes(Span<byte> destination, bool bounceable = true, bool testNet = false)
        {
            byte tag = 0b00010001;

            if (!bounceable)
                tag |= 0b1000000;

            if (testNet)
                tag |= 0b10000000;

            destination[0] = tag;
            destination[1] = (byte)address.Workchain;

            address.Address.AsSpan().CopyTo(destination[2..]);

            ushort checksum = Crc16.ComputeChecksum(destination[..^2]);
            BinaryPrimitives.WriteUInt16BigEndian(destination[^2..], checksum);
        }
    }
}