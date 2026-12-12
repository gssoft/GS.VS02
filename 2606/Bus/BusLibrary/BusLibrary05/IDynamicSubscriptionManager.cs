
namespace BusLibrary05;

/// <summary>
/// Управляет динамическими подписками на сообщения EventHub.
/// </summary>
public interface IDynamicSubscriptionManager
{
    /// <summary>
    /// Подписывает обработчик на сообщения указанного типа.
    /// </summary>
    /// <typeparam name="TMessage">Тип сообщения.</typeparam>
    /// <param name="handler">Делегат обработчика.</param>
    /// <returns>Токен для последующей отмены подписки.</returns>
    IDisposable Subscribe<TMessage>(
        Func<TMessage, CancellationToken, ValueTask> handler)
        where TMessage : IMessage;
}
