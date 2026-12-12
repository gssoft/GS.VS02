
namespace BusLibrary05;

/// <summary>
/// Определяет обработчиков для маршрутизации сообщения.
/// </summary>
public interface IKeyRouter
{
    /// <summary>
    /// Возвращает обработчики для указанного ключа сообщения.
    /// </summary>
    /// <param name="keyId">Ключ маршрутизации.</param>
    /// <param name="messageType">Фактический тип сообщения.</param>
    /// <returns>Типы обработчиков, предназначенных для обработки сообщения.</returns>
    IReadOnlyList<Type> Resolve(
        long keyId,
        Type messageType);
}

