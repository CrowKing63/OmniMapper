namespace OmniMapper.Protocol;

public enum FrameParseStatus
{
    Ok,
    InvalidLength,
    InvalidMagic,
    UnsupportedVersion,
    UnknownMessageType,
    UnknownInputKind
}

public readonly record struct FrameParseResult(FrameParseStatus Status, InputFrame? Frame)
{
    public bool IsOk => Status == FrameParseStatus.Ok;

    public static FrameParseResult Ok(InputFrame frame) => new(FrameParseStatus.Ok, frame);

    public static FrameParseResult Fail(FrameParseStatus status) => new(status, null);
}

