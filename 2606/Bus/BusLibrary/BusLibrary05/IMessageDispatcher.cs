
namespace BusLibrary05;

/// <summary>
/// Внутренний контракт диспетчера сообщений.
/// </summary>
internal interface IMessageDispatcher
{
    /// <summary>
    /// Выполняет обработку сообщения.
    /// </summary>
    ValueTask DispatchAsync(
        IMessage message,
        CancellationToken cancellationToken = default);
}

