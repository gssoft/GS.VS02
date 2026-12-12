
namespace BusLibrary05;

/// <summary>
/// Управляет динамическими подписками на сообщения EventHub.
/// </summary>
public sealed class DynamicSubscriptionManager
    : IDynamicSubscriptionManager
{
    private readonly object _sync = new();

    private readonly Dictionary<(long KeyId, Type MessageType),
        List<SubscriptionEntry>> _subscriptions = new();

    /// <inheritdoc />
    public IDisposable Subscribe<TMessage>(
        long keyId,
        Func<TMessage, CancellationToken, ValueTask> handler)
        where TMessage : IMessage
    {
        ArgumentNullException.ThrowIfNull(handler);

        var subscription = new SubscriptionEntry(
            (message, cancellationToken) =>
                handler((TMessage)message, cancellationToken));

        var subscriptionKey = (keyId, typeof(TMessage));

        lock (_sync)
        {
            if (!_subscriptions.TryGetValue(
                    subscriptionKey, out var handlers))
            {
                handlers = [];
                _subscriptions.Add(subscriptionKey, handlers);
            }

            handlers.Add(subscription);
        }

        return new SubscriptionToken(
            () => Remove(subscriptionKey, subscription));
    }

    /// <inheritdoc />
    public async ValueTask PublishAsync<TMessage>(
        long keyId,
        TMessage message,
        CancellationToken cancellationToken = default)
        where TMessage : IMessage
    {
        ArgumentNullException.ThrowIfNull(message);

        if (message.KeyId != keyId)
        {
            throw new ArgumentException(
                "The routing key does not match the message KeyId.",
                nameof(keyId));
        }

        await DispatchCoreAsync(
            message,
            cancellationToken).ConfigureAwait(false);
    }

    private void Remove(
        (long KeyId, Type MessageType) key,
        SubscriptionEntry subscription)
    {
        lock (_sync)
        {
            if (!_subscriptions.TryGetValue(key, out var handlers))
                return;

            handlers.Remove(subscription);

            if (handlers.Count == 0)
                _subscriptions.Remove(key);
        }
    }

    private sealed class SubscriptionEntry
    {
        private readonly Func<IMessage, CancellationToken, ValueTask>
            _handler;

        public SubscriptionEntry(
            Func<IMessage, CancellationToken, ValueTask> handler)
        {
            _handler = handler;
        }

        public ValueTask InvokeAsync(
            IMessage message,
            CancellationToken cancellationToken)
        {
            return _handler(message, cancellationToken);
        }
    }

    private sealed class SubscriptionToken : IDisposable
    {
        private Action? _unsubscribe;

        public SubscriptionToken(Action unsubscribe)
        {
            _unsubscribe = unsubscribe;
        }

        public void Dispose()
        {
            Interlocked.Exchange(
                ref _unsubscribe, null)?.Invoke();
        }
    }
    
    /// <summary>
    /// Выполняет динамическую диспетчеризацию сообщения.
    /// </summary>
    internal ValueTask DispatchAsync(
        IMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        return DispatchCoreAsync(message, cancellationToken);
    }

    private async ValueTask DispatchCoreAsync(
        IMessage message,
        CancellationToken cancellationToken)
    {
        SubscriptionEntry[] handlers;

        var subscriptionKey = (message.KeyId, message.GetType());

        lock (_sync)
        {
            handlers = _subscriptions.TryGetValue(
                    subscriptionKey, out var subscriptions)
                ? subscriptions.ToArray()
                : [];
        }

        foreach (var subscription in handlers)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await subscription.InvokeAsync(
                message,
                cancellationToken).ConfigureAwait(false);
        }
    }
}

