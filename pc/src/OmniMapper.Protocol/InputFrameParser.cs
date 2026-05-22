using System.Buffers.Binary;

namespace OmniMapper.Protocol;

public sealed class InputFrameParser
{
    public const int FrameLength = 32;
    public const ushort DefaultMagic = 0x4f4d; // "OM" in little-endian frames.
    public const byte SupportedVersion = 1;

    private readonly ushort _magic;
    private readonly byte _version;

    public InputFrameParser(ushort magic = DefaultMagic, byte version = SupportedVersion)
    {
        _magic = magic;
        _version = version;
    }

    public FrameParseResult TryParse(ReadOnlySpan<byte> frame)
    {
        if (frame.Length != FrameLength)
        {
            return FrameParseResult.Fail(FrameParseStatus.InvalidLength);
        }

        ushort magic = BinaryPrimitives.ReadUInt16LittleEndian(frame[0..2]);
        if (magic != _magic)
        {
            return FrameParseResult.Fail(FrameParseStatus.InvalidMagic);
        }

        byte version = frame[2];
        if (version != _version)
        {
            return FrameParseResult.Fail(FrameParseStatus.UnsupportedVersion);
        }

        if (!Enum.IsDefined(typeof(MessageType), frame[3]))
        {
            return FrameParseResult.Fail(FrameParseStatus.UnknownMessageType);
        }

        if (!Enum.IsDefined(typeof(InputKind), frame[16]))
        {
            return FrameParseResult.Fail(FrameParseStatus.UnknownInputKind);
        }

        var parsed = new InputFrame(
            magic,
            version,
            (MessageType)frame[3],
            BinaryPrimitives.ReadUInt32LittleEndian(frame[4..8]),
            BinaryPrimitives.ReadUInt32LittleEndian(frame[8..12]),
            BinaryPrimitives.ReadUInt32LittleEndian(frame[12..16]),
            (InputKind)frame[16],
            frame[17],
            BinaryPrimitives.ReadInt16LittleEndian(frame[20..22]),
            BinaryPrimitives.ReadInt16LittleEndian(frame[22..24]),
            BinaryPrimitives.ReadInt16LittleEndian(frame[24..26]),
            BinaryPrimitives.ReadInt16LittleEndian(frame[26..28]),
            BinaryPrimitives.ReadUInt32LittleEndian(frame[28..32]));

        return FrameParseResult.Ok(parsed);
    }
}

