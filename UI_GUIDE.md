# FPV Training Assistant — UI guide

## Start and navigation

Run the Windows build or use the command in README.md. The English desktop shell
opens at 1300×800 logical pixels, minimum 1080×680, with scrollable detail pages.
The native file picker uses the OS language and initially opens TestSessions.
Numbered final demonstration files are in its Demo subfolder.

Import Session / Ctrl+O selects JSON. Session Result and Trajectory require a
current valid result / sufficient telemetry. History and Settings are available
after storage initialization, independently of an active import. Current navigation
is highlighted; import and conflicting operations are disabled while busy.

## Import and result

Choose a structured JSON file. Validation completes before exact profile/version
resolution and analysis. Errors/warnings show severity, code, path and message.
The validation card appears first; technical exception details are not displayed.
A failed import cannot leave the old result displayed. Choose another file to recover.

Successful analysis is saved atomically when storage is available. Duplicate
SessionIds show a nonfatal warning, without overwrite. A save failure retains the
current analysis and explains that it is unsaved.

Session Result shows operator/exercise/timing/outcome, prominent assistant score
NN.NN / 100, separate source-scale simulator score, exact profile ID/version,
criterion measurements/explanations, mistakes, prioritized recommendations and events.
Scroll to evidence; color is accompanied by text.

Both actions remain:
- View trajectory opens the real analytical 2D replay.
- Open 3D Replay (Prototype) opens a replay-handoff confirmation, not a simulator.

## Analytical 2D Trajectory & Replay

The screen retains recorded path, recommended route/reference points, green/yellow/red
context, current position/heading, telemetry, route metrics and recent events.
Play/Pause, Restart, Step back/forward, 0.5x/1x/2x and timeline seek are implemented.
Seeking pauses; leaving the screen pauses playback. Resize rescales cached geometry.
Target missions may have no route; an intentional message explains this.

The red analytical zone is outside the yellow radius. Its finite drawn band is
visual context, not a scoring boundary. See TRAJECTORY_REPLAY.md.

## Replay handoff

For Contract 1.1 with replay context, valid EnvironmentId and two or more telemetry
samples, Open 3D Replay opens Replay handoff. It shows actual Session ID, exercise,
Environment ID, optional Scenario ID and telemetry/event/entity counts, plus:
"External simulator replay is not launched in this prototype."

The future DroneDiploma protocol is explicitly labeled planned. No camera selector,
simulator viewport or additional playback controls are present. Close leaves the
main app and analytical playback state intact. Reopening the same loaded session
activates its existing handoff window.

Contract 1.0 still supports analysis, history and 2D replay; Open 3D Replay explains
the Contract 1.1 context requirement. No executable, environment variable or original
source file is required for the laboratory confirmation. See REPLAY_HANDOFF.md.

## History and Settings

History scopes sessions to an operator, optionally filters exercise, shows count/
average/best/latest and a native 0..100 score-progress chart. Optional display name/
notes can be edited. Open Result reconstructs saved explanations/results without
SessionAnalyzer; its 2D replay and capable 1.1 handoff work from persisted data.

Settings edits a detached profile/version copy, typed criterion parameters, enabled
weights and route points/radii. Save as New Version retains old configurations.
Activation never substitutes a newer version for an imported explicit version.
Reset/discard/keep protect working edits. No automatic historical reanalysis exists.

Application / Replay contains only Default replay speed (0.5x/1x/2x) and explicit Save.
It initializes new analytical trajectory views; existing playback is not changed.
The handoff has no playback settings. Older unused preference keys do not block startup.

## Demo and verification

Follow DEMO_SCENARIOS.md for valid/invalid input, obstacle/target evidence, progress
56.00/82.67/100.00, history/reopening and handoff metadata. Screenshot targets now use
the compact handoff window instead of simulated camera views. All data is synthetic.

Running WPF checks verified Contract 1.0 analysis/trajectory and its context message;
Contract 1.1 handoff at 21 samples / 4 events / 1 entity; real 2D controls after Close;
history handoff after restart; and speed-only Settings. No simulator was launched.
Quality limits and final automated results are in QUALITY_REVIEW.md.
