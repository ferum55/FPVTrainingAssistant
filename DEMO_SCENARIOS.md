# Final laboratory demonstration

All files in FPVTrainingAssistant/TestSessions/Demo/ are synthetic prototype data
with sourceSimulator SyntheticLaboratoryDemo. They were not exported by DroneDiploma.
No exporter or real Unreal replay implementation is claimed.

## Manifest

All valid files reference seeded baseline profile version 1. No manual v2 setup
is required. They have unique valid SessionIds and 21 drone samples over 10 seconds.
The 1.1 files also retain a six-sample dynamic track for future external integration.

| Scenario/purpose | Fixture in Demo | Contract | Action and expected result |
| --- | --- | --- | --- |
| 1 valid import | 01_valid_obstacle_course.json | 1.0 | Import -> accepted/saved result, 100.00. |
| 2 invalid import | 02_invalid_session.json | 1.0 | One RequiredField error at $.sessionId; no analysis/save. |
| 3/5 obstacle evidence | 03_obstacle_course_with_errors.json | 1.0 | 77.42; 2 passed/1 missed checkpoint, 1 collision; trajectory green/yellow/red 80/5/15%, deviation average 1.09 m/max 4.50 m. |
| 4 strong target | 04_target_mission.json | 1.0 | 90.00; correct detection, hit, central damage zone and success. |
| 4/5 weaker target | 05_target_mission_with_errors.json | 1.0 | 17.50; correct/false detection, no confirmed hit, mission failure and guidance. |
| 6 weak progress | 06_history_progress_01.json | 1.1 | 56.00 from recorded mistakes. |
| 6 medium progress | 07_history_progress_02.json | 1.1 | 82.67 from recorded events. |
| 6 strong progress | 08_history_progress_03.json | 1.1 | 100.00; three passed checkpoints, no collision. |
| 1.1 obstacle handoff | 09_replay_obstacle_course_v1_1.json | 1.1 | 82.67; View Trajectory works; Open 3D Replay shows handoff with 21 samples/4 events/1 entity. |
| 1.1 target handoff | 10_replay_target_mission_v1_1.json | 1.1 | 90.00; trajectory and handoff with 21 samples/3 events/1 entity. |

The invalid file differs from 01 primarily by omitted SessionId. No final Demo file
supplies AssistantFinalScore. Source-scale simulator score 750 is separate. Central
damage uses the existing default category score 50, explaining the target result 90.
Progress fixtures share demo-operator-01; other cases use demo-review-operator.
Progress is 56.00 -> 82.67 -> 100.00, average 79.56 and best/latest 100.00.
Times are UTC; History displays local time.

## Clean launch/reset/restart

From repository root on Windows with .NET 10:

~~~powershell
dotnet build FPVTrainingAssistant.sln
$demoDirectory = Join-Path $env:TEMP ("FPVTrainingAssistant-demo-" + [guid]::NewGuid().ToString("N"))
dotnet run --project FPVTrainingAssistant --framework net10.0-windows -- --data-directory "$demoDirectory"
~~~

Reuse the same absolute directory on restart. Choose a new GUID directory for a fresh
rehearsal; no deletion or manual SQL is required. No fixtures are imported automatically.
Normal storage is %LOCALAPPDATA%\FPVTrainingAssistant\assistant.db.
The native picker starts in copied TestSessions; open its Demo folder.
Reimporting the same SessionId shows a nonfatal duplicate warning without overwrite.

## Short demonstration order

1. Show start, import 02 and explain the single validation error.
2. Import 01, then 03: saved scores, criterion measurements, mistake/recommendation evidence.
3. Open View Trajectory: real recorded path, route/zones/metrics and playback controls.
4. Show 04/05 target outcomes and evidence.
5. Import 09 (or 10), View Trajectory, return to result and Open 3D Replay.
6. Show Replay handoff metadata/counts and explicit no-launch/future-integration text; Close.
7. Import 06–08; choose demo-operator-01 in History, inspect statistics/progress and reopen.
8. Open a historical 1.1 handoff without its source path; show Settings/versioning and
   default analytical replay speed. Restart with the same directory if demonstrating retention.

The assistant provides fully implemented analytical 2D replay. Actual DroneDiploma
FPV/third-person reconstruction is planned, not running. There are no simulated
camera-mode, additional viewport, minimap or separate event-log demonstration steps.

## Screenshot checklist

1. Import/start screen.
2. Valid obstacle Session Result with separate scores and saved status.
3. Error obstacle trajectory with path, route zones and metrics.
4. Canonical invalid-session error.
5. Target result, optionally weaker target evidence.
6. Replay handoff showing Session ID, Environment ID, Scenario ID, counts and
   the explicit prototype/planned-integration explanation.
7. History for demo-operator-01 with three sessions and score-progress chart.
8. Settings criteria/route/default speed and optional retained v1/active v2 selector.

Use synthetic data only, scroll to the relevant card and prefer normal/maximized size.
Report files are not modified. Captures are suggestions, not inserted report evidence.

## Verification and coverage

LaboratoryScenarioTests still represents all six scenarios with real import,
profile resolution, analysis, SQLite and history. It verifies meaningful components,
evidence, weighted score, chronological progress and persisted results without
reanalysis. Final 1.1 tests now verify handoff metadata, retained entities and real
2D replay instead of obsolete presentation controls. Both baseline scores remain.

Current WPF checks confirmed Contract 1.0 analysis/trajectory and clear context
requirement; Contract 1.1 obstacle preparation at 21/4/1; Close leaves the main app
functional; a saved session reopened handoff after restart; and Settings retains only
meaningful default 2D replay speed. No simulator was launched. See REPLAY_HANDOFF.md
and QUALITY_REVIEW.md for architecture and final command results.
