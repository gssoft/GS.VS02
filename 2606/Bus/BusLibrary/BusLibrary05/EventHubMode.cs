
namespace BusLibrary05;

/// <summary>
/// Режим маршрутизации сообщений EventHub.
/// </summary>
public enum EventHubMode
{
    /// <summary>
    /// Обработка сообщений только зарегистрированными статическими обработчиками.
    /// </summary>
    Static = 0,

    /// <summary>
    /// Обработка сообщений только динамическими подписчиками.
    /// </summary>
    Dynamic = 1,

    /// <summary>
    /// Обработка сообщений статическими и динамическими обработчиками.
    /// </summary>
    Both = 2
}

