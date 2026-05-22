using System.Net;
using System.Net.Sockets;

namespace OmniMapper.Protocol;

public sealed class UdpInputReceiver : IAsyncDisposable
{
    private readonly UdpClient _client;
    private readonly InputFrameParser _parser;

    public UdpInputReceiver(IPEndPoint endpoint, InputFrameParser? parser = null)
    {
        _client = new UdpClient(endpoint);
        _parser = parser ?? new InputFrameParser();
    }

    public async Task ReceiveAsync(
        Func<InputFrame, IPEndPoint, ValueTask> onFrame,
        Func<FrameParseStatus, IPEndPoint, ValueTask>? onRejected,
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            UdpReceiveResult packet = await _client.ReceiveAsync(cancellationToken).ConfigureAwait(false);
            FrameParseResult result = _parser.TryParse(packet.Buffer);
            if (result.Frame is { } frame)
            {
                await onFrame(frame, packet.RemoteEndPoint).ConfigureAwait(false);
            }
            else if (onRejected is not null)
            {
                await onRejected(result.Status, packet.RemoteEndPoint).ConfigureAwait(false);
            }
        }
    }

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return ValueTask.CompletedTask;
    }
}

