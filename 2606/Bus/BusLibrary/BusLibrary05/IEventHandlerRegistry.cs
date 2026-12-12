
namespace BusLibrary05;

/// <summary>
/// Предоставляет информацию о статически зарегистрированных обработчиках.
/// </summary>
public interface IEventHandlerRegistry
{
    /// <summary>
    /// Возвращает типы обработчиков для указанного ключа сообщения.
    /// </summary>
    /// <param name="keyId">Ключ маршрутизации сообщения.</param>
    /// <returns>Список типов обработчиков.</returns>
    IReadOnlyList<Type> GetHandlerTypes(long keyId);
}

