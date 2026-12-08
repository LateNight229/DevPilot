# PROJECT OS — UPGRADE_PLAN v1.1

- Revision: 1.0 Draft — 2026-12-08. Product v1.1: Agent Workspace / Human-in-the-loop orchestration.
- Status: document-level compatibility review and reference validation; NOT owner sign-off, implementation approval, live upgrade or provider certification.
- Normative inputs: owner-approved scope/version policy, v1.0 design and approved amendments, v1.1 deltas once approved. See VERSION_STRATEGY §4 for conflict resolution; no newest-file-wins.
- Companion: `UPGRADE_REFERENCE_VALIDATION.py`, `UPGRADE_REFERENCE_VALIDATION.json`; synthetic SQLite file-based migration/backup tests only. Source checksums below. No production DB or external account used.

## 1. Objective and invariant (AWU-01)

Build and accept v1.0 first, then add v1.1 to the same repository and same Core. Do not make a second project ledger or run ahead of T001–T078. Preserve project/task UUID, baseline B0, plan history, acceptance, criteria, dependencies, human sessions, checkpoint, audit, core sync/outbox, tombstones and approved source ownership. Agent work is not additional scope weight or human working time. Agent completion is not task acceptance. Existing manual usage works without any managed provider, cloud or paid API.

- Product v1.0: no AW DB tables, runtime, provider SDK, agent process, queue, Auto selector or worktree creation. Prepare only the seams already in scope or explicitly approved CRs.
- Product v1.1: Manual default; SemiAuto explicitly configured and separately authorized; Auto hidden and rejected in UI, config, import and commands. Manual works even if all runtime verification fails.
- No implicit resume/start from launch, sync, import, restored backup, upgrade, device transfer, notifications or changing mode. Existing approval and session history are never executable authority after restore/upgrade.
- New reference schema = 70 existing tables + 41 `aw_*` tables. Production migrations are EF Core migrations, not execution of reference scripts over a live database.

## 2. Two review moments and scope governance (AWU-02)

| Gate | Timing | Deliverable | Authority |
|---|---|---|---|
| D1 | After all 12 v1.1 docs | design traceability, unresolved decisions, migration/test/estimate draft | Owner review |
| D2 | Before v1.0 kickoff | full compatibility review; accept/reject CRs; update approved v1.0 docs and references only if needed | Owner freezes v1.0 |
| K0 | Before T001 | active version v1.0, repo, environment, AGENTS.md, status, next action, actual DoR | Owner |
| G-M1/M2 | v1.0 delivery | usable portfolio and ≥3 workday dogfood, original gates | Core owner acceptance |
| G-M4/M5 | v1.0 delivery | verify real context/report/AI seams; optional explicit roadmap revision | Owner, no silent skip of M6 |
| G-M6 | default prerequisite | full v1.0 accepted including sync and release/backup drill | Owner |
| AW-Ready | before feature implementation | verify actual code/schema, migration rehearsal, provider feasibility and approved backlog | Owner |
| AW-Release | after implementation | regression, real Windows verification, release criteria §13, UAT and rollback rehearsal | Owner |

D1/D2 are NOT complete yet: ROADMAP, TASKS and TEST_PLAN remain to be written; this document is the detailed compatibility input, not the final freeze. Default retain M6. Alternative after M4/M5 requires explicit rebaseline and documented deferred v1.0 scope; never label an incomplete release full v1.0. AW-Ready may authorize a bounded S0 discovery/spike on disposable fixtures before feature tasks, but must not allow real managed runtime or unapproved spend. No schedule, estimate or deadline fixed here.

## 3. Compatibility audit — preparation versus implementation (AWU-03)

`Keep` = already supported by v1.0 design; `Clarify` = add verification/interpretation only within existing scope; `CR-if-gap` = if real code/design needs additional behavior, approved CR before change; `Later` = future implementation only. See companion task anchor table below for exact backlog references. This is not a source-code audit; no app exists yet.

| ID | Seam | v1.0 action / check | v1.1 extension | Category | Existing task anchors |
|---|---|---|---|---|---|
| C01 | Solution dependencies | retain six projects, composition root and dependency tests | AW modules in existing layers | Keep | T001,T002,T003 |
| C02 | Host/tray | bounded shutdown, single instance, no vendor runtime in core startup | AW hosted workers gated by schema and readiness | Keep | T003,T004,T026 |
| C03 | Persistence | single writer, short transaction, FK, optimistic revision, receipts | 15 AW transaction boundaries and local lease | Keep | T005,T006 |
| C04 | Schema compatibility | inspect EF history and app/schema guard before any write; test unknown newer schema fails closed | additive upgrade and old binary rejection | CR-if-gap | T005,T007,T073 |
| C05 | Backup and safe mode | consistent backup, verified restore, no destructive recovery | protected AW blob manifest and authority fence | Clarify | T007,T073,T077 |
| C06 | Stable identity | immutable UUID, Txxx display only; no required agent FK | assignment/chain linked by UUID | Keep | T009,T011,T019 |
| C07 | Readiness | use Core DAG, blocker, WIP and accepted dependency checks | additional dispatch gate | Keep | T012,T024,T025 |
| C08 | Acceptance | owner command with AC/evidence and reopen invalidation | AW evidence proposal and acceptance link | Keep | T013,T046 |
| C09 | Baseline & progress | immutable B0 and accepted leaf weight, unchanged denominator | separate role/run progress display | Keep | T014,T015,T016,T017 |
| C10 | Human time | keep sessions/segments and crash semantics independent | separate AW elapsed usage | Clarify | T020,T021,T051 |
| C11 | Checkpoint | confirmed immutable revision, provenance and evidence refs | AW handoff/checkpoint linkage | Clarify | T022,T023,T041,T046 |
| C12 | Planner | reuse actionable read model; no AW override of Core priority/capacity | show agent work separately | Keep | T028,T029,T030,T031,T032,T033,T034,T035 |
| C13 | Notifications | dedup, tray and quiet-hour behavior | AW decisions, stop/recovery notifications | Clarify | T036,T037,T052 |
| C14 | Repository | device path vs identity; v1.0 Git remains read-only | worktree binding / canonical root / artifact pin | Clarify | T039,T040,T041 |
| C15 | Manifest | single authoritative technical master after approved CR; stable revision, explicit writeback | read-only context selection from canonical input | CR-if-gap | T042,T043,T047,T048 |
| C16 | Context export | Application-level deterministic projection and versioned serializer, not ViewModel logic | role packet builder and prompt revision | CR-if-gap | T044 |
| C17 | Report ingest | V1 parser/dedup/quarantine; no forced new run/assignment ID | AW envelopes map into same inbox / standalone mapping | Clarify | T045,T046 |
| C18 | Git remote | read-only facts, safe remote adapter | no managed push/merge/deploy | Keep | T049,T050 |
| C19 | Forecast | no Agent hours added to personal capacity | separate descriptive usage | Keep | T053,T054,T055,T056,T057 |
| C20 | AI port | IAiProvider for consented structured proposals; no execution | independent IManagedAgentAdapter, PM proposals only | Clarify | T058,T059,T060,T061,T062 |
| C21 | Cloud whitelist | typed allowlist, device local settings, RLS, revision and conflict rules | no AW table sync, only approved core DTO | CR-if-gap | T064,T065,T066,T067,T068,T069,T070,T071,T072 |
| C22 | Install and security | migration/version gate, dependencies, protected credentials, regression | capability flag and provider version pin, no credential copying | Clarify | T073,T074,T075,T076,T077,T078 |
| C23 | AW runtime | no future runtime implementation in v1.0 | profiles, chain, grants, queue, runtime, lease, budget, recovery | Later | none |

At v1.0 task review attach evidence of the applicable seam, not a demand to implement AW. If test/behavior is beyond existing AC, submit change record with effort delta, dependencies, tests and owner approval. Keep original plan and ZIP immutable; create an approved revision and regenerate derived JSON only after approval. Do not estimate future features in v1.0. Cross-cutting test tasks T002/T076 cover architecture/regression, not new functionality.

## 4. Issues to resolve before freeze (AWU-04)

| ID | Finding / source | Proposed resolution | Status / gate |
|---|---|---|---|
| CR-C01 | INTEGRATION_SPEC §8/§20.1 and SYSTEM_ARCHITECTURE §12 illustrate different manifest layouts; actual single envelope proposal at INTEGRATION_SPEC line 112 | Approve `.projectos/project.json` as one technical master; split files import-only; update old examples, not execution ownership | Pending owner / D2 |
| CR-C02 | INTEGRATION_SPEC §9 and §20.1 note old `suggested_status` and T010 as `task_id` examples | Approve V1 schema `status_proposal`, UUID task_id, display task_code; `Done` suggestion -> review only | Pending owner / D2 |
| CR-C03 | SYSTEM_ARCHITECTURE §10.2 requires newer-schema gate; aw_schema_info alone unknown to old binaries | Verify v1.0 pre-write gate actually rejects unknown migration IDs/version; test old executable against migrated copy, including tray/repair/installer | Existing design; CR only if implementation lacks coverage / T005,T073 |
| CR-C04 | Existing context export, AI and report seams specified but code not written | Reuse T044/T045/T058 ports; no premature managed interface, only clean separation | Clarify / D2 and G-M4/M5 |
| CR-C05 | Core cloud envelopes not full typed registry until M6; new local AW acceptance links must not leak raw data or require AW FK on receiver | T064–T072 keep existing core sync scope; AW-specific payloads denied; explicit compatibility fixture at AW release | Existing scope + v1.1 verification |
| CR-C06 | Shared ARCHITECTURE_EVOLUTION §5 cites INTEGRATION_SPEC §22 for canonical manifest; actual refinement is line 112 and §20.1 | Correct cross-reference in next approved shared revision; not a product change | Editorial, pending |
| CR-C07 | AW standalone/manual report mapping and pinned artifact recipe semantics remain open in INTEGRATION_EXTENSION §19 | Resolve before dependent implementation, validate real V1 parser and evidence handling; do not invent repository or synthetic managed run | AW-Ready/S1 |
| CR-C08 | Provider safety, external fence durability, encryption and EF/STRICT parity unverified | Spike on actual Windows; fail closed; no claim of verified capability | AW-Ready/S2 |

These are candidate decisions, not approved changes. CR-C01/02 need explicit owner sign-off on already proposed canonical contract and consistent examples before implementation. Existing PRD/BR authority conflicts are raised, not silently overridden. Actual code/schema audit repeats at AW-Ready; if actual code differs from reference, use actual released migration history and an approved revised mapping, not destructive repair to fit the document. No broad refactor recommended based on document review alone.

## 5. Data classification and migration matrix (AWU-05)

| Data family | Examples | Upgrade behavior | Sync / rollback concern |
|---|---|---|---|
| Identity and plan | project, work_node, task, plan_revision, plan_head, plan_leaf | preserve exact IDs/rows, B0 and selected/current plan pointers | core sync, no recreated baseline |
| Acceptance / evidence | criterion, criterion_revision, acceptance, acceptance_result, evidence | preserve historic acceptance and provenance; new AW links optional | no stale evidence substituted, no implicit acceptance |
| Human work | work_session, session_segment, checkpoint, checkpoint_revision | preserve timestamps, durations, confirmed/pending history | do not infer Agent runtime or resume |
| Integration | repository, agent_report, change_proposal, writeback_intent | preserve hash/dedup/status and unresolved work; no synthetic run | reconcile pending writeback; never replay side effect |
| Core operations | audit_event, command_receipt, notification state, settings | preserve history, restore/upgrade audit append only after validation | no lost idempotency receipts |
| Core sync | sync_binding, sync_outbox, sync_entity_version, sync_cursor, sync_inbox, sync_conflict, tombstone | preserve all, pause transport and reconcile before resuming | no blind outbox replay, cursor rewind or tombstone purge |
| AW configuration & history | policy/profile revisions, chain, assignment, artifact, report links, usage | create empty on initial migration; existing AW data stays on forward upgrades | all 41 AW tables local by default |
| AW authority | runtime_control, task_fence, grant, grant_member, intent, session, run, lease, run_control, reservations | no initial seed; later upgrade/restore marks authority unusable; retain historical evidence | never transferable or reusable from backup |
| Protected payload | prompt/report/raw output/log blobs | reference + hash, protected store; missing/decrypt failure -> unavailable | verify same-user/device decryptability; no plaintext fallback |
| External credentials/fence | provider-owned login, app DPAPI secret, local external authority epoch | no copy/migrate secrets in data; fresh owner setup; fence not restored | absent/corrupt fence -> runtime disabled |

The fresh migration preserves old row bytes/values, not physical SQLite page layout. Some later application maintenance (audit, schema metadata, projection rebuild) intentionally changes data through approved commands; distinguish before/after of migration from subsequent reconciliation. Core acceptance criteria remain in Core. No AW table is mandatory for loading any v1.0 entity. Raw context and credentials excluded from portable sanitized export. Full encrypted local backup may include local history and protected references with explicit consent; never export reusable authority or provider secret. DB files themselves are not automatically encrypted by DPAPI blob storage.

## 6. Version gates, installer and staged DB migration (AWU-06)

Version axes are independent: app release, EF migration history, core wire versions, AW contract versions, provider versions, profile/template and external authority epoch. Exact production EF migration IDs and supported old binary versions are recorded at release after actual code exists. Reference marker `aw_schema_info(product_version='1.1',reference_revision=1)` is not a production version gate. Never use EnsureCreated for production, never run reference DDL over EF-managed live DB.

| Source | Target | Expected behavior |
|---|---|---|
| Accepted v1.0 | v1.0 patch | supported Core migrations only |
| Accepted v1.0 | v1.1 | verified additive migration, Manual, managed disabled |
| pre-M6 alpha or unknown schema | v1.1 | unsupported until explicit migration path tested; no guessing |
| v1.1 | same supported v1.1 build | no duplicate migration; validate exact history and objects; no replay |
| v1.1 | old v1.0 executable | reject write before startup/DB mutation; safe read/export only if explicitly tested, otherwise block |
| partial/unknown migration | either | recovery only, no domain writes/sync/launch |
| future unsupported schema | v1.1 | require upgrade, no destructive downgrade |

Proposed EF phases (dependency grouping per ERD §9): DB-A marker/policy/profile/capability/task fence/workspace/artifact; DB-B chain/stage/assignment/manual/context/template; DB-C authority/queue/intent/session/run/lease/runtime control (FK group together); DB-D resource accounting/report/result/handoff/evidence/checkpoint/recovery/diagnostics/PM. DB-E is app integration and capability gate, not a table migration. Reference DDL applies all in one transaction. Production may split only if each committed step is internally consistent, recorded, feature-disabled and restartable; otherwise prefer one atomic bundle. No automatic Down migration after data exists. Validate STRICT, FK, partial indexes, triggers and checks against approved reference; a change requires ADR and tests. No seeding active grants, designated device, sessions, runs, leases, reservations or fake legacy Agent history. Initial global absence resolves Manual/SingleTask/Recommended. Initial absence of runtime row means disabled and recovery latch.

### 6.1 Preflight checklist (all mandatory; unknown = block affected operation)

1. Identify executable, supported EF history, app schema compatibility, workspace/device ID, SQLite engine features, exact database root; reject live network/synced-drive DB and unknown schema.
2. Check original DB `integrity_check` and `foreign_key_check`, semantic invariants, file readability and free space for staging DB/WAL + verified backup + rollback copy + blob manifest. Measure actual sizes; no magic fixed free-space threshold.
3. User sees target version, affected workspace, backup location/type and loss risks. Obtain explicit upgrade approval; do not auto-enable runtime.
4. Pause new writes, sync, report ingestion and dispatch; drain short accepted commands, close contexts, acquire exclusive maintenance/instance lock. Reconcile any pending Git writeback, human session and manual external writer; do not kill unknown process. For later upgrades with AW data, stop/reconcile managed writers before DB swap; unresolved writer -> block affected restore/upgrade.
5. Disable runtime, persist external fence/latch before any database replacement. Missing fence or failed durable write -> stop; never overwrite fence with restored data. Old v1.0 app has no managed runtime, but ensure old binary cannot reopen new DB.
6. Create verified consistent backup, capture schema+core fingerprints and sync watermark; restore on disposable copy and verify integrity and required references. Do not delete last good backup.

### 6.2 Apply, validate, activate

```mermaid
flowchart TD
 A[Supported v1.0] --> B[Pause writers and sync]
 B --> D[Acquire maintenance lock]
 D --> C[Verified backup and restore drill]
 C --> E[Staged EF migration]
 E --> F{Integrity and semantic checks pass?}
 F -->|No| G[Rollback or retain verified recovery copy]
 F -->|Yes| H[Commit migration and schema ledger]
 H --> I[Rebuild Core projections]
 I --> J[Manual only, runtime disabled]
 J --> K[Owner enables verified provider later]
```

Preflight and backup must be under quiesced state; acquire and retain the maintenance lock across snapshot and migration. Production migrator validates prior ledger and fingerprint, performs ordered changes transactionally where supported, verifies row/column/constraint invariants before commit where feasible; any post-commit validation failure enters safe mode and retains original backup, not normal startup. Validate all Core rows and schema on frozen reference, actual migration expected differences explicitly enumerated, counts + exact stable typed row digests and critical semantic projections. Compare accepted weight, task readiness, B0/current pointers, checkpoints, human duration, report dedup, audit and sync state. Verify no active AW authority and migration marker/ledger. Rebuild derived projections after successful validation; compare outputs with frozen pre-upgrade expected values, no auto rebaseline. New app opens Manual; report/notification/sync replay cannot launch. Resume Core sync only after §10 reconciliation; enable AW managed runtime via separate setup and grant (§11).

## 7. Backup, restore and protected blobs (AWU-07)

Preserve existing v1.0 retention (daily 7 / weekly 4 with last verified good retained) and pre-migration snapshot; retention AW raw diagnostic policy separately reviewed. Backup via SQLite backup API or equivalent consistent supported snapshot, not file copy of a live WAL database. Snapshot includes a manifest of referenced protected blobs with hashes and availability, schema/app versions, workspace ID, backup type, UTC, sizes, integrity and encryption metadata. Coordinate writer/GC freeze so every committed reference in backup has a corresponding blob or an explicit unavailable state. Never include auth tokens, raw secrets or external authority fence. Do not put credentials in diagnostic export or file name. Check hash for corruption; not proof of authenticity. Use existing approved encryption design for full backup; cross-device DPAPI decryptability cannot be assumed.

Restore steps: (a) stop/pause and reconcile managed/manual writers, refuse loss of unknown-run recovery data; (b) durable runtime disable/fence outside DB; (c) stage restored DB + blobs in isolated dir, verify version, checksum, decryptability, FK and semantic state; (d) preview impact incl. unsynced/new history, obtain owner approval; (e) exclusive swap with rollback copy, handle WAL/SHM safely with connections closed, durable journal for file swap; (f) startup recovery disabled, recreate local settings only through approved commands, quarantine missing blobs, relink repositories; (g) explicit cloud reconcile, user fresh provider setup/grants. At any interrupted swap, choose verified whole generation through journal/manifest, never mix old DB with new blob set. If neither valid -> recovery only. Missing reference cannot be repaired by silently replacing approved context with current content. Preserve recovery records until safe resolution; GC never clears unresolved evidence or active/unknown payloads.

## 8. Rollback matrix and recovery runbook (AWU-08)

| Failure point | Required action | Expected data state |
|---|---|---|
| Preflight or backup fails | abort upgrade, keep old build/data; show reason | unchanged |
| DDL fails mid-transaction | rollback, check original schema and data, safe mode if uncertain | original committed state |
| Crash after intermediate production migration | inspect migration ledger and verified boundary; resume only explicitly supported path or restore | no normal app writes before verified state |
| Post-commit validation fails | stop all normal workers; preserve failed copy for diagnostics; restore verified backup only with owner decision | no silent downgrade |
| Installer crashes during DB/blob swap | recover from durable swap journal; choose verified generation | no mixed generation |
| v1.1 app bug with good DB | prefer forward fix or disable AW; keep Core/history | no data loss |
| v1.1 used, owner requests downgrade | stop/reconcile writers; export post-upgrade changes/history; owner loss preview; restore verified pre-upgrade DB + compatible binary | new history may be lost unless explicitly recovered |
| Provider stop unconfirmed | Unknown + holds slot/lease; no destructive rollback of code or recovery record | workspace stays blocked |
| Backup missing protected blob | mark unavailable; block related dispatch/evidence; recover if possible | no fabricated context |
| Old app tries new DB | reject at pre-write guard; no migration-down or auto repair | new DB intact |

Rollback not automatic because v1.1 may have accepted real Core work, modified source, created external provider effects or synced changes. DB restore does not undo Git edits, provider usage, remote changes or filesystem side effects. Preserve source changes and git status; no auto reset/clean, merge or push. Old binary + old DB pair only after owner confirms impact. Export accepted Core changes in existing portable format where supported, AW history as redacted archive with manifest and provenance; do not promise lossless reimport to v1.0. If cloud ahead, reconcile via V1 conflict rules before push. Prefer forward recovery for any data-bearing v1.1 install. Document RPO/RTO as measured after drill, not promised here.

## 9. Feature availability / rollout gates (AWU-09)

These are logical feature gates, not mandatory new DB columns. Resolve in one Application gate and fail closed on missing state. UI flags alone are not enforcement. Production gate version changes require explicit approval and capability invalidation; no feature toggles activate a run.

| Gate | Default | Enable criteria | Disable behavior |
|---|---|---|---|
| AW module | false in v1.0 | supported v1.1 schema and migration validation | Core remains usable |
| AW Manual | true in validated v1.1 | schema + context/report/manual tests | Core legacy flow still usable |
| Managed runtime | false | local designated device, recovery clear, verified capability, owner enable | stop new dispatch; active runs reconcile |
| Codex managed | false | actual App Server/Windows tests, official auth route and safety | Manual fallback |
| Claude managed | false | actual isolated WSL2/host + SDK/auth/safety tests | Manual fallback; Windows native disabled initially |
| Resume | false until verified | exact provider session capability + approval | new draft only, no silent new session |
| Approved Queue | false until verified | role/queue/recovery/acceptance tests, explicit members & bounded grant | pause new intents |
| Multi-run >1 | false in pilot | isolation/concurrency/usage stress and owner approval | no new runs above cap; handle existing safely |
| AI PM proposals | independent opt-in | separate AI provider consent + structured validation | deterministic PM / Manual still works |
| Auto | permanently false in v1.1 | not available | deny all activation including config/import/API |

Global Manual, Task > Project > Global inheritance, dispatch SingleTask, strategy Recommended; max one managed Agent default, one writer per mutable root invariant; auto retry/rework 0 and max 20 queue entries proposed BR defaults. Expiry, attempt/runtime caps required at approval; hard billed cap only if proven. Switching to SemiAuto is preference only; grant and launch gate remain separate. Emergency Stop latches device, cancels/request stops and keeps Unknown reserved; clearing latch never resumes queue automatically. Disable feature via application policy, not by deleting rows or dropping tables. Owner can still do hands-on work through Manual with verified workspace safety. No promise a Manual external process can be observed or stopped by app.

## 10. Contract and multi-device sync compatibility (AWU-10)

Keep original 9 V1 schemas and canonical serialization unchanged unless approved versioned CR. AW pack has 8 new schemas, 3 legacy copies/examples. Compare original hashes on build. No V1 parser requiring AW IDs. Unknown versions -> quarantine/unsupported, not reinterpret; report ID/hash dedup and freshness remain. `Done` report is proposal only; actual acceptance command unchanged. AW report mapping to Core uses approved provenance, no fabricated repository for standalone, no duplicate Core report. Review/test result tied to artifact pin; source drift invalidates affected evidence.

Cloud server: existing Core typed command allowlist, revision CAS, RLS and account/device membership gates unchanged. No AW raw fields, table auto-discovery or generic serializer; 41 local tables do not enter outbox. Core command may carry approved existing evidence provenance with safe ref, never local secret or mandatory AW FK. V1.0 clients can continue reading/writing shared Core cloud state only if actual contract parity tests pass; that does not allow opening v1.1 SQLite locally. Incompatible payload/schema: block writes, preserve pending queue, upgrade required. No cloud runtime, shared grant, remote stop or distributed workspace lock.

| Scenario | Required result |
|---|---|
| Laptop v1.0, PC v1.1 Manual | same compatible core DTO, no AW data required |
| Laptop v1.0, PC v1.1 SemiAuto | core progress only; laptop cannot infer live run or acquire its authority |
| Sync received old task revision | Core conflict/CAS rules; stale AW context/grant blocks launch |
| Restore old backup and cloud ahead | pause, get server watermark and versions, review pending changes, dedup receipts/outbox, no blind replay or cursor reset |
| Transfer designated device | stop/verify old writer; revoke old local authority; owner confirms new device/config/credential and fresh grant |
| Old device unreachable | no remote-stop claim; affected workspace remains blocked until verified safe isolation/owner recovery |

Local lease is not cross-device lock; designated-device policy and owner handover required. No promise that a separate unmanaged process cannot change files. If external changes detected, stale evidence/context and stop gate protect future dispatch. Cloud read-only core coexistence not certified by schema tests alone.

## 11. Runtime activation and provider rollout (AWU-11)

S0 compare actual released app/DB and contract, run SP-01–SP-12 per INTEGRATION_EXTENSION §16. Technical spike on disposable synthetic repository, no personal credentials/files except approved auth setup, no real financial/deploy actions. Owner consents before inference/spend. Record provider binary/SDK version, OS/build, isolation config, auth route, exact evidence and capability result. Codex App Server stdio target first; CLI smoke only. Claude Agent SDK TS bridge candidate isolated WSL2/host, Windows native Manual default. Recheck official docs/terms and account eligibility at implementation; no subscription-to-API switch on quota/error, no credential scraping. No private GUI automation.

S1 Manual workspace + V1 context/report parity; independent of provider. S2 managed single dispatch only for verified provider: grant+intent, reservation, durable launch marker and final serialized authority check; external launch outside DB transaction; Unknown never retry/release blindly. S3 role chain/artifact pin/handoff/exact Resume/takeover. S4 bounded queue and budget, concurrency only after stress and security proof. S5 integrated release with Core regression. Each next phase depends on actual previous gate, not on passage of time. These are architecture slices, not final roadmap estimates.

When provider version/auth/model/config or isolation changes, invalidate affected capabilities and pause relevant dispatch, reconcile existing run. Require re-probe/verification and owner approval. Missing mandatory permission containment or cancellation evidence -> managed provider blocked; if no safe provider, v1.1 full promised scope not met. Manual remains usable and owner decides whether to release reduced scope with explicit label or delay. No hard cap claim based on estimate, no actual usage claim from missing data.

## 12. Regression and upgrade acceptance catalogue (AWU-12)

All below are planned application tests (`NOT_RUN`). Reference script only verifies limited synthetic file-based DB mechanics; it cannot certify Windows, EF or runtime. IDs stable for TEST_PLAN, do not confuse with AW-DDL, AW-REF, AW-UX or AW-BR vectors. P0 blocks release; P1 blocks affected approved feature. Every test requires actual build/config, input fixture, expected vs observed, logs and owner-readable outcome.

| ID | Priority | Scenario | Required result |
|---|---|---|---|
| AW-UP-T01 | P0 | Supported populated v1.0 upgrade | Core IDs/rows/history preserved; 41 intended tables or approved equivalent |
| AW-UP-T02 | P0 | B0/selected/current plan and accepted weight | exact semantic parity |
| AW-UP-T03 | P0 | Dependencies and reopened accepted task | Core readiness/invalidations unchanged |
| AW-UP-T04 | P0 | Human time and confirmed/pending checkpoints | no fabricated session or time |
| AW-UP-T05 | P0 | Legacy reports/hash duplicate and conflict | same V1 behavior, no synthetic run |
| AW-UP-T06 | P0 | Sync pending/outbox/cursor/tombstone | no replay/reset/lost receipt |
| AW-UP-T07 | P0 | Unsupported/newer schema preflight | block before any write |
| AW-UP-T08 | P0 | Older v1.0 exe opens upgraded DB | actual binary refuses mutation, including tray/repair |
| AW-UP-T09 | P0 | Reopen same v1.1 after migration | no duplicate migration or execution |
| AW-UP-T10 | P0 | Inject SQL error mid-migration | atomic rollback or supported verified recovery |
| AW-UP-T11 | P0 | Kill process before/after commit or intermediate ledger | no unverified normal startup |
| AW-UP-T12 | P0 | Disk full / corrupt DB / backup fail | safe abort, retain good copy |
| AW-UP-T13 | P0 | Backup from WAL and restore | committed data and required blob manifest consistent |
| AW-UP-T14 | P0 | Swap DB/blobs interrupted | choose verified generation, no mixture |
| AW-UP-T15 | P0 | Restore cross-device / DPAPI failure | unavailable data label, no plaintext or authority |
| AW-UP-T16 | P0 | Restore snapshot with revoked active grant | external fence denies old grant, no provider launch |
| AW-UP-T17 | P0 | Missing/corrupt authority fence | managed disabled; no auto recreate permission |
| AW-UP-T18 | P0 | Upgrade or restore while run Unknown | preserve lease/recovery, block unsafe swap/takeover |
| AW-UP-T19 | P0 | Fresh upgrade no provider | default Manual, no grant/session/run/lease seed |
| AW-UP-T20 | P0 | Auto config through UI/import/command | hidden, reject, no dispatch |
| AW-UP-T21 | P0 | Switch mode or enable verified provider | no launch without approved intent |
| AW-UP-T22 | P0 | Disable runtime / emergency latch | block new dispatch; stop requested != stopped |
| AW-UP-T23 | P0 | New provider binary / config changes | affected capability invalidation, no silent fallback |
| AW-UP-T24 | P0 | Provider not enforce sandbox or hard limit | deny required unsupported execution |
| AW-UP-T25 | P0 | V1.0 and V1.1 mixed cloud clients | core contract/RLS/CAS parity; no AW fields/outbox |
| AW-UP-T26 | P0 | Old backup cloud ahead | owner reconcile, no blind replay |
| AW-UP-T27 | P0 | Device transfer with unreachable old writer | blocked until verified safe |
| AW-UP-T28 | P0 | Downgrade after real AW writes | explicit loss preview; no destructive Down; export/forward fix |
| AW-UP-T29 | P0 | Agent completed, owner pending | no Core progress earned or dependent task launch |
| AW-UP-T30 | P0 | Report contains executable authority / raw secret | reject/quarantine, redacted diagnostics |
| AW-UP-T31 | P1 | Standalone Manual task without repository | use approved mapping, no fake repository/run |
| AW-UP-T32 | P1 | Runtime offline, provider quota or credential absent | Core/Manual usable, no silent billing switch |
| AW-UP-T33 | P1 | Profile/role/policy inheritance migration | correct defaults and override source; invalid config blocked |
| AW-UP-T34 | P1 | v1.0 full suite on v1.1 build | actual regression all required tests pass or explicit owner deferral of non-blocking items |
| AW-UP-T35 | P1 | Idle and active load, DPI/keyboard/stop access | inherited NFR and AW NFR measured separately |
| AW-UP-T36 | P1 | Owner dogfood and backup/rollback drill | complete workflow across Manual/SemiAuto, recovery and restore evidence |

## 13. Release criteria and operational handoff (AWU-13)

Release checklist (all NOT_RUN unless reference-only explicitly labeled):

| Gate | Evidence required |
|---|---|
| R1 Scope and design | 12 deltas approved, CR disposition, roadmap/tasks/test IDs, actual v1.0 release prerequisite |
| R2 Migration | real EF Windows upgrade/rollback drills on representative accepted v1.0 backups; actual previous binary deny test |
| R3 Core regression | original 169 reference cases plus other v1.0 test groups as applicable; full actual suite, no P0/P1 unresolved for approved scope |
| R4 Manual | context, report, checkpoint, acceptance and mixed-mode without provider, usable independently |
| R5 SemiAuto | at least approved provider scope verified, actual auth/permission/isolation/stop/recovery, queue and owner acceptance gates; Claude failure not silently counted as full support |
| R6 Security | Auto denial, external fence, no authority sync/replay, no secrets in logs/export, negative tests, Unknown holds reservations |
| R7 Performance & UX | inherited idle targets plus AW benchmarks, accessibility and clear statuses; no invented usage/progress |
| R8 Operations | installer version gate, backup and rollback runbook, release notes, capability/limitations, support diagnostics, owner UAT |

Owner decides release/blocked/revised scope. No automatic release, deploy or scope removal. Release notes distinguish supported platform/provider/config and exact verified feature matrix, Manual fallback and known unsupported hard billing. Document old DB compatibility and downgrade implications. Owner UAT includes working on project A Manual while independent project B Agent runs if configured and within WIP/slot constraints; transfer/takeover, review failure, acceptance and crash recovery. Dogfood duration for v1.1 to be defined in ROADMAP, not reuse v1.0 M2 three-day rule as automatic release criterion.

## 14. Risk register and implementation decisions (AWU-14)

| Risk | Severity | Control / owner decision |
|---|---|---|
| Design expansion delays usable v1.0 | High | D2 freeze, no future code in active tasks |
| 41-table design overcomplex | Medium/High | review actual domain and schema; simplify only with invariant parity, CR and migration tests |
| Old binary ignores new marker | Critical | pre-write gate and old binary tests, installer checks |
| Backup lacks new history or blob | Critical | consistent snapshot + restore drill, forward fix preferred |
| Restored grant runs again | Critical | external fence + disabled recovery latch + fresh grant |
| Provider unsupported/terms change | High | S0 verify current official route, scope decision, Manual fallback |
| Agent modifies outside allowed root | Critical | proven sandbox/process containment, deny unsupported managed mode |
| Cloud conflict or duplicate dispatch | Critical | local-only authority, CAS, no remote lock claim, safe transfer |
| EF reference mismatch | High | actual migration history/constraint parity, test fixture and ADR |
| Quota/usage unknown | High | honest coverage, no silent billing, hard-limit fail closed |
| Unresolved writer during upgrade | Critical | preserve recovery facts, block unsafe restore/lease release |

Proposed decisions this turn: version matrix, no unsupported alpha upgrade promise, production migration phases with independent ledger, explicit pre-write old-client test, durable staged swap journal, forward fix preferred, all 41 AW tables local, feature flags fail closed, preserved core sync reconciliation. These extend prior decisions but require owner review. Exact EF migration versions, installer packaging, disk sizing, protected storage/fence atomicity, provider version/auth/permissions, retention and all real test results remain open. No effort estimate added; ROADMAP must allocate actual upgrade, compatibility and regression work, include risk reserve and provider decision gates. TASKS maps C01–C23/CR/SP and AW-UP tests; TEST_PLAN deduplicates overlaps with existing suites while preserving traceability.

## 15. Reference verification and source integrity (AWU-15)

Companion script validates archive integrity, source file parity and synthetic file-based SQLite migration/backup mechanics in a temporary directory. It does not run EF Core, Windows binary, provider, Git operations, protected blobs, actual Sync or production data. See JSON for precise executed outcomes. All AW-UP tests remain NOT_RUN as application tests. Existing ERD reference checks (45) and integration reference checks (83) are separate prior reference suites, not new application test evidence. No change to original v1.0 or shared docs. Source hashes generated below for reproducibility. No credentials or network needed by script.

### 15.1 Executed reference checks — 19/19 PASS

| ID | Check | Result |
|---|---|---|
| AW-UP-REF-01 | ZIP CRC PROJECT_OS_DESIGN_V1.zip | PASS |
| AW-UP-REF-02 | ZIP CRC PROJECT_OS_SHARED_DESIGN.zip | PASS |
| AW-UP-REF-03 | ZIP CRC PROJECT_OS_V1_1_ERD_PACK.zip | PASS |
| AW-UP-REF-04 | ZIP CRC PROJECT_OS_V1_1_INTEGRATION_PACK.zip | PASS |
| AW-UP-REF-05 | Ten original Core docs byte-identical | PASS |
| AW-UP-REF-06 | Three shared docs byte-identical | PASS |
| AW-UP-REF-07 | Healthy populated 70-table Core fixture in WAL | PASS |
| AW-UP-REF-08 | SQLite backup captures committed WAL data | PASS |
| AW-UP-REF-09 | Additive schema 70 + 41 tables | PASS |
| AW-UP-REF-10 | All original schema objects and rows preserved | PASS |
| AW-UP-REF-11 | Fixture progress arithmetic 120/360 unchanged | PASS |
| AW-UP-REF-12 | Pending sync and cursor/tombstone preserved | PASS |
| AW-UP-REF-13 | No AW runtime authority or execution rows seeded | PASS |
| AW-UP-REF-14 | Migrated DB integrity and FK | PASS |
| AW-UP-REF-15 | Reopen persisted migrated DB without data changes | PASS |
| AW-UP-REF-16 | Reference migration rerun rejected without data change | PASS |
| AW-UP-REF-17 | Injected mid-DDL error rolls back earlier marker | PASS |
| AW-UP-REF-18 | Pre-upgrade backup restores original schema and all rows | PASS |
| AW-UP-REF-19 | Original backup still intact after successful and failed migration | PASS |

Reproduce with `python projectos_v1.1/UPGRADE_REFERENCE_VALIDATION.py --root . --report projectos_v1.1/UPGRADE_REFERENCE_VALIDATION.json` from the extracted reference root containing original ZIPs, original docs/SQL and `projectos_shared_design/` and `projectos_v1.1/` directories. Script uses temporary databases only. The arithmetic fixture 120/360 is not a test of the C# progress engine. No live WAL corruption test, crash kill, actual binary guard or protected-storage verification performed.

### 15.2 Existing task anchors — resolved against TASKS_REFERENCE.json

| ID | Milestone | Existing title (unchanged) |
|---|---|---|
| T001 | M0 | Khởi tạo solution và khóa dependency |
| T002 | M0 | Thiết lập CI và architecture tests |
| T003 | M0 | WPF Shell, host và tray lifecycle |
| T004 | M0 | Startup opt-in, hotkey và theme cơ sở |
| T005 | M0 | SQLite persistence và single writer |
| T006 | M0 | Workspace settings, audit và diagnostics |
| T007 | M0 | Backup restore và safe mode |
| T009 | M1 | Project, goal và lifecycle domain |
| T010 | M1 | Portfolio CRUD và project detail cơ bản |
| T011 | M1 | Work node, milestone, phase và task aggregate |
| T012 | M1 | Dependency graph và readiness tối thiểu |
| T013 | M1 | Task/milestone acceptance và reopen |
| T014 | M1 | Baseline B0, plan revision và scope mapping |
| T015 | M1 | Roadmap revision, timeline và preview diff |
| T016 | M1 | Actual/Expected Progress và rollup |
| T017 | M1 | Health, snapshots và evaluation projection |
| T019 | M1 | Portable import/export và first usable gate |
| T020 | M2 | Work session và segment lifecycle |
| T021 | M2 | Heartbeat, sleep/crash và adjustment |
| T022 | M2 | Checkpoint revision và pending inbox |
| T023 | M2 | Resume Center và mở context |
| T024 | M2 | Task Clarity Engine và action generation |
| T025 | M2 | Clarity/Blocker UI và manual review |
| T026 | M2 | Switch Project, Focus Session và tray actions |
| T028 | M3 | Calendar, capacity và allocation model |
| T029 | M3 | Rule version settings và capacity UI |
| T030 | M3 | Priority Engine và actionable candidates |
| T031 | M3 | Priority breakdown, pin và owner override |
| T032 | M3 | Daily Planner scheduling và unscheduled queue |
| T033 | M3 | Daily plan revisions và approve/replan |
| T034 | M3 | Daily Review và carry-over |
| T035 | M3 | Briefing, inactivity và recovery cơ bản |
| T036 | M3 | Notification policy và Windows delivery |
| T037 | M3 | Today, Reviews và Settings UX tích hợp |
| T039 | M4 | Git repository binding và read-only CLI |
| T040 | M4 | Watcher, debounce và periodic reconciliation |
| T041 | M4 | Git evidence, activity và Resume enrichment |
| T042 | M4 | Markdown import và preview mapping |
| T043 | M4 | Manifest V1 và source ownership |
| T044 | M4 | Task context export và agent templates |
| T045 | M4 | Agent Report ingestion và quarantine |
| T046 | M4 | Inbox review, evidence và checkpoint proposal |
| T047 | M4 | Three-way reconciliation và durable writeback |
| T048 | M4 | Writeback review UI và manual fallback |
| T049 | M4 | GitHub/GitLab read-only remote adapters |
| T050 | M4 | Remote mapping UX và live smoke |
| T051 | M4 | Analytics, Focus Guard và weekly allocation |
| T052 | M4 | Notification Center, weekly review và G-M4 |
| T053 | M5 | Forecast inputs và calibration |
| T054 | M5 | Shared-capacity forecast simulator |
| T055 | M5 | Forecast projection, freshness và health integration |
| T056 | M5 | Recovery và What-if Engine |
| T057 | M5 | Recovery compare/approve và revision application |
| T058 | M5 | AI provider port, consent và budget |
| T059 | M5 | Real provider adapter và diagnostics |
| T060 | M5 | Structured AI proposal pipeline |
| T061 | M5 | AI use cases: breakdown, context và portfolio Q&A |
| T062 | M5 | Forecast/Recovery/AI UX hoàn thiện |
| T064 | M6 | Finalize typed cloud command contracts |
| T065 | M6 | Cloud Auth, ownership và RLS |
| T066 | M6 | Server command validation và sequenced change log |
| T067 | M6 | Local durable outbox/inbox và device binding |
| T068 | M6 | Push/pull coordinator và retry |
| T069 | M6 | Snapshot bootstrap, ack và Sync status |
| T070 | M6 | Conflict policy, resolution và tombstones |
| T071 | M6 | Overlap handling, account/device and restore reconcile |
| T072 | M6 | Cloud settings, conflict inbox và device UI |
| T073 | M6 | Windows installer, startup và upgrade/rollback |
| T074 | M6 | Performance, accessibility và localization |
| T075 | M6 | Security hardening và operational diagnostics |
| T076 | M6 | Full regression và traceability verification |
| T077 | M6 | Two-device offline UAT và backup disaster drill |
| T078 | M6 | Release candidate, docs và G-M6 sign-off |

### 15.3 Source hashes

| Input | SHA-256 |
|---|---|
| `PROJECT_OS_DESIGN_V1.zip` | `fcb7d7e22b1ca6668dd46123154bedd847c9c6c4d76e71dcc1c0cefcf2f0623f` |
| `PROJECT_OS_SHARED_DESIGN.zip` | `c1ba007ee9291e4f4dc9d52e52cbd1f7a880a12bb8f1e730da51917b03257873` |
| `PROJECT_OS_V1_1_ERD_PACK.zip` | `27a1f2d8bf5b052f128c3455769418ab01308ac47b6e68bb9ec96f39ca7fd161` |
| `PROJECT_OS_V1_1_INTEGRATION_PACK.zip` | `a79fb51f6d8a4d609ce6d16327306aa9e5f9502b6b7d13722adbc3771131790b` |
| `ERD_REFERENCE_SQLITE.sql` | `ec0eeab2fd6bc5f4973693d50c57cf89c22da75d328877a75fcd475f13797126` |
| `TASKS_REFERENCE.json` | `5c1934436ea301080c048768716265f10ec0f5b9b9037ef03b9b98297c7ee661` |
| `projectos_v1.1/ERD_EXTENSION_SQLITE.sql` | `49ca988d0b7073822fa28280943b6245545193f9175a7be1b0c9ef2cfcc01773` |
| `projectos_v1.1/PRODUCT_REQUIREMENTS_DELTA.md` | `aaed325ee25d54bf917a91c8dbb75c16c31689585666616e1a185e10459c19e2` |
| `projectos_v1.1/AGENT_WORKSPACE_SPEC.md` | `92c21c8cab04e0417ad54a82441d10740c3ed01008b3881a3b7fcccf1da6a927` |
| `projectos_v1.1/USER_WORKFLOW_DELTA.md` | `b8bc784d77f7e8c2e6456e83de29173b12680f67c0453a90fbfb960c03438be7` |
| `projectos_v1.1/BUSINESS_RULES_DELTA.md` | `a85a44b4e8b86d079da426b54755f771bccc196462cdd62181ea002c0ff0a82a` |
| `projectos_v1.1/ERD_EXTENSION.md` | `572d719576d8cacfb4951144f0c8c126e933836f0359bf8148b79abdb12b73d8` |
| `projectos_v1.1/ARCHITECTURE_EXTENSION.md` | `2770c66fef72f4711937069e77dd82e293f12f5759c046e3250eb9ff1677236e` |
| `projectos_v1.1/UI_UX_EXTENSION.md` | `7239fe2a4ac9e4a5f674ca6367388c03077395317c9ed4b90205ddeb32618e75` |
| `projectos_v1.1/INTEGRATION_EXTENSION.md` | `fb7e721fc3dff84de507995c1a5f01625b6565ba448501f062f5472b6500556a` |

## 16. Design exit and next document (AWU-16)

UPGRADE_PLAN draft complete when C01–C23 resolved to original tasks or Later, CR-C01–08 recorded, version/migration/rollback/feature/sync gates explicit, AW-UP-T01–36 uniquely indexed, and reference results attached. This is not D2 approval. ROADMAP next: preserve M0–M6, define S0–S5 milestones, technical spike decision gates, effort ranges + contingency, dependencies and dogfood criteria, no calendar deadline without capacity. TASKS and TEST_PLAN follow. Before kickoff owner approves or rejects actual CRs and freezes v1.0.
