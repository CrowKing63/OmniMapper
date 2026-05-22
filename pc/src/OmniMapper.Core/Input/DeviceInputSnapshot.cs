using OmniMapper.Protocol;

namespace OmniMapper.Core.Input;

public enum DeviceConnectionState
{
    Connected,
    Stale,
    Disconnected
}

public sealed record DeviceInputSnapshot(
    uint DeviceId,
    uint Sequence,
    DateTimeOffset ReceivedAt,
    InputFrame Frame,
    DeviceConnectionState ConnectionState);

