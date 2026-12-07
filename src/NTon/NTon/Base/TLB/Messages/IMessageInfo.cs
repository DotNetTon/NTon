using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Exposes a list of parameters that defines how a message will be delivered in the TON blockchain.
/// </summary>
public interface IMessageInfo : ITLBSchema;

/// <inheritdoc cref="IMessageInfo"/>
/// <typeparam name="TSelf">The type that implements the interface.</typeparam>
public interface IMessageInfo<out TSelf> : IMessageInfo, IDeserializableTLBSchema<TSelf>
    where TSelf : IDeserializableTLBSchema<TSelf>;