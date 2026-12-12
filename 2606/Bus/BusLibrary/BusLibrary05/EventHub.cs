
namespace BusLibrary05;

/// <summary>
/// Основная точка публикации сообщений EventHub.
/// </summary>
public sealed class EventHub : IEventHub
{
    private readonly IMessageDispatcher _dispatcher;

    internal EventHub(IMessageDispatcher dispatcher)
    {
        ArgumentNullException.ThrowIfNull(dispatcher);

        _dispatcher = dispatcher;
    }

    /// <inheritdoc />
    public ValueTask PublishAsync<TMessage>(
        TMessage message,
        CancellationToken cancellationToken = default)
        where TMessage : IMessage
    {
        ArgumentNullException.ThrowIfNull(message);

        return _dispatcher.DispatchAsync(
            message,
            cancellationToken);
    }
}

