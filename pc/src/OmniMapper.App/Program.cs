using OmniMapper.Core.Input;
using OmniMapper.Core.Mapping;
using OmniMapper.Core.Profiles;
using OmniMapper.Core.Settings;
using OmniMapper.Drivers;

string dataRoot = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "OmniMapper");
string settingsPath = args.FirstOrDefault(arg => arg.StartsWith("--settings=", StringComparison.OrdinalIgnoreCase))?.Split('=', 2)[1]
    ?? Path.Combine(dataRoot, "settings.json");

var settingsStore = new JsonSettingsStore(settingsPath);
AppSettings settings = await settingsStore.LoadOrCreateAsync();

using OutputBackendRegistry backends = OutputBackendRegistry.CreateDefaultStubRegistry(settings.PreferredGamepad);
backends.InitializeAll();

var inputStore = new InputStateStore(
    settings.KnownDevices.Select(device => device.DeviceId),
    TimeSpan.FromMilliseconds(settings.StaleAfterMilliseconds),
    TimeSpan.FromMilliseconds(settings.DisconnectAfterMilliseconds));
var mapper = new SimpleMappingEngine();
Profile activeProfile = settings.StartupProfilePolicy == StartupProfilePolicy.LastProfile
    ? settings.Profiles.FirstOrDefault(profile => profile.Id == settings.LastProfileId) ?? settings.Profiles.First()
    : settings.Profiles.First(profile => profile.OutputType == OutputType.Mouse);

Console.WriteLine("OmniMapper PC receiver bootstrap");
Console.WriteLine($"Settings: {settingsPath}");
Console.WriteLine($"Known devices: {string.Join(", ", settings.KnownDevices.Select(device => $"{device.Name}={device.DeviceId}"))}");
Console.WriteLine($"Active profile: {activeProfile.Name} ({activeProfile.OutputType})");
Console.WriteLine("Output backends:");
foreach (IOutputBackend backend in backends.Backends)
{
    Console.WriteLine($"- {backend.Name}: {backend.State}");
}

_ = inputStore;
_ = mapper;

Console.WriteLine("UDP receiver is available in OmniMapper.Protocol.UdpInputReceiver.");
Console.WriteLine("This bootstrap build does not start a resident tray UI yet.");
