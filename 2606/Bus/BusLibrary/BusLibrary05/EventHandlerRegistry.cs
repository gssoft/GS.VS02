
namespace BusLibrary05;

/// <summary>
/// Реестр статически зарегистрированных обработчиков сообщений.
/// </summary>
public sealed class EventHandlerRegistry : IEventHandlerRegistry
{
    private readonly Dictionary<long, IReadOnlyList<Type>> _handlerMap;

    /// <summary>
    /// Создаёт реестр на основании переданных типов обработчиков.
    /// </summary>
    /// <param name="handlerTypes">Типы классов-обработчиков.</param>
    public EventHandlerRegistry(IEnumerable<Type> handlerTypes)
    {
        ArgumentNullException.ThrowIfNull(handlerTypes);

        var map = new Dictionary<long, List<Type>>();

        foreach (var handlerType in handlerTypes.Distinct())
        {
            ArgumentNullException.ThrowIfNull(handlerType);

            var attributes =
                handlerType.GetCustomAttributes(
                    typeof(HandlesAttribute),
                    inherit: false);

            foreach (HandlesAttribute attribute in attributes)
            {
                if (!map.TryGetValue(attribute.KeyId, out var handlers))
                {
                    handlers = [];
                    map.Add(attribute.KeyId, handlers);
                }

                if (!handlers.Contains(handlerType))
                {
                    handlers.Add(handlerType);
                }
            }
        }

        _handlerMap = map.ToDictionary(
            pair => pair.Key,
            pair => (IReadOnlyList<Type>)pair.Value.AsReadOnly());
    }

    /// <inheritdoc />
    public IReadOnlyList<Type> GetHandlerTypes(long keyId)
    {
        return _handlerMap.TryGetValue(keyId, out var handlers)
            ? handlers
            : Array.Empty<Type>();
    }
}

