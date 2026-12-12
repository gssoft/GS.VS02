
namespace BusLibrary05;

/// <summary>
/// Маршрутизатор статических обработчиков сообщений.
/// </summary>
public sealed class StaticKeyRouter : IKeyRouter
{
    private readonly IEventHandlerRegistry _registry;

    /// <summary>
    /// Создаёт маршрутизатор.
    /// </summary>
    /// <param name="registry">Реестр статических обработчиков.</param>
    public StaticKeyRouter(IEventHandlerRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);

        _registry = registry;
    }

    /// <inheritdoc />
    public IReadOnlyList<Type> Resolve(
        long keyId,
        Type messageType)
    {
        ArgumentNullException.ThrowIfNull(messageType);

        if (!typeof(IMessage).IsAssignableFrom(messageType))
        {
            throw new ArgumentException(
                "Тип сообщения должен реализовывать IMessage.",
                nameof(messageType));
        }

        var handlerTypes = _registry.GetHandlerTypes(keyId);

        return handlerTypes
            .Where(handlerType =>
                handlerType.GetInterfaces().Any(interfaceType =>
                    interfaceType.IsGenericType &&
                    interfaceType.GetGenericTypeDefinition() ==
                    typeof(IMessageHandler<>) &&
                    interfaceType.GetGenericArguments()[0] == messageType))
            .Distinct()
            .ToArray();
    }
}

