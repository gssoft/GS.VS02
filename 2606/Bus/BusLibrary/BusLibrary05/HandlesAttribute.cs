
namespace BusLibrary05;

/// <summary>
/// Указывает ключ сообщения, который обрабатывает данный обработчик.
/// </summary>
[AttributeUsage(
    AttributeTargets.Class,
    AllowMultiple = true,
    Inherited = false)]
public sealed class HandlesAttribute : Attribute
{
    /// <summary>
    /// Создаёт атрибут для указанного ключа сообщения.
    /// </summary>
    /// <param name="keyId">Ключ маршрутизации сообщения.</param>
    public HandlesAttribute(long keyId)
    {
        KeyId = keyId;
    }

    /// <summary>
    /// Ключ маршрутизации сообщения.
    /// </summary>
    public long KeyId { get; }
}

