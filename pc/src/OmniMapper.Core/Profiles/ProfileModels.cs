namespace OmniMapper.Core.Profiles;

public enum OutputType
{
    Mouse,
    Keyboard,
    Xbox360,
    DualShock4
}

public sealed record AxisMapping(
    string SourceAxis,
    string Target,
    double Scale = 1.0,
    int DeadZone = 0,
    bool Invert = false);

public sealed record ButtonMapping(
    int SourceButton,
    string Target,
    bool Toggle = false);

public sealed record ProfileSwitchBinding(
    IReadOnlyList<int> Buttons,
    string TargetProfileId);

public sealed record Profile(
    string Id,
    string Name,
    OutputType OutputType,
    IReadOnlyList<AxisMapping> Axes,
    IReadOnlyList<ButtonMapping> Buttons,
    IReadOnlyList<ProfileSwitchBinding> SwitchBindings,
    Dictionary<string, string> Extensions);

