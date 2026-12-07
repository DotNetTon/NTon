namespace NTon.TWM;

/// <summary>
/// The list of standard exit codes contains all universal TVM exit codes defined for the TON Blockchain.
/// <para>Alternative exit codes should be sought in the source code of the corresponding contract.</para>
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/tvm/tvm-exit-codes"/>
public enum ExitCode
{
    /// <summary>
    /// <para>Compute Phase</para>
    /// Standard successful execution exit code.
    /// </summary>
    StandardSuccessful = 0,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Alternative successful execution exit code.
    /// </summary>
    AlternativeSuccessful = 1,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Stack underflow. The last op-code consumed more elements than there are on the stacks.
    /// <para>If you encounter such exception in a func contract it probably means a type error in asm declarations.</para>
    /// </summary>
    StackUnderflow = 2,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Stack overflow. More values have been stored on a stack than are allowed by this version of TVM.
    /// </summary>
    StackOverflow = 3,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Integer overflow. Integer does not fit into −2 ^ 256 ≤ x &lt; 2 ^ 256 or a division by zero has occurred.
    /// </summary>
    IntegerOverflow = 4,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Integer is out of expected range.
    /// </summary>
    IntegerIsOutOfExpectedRange = 5,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Invalid opcode. The instruction is unknown in the current TVM version.
    /// </summary>
    InvalidOpcode = 6,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Type check error. An argument to a primitive has an incorrect value type.
    /// <para>If you encounter such exception in a func contract it probably means a type error in asm declarations.</para>
    /// </summary>
    TypeCheckError = 7,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Cell overflow. Writing to the builder is not possible since after operation there would be more than 1023 bits or 4 references.
    /// </summary>
    CellOverflow = 8,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Cell underflow. The read operation from slice primitive tried to read more bits or references than available.
    /// </summary>
    CellUnderflow = 9,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Dictionary error. An error during manipulation with the dictionary (hashmaps).
    /// </summary>
    DictionaryError = 10,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Most often caused by trying to call get-method whose id wasn't found in the code (missing method_id modifier or wrong get-method name specified when trying to call it).
    /// In TVM docs its described as "Unknown error, may be thrown by user programs".
    /// </summary>
    UnknowGetMethod = 11,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Thrown by TVM in situations considered impossible.
    /// </summary>
    Exception = 12,

    /// <summary>
    /// <para>Compute Phase</para>
    /// Out of gas error. Thrown by TVM when the remaining gas turns negative.
    /// </summary>
    OutOfGas = 13,

    /// <summary>
    /// <para>Compute Phase</para>
    /// This indicates an out of gas error, the same as <see cref="OutOfGas">code 13</see>.
    /// It is negative because it cannot be faked.
    /// </summary>
    NegativeGas = -14,

    /// <summary>
    /// <para>Action Phase</para>
    /// Action list is invalid. Set during the action phase if c5 register after execution contains unparsable object.
    /// </summary>
    ActionListIsInvalid = 32,

    /// <summary>
    /// <para>Action Phase</para>
    /// (the same as <see cref="ActionListIsInvalid">prev 32</see>) - Method ID not found.
    /// Returned by TonLib during an attempt to execute non-existent get method.
    /// </summary>
    MethodIdNotFound = -32,

    /// <summary>
    /// <para>Action Phase</para>
    /// The action list is too long.
    /// </summary>
    ActionListIsTooLong = 33,

    /// <summary>
    /// <para>Action Phase</para>
    /// Action is invalid or not supported. Set during the action phase if current action cannot be applied.
    /// </summary>
    ActionIsInvalidOrNotSupported = 34,

    /// <summary>
    /// <para>Action Phase</para>
    /// Invalid Source address in the outbound message.
    /// </summary>
    InvalidSourceAddress = 35,

    /// <summary>
    /// <para>Action Phase</para>
    /// Invalid Destination address in the outbound message.
    /// </summary>
    InvalidDestinationAddress = 36,

    /// <summary>
    /// <para>Action Phase</para>
    /// Not enough TON. The message sends too much TON, or there isn't enough TON remaining after deducting fees.
    /// </summary>
    NotEnoughTon = 37,

    /// <summary>
    /// <para>Action Phase</para>
    /// Not enough extra-currencies.
    /// </summary>
    NotEnoughExtraCurrencies = 38,

    /// <summary>
    /// <para>Action Phase</para>
    /// Not enough funds to process the message.
    /// This error is thrown when there is only enough gas to partially cover the message, but not enough to cover it completely.
    /// </summary>
    NotEnoughFunds = 40,

    /// <summary>
    /// <para>Action Phase</para>
    /// The maximum number of cells in the library has been exceeded, or the maximum depth of the Merkle tree has been surpassed.
    /// </summary>
    MaximumNumberOfCellsExceeded = 43,

    /// <summary>
    /// <para>Action Phase</para>
    /// This usually means that the received opcode is unknown to the contract.
    /// When writing contracts, this code is set by the developer himself.
    /// </summary>
    WrongOperation = 65535
}