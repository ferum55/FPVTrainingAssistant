namespace FPVTrainingAssistant.Services;

/// <summary>Laboratory handoff confirmation. Never starts an external process.</summary>
public sealed class ReplayHandoffLauncher(IReplayHandoffWindowService? windows = null) : ISimulatorReplayLauncher
{
    public bool IsHandoffPrototype => true;
    public string? SimulatorExecutablePath => null;

    public SimulatorReplayLaunchResult Launch(string? sourceFilePath) =>
        new(false, ReplayCapabilityService.RequiresContext);

    public SimulatorReplayLaunchResult Launch(ReplayLaunchRequest request)
    {
        var capability = new ReplayCapabilityService().Evaluate(request.Session, null, null);
        if (!capability.CanPrepareHandoff) return new(false, capability.HandoffLimitations[0]);
        try
        {
            if (windows is null) return new(false, "The replay handoff window is unavailable.");
            windows.Show(request);
            return new(true, "Replay session prepared. External simulator replay is not launched in this prototype.");
        }
        catch (Exception)
        {
            return new(false, "The replay handoff could not be opened. Try again.");
        }
    }
}
