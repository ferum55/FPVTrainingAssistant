# Persistence, operators, history and progress

## Local storage and safety

Microsoft.Data.Sqlite uses %LOCALAPPDATA%\FPVTrainingAssistant\assistant.db by default.
The --data-directory <absolute directory> developer override selects isolated
assistant.db storage without resetting/copying data. Normal workflows use the UI.

DatabaseConnectionFactory opens short-lived non-pooled connections with foreign
keys enabled; initialization enables WAL. SQLite operations run off the UI thread.
Transactions save complete validated analysis snapshots. Duplicate SessionIds are
reported without overwriting or merging children. Storage failures retain the
current analysis and show that it is unsaved. Initialization failure leaves import/
analysis usable while disabling storage-dependent History/Settings.

## Schema and compatibility

Schema version remains 2. Existing schema-1 databases upgrade transactionally to 2
by adding app_settings; existing sessions/operators/profiles/replay records remain.
Unsupported versions fail without resetting the database. Built-in v1 seeds are
inserted only if absent.

Current app_settings uses only default_replay_speed. Fresh initialization/migration
seeds this key, and load/save accesses only it. Old unused presentation preference
keys may remain in schema-2 databases; they are ignored even if malformed, never
required or deleted. No new schema version/migration is needed for this cleanup.

| Table | Purpose |
| --- | --- |
| app_metadata | Schema version. |
| app_settings | Default analytical replay speed. |
| operators | Internal ID, optional name/notes and audit timestamps. |
| exercise_profiles | Logical profile/version, configuration identity and active flag. |
| reference_points | Versioned ordered route geometry/radii. |
| evaluation_criteria | Versioned rules, weights, enabled state and parameters. |
| training_sessions | Session identity, timing/source/outcome, separate scores and saved metrics. |
| telemetry_samples | Ordered telemetry including optional 1.1 values. |
| session_events | Chronological event payloads and stable ordinal. |
| evaluation_results | Criterion measurement/score/explanation tied to exact version. |
| recommendations | Evidence-backed guidance/priority. |
| detected_mistakes | Observed mistakes and evidence. |
| route_analysis | Saved zone percentages and deviations. |
| replay_contexts | Neutral environment/scenario identity. |
| replay_entity_tracks | Recorded entity identity/type/archetype/metadata. |
| replay_entity_samples | Timed transforms/activity/state/metadata. |

Foreign keys link sessions/operators/profiles and child data. Primary/composite keys
support identity and many child lookups; ix_sessions_operator_time supports scoped
history. There is no delete UI, despite relational cascade definitions.

## Historical snapshots and profiles

SaveAsync persists the operator link, exact profile configuration, session/events/
telemetry, analysis results, mistakes/recommendations, route metrics and replay data
atomically. LoadAsync reconstructs stored results without SessionAnalyzer or source JSON.
SimulatorScore is separate from the assistant score; imported assistant values are
not substituted for newly calculated results.

Settings always saves a new profile version; activation changes only selection
metadata. Exact session ProfileId/ProfileVersion continues to resolve, including
an explicitly requested inactive version. Same-version configuration conflicts fail
saving rather than rewriting history. Source paths remain runtime-only.

## History and replay handoff

History selects an operator, edits optional name/notes, filters exercises and shows
newest-first sessions, count/average/best/latest plus chronological 0..100 progress.
Open Result uses saved explanations, evidence and scores. View Trajectory reconstructs
the fully implemented analytical 2D screen from saved telemetry/route/metrics.

For capable stored 1.1 data, Open 3D Replay opens Replay handoff with actual context
and counts. It does not play a simulator scene or need the original source file.
Entity data remains persisted for future external consumers. A future real launcher
would need explicit file reconstruction/export, which is not implemented.

## Verification and limits

Persistence/laboratory tests retain complete snapshot/extended telemetry/entity
round trips, duplicate/rollback behavior, exact profiles, migration, concurrent saves,
statistics and reopening without analysis. Compatibility tests include obsolete
schema-2 keys without changing saved history.

Running WPF checks reopened saved 1.1 result/trajectory/handoff after process restart
and verified speed-only Settings. Normal per-user data was not reset for the demo.
See QUALITY_REVIEW.md for final suite results. Local files are not encrypted by the
application; no authentication, cloud, backup/restore UI or history export is provided.
