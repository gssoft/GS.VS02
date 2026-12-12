
namespace BusLibrary05;

/// <summary>
/// Очередь сообщений EventHub.
/// </summary>
internal interface IMessageQueue
{
    ValueTask WriteAsync(
        IMessage message,
        CancellationToken cancellationToken = default);

    IAsyncEnumerable<IMessage> ReadAllAsync(
        CancellationToken cancellationToken = default);
}

