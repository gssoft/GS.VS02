
using System.Reflection;

namespace BusLibrary05;

/// <summary>
/// Выполняет поиск классов-обработчиков в сборках.
/// </summary>
public static class HandlerDiscovery
{
    /// <summary>
    /// Находит классы, реализующие IMessageHandler<TMessage>,
    /// и имеющие атрибут HandlesAttribute.
    /// </summary>
    /// <param name="assemblies">Сборки для поиска.</param>
    /// <returns>Уникальный список типов обработчиков.</returns>
    public static IReadOnlyList<Type> Discover(
        IEnumerable<Assembly> assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);

        var handlerTypes = new HashSet<Type>();

        foreach (var assembly in assemblies.Distinct())
        {
            ArgumentNullException.ThrowIfNull(assembly);

            foreach (var type in assembly.GetTypes())
            {
                if (!type.IsClass ||
                    type.IsAbstract ||
                    type.ContainsGenericParameters)
                {
                    continue;
                }

                bool implementsHandler = type
                    .GetInterfaces()
                    .Any(interfaceType =>
                        interfaceType.IsGenericType &&
                        interfaceType.GetGenericTypeDefinition() ==
                        typeof(IMessageHandler<>));

                if (!implementsHandler)
                    continue;

                bool hasHandlesAttribute = type
                    .GetCustomAttributes(
                        typeof(HandlesAttribute),
                        inherit: false)
                    .Length > 0;

                if (hasHandlesAttribute)
                    handlerTypes.Add(type);
            }
        }

        return handlerTypes.ToArray();
    }
}

