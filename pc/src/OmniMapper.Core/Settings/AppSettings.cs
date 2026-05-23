using OmniMapper.Core.Profiles;

namespace OmniMapper.Core.Settings;

public enum StartupProfilePolicy
{
    Mouse,
    LastProfile
}

public enum PreferredGamepad
{
    Xbox360,
    DualShock4
}

public sealed record KnownDevice(uint DeviceId, string Name);

public sealed class AppSettings
{
    public StartupProfilePolicy StartupProfilePolicy { get; set; } = StartupProfilePolicy.Mouse;
    public PreferredGamepad PreferredGamepad { get; set; } = PreferredGamepad.Xbox360;
    public string LastProfileId { get; set; } = "mouse-default";
    public int UdpPort { get; set; } = 51732;
    public int StaleAfterMilliseconds { get; set; } = 500;
    public int DisconnectAfterMilliseconds { get; set; } = 3000;
    public List<KnownDevice> KnownDevices { get; set; } = [new KnownDevice(1, "Wheelchair ESP32")];
    public List<Profile> Profiles { get; set; } = [DefaultProfiles.Mouse];
}

public static class DefaultProfiles
{
    public static Profile Mouse => new(
        "mouse-default",
        "Mouse",
        OutputType.Mouse,
        [
            new AxisMapping("axis_x", "mouse.deltaX"),
            new AxisMapping("axis_y", "mouse.deltaY")
        ],
        [
            new ButtonMapping(0, "mouse.left"),
            new ButtonMapping(1, "mouse.right")
        ],
        [],
        new Dictionary<string, string>());
}
