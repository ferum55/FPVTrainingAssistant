namespace FPVTrainingAssistant.Models;

public sealed record ReplayCapability(
    bool CanReplayDrone,
    bool HasEnvironment,
    bool HasDynamicEntityTracks,
    bool CanLaunchSimulatorReplay,
    IReadOnlyList<string> Limitations)
{
    public bool CanPrepareHandoff { get; init; }
    public bool CanLaunchExternalSimulator => CanLaunchSimulatorReplay;
    public IReadOnlyList<string> HandoffLimitations { get; init; } = [];
}
