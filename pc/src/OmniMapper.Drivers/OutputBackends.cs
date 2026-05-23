using OmniMapper.Core.Mapping;
using OmniMapper.Core.Profiles;
using OmniMapper.Core.Settings;

namespace OmniMapper.Drivers;

public enum OutputBackendState
{
    Created,
    Initialized,
    Disposed
}

public interface IOutputBackend : IDisposable
{
    OutputType OutputType { get; }
    string Name { get; }
    OutputBackendState State { get; }
    void Initialize();
    void Apply(MappedOutput output);
}

public sealed class NullOutputBackend : IOutputBackend
{
    public NullOutputBackend(OutputType outputType, string name)
    {
        OutputType = outputType;
        Name = name;
    }

    public OutputType OutputType { get; }
    public string Name { get; }
    public OutputBackendState State { get; private set; } = OutputBackendState.Created;
    public MappedOutput? LastOutput { get; private set; }

    public void Initialize()
    {
        State = OutputBackendState.Initialized;
    }

    public void Apply(MappedOutput output)
    {
        if (State != OutputBackendState.Initialized)
        {
            throw new InvalidOperationException($"{Name} is not initialized.");
        }

        LastOutput = output;
    }

    public void Dispose()
    {
        State = OutputBackendState.Disposed;
    }
}

public sealed class OutputBackendRegistry : IDisposable
{
    private readonly IReadOnlyList<IOutputBackend> _backends;

    public OutputBackendRegistry(IEnumerable<IOutputBackend> backends)
    {
        _backends = backends.ToArray();
    }

    public IReadOnlyList<IOutputBackend> Backends => _backends;

    public void InitializeAll()
    {
        foreach (IOutputBackend backend in _backends)
        {
            backend.Initialize();
        }
    }

    public IOutputBackend Get(OutputType outputType)
    {
        return _backends.First(backend => backend.OutputType == outputType);
    }

    public static OutputBackendRegistry CreateDefaultStubRegistry(PreferredGamepad preferredGamepad = PreferredGamepad.Xbox360)
    {
        IOutputBackend gamepadBackend = preferredGamepad switch
        {
            PreferredGamepad.Xbox360 => new NullOutputBackend(OutputType.Xbox360, "ViGEm Xbox 360 Stub"),
            PreferredGamepad.DualShock4 => new NullOutputBackend(OutputType.DualShock4, "ViGEm DualShock 4 Stub"),
            _ => throw new ArgumentOutOfRangeException(nameof(preferredGamepad), preferredGamepad, "Unsupported gamepad type.")
        };

        return new OutputBackendRegistry(new IOutputBackend[]
        {
            new NullOutputBackend(OutputType.Mouse, "Interception Mouse Stub"),
            gamepadBackend
        });
    }

    public void Dispose()
    {
        foreach (IOutputBackend backend in _backends)
        {
            backend.Dispose();
        }
    }
}
