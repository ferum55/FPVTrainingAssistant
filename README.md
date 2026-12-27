# FPV Training Assistant

A local Windows university prototype for an FPV instructor: import structured
training sessions, review explainable scores/recommendations, replay recorded
telemetry in 2D and compare operator progress. An internal OperatorId is sufficient;
personal metadata is optional.

C# / .NET 10 / WPF / MVVM / System.Text.Json / Microsoft.Data.Sqlite.

## Build, test, run

On Windows with the .NET 10 SDK and Windows Desktop support, from repository root:

~~~powershell
dotnet restore
dotnet build FPVTrainingAssistant.sln
dotnet test FPVTrainingAssistant.sln
dotnet run --project FPVTrainingAssistant --framework net10.0-windows
~~~

The built FPVTrainingAssistant.exe also starts the UI directly. NuGet restore needs
packages to be available; normal local processing has no network dependency.
The net10.0 library target supports headless tests.

## Implemented workflow

External simulator -> structured session file -> FPV Training Assistant.

Models hold neutral data, Services own validation/analysis/replay, Data owns SQLite,
ViewModels own presentation state/commands and Views own WPF behavior/rendering.

- Contract 1.0/1.1 JSON validation before analysis; exact profile/version resolution.
- ObstacleCourse and TargetMission, weighted assistant scores on 0..100, explained
  criterion results, mistakes and evidence-based recommendations.
- Fully implemented analytical 2D trajectory replay: recorded path, recommended
  route/zones, drone heading, telemetry, timeline, play/pause/steps/speed and recent events.
- SQLite history, operator metadata, progress, versioned profiles, criteria/parameters,
  route-point table and default speed for newly opened 2D replay views.
- Open 3D Replay: a small replay-handoff confirmation showing actual session/context
  identity and telemetry/event/entity counts for capable Contract 1.1 data.

Contract 1.1 retains optional sensors/camera values, environment identity and recorded
entity tracks. These are validated/persisted for future integration; removing a visual
presentation does not remove the data. The handoff uses loaded/history data without
a source file or installed simulator.

## Demo and storage

Synthetic numbered files: FPVTrainingAssistant/TestSessions/Demo/ (copied beside build
output under TestSessions/Demo). They are not DroneDiploma exports.
[DEMO_SCENARIOS.md](DEMO_SCENARIOS.md) gives the workflow and screenshot checklist.

Default database: %LOCALAPPDATA%\FPVTrainingAssistant\assistant.db.
For a fresh isolated developer/demo run:

~~~powershell
$demoDirectory = Join-Path $env:TEMP ("FPVTrainingAssistant-demo-" + [guid]::NewGuid().ToString("N"))
dotnet run --project FPVTrainingAssistant --framework net10.0-windows -- --data-directory "$demoDirectory"
~~~

Use the same directory on restart, a new directory for a fresh rehearsal. Nothing
is reset/imported automatically. Schema 1 upgrades to 2 without deleting history.
Obsolete preference keys in existing schema-2 databases are ignored safely.
Normal instructor workflows use the UI, not manual database editing.

## Integration boundary and limitations

The prototype prepares and validates replay-capable session data for an external
simulator. The laboratory demonstrates the handoff boundary; actual FPV/third-person
3D reconstruction in DroneDiploma remains future integration work.
The assistant itself provides a fully implemented analytical 2D trajectory replay.

Open 3D Replay does not launch DroneDiploma/Unreal or render a 3D world.
The future protocol is DroneDiploma.exe -ReplayMode -ReplayFile=...
The laboratory flow does not depend on FPVTRAINING_SIMULATOR_EXE.

No video, cloud synchronization, authentication/authorization or application-level
SQLite encryption. No graphical route dragging, automatic historical reanalysis,
session deletion/export UI, arbitrary rule creation or new exercise types.

See [UI guide](UI_GUIDE.md), [handoff](REPLAY_HANDOFF.md),
[future integration](REPLAY_INTEGRATION.md), [contract](SESSION_CONTRACT.md),
[analysis](ANALYSIS_RULES.md), [trajectory](TRAJECTORY_REPLAY.md),
[persistence](PERSISTENCE_HISTORY.md), [settings](SETTINGS_CONFIGURATION.md),
[quality](QUALITY_REVIEW.md), [defense summary](DEFENSE_SUMMARY.md)
and [implementation plan](IMPLEMENTATION_PLAN.md).
