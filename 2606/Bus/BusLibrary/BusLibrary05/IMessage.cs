namespace BusLibrary05;

/// <summary>
/// Базовый контракт сообщения EventHub.
/// Каждое сообщение обязательно имеет ключ маршрутизации.
/// </summary>
public interface IMessage
{
    long KeyId { get; }
}
