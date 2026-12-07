using System.Numerics;
using NativeInt128 = System.Int128;
using NativeInt256 = MissingValues.Int256;
using NativeUInt128 = System.UInt128;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.Tests.TLBSchemas;

public class Int8Test : IntegersTest<NTon.Base.TLB.Integers.Int8, sbyte>;
public class Int16Test : IntegersTest<NTon.Base.TLB.Integers.Int16, short>;
public class Int32Test : IntegersTest<NTon.Base.TLB.Integers.Int32, int>;
public class Int64Test : IntegersTest<NTon.Base.TLB.Integers.Int64, long>;
public class Int128Test : IntegersTest<NTon.Base.TLB.Integers.Int128, NativeInt128>;
public class Int256Test : IntegersTest<NTon.Base.TLB.Integers.Int256, NativeInt256>;
public class UInt8Test : IntegersTest<NTon.Base.TLB.Integers.UInt8, byte>;
public class UInt16Test : IntegersTest<NTon.Base.TLB.Integers.UInt16, ushort>;
public class UInt32Test : IntegersTest<NTon.Base.TLB.Integers.UInt32, uint>;
public class UInt64Test : IntegersTest<NTon.Base.TLB.Integers.UInt64, ulong>;
public class UInt128Test : IntegersTest<NTon.Base.TLB.Integers.UInt128, NativeUInt128>;
public class UInt256Test : IntegersTest<NTon.Base.TLB.Integers.UInt256, NativeUInt256>;
public abstract class IntegersTest<T, TValue> : TonIntegerTest<T, TValue>
    where T : TonInteger<TValue>, IParsableTonInteger<T, TValue>
    where TValue : struct, IBinaryInteger<TValue>, IMinMaxValue<TValue>;