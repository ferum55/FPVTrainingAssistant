# Replay handoff prototype

The laboratory application prepares and validates replay-capable session data for
an external simulator. Open 3D Replay opens a small **Replay handoff** confirmation
window. It does not launch DroneDiploma or Unreal Engine, render a 3D world or
provide FPV/third-person playback. Actual external reconstruction remains future
integration work. The assistant itself provides fully implemented analytical
[2D trajectory replay](TRAJECTORY_REPLAY.md).

## Current behavior

1. Import a valid Contract 1.1 session, or reopen a saved session from History.
2. On Session Result choose Open 3D Replay (marked Prototype).
3. Replay handoff shows the actual Session ID, exercise type, Environment ID,
   optional Scenario ID, telemetry sample count, event count and dynamic entity count.
4. Read the preparation confirmation and future-integration explanation; Close
   returns to the main application. No file paths or installed simulator are needed.

The planned protocol is labeled explicitly:

```text
DroneDiploma.exe -ReplayMode -ReplayFile=...
```

This is an architectural boundary, not an executed command. There are no camera
selectors, viewport, additional playback controller, minimap or separate event-log
controls in this window. Recorded entities remain neutral data for future consumers.
The real 2D screen retains its telemetry, recent events and playback controls.

## Capability and architecture

`ReplayCapabilityService.CanPrepareHandoff` requires contract 1.1, replay context,
a valid neutral EnvironmentId and at least two drone samples. Dynamic tracks and
ScenarioId remain optional. Missing ScenarioId displays Not provided; an absent
entity list displays zero. Unknown compatible entity types remain representable.

Contract 1.0 continues to support analysis, history and 2D replay. Open 3D Replay
then explains: External replay requires Contract 1.1 replay context. Missing or
invalid context never opens a misleading success window.

App injects `ReplayHandoffLauncher` through `ISimulatorReplayLauncher`.
`IReplayHandoffWindowService` is the UI boundary; `ReplayHandoffWindowService`
owns one window, activating it for the same loaded session and clearing references
on close. `ReplayHandoffViewModel` copies only presentation metadata/counts; it owns
no timer and cannot change the main replay controller. Closing it does not pause,
reset or replace analytical replay. Another loaded session replaces the old handoff.

The laboratory flow reads neither a source JSON file nor
`FPVTRAINING_SIMULATOR_EXE` to prepare handoff. History therefore works without its
original source path. The preserved `SimulatorReplayLauncher` and process-starter
abstraction remain separately tested future production components; App does not
select them. Future physical launch would require an executable, compatible
simulator implementation and accessible contract file.

## Settings and database compatibility

Only Default replay speed remains in Application / Replay settings. It initializes
new 2D trajectory controllers; changing it does not mutate running playback.
The handoff has no playback preferences. ApplicationSettings contains only speed;
load/save touches only `default_replay_speed`.

Schema stays at version 2. Existing obsolete settings keys are ignored and retained,
even if their values cannot be parsed as booleans. No history or profile is deleted.
Fresh initialization and the existing 1 -> 2 migration seed only the speed key.

## Verification

ReplayHandoffTests checks both replay fixtures' actual metadata/counts, capability,
missing/invalid context, Contract 1.0, no-executable/no-source operation and friendly
window-host failures. Existing persistence/laboratory tests now reopen handoff data
and continue exercising real 2D replay. Core interpolation, extended telemetry,
entity persistence and baseline analysis tests remain.

Running WPF checks verified Contract 1.0 analysis/trajectory with the context
requirement message; Contract 1.1 obstacle handoff at 21 samples / 4 events / 1 entity;
closing without breaking the main app; history handoff after restart; and speed-only
Settings. No simulator process was started. See DEMO_SCENARIOS.md for the current
walkthrough and screenshot checklist. Build/test totals are recorded in QUALITY_REVIEW.md.
