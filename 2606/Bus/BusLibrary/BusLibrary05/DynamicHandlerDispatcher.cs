
namespace BusLibrary05;

/// <summary>
/// Выполняет динамическую обработку сообщений.
/// </summary>
internal sealed class DynamicHandlerDispatcher : IMessageDispatcher
{
    private readonly DynamicSubscriptionManager _subscriptionManager;

    public DynamicHandlerDispatcher(
        DynamicSubscriptionManager subscriptionManager)
    {
        ArgumentNullException.ThrowIfNull(subscriptionManager);

        _subscriptionManager = subscriptionManager;
    }

    /// <inheritdoc />
    public ValueTask DispatchAsync(
        IMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        return _subscriptionManager.DispatchAsync(
            message,
            cancellationToken);
    }
}

