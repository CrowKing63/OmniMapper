namespace OmniMapper.Protocol;

public enum MessageType : byte
{
    Input = 1,
    Status = 2
}

public enum InputKind : byte
{
    RelativeDelta = 1,
    AbsoluteAxis = 2
}

public readonly record struct InputFrame(
    ushort Magic,
    byte Version,
    MessageType MessageType,
    uint DeviceId,
    uint Sequence,
    uint TimestampMs,
    InputKind InputKind,
    byte Flags,
    short AxisX,
    short AxisY,
    short AxisZ,
    short AxisRz,
    uint Buttons);

