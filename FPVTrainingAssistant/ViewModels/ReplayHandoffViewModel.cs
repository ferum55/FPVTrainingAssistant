using FPVTrainingAssistant.Models;
using FPVTrainingAssistant.Services;

namespace FPVTrainingAssistant.ViewModels;

public sealed class ReplayHandoffViewModel
{
    public ReplayHandoffViewModel(TrainingSession session)
    {
        var capability = new ReplayCapabilityService().Evaluate(session, null, null);
        if (!capability.CanPrepareHandoff)
            throw new ArgumentException(string.Join(" ", capability.HandoffLimitations), nameof(session));

        SessionId = session.SessionId;
        ExerciseType = DisplayText.Name(session.ExerciseType);
        EnvironmentId = session.Replay!.EnvironmentId;
        ScenarioId = session.Replay.ScenarioId ?? "Not provided";
        TelemetryCount = session.Telemetry.Count;
        EventCount = session.Events.Count;
        EntityCount = session.Replay.Entities.Count;
    }

    public string SessionId { get; }
    public string ExerciseType { get; }
    public string EnvironmentId { get; }
    public string ScenarioId { get; }
    public int TelemetryCount { get; }
    public int EventCount { get; }
    public int EntityCount { get; }
}
