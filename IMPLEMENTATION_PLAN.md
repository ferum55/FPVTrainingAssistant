# FPVTrainingAssistant — implementation plan

All stages 1–9 are delivered. The simulator-integration presentation has subsequently
been simplified to the current replay-handoff confirmation. This plan describes
current retained functionality; real simulator integration is outside laboratory scope.

## Stage 1 — scaffold and domain models (complete)
.NET 10 WPF solution, neutral domain/data classes, separated Models/Services/Data/
ViewModels/Views and documented ownership/units. No Unreal dependencies.

## Stage 2 — JSON import and validation (complete)
Asynchronous System.Text.Json import, structural/semantic errors and warnings,
contract 1.0 support, angle normalization, event ordering and invalid-input gating.

## Stage 3 — deterministic analysis (complete)
SessionAnalyzer, route geometry/time weighting, eight configurable criteria,
normalized enabled weights, explanations, detected mistakes and recommendations.
Established v1 obstacle/target baselines remain 82.67/90.00; no formula changed.

## Stage 4 — instructor review UI (complete)
Import/results with separate source and assistant scores, validation recovery,
criterion/evidence presentation and exact profile identity.

## Stage 5 — analytical trajectory/replay (complete)
Fully implemented X/Y path, recommended route/zones/reference points, current
position/heading/telemetry, timeline, play/pause, restart, sample steps, speeds,
route metrics and recent events. Cached static drawings rescale on resize.

## Stage 5.5A — replay contract and future boundary (complete)
Optional contract 1.1 sensors/camera values, ReplayContext/entity tracks/samples,
validation and source-file runtime state. Future external SimulatorReplayLauncher
and safe ReplayMode/ReplayFile protocol remain separate tested components.

## Stage 5.5B — laboratory replay handoff (complete, revised)
Open 3D Replay now opens ReplayHandoffWindow with actual identity/context/counts
and truthful planned-integration wording. ReplayHandoffLauncher is the laboratory
binding. No simulator process, viewport, camera switching or additional playback
controller is provided. Contract 1.0 explains required 1.1 context without breaking
analysis/history/2D replay. Domain replay data and interpolation remain intact.
REPLAY_HANDOFF.md records the current scope.

## Stage 6 — SQLite/history (complete)
Local schema, foreign keys, WAL, atomic snapshots, duplicate rejection, operator
metadata, exact versioned profiles, statistics/progress and reopening without
reanalysis. Replay-capable historical data can prepare handoff without source JSON.

## Stage 7 — profile/settings configuration (complete)
Detached copies, typed criteria/weights/parameters, route table, validation,
reset/discard/keep, immutable new versions and transactional activation. Imports
resolve exact versions. Default replay speed initializes new analytical 2D views.
Schema 1 -> 2 adds settings safely. Existing unused preference keys are ignored,
not parsed/deleted; fresh initialization seeds only speed. Schema stays 2.

## Stage 8 — final dataset/laboratory scenarios (complete)
Ten numbered synthetic fixtures cover both contracts, valid/invalid import,
obstacle/target errors and legitimate 56.00/82.67/100.00 progress.
LaboratoryScenarioTests uses real local services and temporary SQLite storage.
DEMO_SCENARIOS.md now demonstrates handoff instead of simulated camera views.

## Stage 9 — polish/quality/defense review (complete)
Shared dark controls, readable validation/results/settings, cached analytical
geometry/resource cleanup, large-session testing and README/quality/defense guides.
The removed simulator-only presentation, settings and tests are no longer features
or coverage claims; real replay/core persistence coverage is retained/rewritten.

## Current acceptance

Build must have 0 warnings/errors, all remaining tests pass, and git diff --check
must pass. Current results are in QUALITY_REVIEW.md. Running WPF checks cover
Contract 1.0 analysis/trajectory/context message; 1.1 metadata/count handoff and close;
history handoff from persisted data; and speed-only Settings. No scoring formula,
session contract format or final Demo data changed. DroneDiploma is not modified
or launched. No commit/push is part of these tasks.

Accepted limitations: real simulator/Unreal reconstruction, video, cloud,
authentication/application encryption, graphical route dragging, automatic
historical reanalysis and session deletion/export UI.
