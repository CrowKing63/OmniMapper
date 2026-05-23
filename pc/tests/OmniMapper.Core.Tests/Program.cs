using OmniMapper.Core.Input;
using OmniMapper.Core.Mapping;
using OmniMapper.Core.Profiles;
using OmniMapper.Core.Settings;
using OmniMapper.Drivers;
using OmniMapper.Protocol;

var tests = new List<(string Name, Action Test)>
{
    ("rejects unknown devices", RejectsUnknownDevices),
    ("rejects duplicate and older sequences", RejectsDuplicateAndOlderSequences),
    ("calculates stale and disconnected states", CalculatesConnectionStates),
    ("maps axes and buttons", MapsAxesAndButtons),
    ("initializes selected stub backends", InitializesSelectedStubBackends),
    ("round trips settings json", () => RoundTripsSettingsJson().GetAwaiter().GetResult())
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

static void RejectsUnknownDevices()
{
    var store = NewStore(knownDevices: [1]);
    FrameAcceptResult result = store.Accept(NewFrame(deviceId: 99), DateTimeOffset.UnixEpoch);
    Assert(result.Status == FrameAcceptStatus.UnknownDevice, "status");
}

static void RejectsDuplicateAndOlderSequences()
{
    var store = NewStore(knownDevices: [1]);
    Assert(store.Accept(NewFrame(sequence: 10), DateTimeOffset.UnixEpoch).Accepted, "initial accept");
    Assert(store.Accept(NewFrame(sequence: 10), DateTimeOffset.UnixEpoch).Status == FrameAcceptStatus.DuplicateSequence, "duplicate");
    Assert(store.Accept(NewFrame(sequence: 9), DateTimeOffset.UnixEpoch).Status == FrameAcceptStatus.OlderSequence, "older");
    Assert(store.Accept(NewFrame(sequence: 11), DateTimeOffset.UnixEpoch).Accepted, "newer");
}

static void CalculatesConnectionStates()
{
    var store = NewStore(knownDevices: [1], staleAfter: TimeSpan.FromMilliseconds(500), disconnectAfter: TimeSpan.FromSeconds(3));
    DateTimeOffset now = DateTimeOffset.UnixEpoch;
    store.Accept(NewFrame(), now);

    Assert(store.GetSnapshot(1, now.AddMilliseconds(499))!.ConnectionState == DeviceConnectionState.Connected, "connected");
    Assert(store.GetSnapshot(1, now.AddMilliseconds(500))!.ConnectionState == DeviceConnectionState.Stale, "stale");
    Assert(store.GetSnapshot(1, now.AddSeconds(3))!.ConnectionState == DeviceConnectionState.Disconnected, "disconnected");
}

static void MapsAxesAndButtons()
{
    var profile = new Profile(
        "test",
        "Test",
        OutputType.Mouse,
        [new AxisMapping("axis_x", "mouse.deltaX", Scale: 2), new AxisMapping("axis_y", "mouse.deltaY", Invert: true)],
        [new ButtonMapping(0, "mouse.left"), new ButtonMapping(2, "mouse.middle")],
        [],
        new Dictionary<string, string>());
    var snapshot = new DeviceInputSnapshot(1, 1, DateTimeOffset.UnixEpoch, NewFrame(x: 5, y: 7, buttons: 0b101), DeviceConnectionState.Connected);

    MappedOutput output = new SimpleMappingEngine().Map(snapshot, profile);

    Assert(output.Axes["mouse.deltaX"] == 10, "x mapping");
    Assert(output.Axes["mouse.deltaY"] == -7, "y mapping");
    Assert(output.Buttons.SetEquals(["mouse.left", "mouse.middle"]), "buttons");
}

static void InitializesSelectedStubBackends()
{
    using OutputBackendRegistry registry = OutputBackendRegistry.CreateDefaultStubRegistry();
    registry.InitializeAll();

    Assert(registry.Backends.Count == 2, "backend count");
    Assert(registry.Backends.All(backend => backend.State == OutputBackendState.Initialized), "states");
    Assert(registry.Backends.Any(backend => backend.OutputType == OutputType.Mouse), "mouse backend");
    Assert(registry.Backends.Any(backend => backend.OutputType == OutputType.Xbox360), "default xbox backend");
    Assert(registry.Backends.All(backend => backend.OutputType != OutputType.Keyboard), "keyboard backend removed");
    Assert(registry.Backends.All(backend => backend.OutputType != OutputType.DualShock4), "non-selected gamepad removed");

    using OutputBackendRegistry ds4Registry = OutputBackendRegistry.CreateDefaultStubRegistry(PreferredGamepad.DualShock4);
    ds4Registry.InitializeAll();

    Assert(ds4Registry.Backends.Count == 2, "ds4 backend count");
    Assert(ds4Registry.Backends.Any(backend => backend.OutputType == OutputType.DualShock4), "selected ds4 backend");
    Assert(ds4Registry.Backends.All(backend => backend.OutputType != OutputType.Xbox360), "non-selected xbox backend removed");
}

static async Task RoundTripsSettingsJson()
{
    string path = Path.Combine(Path.GetTempPath(), $"omnimapper-settings-{Guid.NewGuid():N}.json");
    try
    {
        var store = new JsonSettingsStore(path);
        AppSettings created = await store.LoadOrCreateAsync();
        created.LastProfileId = "changed";
        await store.SaveAsync(created);

        AppSettings loaded = await store.LoadOrCreateAsync();
        Assert(loaded.PreferredGamepad == PreferredGamepad.Xbox360, "default gamepad");
        Assert(loaded.LastProfileId == "changed", "last profile");
        Assert(loaded.KnownDevices.Count > 0, "known devices");
        Assert(loaded.Profiles.Count > 0, "profiles");
    }
    finally
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}

static InputStateStore NewStore(uint[] knownDevices, TimeSpan? staleAfter = null, TimeSpan? disconnectAfter = null)
{
    return new InputStateStore(knownDevices, staleAfter ?? TimeSpan.FromSeconds(1), disconnectAfter ?? TimeSpan.FromSeconds(5));
}

static InputFrame NewFrame(uint deviceId = 1, uint sequence = 1, short x = 0, short y = 0, uint buttons = 0)
{
    return new InputFrame(
        InputFrameParser.DefaultMagic,
        InputFrameParser.SupportedVersion,
        MessageType.Input,
        deviceId,
        sequence,
        0,
        InputKind.RelativeDelta,
        0,
        x,
        y,
        0,
        0,
        buttons);
}

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}
