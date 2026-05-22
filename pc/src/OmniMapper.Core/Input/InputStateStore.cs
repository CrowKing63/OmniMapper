using OmniMapper.Protocol;

namespace OmniMapper.Core.Input;

public enum FrameAcceptStatus
{
    Accepted,
    UnknownDevice,
    DuplicateSequence,
    OlderSequence
}

public readonly record struct FrameAcceptResult(FrameAcceptStatus Status, DeviceInputSnapshot? Snapshot)
{
    public bool Accepted => Status == FrameAcceptStatus.Accepted;
}

public sealed class InputStateStore
{
    private readonly HashSet<uint> _knownDevices;
    private readonly Dictionary<uint, DeviceInputSnapshot> _latest = new();
    private readonly TimeSpan _staleAfter;
    private readonly TimeSpan _disconnectAfter;

    public InputStateStore(IEnumerable<uint> knownDevices, TimeSpan staleAfter, TimeSpan disconnectAfter)
    {
        if (disconnectAfter <= staleAfter)
        {
            throw new ArgumentException("Disconnect timeout must be greater than stale timeout.", nameof(disconnectAfter));
        }

        _knownDevices = new HashSet<uint>(knownDevices);
        _staleAfter = staleAfter;
        _disconnectAfter = disconnectAfter;
    }

    public FrameAcceptResult Accept(InputFrame frame, DateTimeOffset receivedAt)
    {
        if (!_knownDevices.Contains(frame.DeviceId))
        {
            return new FrameAcceptResult(FrameAcceptStatus.UnknownDevice, null);
        }

        if (_latest.TryGetValue(frame.DeviceId, out DeviceInputSnapshot? previous))
        {
            if (frame.Sequence == previous.Sequence)
            {
                return new FrameAcceptResult(FrameAcceptStatus.DuplicateSequence, previous);
            }

            if (IsOlder(frame.Sequence, previous.Sequence))
            {
                return new FrameAcceptResult(FrameAcceptStatus.OlderSequence, previous);
            }
        }

        var snapshot = new DeviceInputSnapshot(
            frame.DeviceId,
            frame.Sequence,
            receivedAt,
            frame,
            DeviceConnectionState.Connected);

        _latest[frame.DeviceId] = snapshot;
        return new FrameAcceptResult(FrameAcceptStatus.Accepted, snapshot);
    }

    public DeviceInputSnapshot? GetSnapshot(uint deviceId, DateTimeOffset now)
    {
        if (!_latest.TryGetValue(deviceId, out DeviceInputSnapshot? snapshot))
        {
            return null;
        }

        return snapshot with { ConnectionState = GetConnectionState(snapshot.ReceivedAt, now) };
    }

    public IReadOnlyList<DeviceInputSnapshot> GetSnapshots(DateTimeOffset now)
    {
        return _latest.Values
            .Select(snapshot => snapshot with { ConnectionState = GetConnectionState(snapshot.ReceivedAt, now) })
            .OrderBy(snapshot => snapshot.DeviceId)
            .ToArray();
    }

    private DeviceConnectionState GetConnectionState(DateTimeOffset receivedAt, DateTimeOffset now)
    {
        TimeSpan age = now - receivedAt;
        if (age >= _disconnectAfter)
        {
            return DeviceConnectionState.Disconnected;
        }

        if (age >= _staleAfter)
        {
            return DeviceConnectionState.Stale;
        }

        return DeviceConnectionState.Connected;
    }

    private static bool IsOlder(uint incoming, uint previous)
    {
        return incoming < previous && previous - incoming < int.MaxValue;
    }
}

