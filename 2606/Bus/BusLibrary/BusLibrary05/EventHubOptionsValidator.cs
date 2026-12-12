
namespace BusLibrary05;

/// <summary>
/// Проверяет настройки EventHub.
/// </summary>
internal static class EventHubOptionsValidator
{
    public static void Validate(EventHubOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (!Enum.IsDefined(options.Mode))
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.Mode),
                "Unknown EventHub mode.");
        }

        if (options.Capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.Capacity),
                "Capacity must be greater than zero.");
        }

        if (options.ShutdownTimeout <= TimeSpan.Zero
            && options.ShutdownTimeout != Timeout.InfiniteTimeSpan)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.ShutdownTimeout),
                "ShutdownTimeout must be positive or infinite.");
        }
    }
}

