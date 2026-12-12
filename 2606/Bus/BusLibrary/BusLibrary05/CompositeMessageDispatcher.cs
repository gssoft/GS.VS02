namespace BusLibrary05;

/// <summary>
/// Объединяет несколько диспетчеров сообщений.
/// </summary>
internal sealed class CompositeMessageDispatcher : IMessageDispatcher
{
    private readonly IMessageDispatcher[] _dispatchers;

    public CompositeMessageDispatcher(
        IEnumerable<IMessageDispatcher> dispatchers)
    {
        ArgumentNullException.ThrowIfNull(dispatchers);

        _dispatchers = dispatchers.ToArray();

        if (_dispatchers.Any(dispatcher => dispatcher is null))
        {
            throw new ArgumentException(
                "The collection cannot contain null dispatchers.",
                nameof(dispatchers));
        }
    }

    /// <inheritdoc />
    public async ValueTask DispatchAsync(
        IMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        foreach (var dispatcher in _dispatchers)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await dispatcher.DispatchAsync(
                message,
                cancellationToken).ConfigureAwait(false);
        }
    }
}

