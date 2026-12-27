# Replay integration boundary

## Implemented laboratory behavior

FPV Training Assistant validates Contract 1.0/1.1 session files, analyzes them,
persists snapshots and provides a fully implemented analytical 2D trajectory replay.

For capable Contract 1.1 data, Open 3D Replay prepares a replay-handoff confirmation
with actual identity/context/counts. This is not an external process launch or a
3D playback scene. See REPLAY_HANDOFF.md for architecture and current UI behavior.
The former interactive simulator presentation has been removed.

App injects ReplayHandoffLauncher through ISimulatorReplayLauncher. Its
IsHandoffPrototype is true and SimulatorExecutablePath is null; MainViewModel checks
CanPrepareHandoff and HandoffLimitations independently of physical-file/executable
availability. History therefore works without the original JSON path.
CanLaunchExternalSimulator remains a separate future-facing capability.

The laboratory never reads FPVTRAINING_SIMULATOR_EXE to prepare handoff and never
selects the preserved SimulatorReplayLauncher.

## Preserved neutral data and services

Contract 1.1 retains ReplayContext (EnvironmentId, optional ScenarioId and entity tracks),
ReplayEntityTrack (identity/type/archetype/metadata) and timed ReplayEntitySample
transforms/activity/state. Extended telemetry retains camera/sensor/battery/link
values, with documented optional semantics. Unknown compatible types remain data.

The importer validates this data and SQLite retains it, including historical 1.1
sessions. TelemetryReplayService and ReplayEntityService retain linear position and
shortest-path angle interpolation. These reusable services and their tests are
independent of a simulator viewport. Static environment assets remain simulator-owned.

Coordinates are local X/Y horizontal, Z up, meters; times are elapsed seconds and
angles degrees with the contract's pitch/roll/yaw conventions. UTC absolute timestamps
and conversion responsibilities are in SESSION_CONTRACT.md. A future source adapter
must convert Unreal centimeters/signs before supplying neutral data. No exporter
implementation or current DroneDiploma export capability is claimed.

## Planned production flow

~~~text
FPVTrainingAssistant
  -> Contract 1.1 session/replay data
  -> DroneDiploma.exe -ReplayMode -ReplayFile=<absolute file path>
  -> real simulator-side FPV / third-person reconstruction
~~~

SimulatorReplayLauncher, IReplayProcessStarter and safe ProcessStartInfo.ArgumentList
remain tested future components. They check executable/source-file availability;
UseShellExecute is false and paths are separate arguments, not shell text.
FPVTRAINING_SIMULATOR_EXE belongs to that future launcher, not the laboratory UI.

Future simulator work, outside this repository/task, includes:
1. Validate ReplayMode/ReplayFile and the contract before changing gameplay mode.
2. Resolve neutral environment/scenario/archetype IDs through a simulator-owned catalog.
3. Reconstruct recorded transforms/states without live gameplay AI or physics.
4. Provide actual camera projection, body-relative tilt/FOV and synchronized playback.
5. Supply any external route/overview/event presentation from compatible recorded data.
6. Handle missing assets, invalid files and unsupported versions without disrupting normal mode.

Physical launch is not proof that a simulator understands the protocol. Historical
assistant data may require explicit future contract-file export/reconstruction;
source paths are deliberately not stored. Route geometry is an exact versioned
assistant profile snapshot, not embedded in session JSON.

## Limits and evidence

Synthetic fixtures in TestSessions/Demo reference synthetic environments/archetypes,
not real map assets. DroneDiploma is unchanged and unlaunched. There is no real
Unreal renderer, video, simulator exporter, cloud or authentication.

ReplayHandoffTests covers preparation without installations/files and truthful
failures; SimulatorReplayTests continues testing future process argument handling
with a recording process starter, not an installed simulator. Persistence/laboratory
tests retain both contracts, extended telemetry, entities and 2D playback.
