using System.Text.Json.Nodes;
using FPVTrainingAssistant.Services;

namespace FPVTrainingAssistant.Tests;

internal static class ReplayTestData
{
    public static ReplayLaunchRequest Request(string file = "replay_obstacle_course_v1_1.json", Action<JsonObject>? edit = null)
    {
        var document = ReplayTestFiles.Document(file);
        edit?.Invoke(document);
        var session = ReplayTestFiles.Session(document);
        var profile = new ExerciseProfileProvider().Resolve(session)!;
        return new(session, profile, new SessionAnalyzer().Analyze(session, profile), ReplayTestFiles.FixturePath(file));
    }
}
