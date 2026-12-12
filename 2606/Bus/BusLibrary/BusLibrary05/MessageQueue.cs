
using System.Threading.Channels;

namespace BusLibrary05;

/// <summary>
/// Очередь сообщений на основе Channel.
/// </summary>
internal sealed class MessageQueue : IMessageQueue
{
    private readonly Channel<IMessage> _channel;

    public MessageQueue(EventHubOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var channelOptions = new BoundedChannelOptions(options.Capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        };

        _channel = Channel.CreateBounded<IMessage>(channelOptions);
    }

    public ValueTask WriteAsync(
        IMessage message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        return _channel.Writer.WriteAsync(
            message,
            cancellationToken);
    }

    public IAsyncEnumerable<IMessage> ReadAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }
}

