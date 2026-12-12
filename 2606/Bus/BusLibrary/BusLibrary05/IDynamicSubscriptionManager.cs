
namespace BusLibrary05;

/// <summary>
/// Управляет динамическими подписками на сообщения EventHub.
/// </summary>
public interface IDynamicSubscriptionManager
{
    /// <summary>
    /// Подписывает обработчик на сообщения указанного типа и ключа.
    /// </summary>
    IDisposable Subscribe<TMessage>(
        long keyId,
        Func<TMessage, CancellationToken, ValueTask> handler)
        where TMessage : IMessage;

    /// <summary>
    /// Передаёт сообщение всем подходящим динамическим подписчикам.
    /// </summary>
    ValueTask PublishAsync<TMessage>(
        long keyId,
        TMessage message,
        CancellationToken cancellationToken = default)
        where TMessage : IMessage;
}


//namespace BusLibrary05;

///// <summary>
///// Управляет динамическими подписками на сообщения EventHub.
///// </summary>
//public interface IDynamicSubscriptionManager
//{
//    /// <summary>
//    /// Подписывает обработчик на сообщения указанного типа и ключа.
//    /// </summary>
//    IDisposable Subscribe<TMessage>(
//        long keyId,
//        Func<TMessage, CancellationToken, ValueTask> handler)
//        where TMessage : IMessage;

//    /// <summary>
//    /// Передаёт сообщение всем подходящим динамическим подписчикам.
//    /// </summary>
//    ValueTask PublishAsync<TMessage>(
//        long keyId,
//        TMessage message,
//        CancellationToken cancellationToken = default)
//        where TMessage : IMessage;
//}



//namespace BusLibrary05;

///// <summary>
///// Управляет динамическими подписками на сообщения EventHub.
///// </summary>
//public interface IDynamicSubscriptionManager
//{
//    /// <summary>
//    /// Подписывает обработчик на сообщения указанного типа и ключа.
//    /// </summary>
//    /// <typeparam name="TMessage">Тип сообщения.</typeparam>
//    /// <param name="keyId">Ключ маршрутизации.</param>
//    /// <param name="handler">Делегат обработчика.</param>
//    /// <returns>Токен для последующей отмены подписки.</returns>
//    IDisposable Subscribe<TMessage>(
//        long keyId,
//        Func<TMessage, CancellationToken, ValueTask> handler)
//        where TMessage : IMessage;
//}



//namespace BusLibrary05;

///// <summary>
///// Управляет динамическими подписками на сообщения EventHub.
///// </summary>
//public interface IDynamicSubscriptionManager
//{
//    /// <summary>
//    /// Подписывает обработчик на сообщения указанного типа.
//    /// </summary>
//    /// <typeparam name="TMessage">Тип сообщения.</typeparam>
//    /// <param name="handler">Делегат обработчика.</param>
//    /// <returns>Токен для последующей отмены подписки.</returns>
//    IDisposable Subscribe<TMessage>(
//        Func<TMessage, CancellationToken, ValueTask> handler)
//        where TMessage : IMessage;
//}
