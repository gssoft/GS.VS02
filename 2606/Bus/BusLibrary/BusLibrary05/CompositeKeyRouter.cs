
namespace BusLibrary05;

/// <summary>
/// Объединяет результаты нескольких маршрутизаторов.
/// </summary>
public sealed class CompositeKeyRouter : IKeyRouter
{
    private readonly IReadOnlyList<IKeyRouter> _routers;

    /// <summary>
    /// Создаёт составной маршрутизатор.
    /// </summary>
    /// <param name="routers">Маршрутизаторы для объединения.</param>
    public CompositeKeyRouter(IEnumerable<IKeyRouter> routers)
    {
        ArgumentNullException.ThrowIfNull(routers);

        _routers = routers.ToArray();

        if (_routers.Any(router => router is null))
        {
            throw new ArgumentException(
                "Список маршрутизаторов не должен содержать null.",
                nameof(routers));
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<Type> Resolve(
        long keyId,
        Type messageType)
    {
        ArgumentNullException.ThrowIfNull(messageType);

        return _routers
            .SelectMany(router => router.Resolve(keyId, messageType))
            .Distinct()
            .ToArray();
    }
}

