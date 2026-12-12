
namespace BusLibrary05;

/// <summary>
/// Создаёт типизированные механизмы вызова обработчиков.
/// </summary>
internal sealed class MessageHandlerInvokerFactory
{
    private readonly Dictionary<Type, IMessageHandlerInvoker> _invokers = new();

    private readonly object _sync = new();

    /// <summary>
    /// Возвращает механизм вызова для указанного типа сообщения.
    /// </summary>
    public IMessageHandlerInvoker GetInvoker(Type messageType)
    {
        ArgumentNullException.ThrowIfNull(messageType);

        if (!typeof(IMessage).IsAssignableFrom(messageType))
        {
            throw new ArgumentException(
                "Message type must implement IMessage.",
                nameof(messageType));
        }

        lock (_sync)
        {
            if (_invokers.TryGetValue(messageType, out var invoker))
                return invoker;

            var invokerType = typeof(MessageHandlerInvoker<>)
                .MakeGenericType(messageType);

            invoker = (IMessageHandlerInvoker)Activator.CreateInstance(
                invokerType)!;

            _invokers.Add(messageType, invoker);

            return invoker;
        }
    }
}

