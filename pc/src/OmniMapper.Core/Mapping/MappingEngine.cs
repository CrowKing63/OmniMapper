using OmniMapper.Core.Input;
using OmniMapper.Core.Profiles;

namespace OmniMapper.Core.Mapping;

public sealed record MappedOutput(
    string ProfileId,
    OutputType OutputType,
    IReadOnlyDictionary<string, double> Axes,
    IReadOnlySet<string> Buttons);

public interface IMappingEngine
{
    MappedOutput Map(DeviceInputSnapshot input, Profile profile);
}

public sealed class SimpleMappingEngine : IMappingEngine
{
    public MappedOutput Map(DeviceInputSnapshot input, Profile profile)
    {
        var axes = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (AxisMapping mapping in profile.Axes)
        {
            short raw = mapping.SourceAxis.ToLowerInvariant() switch
            {
                "x" or "axis_x" => input.Frame.AxisX,
                "y" or "axis_y" => input.Frame.AxisY,
                "z" or "axis_z" => input.Frame.AxisZ,
                "rz" or "axis_rz" => input.Frame.AxisRz,
                _ => 0
            };

            double value = Math.Abs(raw) <= mapping.DeadZone ? 0 : raw * mapping.Scale;
            axes[mapping.Target] = mapping.Invert ? -value : value;
        }

        var buttons = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (ButtonMapping mapping in profile.Buttons)
        {
            uint mask = 1u << mapping.SourceButton;
            if ((input.Frame.Buttons & mask) != 0)
            {
                buttons.Add(mapping.Target);
            }
        }

        return new MappedOutput(profile.Id, profile.OutputType, axes, buttons);
    }
}

