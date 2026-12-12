
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace BusLibrary05;

/// <summary>
/// Методы регистрации EventHub в Dependency Injection.
/// </summary>
public static class EventHubServiceCollectionExtensions
{
    public static IServiceCollection AddEventHub(
        this IServiceCollection services,
        Action<EventHubOptions>? configure = null,
        params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assemblies);

        //var options = new EventHubOptions();

        //configure?.Invoke(options);

        //if (!Enum.IsDefined(options.Mode))
        //{
        //    throw new ArgumentOutOfRangeException(
        //        nameof(options.Mode),
        //        "Unknown EventHub mode.");
        //}

        var options = new EventHubOptions();

        configure?.Invoke(options);

        EventHubOptionsValidator.Validate(options);

        if (options.Mode is EventHubMode.Static or EventHubMode.Both
            && assemblies.Length == 0)
        {
            throw new ArgumentException(
                "At least one assembly must be provided for static handlers.",
                nameof(assemblies));
        }

        services.AddSingleton(options);

        var handlerTypes = assemblies.Length == 0
            ? Array.Empty<Type>()
            : HandlerDiscovery.Discover(assemblies);

        foreach (var handlerType in handlerTypes)
        {
            services.AddTransient(handlerType);
        }

        services.AddSingleton<IEventHandlerRegistry>(
            _ => new EventHandlerRegistry(handlerTypes));

        services.AddSingleton<IKeyRouter, StaticKeyRouter>();

        services.AddSingleton<MessageHandlerInvokerFactory>();

        services.AddSingleton<DynamicSubscriptionManager>();

        services.AddSingleton<IDynamicSubscriptionManager>(
            provider =>
                provider.GetRequiredService<DynamicSubscriptionManager>());

        services.AddSingleton<IMessageDispatcher>(provider =>
        {
            var dispatchers = new List<IMessageDispatcher>();

            if (options.Mode is EventHubMode.Static or EventHubMode.Both)
            {
                dispatchers.Add(
                    new StaticHandlerDispatcher(
                        provider.GetRequiredService<IKeyRouter>(),
                        provider.GetRequiredService<IServiceScopeFactory>(),
                        provider.GetRequiredService<MessageHandlerInvokerFactory>()));
            }

            if (options.Mode is EventHubMode.Dynamic or EventHubMode.Both)
            {
                dispatchers.Add(
                    new DynamicHandlerDispatcher(
                        provider.GetRequiredService<DynamicSubscriptionManager>()));
            }

            return dispatchers.Count == 1
                ? dispatchers[0]
                : new CompositeMessageDispatcher(dispatchers);
        });

        services.AddSingleton<IEventHub>(
            provider => new EventHub(
                provider.GetRequiredService<IMessageDispatcher>()));

        return services;
    }
}

