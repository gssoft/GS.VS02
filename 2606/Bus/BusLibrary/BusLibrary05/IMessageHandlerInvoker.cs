
namespace BusLibrary05;

/// <summary>
/// Внутренний механизм вызова типизированных обработчиков.
/// </summary>
internal interface IMessageHandlerInvoker
{
    /// <summary>
    /// Вызывает обработчик для указанного сообщения.
    /// </summary>
    /// <param name="handler">Экземпляр обработчика.</param>
    /// <param name="message">Сообщение для обработки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    ValueTask InvokeAsync(
        object handler,
        IMessage message,
        CancellationToken cancellationToken);
}

