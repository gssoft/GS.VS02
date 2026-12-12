namespace BusLibrary05;

/// <summary>
/// Контракт обработчика сообщений EventHub.
/// </summary>
/// <typeparam name="TMessage">Тип обрабатываемого сообщения.</typeparam>
public interface IMessageHandler<TMessage>
    where TMessage : IMessage
{
    /// <summary>
    /// Асинхронная обработка сообщения.
    /// </summary>
    ValueTask HandleAsync(
        TMessage message,
        CancellationToken cancellationToken = default);
}

