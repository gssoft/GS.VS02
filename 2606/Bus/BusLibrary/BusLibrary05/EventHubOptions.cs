
namespace BusLibrary05;

/// <summary>
/// Настройки EventHub.
/// </summary>
public sealed class EventHubOptions
{
    /// <summary>
    /// Режим маршрутизации сообщений.
    /// </summary>
    public EventHubMode Mode { get; set; } = EventHubMode.Static;

    /// <summary>
    /// Максимальное количество сообщений в очереди.
    /// </summary>
    public int Capacity { get; set; } = 1000;

    /// <summary>
    /// Время ожидания завершения обработки сообщений при остановке.
    /// </summary>
    public TimeSpan ShutdownTimeout { get; set; } =
        TimeSpan.FromSeconds(30);
}
