# Settings and exercise profile configuration — Stage 7

## Scope and entry points

Settings opens independently of the current session after SQLite initialization.
The screen uses the existing dark WPF shell and has a version selector, general
profile fields, Evaluation criteria and Reference route panels, and Application /
Replay preferences. No extra package, graphical map editor, score editor or
automatic historical reanalysis is introduced. DroneDiploma remains unchanged.

App constructs ExerciseProfileRepository and ApplicationSettingsService, injects
the repository into ExerciseProfileProvider, and supplies both to SettingsViewModel.
SQL lives in Data; SettingsViewModel owns commands and status; ProfileEditorViewModel,
CriterionEditorViewModel and ReferencePointEditor own detached presentation fields.
SettingsView code-behind only initializes the view. Existing result and history
screens remain shared rather than gaining separate configuration editors.

## Working copies and immutable versions

The selector lists stored names, logical IDs, exercise types, versions and active
states. ProfileId is read-only. Name and supported exercise type can be changed in
the working copy. Domain strings remain open, while this UI offers ObstacleCourse
and TargetMission, the exercise types the analyzer currently supports.

Editing changes only the working copy. Save as New Version validates it, checks
the latest stored version observed by the editor and writes version MAX(version)+1.
Profile, criteria and route points are inserted in one transaction. Existing rows
are never overwritten. A concurrent save that advances the version returns a clear
Conflict message and retains the draft; Refresh profiles updates the version list
without discarding the draft, allowing a reviewed retry to create the next version.
Insert failure rolls back both child records and any requested activation change.

Reset Changes restores the selected stored version without writing to SQLite.
Selecting another version while dirty keeps the current editor and shows explicit
Discard and switch / Keep editing actions. Navigation away retains the in-memory
working copy; returning or refreshing does not silently replace dirty fields.
Unsaved profile changes are not retained across application shutdown.

The optional Make the new version active after saving checkbox defaults off.
Activate selected version selects an already stored configuration. Each activation
deactivates all other versions of that logical ProfileId inside the same transaction,
without affecting a different profile family. Activation is unavailable while the
selected draft has unsaved edits, avoiding confusion with unsaved configuration.

IsActive is operational selection metadata and may change on stored versions.
Names, exercise type, criteria, weights, parameters and reference points of an
existing version remain immutable. Historical session/result rows are never updated
by activation or version creation. SessionRepository's snapshot comparison excludes
only IsActive so a harmless activation change cannot block an otherwise identical
session save; configuration mismatches for the same version still fail.

## Exact profile resolution and history

When storage is available, ExerciseProfileProvider.ResolveAsync loads the exact
ProfileId + ProfileVersion and checks ExerciseType. It does not choose the newest
or active version in place of an explicit session version. A file requesting v1
continues to use v1 after v2 becomes active; a file requesting v2 uses the persisted
v2; a missing v3 remains unavailable. The active state tells instructors which
version should normally be used for future compatible data, but does not rewrite
the versioned JSON contract. Built-in v1 seed profiles are retained and initialization
does not overwrite them. If storage is unavailable the existing built-in v1
fallback remains available for non-persistent analysis, without inventing v2 data.

SessionAnalyzer.Analyze retains its original active-profile guard. The import
workflow now uses AnalyzeRequestedVersion, which permits an explicitly matched
inactive version while retaining identity/type/configuration validation. Both entry
points share exactly the same calculation body. No criterion formulas, default
penalties, route calculations or recommendation rules changed.

History reads its saved SessionAnalysisResult and exact versioned configuration.
It never invokes either analysis entry point to reopen old results. A selected
version becoming inactive does not change its stored score, measured values,
explanations, mistakes, recommendations or route metrics. Result already shows
the profile identity/version read-only. Reanalysis remains a future explicit feature.

## Criteria, weights and typed parameters

Each criterion shows name, description, immutable RuleType, Enabled, stored Weight
and normalized contribution. RuleType is not an arbitrary text field. Weights need
not sum to 1 or 100 and are never normalized back into storage: 40/30/20/10 and
4/3/2/1 produce the same 40%/30%/20%/10% display. Scaling by the largest enabled
weight avoids overflow in the presentation, matching the existing analyzer convention.

The editor presents named numeric fields rather than parameter JSON:

| Rule | Fields |
| --- | --- |
| CheckpointAccuracy | Enabled and weight. |
| CollisionAvoidance | Penalty per collision -> PenaltyPerCollision. |
| RouteAdherence | Yellow-zone contribution -> YellowZoneFactor. |
| CompletionTime | Target time / maximum time -> TargetTimeSec / MaximumTimeSec. |
| TargetIdentification, TargetHit, MissionSuccess | Enabled and weight. |
| TargetDamage | Critical, engine, weapon, track, hull and default damage scores -> the six DamageScore_* parameters. |

Blank parameter fields remove that explicit override and show the documented
engine fallback as a hint. Completion times are required instead; blank values
cannot form a valid enabled CompletionTime criterion. Existing unknown parameter keys are preserved. Numeric
fields use English decimal-point syntax; raw invalid input stays visible and is
rejected on save rather than silently retaining an older value. Current rules use
named parameters, not the generic Threshold. An existing non-null threshold is
retained/editable and labeled as unused by the current rule; no new threshold-based
scoring is claimed.

ExerciseProfileConfigurationValidator delegates criterion semantics to the existing
AnalysisProfileValidator. Enabled weights must be finite and positive, disabled
weights nonnegative, at least one criterion enabled, and rule/exercise compatibility
must hold. Collision penalty is nonnegative, YellowZoneFactor is 0..1, completion
target > 0 and maximum > target, and enabled damage-category values are 0..100.
Disabled rule-specific ranges follow the existing analyzer policy; enabling such a
criterion validates its parameters before saving. Clear issue text appears in-app.
Repository methods also validate, so bypassing the ViewModel cannot store an invalid
supported configuration through the settings API.

## Reference route table

The table edits PointType, X/Y/Z and Green/Yellow radii. Sequence is read-only.
Add point creates an explicit editable default row; Remove point deletes only the
working row. Move Up / Move Down and additions/removals rebuild SequenceNo as
0..N-1. An unsaved table change cannot alter older versions or recorded trajectories.

ReferencePoint's existing constructor enforces GreenRadiusM >= 0 and
YellowRadiusM >= GreenRadiusM. Coordinates must be finite; point types must be
nonblank and sequences unique. The shared RouteAnalyzer geometry validation rejects
an unusable enabled RouteAdherence route. Two or more supplied points must also
form a usable polyline for the analyzer's optional route metrics, even without a
route scoring criterion. A target profile may omit route points entirely.
There is no dragging, GIS, terrain editing or 3D route editor.

## Application / Replay

ApplicationSettings is an immutable speed-only record. DefaultReplaySpeed accepts
0.5x, 1x or 2x; fresh default is 1x. Explicit Save persists the value transactionally.
MainViewModel initializes newly constructed analytical 2D trajectory controllers
from the cached setting. Saving does not mutate an already running controller.

Replay handoff is a metadata/count confirmation, with no playback or additional
presentation preferences. Its close/activation behavior is independent of 2D replay.

## Database compatibility

Stage 6 used schema 1. The existing non-destructive 1 -> 2 migration creates
app_settings(key TEXT PRIMARY KEY, value TEXT NOT NULL), seeds the speed default
only when absent, and preserves all session/profile/operator/replay records.
Existing schema 2 opens normally. Old unrelated settings keys are ignored, not
parsed or deleted. Saving changes only default_replay_speed. No new migration or
schema version is needed; repeated initialization remains idempotent.

ApplicationSettingsTests verifies a v1 migration with retained snapshots, preferences
across recreation, invalid speed rejection, unchanged running trajectory and old
schema-2 keys with invalid obsolete values. Profile/settings/laboratory tests keep
new-version, activation, immutable-history and exact v1/v2 resolution coverage.
See REPLAY_HANDOFF.md and QUALITY_REVIEW.md for current behavior and verification.

## Scope

Profiles, criteria, weights, named parameters and route table remain implemented.
The handoff cleanup does not change any scoring formula or historical result.
Profile-family creation, arbitrary new criterion rules, graphical route editing,
automatic reanalysis, manual score editing, session deletion/export, external
simulator replay, cloud and authentication remain outside prototype scope.