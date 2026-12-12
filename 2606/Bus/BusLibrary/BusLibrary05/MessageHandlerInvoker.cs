
namespace BusLibrary05;

/// <summary>
/// Типизированный механизм вызова обработчиков сообщений.
/// </summary>
internal sealed class MessageHandlerInvoker<TMessage>
    : IMessageHandlerInvoker
    where TMessage : IMessage
{
    /// <inheritdoc />
    public ValueTask InvokeAsync(
        object handler,
        IMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(handler);
        ArgumentNullException.ThrowIfNull(message);

        if (handler is not IMessageHandler<TMessage> typedHandler)
        {
            throw new ArgumentException(
                $"Handler must implement IMessageHandler<{typeof(TMessage).Name}>.",
                nameof(handler));
        }

        if (message is not TMessage typedMessage)
        {
            throw new ArgumentException(
                $"Message must be of type {typeof(TMessage).Name}.",
                nameof(message));
        }

        return typedHandler.HandleAsync(
            typedMessage,
            cancellationToken);
    }
}

