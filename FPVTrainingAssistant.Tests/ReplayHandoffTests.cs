using System.Text.Json;
using System.Text.Json.Nodes;
using FPVTrainingAssistant.Services;
using FPVTrainingAssistant.ViewModels;

namespace FPVTrainingAssistant.Tests;

public sealed class ReplayHandoffTests
{
    [Theory]
    [InlineData("replay_obstacle_course_v1_1.json", "Obstacle Course", "obstacle-course-basic", 4)]
    [InlineData("replay_target_mission_v1_1.json", "Target Mission", "target-mission-01", 3)]
    public void HandoffDisplaysActualDataWithoutExecutableSourceFileOrSessionMutation(string file, string exercise, string scenario, int events)
    {
        var request = ReplayTestData.Request(file) with { SourceFilePath = null };
        var original = JsonSerializer.Serialize(request.Session);
        var host = new RecordingWindowService();
        ISimulatorReplayLauncher launcher = new ReplayHandoffLauncher(host);
        Assert.True(launcher.IsHandoffPrototype);
        Assert.Null(launcher.SimulatorExecutablePath);
        var result = launcher.Launch(request);
        Assert.True(result.IsSuccess);
        Assert.Same(request, Assert.Single(host.Requests));
        Assert.Contains("Replay session prepared", result.Message);
        Assert.Contains("not launched", result.Message);
        var capability = new ReplayCapabilityService().Evaluate(request.Session, null, null);
        Assert.True(capability.CanPrepareHandoff);
        Assert.Empty(capability.HandoffLimitations);
        Assert.False(capability.CanLaunchExternalSimulator);
        var vm = new ReplayHandoffViewModel(request.Session);
        Assert.Equal(request.Session.SessionId, vm.SessionId);
        Assert.Equal(exercise, vm.ExerciseType);
        Assert.Equal("synthetic-training-ground-01", vm.EnvironmentId);
        Assert.Equal(scenario, vm.ScenarioId);
        Assert.Equal(21, vm.TelemetryCount);
        Assert.Equal(events, vm.EventCount);
        Assert.Equal(1, vm.EntityCount);
        Assert.Equal(original, JsonSerializer.Serialize(request.Session));
    }

    [Fact]
    public void Contract10DoesNotOpenAWindowAndExplainsRequiredContext()
    {
        var host = new RecordingWindowService();
        var result = new ReplayHandoffLauncher(host).Launch(ReplayTestData.Request("valid_obstacle_course.json"));
        Assert.False(result.IsSuccess);
        Assert.Contains("Contract 1.1 replay context", result.Message);
        Assert.Empty(host.Requests);
    }

    [Fact]
    public void MissingContextPreventsHandoffWithoutAWindow()
    {
        var host = new RecordingWindowService();
        var request = ReplayTestData.Request(edit: document => document.Remove("replay"));
        var result = new ReplayHandoffLauncher(host).Launch(request);
        Assert.False(result.IsSuccess);
        Assert.Equal(ReplayCapabilityService.RequiresContext, result.Message);
        Assert.Throws<ArgumentException>(() => new ReplayHandoffViewModel(request.Session));
        Assert.Empty(host.Requests);
    }

    [Fact]
    public void InvalidEnvironmentPreventsHandoff()
    {
        var request = ReplayTestData.Request(edit: document => document["replay"]!["environmentId"] = "");
        var host = new RecordingWindowService();
        var result = new ReplayHandoffLauncher(host).Launch(request);
        Assert.False(result.IsSuccess);
        Assert.Equal(ReplayCapabilityService.MissingEnvironment, result.Message);
        Assert.Empty(host.Requests);
    }

    [Fact]
    public void InsufficientDroneSamplesPreventsHandoff()
    {
        var request = ReplayTestData.Request("replay_target_mission_v1_1.json", document =>
            document["telemetry"] = new JsonArray(document["telemetry"]![0]!.DeepClone()));
        var host = new RecordingWindowService();
        var result = new ReplayHandoffLauncher(host).Launch(request);
        Assert.False(result.IsSuccess);
        Assert.Contains("two telemetry samples", result.Message);
        Assert.Empty(host.Requests);
    }

    [Fact]
    public void OptionalScenarioAndEntitiesHaveTruthfulPresentation()
    {
        var request = ReplayTestData.Request(edit: document =>
        {
            document["replay"]!.AsObject().Remove("scenarioId");
            document["replay"]!["entities"] = new JsonArray();
        });
        var vm = new ReplayHandoffViewModel(request.Session);
        Assert.Equal("Not provided", vm.ScenarioId);
        Assert.Equal(0, vm.EntityCount);
    }

    [Fact]
    public void MissingLoadedSessionHasFriendlyResult()
    {
        Assert.False(new ReplayHandoffLauncher().Launch((string?)null).IsSuccess);
        var capability = new ReplayCapabilityService().Evaluate(null, null, null);
        Assert.False(capability.CanPrepareHandoff);
        Assert.NotEmpty(capability.HandoffLimitations);
    }

    [Fact]
    public void WindowCreationFailureIsRecoverable()
    {
        var result = new ReplayHandoffLauncher(new ThrowingWindowService()).Launch(ReplayTestData.Request());
        Assert.False(result.IsSuccess);
        Assert.Contains("handoff could not be opened", result.Message);
        Assert.DoesNotContain("Private", result.Message);
    }

    [Fact]
    public async Task MainWorkflowPreparesHandoffAndKeepsLocalPlaybackIndependent()
    {
        var host = new RecordingWindowService();
        var vm = new MainViewModel(new NoDialog(), new SessionImportService(), new ExerciseProfileProvider(), new SessionAnalyzer(), new ReplayHandoffLauncher(host));
        Assert.False(vm.Open3DReplayCommand.CanExecute(null));
        await vm.ImportFileAsync(ReplayTestFiles.FixturePath("replay_obstacle_course_v1_1.json"));
        vm.TrajectoryView!.CurrentTimeSec = 3.25;
        vm.TrajectoryView.PlayPauseCommand.Execute(null);
        vm.Open3DReplayCommand.Execute(null);
        Assert.Same(vm.ImportedSession, Assert.Single(host.Requests).Session);
        Assert.Equal(3.25, vm.TrajectoryView.CurrentTimeSec);
        Assert.True(vm.TrajectoryView.IsPlaying);
        host.Requests.Clear(); // The host's window lifetime never owns the main replay controller.
        vm.TrajectoryView.AdvanceBy(1);
        Assert.Equal(4.25, vm.TrajectoryView.CurrentTimeSec);
        Assert.Contains("Replay session prepared", vm.ReplayLaunchMessage);
        await vm.ImportFileAsync(ReplayTestFiles.FixturePath("valid_obstacle_course.json"));
        vm.Open3DReplayCommand.Execute(null);
        Assert.Contains("Contract 1.1 replay context", vm.ReplayLaunchMessage);
        Assert.Empty(host.Requests);
        Assert.True(vm.HasTrajectory);
        Assert.Equal(82.67, vm.AnalysisResult!.FinalScore);
    }

    private sealed class RecordingWindowService : IReplayHandoffWindowService
    {
        public List<ReplayLaunchRequest> Requests { get; } = [];
        public void Show(ReplayLaunchRequest request) => Requests.Add(request);
    }
    private sealed class ThrowingWindowService : IReplayHandoffWindowService
    {
        public void Show(ReplayLaunchRequest request) => throw new InvalidOperationException("Private detail");
    }
    private sealed class NoDialog : IFileDialogService { public string? ChooseSessionFile() => null; }
}
