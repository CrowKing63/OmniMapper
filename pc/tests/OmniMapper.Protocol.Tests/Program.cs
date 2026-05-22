using System.Buffers.Binary;
using OmniMapper.Protocol;

var tests = new List<(string Name, Action Test)>
{
    ("parses input frame", ParsesInputFrame),
    ("rejects invalid magic", RejectsInvalidMagic),
    ("rejects invalid version", RejectsInvalidVersion),
    ("rejects invalid length", RejectsInvalidLength),
    ("parses status absolute-axis frame", ParsesStatusAbsoluteAxisFrame)
};

int failed = 0;
foreach ((string name, Action test) in tests)
{
    try
    {
        test();
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"FAIL {name}: {ex.Message}");
    }
}

return failed == 0 ? 0 : 1;

static void ParsesInputFrame()
{
    byte[] bytes = BuildFrame(sequence: 42, kind: InputKind.RelativeDelta, x: -10, y: 20, buttons: 0b101);
    FrameParseResult result = new InputFrameParser().TryParse(bytes);

    Assert(result.IsOk, "frame should parse");
    InputFrame frame = result.Frame!.Value;
    Assert(frame.MessageType == MessageType.Input, "message type");
    Assert(frame.DeviceId == 1, "device id");
    Assert(frame.Sequence == 42, "sequence");
    Assert(frame.InputKind == InputKind.RelativeDelta, "input kind");
    Assert(frame.AxisX == -10, "axis x");
    Assert(frame.AxisY == 20, "axis y");
    Assert(frame.Buttons == 0b101u, "buttons");
}

static void RejectsInvalidMagic()
{
    byte[] bytes = BuildFrame();
    bytes[0] = 0;
    FrameParseResult result = new InputFrameParser().TryParse(bytes);
    Assert(result.Status == FrameParseStatus.InvalidMagic, "status");
}

static void RejectsInvalidVersion()
{
    byte[] bytes = BuildFrame();
    bytes[2] = 2;
    FrameParseResult result = new InputFrameParser().TryParse(bytes);
    Assert(result.Status == FrameParseStatus.UnsupportedVersion, "status");
}

static void RejectsInvalidLength()
{
    FrameParseResult result = new InputFrameParser().TryParse(new byte[31]);
    Assert(result.Status == FrameParseStatus.InvalidLength, "status");
}

static void ParsesStatusAbsoluteAxisFrame()
{
    byte[] bytes = BuildFrame(messageType: MessageType.Status, kind: InputKind.AbsoluteAxis, x: short.MinValue, y: short.MaxValue);
    FrameParseResult result = new InputFrameParser().TryParse(bytes);

    Assert(result.IsOk, "frame should parse");
    Assert(result.Frame!.Value.MessageType == MessageType.Status, "message type");
    Assert(result.Frame.Value.InputKind == InputKind.AbsoluteAxis, "input kind");
    Assert(result.Frame.Value.AxisX == short.MinValue, "axis x");
    Assert(result.Frame.Value.AxisY == short.MaxValue, "axis y");
}

static byte[] BuildFrame(
    MessageType messageType = MessageType.Input,
    uint deviceId = 1,
    uint sequence = 1,
    uint timestamp = 1234,
    InputKind kind = InputKind.RelativeDelta,
    byte flags = 0,
    short x = 1,
    short y = 2,
    short z = 3,
    short rz = 4,
    uint buttons = 0)
{
    var bytes = new byte[InputFrameParser.FrameLength];
    BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(0, 2), InputFrameParser.DefaultMagic);
    bytes[2] = InputFrameParser.SupportedVersion;
    bytes[3] = (byte)messageType;
    BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(4, 4), deviceId);
    BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(8, 4), sequence);
    BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(12, 4), timestamp);
    bytes[16] = (byte)kind;
    bytes[17] = flags;
    BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(20, 2), x);
    BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(22, 2), y);
    BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(24, 2), z);
    BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(26, 2), rz);
    BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(28, 4), buttons);
    return bytes;
}

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

