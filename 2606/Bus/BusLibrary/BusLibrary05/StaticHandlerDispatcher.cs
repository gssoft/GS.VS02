
using Microsoft.Extensions.DependencyInjection;

namespace BusLibrary05;

/// <summary>
/// Выполняет статическую обработку сообщений.
/// </summary>
/// 

internal sealed class StaticHandlerDispatcher : IMessageDispatcher
// internal sealed class StaticHandlerDispatcher
{
    private readonly IKeyRouter _router;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly MessageHandlerInvokerFactory _invokerFactory;

    public StaticHandlerDispatcher(
        IKeyRouter router,
        IServiceScopeFactory scopeFactory,
        MessageHandlerInvokerFactory invokerFactory)
    {
        ArgumentNullException.ThrowIfNull(router);
        ArgumentNullException.ThrowIfNull(scopeFactory);
        ArgumentNullException.ThrowIfNull(invokerFactory);

        _router = router;
        _scopeFactory = scopeFactory;
        _invokerFactory = invokerFactory;
    }

    /// <summary>
    /// Выполняет обработку сообщения статическими обработчиками.
    /// </summary>
    public async ValueTask DispatchAsync(
        IMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        cancellationToken.ThrowIfCancellationRequested();

        var handlerTypes = _router.Resolve(
            message.KeyId,
            message.GetType());

        if (handlerTypes.Count == 0)
            return;

        await using var scope =
            _scopeFactory.CreateAsyncScope();

        var invoker = _invokerFactory.GetInvoker(
            message.GetType());

        foreach (var handlerType in handlerTypes)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var handler = scope.ServiceProvider
                .GetRequiredService(handlerType);

            await invoker.InvokeAsync(
                handler,
                message,
                cancellationToken).ConfigureAwait(false);
        }
    }
}

