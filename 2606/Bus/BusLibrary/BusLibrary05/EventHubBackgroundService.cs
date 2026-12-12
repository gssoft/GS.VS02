
using Microsoft.Extensions.Hosting;

namespace BusLibrary05;

/// <summary>
/// Фоновая служба EventHub.
/// </summary>
internal sealed class EventHubBackgroundService : BackgroundService
{
    protected override Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        return Task.CompletedTask;
    }
}

