
namespace BusLibrary05;

/// <summary>
/// Основной интерфейс для публикации сообщений EventHub.
/// </summary>
public interface IEventHub
{
    /// <summary>
    /// Асинхронно публикует сообщение в EventHub.
    /// </summary>
    /// <typeparam name="TMessage">Тип публикуемого сообщения.</typeparam>
    /// <param name="message">Публикуемое сообщение.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    ValueTask PublishAsync<TMessage>(
        TMessage message,
        CancellationToken cancellationToken = default)
        where TMessage : IMessage;
}

