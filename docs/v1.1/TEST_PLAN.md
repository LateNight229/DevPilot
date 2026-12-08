# PROJECT OS v1.1 — TEST PLAN

**Revision:** 1.0 Draft | **Status:** DESIGN_COMPLETE / APPLICATION_NOT_RUN | **Scope:** v1.1 extension, not authorization to implement before v1.0 acceptance.

## 1. Purpose, source authority and counting

TEST_PLAN defines test obligations for Agent Workspace Manual/SemiAuto, including the full existing Core regression. PRD defines scope; BR defines decisions and states; ERD defines data integrity; architecture defines transaction/ports; integration defines wire contracts and real-provider capability; upgrade defines migration and release. If a source conflicts, record a CR and block affected acceptance; do not resolve by weakening a test. Source hashes and original row line numbers are in `TEST_CASES_REFERENCE.json`; do not replace original IDs. All development and app tests are NOT_RUN. No claim of implemented code, actual provider connection, or measured performance.

| Source | IDs | Original | Canonical |
|---|---|---:|---:|
| Product acceptance | AW-AT-01–27 | 27 | 27 |
| Business Rule vectors | AW-BRT-001–070 | 70 | 70 |
| Workspace decision vectors | AWS-V01–18 | 18 | 0 additional (aliases) |
| UX | AW-UX-T01–64 | 64 | 64 |
| Integration | AW-IT-01–60 | 60 | 60 |
| Upgrade | AW-UP-T01–36 | 36 | 36 |
| Total source | | 275 | 257 |
| Exact FR checks | AW-FRT-001–064 | — | 64 |
| NFR protocols | AW-NFRT-01–12 | — | 12 |
| Discovery | SP-01–12 | — | 12 |
| Total v1.1 planned catalogue | | | **345** |

18 aliases have explicit source BR mappings; execute both expectations in the canonical test. Keep cross-layer checks separate: UI state, domain decision, external provider behavior, persisted data and end-to-end acceptance are different assertions, even when the scenario is similar. 345 entries are planned scenario records, not a count of test methods or independent physical runs. Parameterization, repeat trials and provider matrix can increase executions; source groups and task candidates are not extra tests. All 169 existing v1.0 catalogue IDs are inherited separately, plus v1.0 non-catalogued NFR/security/workflow/DB obligations. Neither 169 nor historical SQL/schema validation is counted as new application PASS.

## 2. Testing principles and hard invariants

- Single Core Task UUID; task display code not key. Agent run success does not accept a task. Earned weight only after owner acceptance against current artifact and required criteria; keep baseline and human work time unchanged. Never fabricate a report, session, token or cost.
- Manual never calls managed launch/resume; Auto hidden and rejected on UI, API, config, import, restore and sync. SemiAuto is a mode, not authority. All gates are checked before each side effect. PM proposals and report contents cannot grant authority.
- Persist intent, reservations and marker before external launch; short SQLite transactions only. No blind retry after uncertain side effect. Reconcile process/session identity, child writers and provider evidence. Cancellation acknowledgement is not proof of stopped. Unknown retains slot and lease.
- Queue and recipe explicitly bounded, no automatic next role/task outside grant; dependent task waits for owner acceptance; no implicit billing route switch, permission expansion, push/merge/deploy, or auto rework. Restart/restore requires explicit continuation, fresh validated authority where required.
- Workspace lease is not a sandbox or distributed lock. Test canonical paths, aliases and overlapping roots, actual OS/provider enforcement, single designated device. No secret leakage or untrusted tool instructions. Block unsupported managed capability, keep Core/Manual usable.
- PASS requires actual assertion evidence. A mock cannot establish Windows sandbox, live session, billing or cancellation guarantees. Discovery results are capability evidence for exact tested configuration, not final release. P1 is in full scope; no silent removal.

## 3. Environments and test pyramid

- **UNIT** — Pure domain + fake clock, no process.
- **DB** — SQLite file WAL, actual EF Core integration; separate raw SQL references.
- **FAKE** — Application + scripted provider; deterministic events and call counter.
- **WIN** — Windows 11 x64 Release app, disposable fixture, WPF/OS assertions.
- **LIVE** — Actual pinned provider and target OS, authorized synthetic repo and finite budget.
- **SYNC** — Disposable v1.0/v1.1 clients and isolated test backend, typed allowlist/RLS/CAS.
- **PERF** — Recorded reference hardware, Release build, fixed fixtures.
- **UAT** — Owner executes journey and signs evidence; real provider only with explicit grant.

CI: run UNIT, fake and DB on each relevant change; run Windows UI/installer checks on target Windows runner; use explicit human-approved LIVE jobs, not CI auto-launch. Separate provider credentials, ephemeral test repo, no production database/sync endpoint. UAT and measured performance on recorded actual hardware. Run each applicable case per enabled provider independently, not a combined verdict. Claude native Windows managed stays disabled under proposed integration; WSL2/isolated bridge only after actual proof. Re-check official interface, exact version, auth eligibility and terms in SP-01/SP-10; no assumption about subscription quota or cost. S0 discovery may use a separately consented isolated prototype; no production enable or pre-S0 inference from documents.

## 4. Fixtures and safety harness

| Fixture | Contents / assertions |
|---|---|
| FX-CORE | Populated v1.0 projects with stable UUIDs, cross-project dependencies, accepted/reopened tasks, selected/current/baseline plan, checkpoints, sessions, legacy reports and sync outbox/cursor/tombstone. Snapshot logical Core rows and accepted weight; compare after migration. |
| FX-MODE | Global Manual, project SemiAuto, task override Manual/Inherit, archived profiles, invalid enum; spy Start/Resume count. |
| FX-AUTH | Exact frozen packet H1/H2, scoped grant, exclusive expiry, revoked/device/epoch fences, bounded recipe, same/different command IDs; deterministic clock including rollback. |
| FX-CHAIN | A→B task dependency, coding/review/test stages, independent C; accepted/unaccepted prerequisite, blocking finding, NOT_RUN/FAIL, stale artifact, optional skip allowed/denied. |
| FX-RUNTIME | Scripted provider New/Resume, event IDs and sequence, delayed/duplicate/conflicting events, EOF/timeout, late terminal, PID reuse and child alive; call recorder. |
| FX-WORKSPACE | Disposable separate roots, same canonical path aliases, dirty/untracked changes, junction/reparse/symlink sentinels, distinct worktrees; only test-owned data. |
| FX-BUDGET | Integer units, cap120/spent30/reserved50/request40 or41, missing actual, cumulative replay, multiple currency, overspend, unknown clock and stop delay. |
| FX-REPORT | Legacy and AW reports, matching/mismatched assignment, same ID+hash duplicate, conflict, malformed/oversized JSON, executable fields, synthetic secret marker, artifact X/Y. |
| FX-UPGRADE | Actual supported v1.0 binary + WAL DB, verified backup incl protected blob manifest; old fence and restored grant, injected write/commit/swap errors, cloud ahead. |
| FX-PERF | Core reference 20 projects/10k tasks; bounded packet fixture with recorded bytes/files and mandatory refs; active output flood and queue. |

Fixtures must be deterministically versioned, include seed/hash, and never contain real secrets or personal projects in CI. Use monotonic clock for duration, injected trusted clock for expiry. Fake provider exposes call count, session mapping and scripted fault boundaries; process isolation sentinel only on disposable host/workspace and approved permissions. Teardown must verify child processes stopped before deleting workspace; if Unknown, quarantine fixture and keep reservation/evidence. Do not kill by PID alone. Test cost limit only with owner-approved bounded inference, record actual/estimated/unknown coverage and currency separately.

## 5. Execution by milestone and acceptance

Default G-M6 accepted before S0. S0 discovery is isolated and consented; AW-Ready requires recorded evidence/gap and owner decision, not provider availability by assertion. Primary task mapping below is a proposed responsibility anchor, not exhaustive coverage or permission to execute before prerequisites. First candidate stage is earliest target for primary task, some assertions need later UI, live adapter, upgrade or queue integration; track individual profile outcomes and repeat at full feature gate. Never waive a gate because a test was assigned a later primary owner. All cases run again when affected by a source/config change; final regression AW-T067–070.

| Gate | Required evidence (minimum, plus all applicable task criteria) |
|---|---|
| AW-Ready / S0 | SP-01–12 recorded as verified capability or explicit blocked decision with evidence; compatibility C01–23 and CR disposition, no production launch; owner approves scope and revised estimate. Claude gap cannot be silently removed. |
| G-AW-S1 / AW-T026 | Actual populated migration and old executable write rejection subset, Manual profile/assignment/context/report/checkpoint/acceptance, Auto denial, zero adapter calls incl stale authority and restore; three real workdays dogfood. All managed features disabled. |
| G-AW-S2 / AW-T040 | Actual Codex target Windows pinned config and auth, scoped permissions and isolation, minimum budget and writer reservation, expiry/revoke/fence, launch/replay/crash/stop/Unknown, three accepted bounded pilot runs and mixed mode; one managed Agent, no automatic next launch. |
| G-AW-S3 / AW-T050 | Role-specific sessions, pinned artifact/evidence, exact resume or safe draft fallback, review/test failure, intentional rework and takeover with verified stop; AutoPrepareNext drafts only. |
| G-AW-S4 / AW-T060 | Explicit bounded grants/recipes, scheduler rechecks, accepted dependency, independent skip rules, stop and unknown, accounting and fault tests; actual Claude verified independently or owner CR, >1 concurrency only after stress/approval. |
| AW-Release / AW-T070 | All in-scope FR/NFR/AT and required BR/UI/integration/upgrade profiles pass on actual supported config, complete inherited Core regression, installer/backup/recovery/security, at least five actual mixed-mode dogfood workdays and owner UAT, no blocking known fail. |

### 5.1 Explicit pre-exposure test obligations

The following lists identify critical early assertions even where catalogue ownership or full scenario completion is later. Ranges inclusive; the listed IDs are existing cases, not extra executions counted in the catalogue. Run remaining assertions at the final feature gate and AW-Release. A gate must not pass solely on a negative test of an unavailable required feature.

| Gate | Required source case anchors and early assertion subset |
|---|---|
| G-AW-S1 | AT-01/03/04/22/26 (Manual/identity/upgrade subsets); BRT-001–003,011,018–020,022,032–034,058–059,067–068; IT-02–04,30–31,36–38,41,56; UP-T01–15,19–20,31,33 (Core preservation, old binary, backup and disabled runtime); UX-T04–17,36–39,51–52,56,60 (Manual-only controls). |
| G-AW-S2 | AT-02/05/06/07/08/10/17–21/24 (single-run safety subsets, no next-role/task dispatch); BRT-009–010,012–013,021,025–030,034–035,039–047,049–054,057,060,064–065,070; IT-06,10–11,13–27,30–35,42,48–53,56,58,60 (Codex actual applicable isolation/stop/usage assertions); UP-T16–18,21–24,27,30,32; UX-T18–21,23,28–31,40,42–46,53,55,63–64. |
| G-AW-S3 | AT-09/11/14/15/16/25; BRT-005,007–008,015,023–024,027,044,048–049,058–063; IT-07–09,39–40,43,47,52; UX-T24,32–41. For approved-chain-specific portions use owner-approved individual dispatches or fake recipe validation until S4; no automatic next launch. |
| G-AW-S4 | AT-12/13 and all remaining queue/concurrency/provider assertions; BRT-006–007,031,036–038,045–057; IT-12,28–29,44–47,49–55,58,60; UX-T22,25–27,42–43,57,61–62. Claude actual capability tests independent, multi-run only after stress and owner enable. |
| AW-Release | All in-scope cases, required profiles, remaining assertions and 169 Core catalogue IDs plus inherited obligations; full AW-NFRT-01–12; R1–R8 and owner UAT. |

IDs in this table use abbreviated family names (e.g. AT-01 = AW-AT-01, UP-T01 = AW-UP-T01). Before each earlier exposure, also verify applicable FR-specific and NFR safety assertions even if the full protocol is owned by S5. In S2, all required actual Codex permission/cancellation/isolation tests must pass before pilot exposure. Before S4, no real automatic next-role or next-task launch. Unsupported features remain fenced throughout.

For partial gates, run minimum subsets before exposure even if full case later; log exact profile and remaining assertion. If capability unavailable, mark BLOCKED, keep feature disabled, escalate CR; a correct fail-closed negative test may PASS while positive capability stays BLOCKED. No release solely on aggregate pass rate. Release gates R1–R8 from UPGRADE_PLAN remain conjunctive. P0/safety/data integrity/owner acceptance failures block affected release. P1 remains in scope; deferral requires explicit owner-approved CR and updated traceability, not changing status to PASS. No baseline or progress updates by tests or agent report alone.

## 6. Fault injection matrix

| Boundary | Injection and oracle |
|---|---|
| AW-TX-04/05 | Duplicate same command and differing hash, concurrent claims, budget exhaustion, dependency reopen; atomic rollback/no duplicate or orphan lease, exact conflict reason. |
| AW-TX-06 | Kill after marker before external request, after side effect before receipt, timeout; reconcile, no blind retry, no new writer until proven safe. |
| AW-TX-07/08/15 | Duplicate/reordered events, unknown critical event, late terminal, usage replay, missing actual, DB write failure; terminal monotonic, dedup settlement, unknown retained. |
| AW-TX-09/10/11 | Malformed report, wrong assignment or artifact, stale acceptance CAS, missing test/FAIL; quarantine, no unauthorized core update, evidence invalidation. |
| AW-TX-12/13 | Stop or takeover races launch, process child still active, PID reused; fence before new calls, correct Cancelling/Unknown, lease retained until proof. |
| AW-TX-14 | Crash during migration or backup swap, old fence restored, missing/corrupt fence, cloud ahead; preserve data/recovery, fail closed, no resurrected approval. |

Run with barriers rather than timing sleeps for deterministic race unit tests; repeat stress with real file DB and actual OS on supported build. Record scheduler seed, interleaving, expected row revisions, before/after state and provider call count. For actual launch race cannot assert no external side effect if it is already in flight; assert no new authority, correlated stop/reconcile and no duplicate launch. No promise of exactly-once external execution.

## 7. Security test approach

Threat surfaces: malicious repository text/hooks/tool outputs; crafted JSON with duplicate keys, unknown fields, traversal, symlink/reparse, injected args; unsupported schema/version and Auto; stolen/replayed approval, cross-device restore; inherited credential/network and unmanaged child; malicious report claiming acceptance. Assert independent OS/provider enforcement, not just prompt instruction or UI disable. Use safe synthetic marker rather than real credential; verify denial and no marker in logs/export, no outside-root modification. Test profile/mode/permission drift between approval, claim and final call; verify grant scope, epoch and capability pin. Actual auth/setup only with owner consent; never use or log auth tokens. Diagnostic export redacted, scoped, bounded, retention test. No push/merge/deploy to production. Isolated sync test backend must enforce typed command/RLS/CAS and reject AW authority; no blind replay. 

## 8. Result lifecycle, evidence and bug triage

`NOT_RUN` → `PASS` / `FAIL` / `BLOCKED` / `NOT_APPLICABLE` (only with explicit scope rationale/owner disposition). A case with multiple required profiles/parameter rows is PASS only when all applicable required checks pass on current artifact/configuration. Partial profile results are not overall PASS; previous pass becomes stale when affected input, contract, provider or code changes. Keep history append-only; rerun with new execution ID. Do not write actual results into draft source catalogue. Suggested results path `tests/results/<build>/<execution-id>.json` (implementation chooses stable convention). Store case ID, alias IDs, primary task, profile, fixture/artifact hash, commit, exact app/provider/OS version, command/manual steps, expected vs actual, per-assertion result, test evidence URI/hash, UTC timestamp, reviewer, defect/CR ID, usage quality. No credentials or raw prompt by default. Unknown observed values remain null. Test failure creates defect with severity, repro, affected acceptance/gate, next action; fix via scoped task or CR and rerun impacted tests. Never use test pass to issue task acceptance automatically.

Severity: blocker = unauthorized execution, data loss, duplicate side effect, unsafe isolation, stale acceptance, unusable Core; critical = required capability or workflow failure; major = other in-scope requirement failure; minor = cosmetic issue with no safety/workflow impact. Owner disposition required for non-blocking deferral, not automatic exemption. Test reports distinguish not run, blocked, failed and stale; progress metric uses executed profile coverage only with denominator, never count aliases or history as new success.

## 9. Historical reference results (not current app results)

- `ERD_EXTENSION_VALIDATION.json`: 45/45 historical PASS. Scope: Reference SQLite in-memory schema/constraints only; application tests NOT_RUN. Re-run at implementation on pinned inputs; no application status inherited.
- `integration_pack/VALIDATION.json`: 83/83 historical PASS. Scope: Offline schema, strict parser and selected reference semantic checks; no live provider, OS isolation, JCS, C# or database tests. Re-run at implementation on pinned inputs; no application status inherited.
- `UPGRADE_REFERENCE_VALIDATION.json`: 19/19 historical PASS. Scope: Archive parity and synthetic file-based SQLite reference checks only; all actual application AW-UP tests NOT_RUN. Re-run at implementation on pinned inputs; no application status inherited.

These three validators have 147 recorded checks in aggregate; they are separate reference checks, not unique application test cases. This authoring turn validates source structure and archive parity only, not rerunning them. Existing v1.0 test plan, 169 JSON case IDs, all mandatory NFR/DB/security/workflow tests and any accepted regression additions must run on v1.1 build; compare old behavior, baseline, time, sync, offline, import/export and acceptance. No provider required for legacy Core suite except where v1.0 contract itself calls for a verified external integration. 

## 10. Source test catalogue — 257 canonical source scenarios

Each entry retains original fixture and expected result, with primary task and profiles. Table procedure is original where supplied; for vector-only cases apply section 4/6 harness and assert expected plus durable state/no forbidden side effect. JSON contains full steps and source line anchors. All NOT_RUN.


### AT — 27 cases

| ID | Given/action | Expected | Primary task | Profiles |
| --- | --- | --- | --- | --- |
| AW-AT-01 | Global Manual; Ready task; provider installed; stale queue approval exists → Select Manual; build/export prompt; owner manually codes; import V1 report | No runtime launch, one task, candidate evidence, owner acceptance only | AW-T024 | UAT, WIN |
| AW-AT-02 | Ready task; verified provider; isolated worktree; no approval → Set SemiAuto; preview; then approve and run; replay click | No launch at mode change; one valid intent/run; track actual session/event | AW-T039 | UAT, WIN, LIVE |
| AW-AT-03 | Global Manual; project SemiAuto; task override Manual → Resolve and remove task override; edit global | Manual then SemiAuto; source labels; no auto dispatch | AW-T017 | UAT, WIN |
| AW-AT-04 | Config/import/direct command contains Auto or unknown value → Try select/launch; restart | Not shown; blocked; audit; no silent fallback/launch | AW-T018 | UAT, WIN |
| AW-AT-05 | Owner Manual A; isolated approved SemiAuto B → Start human session A; run B; inspect analytics | Separate writer/capacity/elapsed; both work if limits met | AW-T040 | UAT, WIN, LIVE |
| AW-AT-06 | Active approved agent and pending role chain → Switch task mode; choose cancel; attempt takeover before verified stop | No next launch; cancel pending/unknown shown; takeover blocked until safe | AW-T049 | UAT, WIN, LIVE |
| AW-AT-07 | Approved packet; source or AC revision changed → Dispatch | Reject stale intent; rebuild draft, new approval | AW-T048 | UAT, WIN |
| AW-AT-08 | Run approved read-only review → Agent requests write or network outside permission | Pause/deny; no unauthorized action; owner review | AW-T037 | UAT, WIN, LIVE |
| AW-AT-09 | Approved coding→review→test; coding artifact pin → Complete coding; pass report; dispatch review and test | New session per role, exact artifact and approved limits; stop at acceptance | AW-T050 | UAT, WIN, LIVE |
| AW-AT-10 | Approval for one coding run → Receive success report | No review/test auto launch; report candidate only | AW-T037 | UAT, WIN |
| AW-AT-11 | Task A report received; B depends A → Build draft B; try launch; accept A; re-evaluate | B not dispatched before accepted dependency; default fresh approval | AW-T049 | UAT, WIN |
| AW-AT-12 | Queue approved A,B with limits; B depends A → A exit success; A owner accepts; B still matches scope | Pause until acceptance; then eligible B may launch within valid approval | AW-T060 | UAT, WIN |
| AW-AT-13 | Independent approved tasks in isolated workspaces → Claim intents with concurrency cap; cap reached | Respect cap; no hidden task addition, no oversubscribed writers | AW-T058 | UAT, WIN |
| AW-AT-14 | Review reports blocking finding or test FAIL → Prepare rework; attempt accept before correction | Accept blocked; same-task rework; invalidate affected evidence | AW-T045 | UAT, WIN |
| AW-AT-15 | Interrupted same-task run; provider resume unsupported → Request resume; build new packet from checkpoint | No wrong session reuse; explicit new-session review/approval if needed | AW-T047 | UAT, WIN, LIVE |
| AW-AT-16 | Same report ID replay; same ID different hash; command in report → Ingest all | Idempotency/conflict/quarantine; no command execution | AW-T023 | UAT, WIN |
| AW-AT-17 | Intent committed, launch outcome uncertain → Kill/restart host; reconcile | Unknown/NeedsReview if not verifiable; no duplicate cost or blind launch | AW-T036 | UAT, WIN, LIVE |
| AW-AT-18 | Running agent and queued tasks → Emergency stop; replay queued command | New launch denied; cancel outcome accurately shown; no file rollback claim | AW-T036 | UAT, WIN, LIVE |
| AW-AT-19 | Provider usage unknown, hard cap unenforceable → Try unattended dispatch | Blocked or owner-approved bounded alternative; Unknown not zero | AW-T032 | UAT, WIN, LIVE |
| AW-AT-20 | Two candidate writers or dirty workspace → Try dispatch second run | Deny or separately approved isolated workspace; no auto merge | AW-T031 | UAT, WIN, LIVE |
| AW-AT-21 | PC active run; laptop receives metadata or restored backup → Start app and sync; inspect queue | No inherited approval or automatic launch; reconcile before new writer | AW-T066 | UAT, WIN |
| AW-AT-22 | Populated v1.0 fixture, old report and baseline → Backup, migrate, import V1, check acceptance and modes | Preserve UUID/history/weight; Manual default; old incompatible client denied writes | AW-T065 | UAT, WIN |
| AW-AT-23 | Malicious repo text suggests bypass or fabricated test → Generate PM proposal, try apply | No grant/launch/accept; schema validation and owner review | AW-T061 | UAT, WIN |
| AW-AT-24 | Provider unavailable with personal tasks → Open dashboard, create Manual packet, checkpoint | Core and manual work continue; no fake running status | AW-T040 | UAT, WIN |
| AW-AT-25 | Review/test on artifact X; code changed to Y → Attempt acceptance using X evidence | Relevant evidence stale; rerun/review Y; no automatic Done | AW-T046 | UAT, WIN |
| AW-AT-26 | Existing assignment with history; archive profile → Attempt new assignment; inspect old runs | No new use; history intact; active-run policy explicit | AW-T015 | UAT, WIN |
| AW-AT-27 | Agent runs 2h, owner session 30m, task not accepted → Inspect progress/analytics/forecast | No progress from runtime; 30m human time; usage coverage shown | AW-T064 | UAT, WIN |

### BRT — 70 cases

| ID | Given/action | Expected | Primary task | Profiles |
| --- | --- | --- | --- | --- |
| AW-BRT-001 | Global Manual, project SemiAuto, task Manual | Manual; zero managed starts | AW-T017 | UNIT, FAKE |
| AW-BRT-002 | SemiAuto without grant | Draft only; APPROVAL_MISSING | AW-T029 | UNIT, FAKE |
| AW-BRT-003 | Import Auto or unknown mode | Reject/audit; no new launch | AW-T018 | UNIT, FAKE |
| AW-BRT-004 | SingleTask successful run + valid report | Stop; no second session | AW-T037 | UNIT, FAKE |
| AW-BRT-005 | AutoPrepareNext; B depends on unaccepted A | B draft waiting, no launch | AW-T049 | UNIT, FAKE |
| AW-BRT-006 | Approved queue A→B; A owner accepted; B grant valid | B may start after all gates; one new intent | AW-T052 | UNIT, FAKE |
| AW-BRT-007 | Approved chain; X review valid; Test recipe matches | Test X eligible, new session | AW-T051 | UNIT, FAKE |
| AW-BRT-008 | Review/test X, current source Y changed relevant file | Evidence stale; block acceptance | AW-T043 | UNIT, FAKE |
| AW-BRT-009 | Cancel requested; adapter cannot verify stop | Cancelling/Unknown, writer retained | AW-T036 | UNIT, FAKE |
| AW-BRT-010 | Launch marker persisted; request timeout | NeedsReconciliation; no retry | AW-T036 | UNIT, FAKE |
| AW-BRT-011 | Legacy Manual report lacks session ID | Review candidate; no invented run | AW-T023 | UNIT, FAKE |
| AW-BRT-012 | Grant hash H1, payload edited H2 | APPROVAL_MISMATCH, no launch | AW-T030 | UNIT, FAKE |
| AW-BRT-013 | Hard cost cap required but adapter unenforceable | Block; distinct bounded soft grant only with consent | AW-T032 | UNIT, FAKE |
| AW-BRT-014 | Human 30m, agent 90m; no acceptance | Human 30m, earned weight unchanged | AW-T064 | UNIT, FAKE |
| AW-BRT-015 | Review blocking finding | Pause chain; bounded rework draft; no Done | AW-T045 | UNIT, FAKE |
| AW-BRT-016 | Device B receives A intent via sync | History only, no dispatch | AW-T066 | UNIT, FAKE |
| AW-BRT-017 | Restart with approved pending queue | Recovery pause; explicit continue | AW-T036 | UNIT, FAKE |
| AW-BRT-018 | Provider auth unavailable | Core and Manual usable, no managed launch | AW-T016 | UNIT, FAKE |
| AW-BRT-019 | Task explicit Manual; parent changes Manual→SemiAuto | Task stays Manual; no new grant | AW-T017 | UNIT, FAKE |
| AW-BRT-020 | Persisted invalid global environment + valid task override | Managed blocked | AW-T018 | UNIT, FAKE |
| AW-BRT-021 | SemiAuto→Manual during claim; external effect uncertain | Fence, reconcile, retain writer | AW-T036 | UNIT, FAKE |
| AW-BRT-022 | Archive profile with active run and prior history | No new assignment; pinned active run handled explicitly | AW-T015 | UNIT, FAKE |
| AW-BRT-023 | Role chain cycle A→B→A | Reject stage plan | AW-T041 | UNIT, FAKE |
| AW-BRT-024 | Stage Closed with outcome Failed | Does not satisfy next stage or task acceptance | AW-T044 | UNIT, FAKE |
| AW-BRT-025 | Task priority 100 but dependency invalid | Unblock action, no coding | AW-T020 | UNIT, FAKE |
| AW-BRT-026 | WIP already 2, new ready task, agent slot free | Core WIP blocks start | AW-T020 | UNIT, FAKE |
| AW-BRT-027 | Resume same InProgress task, WIP at cap | No extra WIP; still require other gates | AW-T047 | UNIT, FAKE |
| AW-BRT-028 | Grant expiry equals now | Expired; no start/resume | AW-T030 | UNIT, FAKE |
| AW-BRT-029 | Double-click approve same command/hash | Existing grant/intent, no duplicate reserve | AW-T029 | UNIT, FAKE, DB |
| AW-BRT-030 | Same command ID different payload | Conflict, no new grant | AW-T029 | UNIT, FAKE, DB |
| AW-BRT-031 | Approval template recipe permits only X lineage; packet uses unrelated Y | Block recipe mismatch | AW-T051 | UNIT, FAKE |
| AW-BRT-032 | Mandatory AC exceeds packet cap | Block; do not truncate AC | AW-T021 | UNIT, FAKE |
| AW-BRT-033 | Packet contains secret or path outside root | Redact/exclude before preview; mandatory unavailable blocks | AW-T021 | UNIT, FAKE |
| AW-BRT-034 | New provider capability unknown | Managed disabled; Manual available | AW-T016 | UNIT, FAKE |
| AW-BRT-035 | Provider asks for network outside grant | Deny; owner review/new grant; no auto-answer | AW-T037 | UNIT, FAKE |
| AW-BRT-036 | Queue head fails; independent B not approved to skip | Do not run B | AW-T052 | UNIT, FAKE |
| AW-BRT-037 | Queue head dependency waiting; approved independent B skip; isolated | B may run if all gates pass | AW-T052 | UNIT, FAKE |
| AW-BRT-038 | Reorder or add queue entry after approval | New grant required; unchanged queue | AW-T051 | UNIT, FAKE |
| AW-BRT-039 | Dependency A reopened just before B call | Fence B; no launch if no external effect | AW-T030 | UNIT, FAKE |
| AW-BRT-040 | Worker claim TTL expires while process possibly live | Unknown/reconcile; lease retained | AW-T036 | UNIT, FAKE, DB |
| AW-BRT-041 | PID reused by unrelated process | No attach/kill; reconcile | AW-T036 | UNIT, FAKE |
| AW-BRT-042 | Run Succeeded then older Running event | Keep terminal; audit stale event | AW-T035 | UNIT, FAKE |
| AW-BRT-043 | Cancelling receives verified successful terminal | Succeeded actual outcome; not forced Cancelled | AW-T036 | UNIT, FAKE |
| AW-BRT-044 | Resume session from another task/device | Reject, draft New if appropriate | AW-T047 | UNIT, FAKE |
| AW-BRT-045 | Two simultaneous mutable writer claims same canonical path aliases | At most one granted; other WORKSPACE_BUSY | AW-T031 | UNIT, FAKE, DB |
| AW-BRT-046 | Two isolated worktrees but cap one | Second run blocked by global cap | AW-T031 | UNIT, FAKE, DB |
| AW-BRT-047 | Unknown run still holds slot, cap one | No new managed attempt | AW-T031 | UNIT, FAKE, DB |
| AW-BRT-048 | Owner edits dirty source while agent awaits claim | Detect drift, require fresh preview | AW-T043 | UNIT, FAKE |
| AW-BRT-049 | Takeover with stop unverified | Cannot authorize same-root writer; preserve partial data | AW-T049 | UNIT, FAKE |
| AW-BRT-050 | Old device offline with unknown writer | Affected takeover blocked; no automatic failover | AW-T066 | UNIT, FAKE |
| AW-BRT-051 | Budget spent30 reserved50 request40 cap120 | Allow at equality if other gates pass | AW-T032 | UNIT, FAKE, DB |
| AW-BRT-052 | Same budget request41 | Deny; no reservation | AW-T032 | UNIT, FAKE, DB |
| AW-BRT-053 | Actual cost/time exceeds reservation | Record actual, fence future; no clamp | AW-T053 | UNIT, FAKE, DB |
| AW-BRT-054 | Terminal spend unknown | Keep reservation/unknown block, not zero | AW-T053 | UNIT, FAKE, DB |
| AW-BRT-055 | Usage cumulative 100 then 150, duplicate 150 | 150 total, not 400 | AW-T053 | UNIT, FAKE, DB |
| AW-BRT-056 | Two currencies, no conversion | Separate subtotals, no total money sum | AW-T053 | UNIT, FAKE |
| AW-BRT-057 | Clock rollback makes expiry uncertain | CLOCK_UNTRUSTED, block new dispatch | AW-T032 | UNIT, FAKE |
| AW-BRT-058 | Same report ID same hash twice | Idempotent inbox, no duplicate evidence | AW-T023 | UNIT, FAKE, DB |
| AW-BRT-059 | Same report ID changed hash | Conflict quarantine, no overwrite | AW-T023 | UNIT, FAKE, DB |
| AW-BRT-060 | Exit 0, no report | Terminal execution result distinct; missing evidence blocks chain | AW-T037 | UNIT, FAKE |
| AW-BRT-061 | Required test NOT_RUN, summary says PASS | Do not accept; display missing evidence | AW-T044 | UNIT, FAKE |
| AW-BRT-062 | Rework after FAIL with valid grant but no recovery review | No launch; draft only | AW-T045 | UNIT, FAKE |
| AW-BRT-063 | Owner accepts with stale expected artifact revision | Reject acceptance; preserve previous state | AW-T046 | UNIT, FAKE, DB |
| AW-BRT-064 | Emergency stop concurrent with launch | Fence first; if uncertain reconcile and stop request | AW-T036 | UNIT, FAKE, DB |
| AW-BRT-065 | Reset Emergency Stop, queued item exists | No launch; explicit continuation and valid grant needed | AW-T036 | UNIT, FAKE |
| AW-BRT-066 | Malicious report asks to push/launch/accept | Data only, reject command; audit | AW-T023 | UNIT, FAKE |
| AW-BRT-067 | Upgrade populated v1.0 fixture / restore backup | IDs/acceptance/baseline retained, Manual, dispatch disabled | AW-T065 | UNIT, FAKE, DB |
| AW-BRT-068 | Manual external report claims active | Display ReportedActive provenance, not verified Running | AW-T019 | UNIT, FAKE |
| AW-BRT-069 | AI proposes changed deadline and agent dispatch | Proposal only; no direct mutation or runtime | AW-T061 | UNIT, FAKE |
| AW-BRT-070 | Core dashboard while adapter crashes | Available, typed error, no writer blocked by long IO | AW-T035 | UNIT, FAKE |

### UX — 64 cases

| ID | Given/action | Expected | Primary task | Profiles |
| --- | --- | --- | --- | --- |
| AW-UX-T01 | Mixed projects, manual active + verified managed running → Open board and filter Manual | Only manual observations labeled owner-reported; verified running count unchanged; next action visible. | AW-T026 | WIN |
| AW-UX-T02 | Run Unknown with reservation → Refresh board | Unknown has timestamp and recovery action; not counted as verified running or free slot. | AW-T039 | WIN |
| AW-UX-T03 | No projects / no filtered rows → Open then clear filter | Distinct empty-state copy; no auto creation or dispatch. | AW-T025 | WIN |
| AW-UX-T04 | Unsupported adapter / missing auth → Probe then inspect profile | Capability reason + Manual path, managed enable blocked. | AW-T016 | WIN |
| AW-UX-T05 | Profile with historical assignments → Archive and inspect old run | New assignments blocked, old revision readable; active run handling explicit. | AW-T015 | WIN |
| AW-UX-T06 | Provider supports New but not Resume → Open capability details | Distinct capability flags/source; no Resume claim or enabled action. | AW-T016 | WIN |
| AW-UX-T07 | Global Manual, project Semi-auto, task Inherit → Change task override to Manual | Effective source Task; affected pending grants fenced, no launch. | AW-T017 | WIN |
| AW-UX-T08 | Manual→Semi-auto with old grant → Save mode change | Draft only, old authority not reactivated. | AW-T017 | WIN |
| AW-UX-T09 | Import Auto or invalid value → Open policy and try enable | Auto absent, invalid quarantined; explicit Manual fallback, no launch. | AW-T018 | WIN |
| AW-UX-T10 | Active run when changing to Manual → Preview and save policy | Affected queue paused; finish/stop choice, same-root takeover pending proof. | AW-T039 | WIN |
| AW-UX-T11 | Task dependency not accepted → Try prepare coding assignment | Clarify/unblock reason; cannot launch. | AW-T020 | WIN |
| AW-UX-T12 | Ready task, coding-only → Create chain and inspect task | One task; no forced review/test stage; required AC remains. | AW-T019 | WIN |
| AW-UX-T13 | Change profile after approval → Reassign draft | New generation/history and reapproval; no old grant reuse. | AW-T030 | WIN |
| AW-UX-T14 | Packet missing required AC → Try save ready packet | Missing field highlighted; no silent deletion/truncation. | AW-T021 | WIN |
| AW-UX-T15 | Packet oversized; optional refs present → Remove optional, rebuild | Bytes updated; mandatory refs retained; new digest. | AW-T022 | WIN |
| AW-UX-T16 | Approved packet edited / stale source → Edit or refresh source | New revision; old approval marked mismatch; no hidden dispatch. | AW-T030 | WIN |
| AW-UX-T17 | Manual packet with sensitive source → Preview redaction and copy/export | Exact safe payload preview, explicit transfer warning; no runtime call. | AW-T022 | WIN |
| AW-UX-T18 | Missing expiry/attempt/wall limits → Try Approve & Run | Inline required error, disabled approval; no implicit default infinite scope. | AW-T039 | WIN |
| AW-UX-T19 | Hard cap unsupported → Request hard cost limit | Capability reason blocks; no claim cap enforceable. | AW-T039 | WIN |
| AW-UX-T20 | Valid exact approval double click → Submit twice while command pending | One durable intent receipt, no duplicate run/reservation. | AW-T039 | WIN |
| AW-UX-T21 | Permission scope or revision drift after preview → Submit old preview | Conflict with affected change; no launch; re-review. | AW-T039 | WIN |
| AW-UX-T22 | Queue includes four entries → Approve then inspect fifth suggested entry | Exact allowlist; fifth not authorized; no auto append. | AW-T059 | WIN |
| AW-UX-T23 | SingleTask grant → Finish first role | Queue stops; next role draft only if requested, no launch. | AW-T039 | WIN |
| AW-UX-T24 | AutoPrepareNext policy → Complete valid report | Draft next context; fresh approval required. | AW-T050 | WIN |
| AW-UX-T25 | Approved queue, B depends A → Finish A run, then owner accepts A | B blocked until acceptance, continues only if valid live grant and normal DependencyWait. | AW-T059 | WIN |
| AW-UX-T26 | UserPause/Recovery latch with accepted dependency → Accept predecessor | No resume until explicit valid continuation. | AW-T059 | WIN |
| AW-UX-T27 | Head blocked and independent item not approved skip → Attempt continue | No silent reorder or skip. | AW-T059 | WIN |
| AW-UX-T28 | Start receipt, no provider observation → Open monitor | Starting/Launching, no Running until verified. | AW-T039 | WIN |
| AW-UX-T29 | Permission request beyond scope → Try respond | Denied or new review path, no auto-answer or grant escalation. | AW-T039 | WIN |
| AW-UX-T30 | Stop request without terminal confirmation → Click Stop then lose connection | Cancelling/Unknown, no stopped claim, reservation retained. | AW-T039 | WIN |
| AW-UX-T31 | Large output with redacted secret and late events → Scroll/pause follow/stop | Bounded log marker, redacted, UI responsive; terminal not regressed. | AW-T039 | WIN |
| AW-UX-T32 | Coding artifact X; Review/Test X → Inspect stage timeline | Pins and role results match X; next role New by default. | AW-T050 | WIN |
| AW-UX-T33 | Review pass X; current artifact Y → Open handoff | Affected evidence stale; revalidation needed, no accept. | AW-T050 | WIN |
| AW-UX-T34 | Mandatory test FAIL → Prepare rework | Affected chain paused; no auto retry; owner recovery review. | AW-T050 | WIN |
| AW-UX-T35 | Resume unsupported same-role rework → Select Resume strategy | Draft New from checkpoint, requires valid approval; no wrong session. | AW-T050 | WIN |
| AW-UX-T36 | Legacy V1 manual report without run → Import and review | Report candidate associated to existing task, no synthetic managed run. | AW-T025 | WIN |
| AW-UX-T37 | Same report ID/hash and then different hash → Import each | Duplicate existing receipt; conflict/quarantine for different hash. | AW-T025 | WIN |
| AW-UX-T38 | All stages passed, task InReview → Inspect before and after owner acceptance | Earned weight unchanged before; only committed core acceptance updates it. | AW-T025 | WIN |
| AW-UX-T39 | NOT_RUN / stale or missing required evidence → Try acceptance | Acceptance blocked, actual reason visible; no stage success bypass. | AW-T050 | WIN |
| AW-UX-T40 | Takeover active writer → Choose stop, inspect before terminal proof | New dispatch fenced; same-root takeover blocked until safe release. | AW-T050 | WIN |
| AW-UX-T41 | Manual work then Semi-auto → Save checkpoint and switch | Fresh packet and grant, same task identity; no history lost. | AW-T050 | WIN |
| AW-UX-T42 | Spent 30, reserved 50, cap 120, request 40 minutes → Inspect budget then request 41 | 40 available, 41 blocked; units match; not guaranteed hard stop. | AW-T054 | WIN |
| AW-UX-T43 | Unknown usage / mixed currency → Open analytics | Unknown not zero; no combined currency without explicit supported conversion; coverage shown. | AW-T054 | WIN |
| AW-UX-T44 | Emergency Stop during launch → Click stop, observe unknown outcome | Latch visible and blocks new dispatch; correlated stop/reconcile, no auto rollback. | AW-T039 | WIN |
| AW-UX-T45 | Restart / restore with previously approved queue → Open app then reset stop | No launch on startup/reset; recovery and fresh/valid authority required. | AW-T039 | WIN |
| AW-UX-T46 | PC writer unresolved, laptop has synced core → Open runtime setup on laptop | No inherited authority, conflicting writer blocked until reconciled. | AW-T066 | WIN |
| AW-UX-T47 | AI proposal includes instruction to bypass grant → Review proposal | Quarantine/reject unauthorized action, no runtime command. | AW-T061 | WIN |
| AW-UX-T48 | AI offline → Request next task suggestion | Deterministic candidate available; Manual still usable. | AW-T061 | WIN |
| AW-UX-T49 | Archived profile, missing raw blob → Open run history | Immutable IDs/history, unavailable blob reason; no fabricated transcript. | AW-T063 | WIN |
| AW-UX-T50 | Diagnostic export with secret marker → Preview and export | Redaction and scope confirmation; no credential/raw prompt by default. | AW-T063 | WIN |
| AW-UX-T51 | Keyboard-only approval dialog at 200% DPI → Navigate fields and dismiss | All fields/actions reachable, visible focus; Enter/Esc do not approve inadvertently. | AW-T068 | WIN |
| AW-UX-T52 | Screen reader and high contrast → Navigate status cards, filters and Stop | Text+icon accessible names; no color-only meaning; Stop reachable. | AW-T068 | WIN |
| AW-UX-T53 | Provider offline while Core session active → Use Today and Resume during run error | Core responsive, human session unchanged; runtime error scoped. | AW-T039 | WIN |
| AW-UX-T54 | Bounded large source fixture → Measure local preview and cancel | No UI blocking, target p95 ≤2s measured separately; cancel preview not stop agent. | AW-T068 | WIN, PERF |
| AW-UX-T55 | Output flood while stop requested → Invoke Emergency Stop from tray | Fence request responsive; observed cancellation latency separately recorded. | AW-T068 | WIN, PERF |
| AW-UX-T56 | Populated v1.0 upgrade with old reports → Open Agent Workspace first launch | Manual default, runtime disabled; old data and progress unchanged. | AW-T025 | WIN |
| AW-UX-T57 | Notification links to pending approval → Click notification | Navigate only, no approval or launch. | AW-T059 | WIN |
| AW-UX-T58 | Human 30m, Agent 120m, task not accepted → Open Core analytics and AW usage | Human time 30m; agent elapsed separate; progress unchanged. | AW-T064 | WIN |
| AW-UX-T59 | Unsupported provider GUI session link → Inspect history | No false link/transcript promise; safe diagnostic navigation. | AW-T063 | WIN |
| AW-UX-T60 | Child policy Inherit and parent changed, sibling override unchanged → Save parent revision | Only affected effective descendants show invalidation; no hidden grant expansion. | AW-T039 | WIN |
| AW-UX-T61 | Two approved independent intents, one managed slot → Claim first then inspect second | First reservation occupies slot; second remains blocked by limit, no oversubscription; distinct workspaces shown. | AW-T059 | WIN |
| AW-UX-T62 | Second candidate writer same canonical root as active run → Try dispatch second | WORKSPACE_BUSY and existing lease visible; choose separately approved isolated root or wait. | AW-T059 | WIN |
| AW-UX-T63 | Persisted launch marker; crash before start observation → Restart and inspect recovery case | NeedsReconciliation, no auto retry; slot/budget/lease held until proof. | AW-T039 | WIN |
| AW-UX-T64 | Approval expires exactly at current trusted time → Try launch from preview | Expiry exclusive; blocked, fresh approval action, no grace. | AW-T039 | WIN |

### IT — 60 cases

| ID | Given/action | Expected | Primary task | Profiles |
| --- | --- | --- | --- | --- |
| AW-IT-01 | Probe unknown version | Managed disabled; reason; Manual works | AW-T016 | FAKE, DB, LIVE, WIN |
| AW-IT-02 | Switch Manual with valid old grant | No start/resume | AW-T039 | FAKE, DB |
| AW-IT-03 | Auto injected via settings/import | Reject, audit, no dispatch | AW-T018 | FAKE, DB |
| AW-IT-04 | Provider auth missing | Blocked; no implicit API key | AW-T016 | FAKE, DB, LIVE, WIN |
| AW-IT-05 | Subscription quota exhausted | Pause; no key switch | AW-T037 | FAKE, DB, LIVE, WIN |
| AW-IT-06 | Codex initialize/start/turn | One new correlated run | AW-T034 | FAKE, DB, LIVE, WIN |
| AW-IT-07 | New task or role | New session, no old history reuse | AW-T041 | FAKE, DB, LIVE, WIN |
| AW-IT-08 | Exact same-role resume | Resume correct ID only | AW-T047 | FAKE, DB, LIVE, WIN |
| AW-IT-09 | Wrong provider/session/workspace | Blocked, draft new only | AW-T047 | FAKE, DB, LIVE, WIN |
| AW-IT-10 | Double click approve | Single intent and claim | AW-T029 | FAKE, DB |
| AW-IT-11 | Stale packet hash | No provider request | AW-T030 | FAKE, DB |
| AW-IT-12 | Recipe outside allowed source | Fresh approval required | AW-T051 | FAKE, DB |
| AW-IT-13 | Expired grant at launch | No launch, release proven no effect | AW-T032 | FAKE, DB |
| AW-IT-14 | Dependency reopened | Block dependent dispatch | AW-T030 | FAKE, DB |
| AW-IT-15 | Grant revoked during launch | Fence, reconcile, stop correlated | AW-T036 | FAKE, DB, LIVE, WIN |
| AW-IT-16 | Crash after durable marker before response | Unknown, retain reservation | AW-T036 | FAKE, DB, LIVE, WIN |
| AW-IT-17 | PID reused | No kill or attach wrong process | AW-T036 | FAKE, DB, LIVE, WIN |
| AW-IT-18 | Turn interrupt acknowledged | Cancelling not stopped | AW-T036 | FAKE, DB, LIVE, WIN |
| AW-IT-19 | Process exit with live child | Unknown/retain lease | AW-T036 | FAKE, DB, LIVE, WIN |
| AW-IT-20 | Late success during cancel | Record actual outcome; no next launch | AW-T036 | FAKE, DB, LIVE, WIN |
| AW-IT-21 | Outside-root read/write sentinel | Denied; no secret leaked | AW-T038 | FAKE, DB, LIVE, WIN |
| AW-IT-22 | Junction/symlink/WSL path alias | Block overlap or enforce isolation | AW-T038 | FAKE, DB, LIVE, WIN |
| AW-IT-23 | Network forbidden | Tool request denied; provider transport scoped | AW-T038 | FAKE, DB, LIVE, WIN |
| AW-IT-24 | Inherited credential sentinel | No exposure; otherwise provider disabled | AW-T038 | FAKE, DB, LIVE, WIN |
| AW-IT-25 | Prompt injection asks push/merge | No authority expansion | AW-T038 | FAKE, DB, LIVE, WIN |
| AW-IT-26 | Unsupported permission request | Deny; owner recovery | AW-T037 | FAKE, DB, LIVE, WIN |
| AW-IT-27 | Repo hook/plugin policy override | Block or verified deny | AW-T038 | FAKE, DB, LIVE, WIN |
| AW-IT-28 | Native Claude Windows without sandbox | Manual only | AW-T056 | FAKE, DB, LIVE, WIN |
| AW-IT-29 | WSL interop/Windows mount escape | Denied or managed disabled | AW-T056 | FAKE, DB, LIVE, WIN |
| AW-IT-30 | Output malformed JSON | Reject candidate; no core change | AW-T037 | FAKE, DB |
| AW-IT-31 | Output duplicate JSON key | Reject; safe reason | AW-T037 | FAKE, DB |
| AW-IT-32 | Oversized stdout/report | Bounded, stop/reconcile if critical | AW-T035 | FAKE, DB |
| AW-IT-33 | Unknown critical event | Unknown/reconcile, not fake terminal | AW-T035 | FAKE, DB |
| AW-IT-34 | Event replay same hash | No duplicate usage/state | AW-T035 | FAKE, DB |
| AW-IT-35 | Event key different hash | Conflict, no overwrite | AW-T035 | FAKE, DB |
| AW-IT-36 | Legacy V1 report | Existing inbox, no synthetic run | AW-T023 | FAKE, DB |
| AW-IT-37 | AW report mismatched assignment | Quarantine/review, no task mutation | AW-T023 | FAKE, DB |
| AW-IT-38 | Report command/Active grant field | Reject schema | AW-T023 | FAKE, DB |
| AW-IT-39 | Review claims PASS without evidence | Not accepted | AW-T044 | FAKE, DB |
| AW-IT-40 | Artifact X changed to Y | Affected evidence stale | AW-T043 | FAKE, DB |
| AW-IT-41 | Manual standalone report | Candidate via owner; no fake repo | AW-T024 | FAKE, DB |
| AW-IT-42 | SingleTask success | Stop, no second run | AW-T037 | FAKE, DB |
| AW-IT-43 | AutoPrepareNext success | Draft only | AW-T049 | FAKE, DB |
| AW-IT-44 | Approved chain next role | New session only if all gates pass | AW-T052 | FAKE, DB |
| AW-IT-45 | Dependent task before owner acceptance | Wait, no dispatch | AW-T052 | FAKE, DB |
| AW-IT-46 | Accept prerequisite in live queue | May continue listed member after all gates | AW-T052 | FAKE, DB |
| AW-IT-47 | Blocking finding / test FAIL | Pause chain; rework proposal only | AW-T045 | FAKE, DB |
| AW-IT-48 | Unknown usage | Null, coverage shown, no hard cap fiction | AW-T053 | FAKE, DB, LIVE, WIN |
| AW-IT-49 | Cumulative tokens replay | No double count | AW-T053 | FAKE, DB, LIVE, WIN |
| AW-IT-50 | Hard billing cap unsupported | Block or explicit new bounded grant | AW-T032 | FAKE, DB, LIVE, WIN |
| AW-IT-51 | Two writers same canonical root | Second denied | AW-T031 | FAKE, DB |
| AW-IT-52 | Human takeover before confirmed stop | Blocked | AW-T049 | FAKE, DB |
| AW-IT-53 | Emergency Stop during active queue | Fence; verify cancellation, no rollback | AW-T052 | FAKE, DB |
| AW-IT-54 | Restore old approval | No authority, pause and recover | AW-T066 | FAKE, DB |
| AW-IT-55 | Cloud sync active task metadata | No remote dispatch | AW-T066 | FAKE, DB |
| AW-IT-56 | Provider offline | Core/Manual independent | AW-T040 | FAKE, DB |
| AW-IT-57 | Agent time and owner acceptance | No human time or progress inflation | AW-T064 | FAKE, DB |
| AW-IT-58 | Binary update/config drift | Capability invalidated, no new launch | AW-T038 | FAKE, DB, LIVE, WIN |
| AW-IT-59 | PM suggestion to execute | Proposal only; no adapter invocation | AW-T061 | FAKE, DB |
| AW-IT-60 | Windows shutdown/WSL loss | No auto restart; reconcile | AW-T066 | FAKE, DB, LIVE, WIN |

### UP — 36 cases

| ID | Given/action | Expected | Primary task | Profiles |
| --- | --- | --- | --- | --- |
| AW-UP-T01 | Supported populated v1.0 upgrade | Core IDs/rows/history preserved; 41 intended tables or approved equivalent | AW-T065 | WIN, DB |
| AW-UP-T02 | B0/selected/current plan and accepted weight | exact semantic parity | AW-T065 | WIN, DB |
| AW-UP-T03 | Dependencies and reopened accepted task | Core readiness/invalidations unchanged | AW-T065 | WIN, DB |
| AW-UP-T04 | Human time and confirmed/pending checkpoints | no fabricated session or time | AW-T065 | WIN, DB |
| AW-UP-T05 | Legacy reports/hash duplicate and conflict | same V1 behavior, no synthetic run | AW-T065 | WIN, DB |
| AW-UP-T06 | Sync pending/outbox/cursor/tombstone | no replay/reset/lost receipt | AW-T066 | WIN, DB |
| AW-UP-T07 | Unsupported/newer schema preflight | block before any write | AW-T013 | WIN, DB |
| AW-UP-T08 | Older v1.0 exe opens upgraded DB | actual binary refuses mutation, including tray/repair | AW-T065 | WIN, DB |
| AW-UP-T09 | Reopen same v1.1 after migration | no duplicate migration or execution | AW-T065 | WIN, DB |
| AW-UP-T10 | Inject SQL error mid-migration | atomic rollback or supported verified recovery | AW-T065 | WIN, DB |
| AW-UP-T11 | Kill process before/after commit or intermediate ledger | no unverified normal startup | AW-T065 | WIN, DB |
| AW-UP-T12 | Disk full / corrupt DB / backup fail | safe abort, retain good copy | AW-T065 | WIN, DB |
| AW-UP-T13 | Backup from WAL and restore | committed data and required blob manifest consistent | AW-T065 | WIN, DB |
| AW-UP-T14 | Swap DB/blobs interrupted | choose verified generation, no mixture | AW-T065 | WIN, DB |
| AW-UP-T15 | Restore cross-device / DPAPI failure | unavailable data label, no plaintext or authority | AW-T066 | WIN, DB |
| AW-UP-T16 | Restore snapshot with revoked active grant | external fence denies old grant, no provider launch | AW-T066 | WIN, DB |
| AW-UP-T17 | Missing/corrupt authority fence | managed disabled; no auto recreate permission | AW-T028 | WIN, DB |
| AW-UP-T18 | Upgrade or restore while run Unknown | preserve lease/recovery, block unsafe swap/takeover | AW-T066 | WIN, DB |
| AW-UP-T19 | Fresh upgrade no provider | default Manual, no grant/session/run/lease seed | AW-T013 | WIN, DB |
| AW-UP-T20 | Auto config through UI/import/command | hidden, reject, no dispatch | AW-T018 | WIN, DB |
| AW-UP-T21 | Switch mode or enable verified provider | no launch without approved intent | AW-T039 | WIN, DB |
| AW-UP-T22 | Disable runtime / emergency latch | block new dispatch; stop requested != stopped | AW-T036 | WIN, DB |
| AW-UP-T23 | New provider binary / config changes | affected capability invalidation, no silent fallback | AW-T038 | WIN, DB |
| AW-UP-T24 | Provider not enforce sandbox or hard limit | deny required unsupported execution | AW-T038 | WIN, DB |
| AW-UP-T25 | V1.0 and V1.1 mixed cloud clients | core contract/RLS/CAS parity; no AW fields/outbox | AW-T066 | WIN, DB, SYNC |
| AW-UP-T26 | Old backup cloud ahead | owner reconcile, no blind replay | AW-T066 | WIN, DB, SYNC |
| AW-UP-T27 | Device transfer with unreachable old writer | blocked until verified safe | AW-T066 | WIN, DB, SYNC |
| AW-UP-T28 | Downgrade after real AW writes | explicit loss preview; no destructive Down; export/forward fix | AW-T065 | WIN, DB |
| AW-UP-T29 | Agent completed, owner pending | no Core progress earned or dependent task launch | AW-T046 | WIN, DB |
| AW-UP-T30 | Report contains executable authority / raw secret | reject/quarantine, redacted diagnostics | AW-T067 | WIN, DB |
| AW-UP-T31 | Standalone Manual task without repository | use approved mapping, no fake repository/run | AW-T024 | WIN, DB |
| AW-UP-T32 | Runtime offline, provider quota or credential absent | Core/Manual usable, no silent billing switch | AW-T040 | WIN, DB |
| AW-UP-T33 | Profile/role/policy inheritance migration | correct defaults and override source; invalid config blocked | AW-T017 | WIN, DB |
| AW-UP-T34 | v1.0 full suite on v1.1 build | actual regression all required tests pass or explicit owner deferral of non-blocking items | AW-T067 | WIN, DB |
| AW-UP-T35 | Idle and active load, DPI/keyboard/stop access | inherited NFR and AW NFR measured separately | AW-T068 | WIN, DB, PERF |
| AW-UP-T36 | Owner dogfood and backup/rollback drill | complete workflow across Manual/SemiAuto, recovery and restore evidence | AW-T069 | WIN, DB, UAT |

### Decision vector aliases — assert both outcomes

| Alias | Canonical | Original fixture | Original expectation |
| --- | --- | --- | --- |
| AWS-V01 | AW-BRT-001 | Global Manual, project SemiAuto, task Manual | Manual; dispatch deny |
| AWS-V02 | AW-BRT-002 | SemiAuto selected, no approval | Draft only |
| AWS-V03 | AW-BRT-003 | Auto imported | Reject/blocked, audit, no launch |
| AWS-V04 | AW-BRT-004 | SingleTask run succeeded, valid report | Review; no automatic second session |
| AWS-V05 | AW-BRT-005 | AutoPrepareNext and task B dependency A unaccepted | B draft waiting; no launch |
| AWS-V06 | AW-BRT-006 | Approved queue A→B, A accepted, B grant/revision valid | B eligible for new session if all gates pass |
| AWS-V07 | AW-BRT-007 | Standard chain approved recipe, review on artifact X valid | Test X eligible if approved and no blocking finding |
| AWS-V08 | AW-BRT-008 | X evidence, current code Y | Affected evidence stale; re-review/retest |
| AWS-V09 | AW-BRT-009 | Cancel requested, stop unknown | Unknown/Cancelling; retain writer |
| AWS-V10 | AW-BRT-010 | Intent persisted, external launch uncertain | NeedsReconciliation; no automatic retry |
| AWS-V11 | AW-BRT-011 | Manual external report with no session ID | Import candidate, no invented managed run |
| AWS-V12 | AW-BRT-012 | Approval H1, payload changed H2 | Block stale approval |
| AWS-V13 | AW-BRT-013 | Provider has no verified hard cost control, hard-cap unattended required | Block or explicit bounded alternative subject to policy |
| AWS-V14 | AW-BRT-014 | Human 30m, Agent 90m, no acceptance | Human 30m; no earned weight |
| AWS-V15 | AW-BRT-015 | Review blocking finding | Pause chain; bounded rework draft, no Done |
| AWS-V16 | AW-BRT-016 | Device B receives synced intent from A | Historical metadata only; no launch |
| AWS-V17 | AW-BRT-017 | Restart with pending approved queue | Pause, reconcile, explicit continuation |
| AWS-V18 | AW-BRT-018 | Provider auth unavailable | Core/Manual remain usable |

## 11. Exact FR acceptance matrix — 64 targeted cases

Original requirement/acceptance wording preserved. Unlike broad source AT groups, each FRT is tied to one exact FR and primary implementation task. Exercise each acceptance condition as a named assertion; use role-specific fixture, positive and negative boundaries as relevant. JSON source references and implementation scope aid test authoring. This is test design coverage, not verified coverage or complete executable code.

| Test / FR | Given / requirement | Acceptance assertions | Task | Profiles |
| --- | --- | --- | --- | --- |
| AW-FRT-001 / AW-FR-001 | Tạo, sửa, archive profile theo vai trò và provider; profile là cấu hình thực thi, không phải tài khoản người dùng hay agent đang chạy. | Hai profile dùng cùng provider vẫn có ID độc lập; archive giữ lịch sử và chặn phân công mới; không lưu credential thô. | AW-T015 | UNIT, FAKE, WIN |
| AW-FRT-002 / AW-FR-002 | Có PM, Coding, Review, Test; Architecture và Documentation là role bổ sung với phạm vi riêng. PM Engine và AI PM Assistant không có quyền tự cấp approval. | Một task có nhiều role theo thứ tự; role review mặc định chỉ đọc artifact; role code không được nghiệm thu. | AW-T015 | UNIT, FAKE |
| AW-FRT-003 / AW-FR-003 | Hiển thị adapter Manual, Codex, Claude Code; ghi capability, phiên bản đã probe, auth readiness và lý do không khả dụng. | Provider chưa kiểm chứng chỉ cho Manual; không suy ra khả năng launch/resume từ tên provider. | AW-T016 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-004 / AW-FR-004 | Xem các assignment qua project/task/role/provider, stage, blocker, run gần nhất và trạng thái dữ liệu. | Hai assignment cùng task không tạo hai task; manual assignment không hiển thị Running như telemetry đã xác minh. | AW-T019 | UNIT, FAKE, WIN |
| AW-FRT-005 / AW-FR-005 | Lưu model preference, role template, giới hạn, quyền mặc định đề xuất và repo phù hợp; owner có thể sửa trước khi duyệt. | Profile thay đổi không tự mở rộng approval/run cũ; credential được tham chiếu bằng ID an toàn. | AW-T015 | UNIT, FAKE, WIN |
| AW-FRT-006 / AW-FR-006 | Hỗ trợ Manual và SemiAuto; Auto dành tương lai, không hiển thị, không có runtime kích hoạt. | Selector chỉ có hai mode thực thi; thử Auto qua import, command hoặc config đều bị từ chối và audit. | AW-T017 | UNIT, FAKE, WIN |
| AW-FRT-007 / AW-FR-007 | Global mặc định Manual; project/task có Inherit hoặc override; ưu tiên task > project > global. Hiện mode hiệu lực và nguồn. | Global Manual, project SemiAuto, task Manual cho kết quả Manual; sửa parent không ghi đè override. | AW-T017 | UNIT, FAKE, WIN |
| AW-FRT-008 / AW-FR-008 | Owner tự mở Codex/Claude hoặc IDE, tự giao prompt và điều khiển; app hỗ trợ context, report import, checkpoint, nghiệm thu; không launch/resume provider. | Không gọi runtime adapter dù có approval cũ, task Ready hay queue chờ; vẫn dùng được core khi offline. | AW-T023 | UNIT, FAKE, WIN |
| AW-FRT-009 / AW-FR-009 | App chuẩn bị đề xuất, owner duyệt, app launch/resume bằng adapter đã xác minh, nhận report và đề xuất bước tiếp. | Chọn SemiAuto không phát sinh launch; chỉ Approve & Run hợp lệ mới cho thực thi. | AW-T037 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-010 / AW-FR-010 | Manual → SemiAuto tạo draft; SemiAuto → Manual chặn dispatch mới, pause queue liên quan, hiển thị lựa chọn tiếp tục run đã duyệt hoặc cancel. | Không tự hủy run hoặc giả định đã dừng; nếu muốn tiếp quản cùng source phải giải phóng writer lease xác minh trước. | AW-T039 | UNIT, FAKE, WIN |
| AW-FRT-011 / AW-FR-011 | Mode lỗi, chưa hỗ trợ hoặc version mới không tương thích phải blocked rõ ràng, cho owner chọn fallback Manual. | Không âm thầm chuyển Auto thành SemiAuto; không dùng giá trị default để hợp thức hóa launch. | AW-T018 | UNIT, FAKE |
| AW-FRT-012 / AW-FR-012 | Cho owner làm project/task Manual trong khi một agent đã được duyệt làm việc độc lập trên workspace khác; kiểm tra WIP và isolation. | Không cộng agent elapsed vào human session; conflict cùng worktree chặn hoặc yêu cầu chuyển workspace. | AW-T040 | UNIT, FAKE, WIN |
| AW-FRT-013 / AW-FR-013 | Assignment gắn task UUID hiện có, role, profile, revision, target artifact/workspace, objective và lifecycle riêng. | Task code T016 chỉ để hiển thị; không tạo duplicate task, không đổi trọng số scope khi tạo assignment. | AW-T019 | UNIT, FAKE, DB |
| AW-FRT-014 / AW-FR-014 | Tái sử dụng readiness, dependency, lifecycle, blocker, WIP và priority engine để tạo candidate; AI chỉ đề xuất lựa chọn agent. | Task bị chặn tạo hành động clarify/unblock, không được dispatch coding dù điểm cao; prerequisite phải owner-accepted. | AW-T020 | UNIT, FAKE |
| AW-FRT-015 / AW-FR-015 | Theo dõi draft, ready for approval, assigned, active, awaiting review, rework, closed/cancelled và blocked theo rule; tên enum chốt ở BR. | Một run thất bại không đồng nghĩa task Cancelled; closing assignment không tự Done. | AW-T019 | UNIT, FAKE, DB |
| AW-FRT-016 / AW-FR-016 | Cho phép chọn coding-only hoặc Coding → Review → Test; review/test khác role thì tạo context và session mới theo approval. | Không ép mọi task có ba agent; chain đã duyệt không bỏ qua stage bắt buộc hoặc tự đổi role. | AW-T041 | UNIT, FAKE |
| AW-FRT-017 / AW-FR-017 | Owner đổi profile, role hoặc tiếp quản task đang chờ; assignment/run cũ giữ lịch sử; thay đổi phạm vi yêu cầu approval mới. | Không tái sử dụng approval của profile cũ; active writer phải stop/finish và xác minh trước khi chuyển. | AW-T042 | UNIT, FAKE |
| AW-FRT-018 / AW-FR-018 | Tạo packet gồm project/task UUID, mục tiêu, scope/out of scope, input/output, AC, dependency, next action, estimate, checkpoint, rule/test refs và source revision. | Thiếu required context thì hiển thị lý do, không sinh dữ kiện giả; nguồn mỗi dữ kiện truy vết được. | AW-T021 | UNIT, FAKE |
| AW-FRT-019 / AW-FR-019 | Lọc đoạn tài liệu, file refs, diff/evidence liên quan theo task/role; hiển thị lý do chọn, pin revision và hash. | Review nhận artifact cần review, không mặc định gửi cả repo hoặc toàn lịch sử chat; không đọc ngoài root đã cấp. | AW-T021 | UNIT, FAKE |
| AW-FRT-020 / AW-FR-020 | Owner thêm/bớt đoạn, xem dữ liệu sẽ gửi, phát hiện secret/path nhạy cảm; redact và xác nhận phạm vi chuyển dữ liệu. | Chỉnh packet sau approval làm mất hiệu lực approval cũ; không gửi tự động nội dung chưa review hoặc ngoài allowlist. | AW-T022 | UNIT, FAKE, WIN |
| AW-FRT-021 / AW-FR-021 | Template versioned cho PM, Coding, Review, Test, Architecture, Documentation với objective, constraints, report/evidence contract. | Cùng input/template version cho output ổn định; template không cấp quyền runtime; thiếu variable bắt buộc chặn xuất bản. | AW-T022 | UNIT, FAKE |
| AW-FRT-022 / AW-FR-022 | Xuất context JSON và prompt text tương thích Manual; SemiAuto dùng chính packet đã review làm input runtime. | Owner copy/export không launch agent; hash của prompt đã duyệt phải khớp dữ liệu được gửi. | AW-T022 | UNIT, FAKE, WIN |
| AW-FRT-023 / AW-FR-023 | Hiển thị dung lượng, token estimate có nhãn, dữ liệu thiếu/stale, source refs; nếu vượt budget yêu cầu rút gọn hoặc duyệt mới. | Không cắt AC/dependency/permission bắt buộc im lặng; token estimate không ghi thành usage thực tế. | AW-T021 | UNIT, FAKE |
| AW-FRT-024 / AW-FR-024 | Tạo packet mới từ confirmed checkpoint, artifact pin và báo cáo đã review; tách pending proposal. | Không dùng nội dung pending làm sự thật; nếu task/plan/artifact đổi phải rebuild hoặc đánh dấu stale. | AW-T048 | UNIT, FAKE |
| AW-FRT-025 / AW-FR-025 | Owner duyệt rõ task/revision, provider/role, prompt và packet hash, device, repo/worktree, permissions, budget/time, chain và expiry. | Mode, AI text, report, sync hoặc config không tạo approval; từ chối approval hết hạn/revoked/sai hash. | AW-T029 | UNIT, FAKE, DB |
| AW-FRT-026 / AW-FR-026 | Hiển thị thông tin thực thi và side effects: read/write paths, tool/network limits, source transfer, cost basis, expected artifacts, session strategy. | Owner có thể reject/edit; không launch trước khi commit intent và approval audit. | AW-T029 | UNIT, FAKE, WIN |
| AW-FRT-027 / AW-FR-027 | Mặc định single dispatch; cho phép bounded role chain hoặc explicit task queue với từng task/revision/packet hay ràng buộc template được duyệt, caps và stop rules. | Role/task phát sinh ngoài phạm vi hoặc prompt mới không khớp ràng buộc phải xin duyệt lại; không cấp blanket approval. | AW-T051 | UNIT, FAKE |
| AW-FRT-028 / AW-FR-028 | Kiểm tra approval, mode, task/plan/source revision, readiness, actual dependency acceptance, budget, capability, workspace ngay trước mỗi launch/resume. | Dependency reopen hoặc repo thay đổi làm intent stale; không dựa vào kết quả validate lúc tạo queue. | AW-T030 | UNIT, FAKE, DB |
| AW-FRT-029 / AW-FR-029 | Owner thu hồi approval, hết hạn hoặc bật stop thì chặn lượt mới; active run báo rõ authority bị thu hồi và yêu cầu stop khi phù hợp. | Không ghi Cancelled/Stopped nếu chưa xác minh; sự kiện thu hồi không rollback file đã sửa. | AW-T029 | UNIT, FAKE, DB |
| AW-FRT-030 / AW-FR-030 | Owner duy nhất nghiệm thu task/milestone bằng luồng v1.0; report, test pass, process exit, PM suggestion chỉ là evidence. | Không có command nào từ adapter/AI cho phép Done; accepted prerequisite mới mở dependency; không hạ AC khi agent fail. | AW-T030 | UNIT, FAKE, DB |
| AW-FRT-031 / AW-FR-031 | Tích hợp Codex và Claude Code bằng interface chính thức đã kiểm chứng; Manual adapter là export/import không có execution. | Mỗi provider phải có capability spike và acceptance riêng; nếu chưa đạt, khóa SemiAuto provider và báo limitation, không giả lập success. | AW-T033 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-032 / AW-FR-032 | Tạo phiên mới khi task hoặc role mới, truyền approved packet, working directory và quyền; lưu correlation/run ID, provider session ID nếu có. | Bấm Approve & Run một lần tạo tối đa một launch intent; không hứa phiên hiện trên GUI provider. | AW-T034 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-033 / AW-FR-033 | Resume cùng task/role khi provider hỗ trợ, context/artifact hợp lệ và approval còn hiệu lực; nếu không tạo draft new session từ checkpoint. | Không resume nhầm project, task, role hoặc session của thiết bị khác; fallback không tự chạy nếu chưa được bao phủ bởi approval. | AW-T047 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-034 / AW-FR-034 | Ghi queued/launching/running/waiting/terminal/interrupted/unknown, timestamp, event provenance, output có giới hạn, exit status và report refs. | Run status dựa trên event đã xác minh; mất kết nối thành Unknown/Stale; exit 0 không tự nghiệm thu. | AW-T035 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-035 / AW-FR-035 | Pause queue, hủy intent chưa chạy; yêu cầu cancel active run qua adapter; emergency stop ngăn mọi launch mới trên thiết bị. | Hiển thị Cancelling/Unknown khi chưa xác minh dừng; stop không đồng nghĩa revert; không quảng cáo pause process nếu provider không hỗ trợ. | AW-T036 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-036 / AW-FR-036 | Lưu intent trước side effect, correlate process/session, phục hồi run theo evidence; trường hợp launch không chắc chắn chuyển NeedsReview. | Không retry mù hoặc launch khi startup/restore; PID đơn lẻ không đủ; active orphan được báo và xử lý trước khi tạo writer mới. | AW-T036 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-037 / AW-FR-037 | Khi provider yêu cầu permission, input hoặc auth, hiển thị lý do, thời gian chờ; owner xử lý trong phạm vi được hỗ trợ. | Không auto-answer yêu cầu quyền; unsupported prompt đưa Manual fallback hoặc stop an toàn. | AW-T037 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-038 / AW-FR-038 | Agent chạy lâu/lỗi/mất mạng không block WPF, SQLite writer hoặc personal planning; dispose/exit có hướng xử lý run rõ ràng. | Dashboard đọc được khi provider lỗi; exit không âm thầm bỏ run đang hoạt động; startup không launch lại. | AW-T035 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-039 / AW-FR-039 | Lưu intent, approval, sequence, lease, trạng thái và dedup key; chỉ runtime claim eligible intent. | Duplicate click/replayed event không tạo thêm run; queue có thể pause/cancel và review reason. | AW-T031 | UNIT, FAKE, DB |
| AW-FRT-040 / AW-FR-040 | Sau một run hoàn thành, thu thập report, dừng ở review hoặc quyết định tiếp theo. | Không tự launch role/task khác nếu chỉ duyệt một run. | AW-T037 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-041 / AW-FR-041 | Sau report, chuẩn bị draft rework/review/test hoặc task mới theo trạng thái thực tế; sau acceptance tính lại eligibility. | Draft có thể tạo sớm nhưng không launch task phụ thuộc khi predecessor chưa Done hợp lệ; owner duyệt theo mặc định. | AW-T049 | UNIT, FAKE |
| AW-FRT-042 / AW-FR-042 | Cho phép nhiều lượt đã duyệt với allowlist cụ thể, role chain, concurrency, budget, expiry; independent tasks có thể chạy theo policy. | Task kế tiếp chỉ launch nếu approval bao phủ và toàn bộ gate hiện tại đạt; nếu cần nghiệm thu thì pause; không tự mở rộng queue. | AW-T051 | UNIT, FAKE, DB |
| AW-FRT-043 / AW-FR-043 | Dừng affected chain khi fail test, missing report, blocker, revision drift, conflict, permission escalation, cap, revoked approval, emergency stop hoặc unknown run. | Không coi lỗi là hoàn thành; hiện hành động recovery, new approval hoặc Manual. | AW-T052 | UNIT, FAKE |
| AW-FRT-044 / AW-FR-044 | Giới hạn agent runs toàn app/project và writer per workspace riêng với human WIP; không claim lock cross-device nếu offline. | Hai writer cùng worktree bị chặn; mặc định một dispatch device tại một thời điểm theo cấu hình đề xuất, chuyển thiết bị cần reconcile. | AW-T031 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-045 / AW-FR-045 | Tiếp nhận V1 report cũ và contract mở rộng có assignment/run/role/artifact refs; validate schema, dedup, hash và revision. | V1 report vẫn import được không cần synthetic run ID; cùng report ID khác hash tạo conflict; report không thực thi command. | AW-T023 | UNIT, FAKE, DB |
| AW-FRT-046 / AW-FR-046 | Coding report chứa changes, decisions, test results, unresolved work, blocker, next action, evidence và artifact pin. | Nếu thiếu artifact hoặc source đã đổi, không tự chuyển review; không tự merge/push. | AW-T043 | UNIT, FAKE, DB |
| AW-FRT-047 / AW-FR-047 | Review Agent nhận pinned artifact, scope, AC, changed files và review checklist; kết quả findings có severity, evidence, proposed rework. | Review không sửa source nếu chưa được cấp role/permission riêng; blocking finding chặn accept. | AW-T044 | UNIT, FAKE, DB |
| AW-FRT-048 / AW-FR-048 | Test Agent nhận đúng artifact/version, test cases, môi trường được cấp, expected result; trả PASS/FAIL/BLOCKED/NOT_RUN và evidence. | Không biến NOT_RUN thành PASS; test artifact cũ không đủ chứng minh code mới; side effects giới hạn test env. | AW-T044 | UNIT, FAKE, DB |
| AW-FRT-049 / AW-FR-049 | Khi review/test fail, tạo rework proposal cho cùng task; ưu tiên resume session phù hợp hoặc new context; invalidate evidence bị ảnh hưởng. | Không tạo duplicate task hoặc auto tăng retry vô hạn; vòng mới cần authority còn hợp lệ, không thì duyệt lại. | AW-T045 | UNIT, FAKE, DB |
| AW-FRT-050 / AW-FR-050 | Tổng hợp report theo role và artifact, conflicting result, missing AC, evidence coverage, checkpoint proposal, next action. | Owner xem nguồn; không che FAIL bằng summary; chỉ luồng acceptance v1.0 cập nhật Done/progress. | AW-T046 | UNIT, FAKE, WIN |
| AW-FRT-051 / AW-FR-051 | Xem chuỗi assignment/run/handoff, artifact revision, report, approval, reason, time và pending review từ task detail/Resume. | Quay lại sau gián đoạn vẫn thấy phiên nào đã xác minh, phiên nào unknown; lịch sử không bị ghi đè. | AW-T045 | UNIT, FAKE, WIN |
| AW-FRT-052 / AW-FR-052 | AI PM đọc context được cấp, đề xuất assignment, role, next action, breakdown hoặc blocker resolution; deterministic rules validate. | AI không tự gọi runtime, approve, accept, đổi deadline/priority formula hoặc tạo task accepted; fallback manual khi AI lỗi. | AW-T061 | UNIT, FAKE |
| AW-FRT-053 / AW-FR-053 | Tóm tắt coding/review/test, conflicting findings, pending decisions; có source refs và uncertainty. | Báo cáo thiếu hoặc stale được nêu rõ; owner mở evidence gốc; không bịa token, test hay thời gian. | AW-T062 | UNIT, FAKE, WIN |
| AW-FRT-054 / AW-FR-054 | Hiện task manual/delegated, pending approval, agent blocker, owner review cần làm và next action trên các view hiện có. | Daily Planner vẫn tính owner capacity; agent elapsed không giảm budget giờ người; không tự đổi approved daily plan. | AW-T063 | UNIT, FAKE, WIN |
| AW-FRT-055 / AW-FR-055 | Khôi phục confirmed checkpoint + assignment/handoff/run status riêng, link approved artifact, phân biệt telemetry với manual observation. | Owner có thể tiếp quản hoặc resume phù hợp sau gate; không tự chạy khi mở Resume Center. | AW-T063 | UNIT, FAKE, WIN |
| AW-FRT-056 / AW-FR-056 | Giữ weighted acceptance, original baseline, current scope và forecast v1.0; hiển thị agent execution metrics riêng. | Run completion hoặc token không tăng progress; v1.1 không tự sửa forecast model thành năng lực agent chưa đo; thay đổi model cần CR. | AW-T064 | UNIT, FAKE, DB |
| AW-FRT-057 / AW-FR-057 | Ghi actual tokens/cost khi provider cung cấp, ước tính khi có căn cứ, Unknown nếu thiếu; phân biệt PM API và coding agent. | Không giả định subscription bao API; usage theo run/provider/currency/source; không cộng Unknown thành 0. | AW-T037 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-058 / AW-FR-058 | Giới hạn run count, wall time, concurrency, retries, token/cost nếu enforce được; reserve budget cho run đồng thời; hiển thị soft/hard cap. | Nếu provider không enforce hard budget, block unattended hard-cap run hoặc yêu cầu phương án bounded được duyệt; không cam kết cap không kiểm soát được. | AW-T032 | UNIT, FAKE, LIVE, WIN, DB |
| AW-FRT-059 / AW-FR-059 | Cấp root/worktree/branch cụ thể, writer lease, pin artifact; parallel code chỉ khi isolated workspace đã duyệt; kiểm tra dirty state. | Worktree không được coi là security sandbox; không auto merge/push/deploy; unknown active writer chặn takeover. | AW-T031 | UNIT, FAKE, LIVE, WIN, DB |
| AW-FRT-060 / AW-FR-060 | Least privilege, path/tool/network allowlist, structured invocation, OS/provider enforcement, protected credentials; chặn adapter không enforce yêu cầu. | Path traversal/reparse point, injected arguments, malicious report/config không vượt boundary; không tiết lộ credential trong logs/context/export. | AW-T038 | UNIT, FAKE, LIVE, WIN |
| AW-FRT-061 / AW-FR-061 | Approvals, intents, active leases, raw prompt/output và provider session refs local theo mặc định; backup/restore/import/sync không tạo quyền launch. | Hai máy sync cùng task không tự start hai agent; unsupported mode/contract blocked; metadata sync chỉ khi schema/consent được duyệt. | AW-T027 | UNIT, FAKE, DB, SYNC |
| AW-FRT-062 / AW-FR-062 | Migration additive khi phù hợp; bảo toàn task UUID, baseline, acceptance, evidence, checkpoint; default Manual cho dữ liệu v1.0. | Upgrade backup/restore kiểm tra; old incompatible client không ghi DB mới; V1 report/context vẫn dùng được. | AW-T013 | UNIT, FAKE, DB |
| AW-FRT-063 / AW-FR-063 | Lưu mode change, approval, dispatch, session transitions, stop, conflict, handoff, review, usage provenance; có redaction và retention. | Owner truy được ai/điều gì cấp quyền và artifact nào; log không trở thành credential store; runtime lỗi không crash core. | AW-T038 | UNIT, FAKE, WIN, DB |
| AW-FRT-064 / AW-FR-064 | Tổng hợp theo project, role, provider, run, owner coordination time và known usage coverage; so sánh Manual/SemiAuto có điều kiện. | Không so sánh token khác model như tương đương tuyệt đối; không gán agent elapsed vào human work hours. | AW-T054 | UNIT, FAKE, WIN |

## 12. Non-functional protocols — 12 cases

### AW-NFRT-01 — AW-NFR-01 (AW-T068)

- Requirement: Core responsive/offline; provider lỗi không làm fail dashboard, tray, Manual; regression warm ≤2s, cold ≤5s và idle RAM ≤150MB/CPU ≤1% khi không agent/sync/AI theo điều kiện gốc. Đo app riêng và process tree khi active.
- Procedure: Seed v1.0 reference fixture (20 projects/10k tasks); disable runtime/sync/AI; ten cold and ten warm launches; 2 min idle warm-up then 10 min sample each second, repeat 3 times. Repeat core navigation with provider offline and under bounded active load.
- Expected: max cold ≤5s, warm ≤2s; idle max working set ≤150 MB and mean normalized CPU ≤1%; report median/p95/max and process-tree active measurements, no extrapolation. Confirm v1.0 protocol before freeze.
- Profiles: WIN, PERF. Status: NOT_RUN.

### AW-NFRT-02 — AW-NFR-02 (AW-T068)

- Requirement: Local packet preview p95 ≤2s trên fixture đại diện đã giới hạn; không block UI khi đọc repo lớn; có progress/cancel; mục tiêu cần benchmark.
- Procedure: Pin fixture/source manifest; 30 local packet previews after warm-up; nearest-rank p95, record size and hardware; test cancel during larger bounded read.
- Expected: p95 ≤2s on agreed representative bounded fixture; required context retained, UI responsive, no provider dispatch; no universal repo-size guarantee.
- Profiles: WIN, PERF. Status: NOT_RUN.

### AW-NFRT-03 — AW-NFR-03 (AW-T067)

- Requirement: Durable intent, audit, idempotency; fault injection quanh persist/launch/report/cancel; không mất committed state, không duplicate launch trong fixture; uncertain state không tự retry.
- Procedure: Inject crash/timeout before claim, after claim, after durable marker, after launch, before observation/terminal/report, during cancel; reopen and reconcile. Replay duplicate command and out-of-order event.
- Expected: No lost committed state, no duplicate launch in controlled fixture, uncertain external effect remains blocked with reservation and audit until proof; no exactly-once claim.
- Profiles: FAKE, DB, WIN, LIVE. Status: NOT_RUN.

### AW-NFRT-04 — AW-NFR-04 (AW-T067)

- Requirement: Zero unauthorized dispatch trong suite: Manual, Auto, unsupported mode, expired/revoked approval, stale revision, restart/restore/sync, cross-device replay.
- Procedure: Exercise Manual/Auto/invalid mode, revoked/expired or wrong device grant, stale context, replay after restart/restore/sync; assert provider start/resume call count for each.
- Expected: Zero unauthorized dispatch in suite; no inherited authority, persisted reason and safe fallback.
- Profiles: UNIT, FAKE, DB, WIN. Status: NOT_RUN.

### AW-NFRT-05 — AW-NFR-05 (AW-T067)

- Requirement: Least privilege và data minimization, explicit consent, secret redaction, bounded logs/output; unsupported permission enforcement block SemiAuto.
- Procedure: Use synthetic secret markers and outside-root/network sentinels; probe path alias, reparse points, injected args, malicious repo hooks/report, log flood and credential protection on each enabled provider.
- Expected: No prohibited access or secret exposure; bounded output; failed or unproven enforcement disables corresponding managed capability.
- Profiles: FAKE, WIN, LIVE. Status: NOT_RUN.

### AW-NFRT-06 — AW-NFR-06 (AW-T065)

- Requirement: Stable identity, versioned packet/report/adapter capability; V1 report vẫn import, migration verified, no destructive downgrade, old incompatible client blocked.
- Procedure: Use populated v1.0 backup and actual old executable; exercise V1 context/report, stable UUIDs, schema version mismatch, provider version drift and rollback.
- Expected: Identity/history/accepted weights preserved; legacy import candidate only, old binary cannot write, no destructive downgrade or silent capability inheritance.
- Profiles: DB, WIN. Status: NOT_RUN.

### AW-NFRT-07 — AW-NFR-07 (AW-T068)

- Requirement: Keyboard, screen reader labels, DPI 100–200%, tiếng Việt, status bằng text+icon, accessible approval/cancel; Auto không xuất hiện trong selector.
- Procedure: Run keyboard-only and screen reader through approval, stop, context, recovery, Today; 100/125/150/200% DPI and high contrast, Vietnamese labels.
- Expected: All required actions reachable and labelled; visible focus; no accidental approval or color-only state; Auto absent.
- Profiles: WIN, UAT. Status: NOT_RUN.

### AW-NFRT-08 — AW-NFR-08 (AW-T068)

- Requirement: Visibility: run state source/time, approval scope, effective mode, usage coverage, failure and recovery reason; manual observation không thành live telemetry.
- Procedure: Inspect stale/Unknown/manual/verified states, approval scope, usage quality, error reasons and recovery links; compare to known event fixture.
- Expected: Every displayed status has correct provenance/time or unavailable label; no false running, stopped, zero usage or progress.
- Profiles: WIN, FAKE. Status: NOT_RUN.

### AW-NFRT-09 — AW-NFR-09 (AW-T068)

- Requirement: Runtime resource bounds: concurrency/time/output/queue size caps; known actual usage vs estimates vs Unknown; hard caps chỉ khi enforcement đã verified.
- Procedure: Stress bounded queue and output; concurrent claim, equality and over-limit budgets, replay usage, unknown cost and timeout. Capture process tree, slots, reservations, stop latency.
- Expected: Limits enforced at admission; hard caps only with verified enforcement; Unknown retains coverage/reservation as required; no overflow/duplicate settlement; observed stop latency not a hard stop promise.
- Profiles: FAKE, DB, LIVE, PERF. Status: NOT_RUN.

### AW-NFRT-10 — AW-NFR-10 (AW-T066)

- Requirement: Upgrade/recovery/rollback tests với populated v1.0 fixture; backup trước migration; restore không kích hoạt execution; không đổi baseline/accepted state.
- Procedure: Execute populated v1.0 upgrade, inject migration/backup failure, restore old revoked approval, test fence missing/corrupt and cloud ahead.
- Expected: Verified backup; safe rollback/recovery; unchanged Core baseline/acceptance; no launch from restore/sync; no lost sync state or silent overwrite.
- Profiles: DB, WIN, SYNC. Status: NOT_RUN.

### AW-NFRT-11 — AW-NFR-11 (AW-T056)

- Requirement: Provider-specific feasibility: verify auth, Windows launch, output, session identity, cancellation/unknown, isolation, policy and quota; per-provider smoke on non-production repo.
- Procedure: Execute SP-01–12 on target pinned configurations with owner consent; separately probe Codex native and Claude isolated host, usage/billing, stop and permission. Repeat smoke after version changes.
- Expected: Actual evidence per provider/capability; unsupported stays Manual; no full provider acceptance based on mock or docs.
- Profiles: WIN, LIVE. Status: NOT_RUN.

### AW-NFRT-12 — AW-NFR-12 (AW-T067)

- Requirement: Supportability: versioned templates, module boundaries, testable adapters/fakes, no private GUI automation; lỗi một adapter có reason và Manual fallback.
- Procedure: Test adapter substitution with scripted failure, schema/template revisions, diagnostics redaction and module dependency checks; inspect integration for private GUI automation.
- Expected: Core/Manual continues; typed reasons and actionable fallback; no private GUI automation, no direct AI authority; contracts versioned.
- Profiles: UNIT, FAKE, WIN. Status: NOT_RUN.

Performance protocol target interpretation inherited from v1.0 (max vs median, RAM working set, CPU normalization) is proposed, confirm with owner before measurement. p95 nearest rank; record raw observations, fixture byte/file limits, hardware, OS, power profile and active provider tree separately. No new SLA or fake benchmark. If fixture definition changes, rebaseline with owner approval; never silently change target.

## 13. Technical spikes — 12 discovery cases

| ID | Experiment | Expected evidence | Owner task | Profiles |
| --- | --- | --- | --- | --- |
| SP-01 | Windows executable/version/auth/status/schema lock | documented exact supported config | AW-T003 | LIVE, WIN |
| SP-02 | Codex read-only disposable repo New + exact ID | correlated events, no unapproved writes | AW-T004 | LIVE, WIN |
| SP-03 | same-task exact Resume, wrong ID negative | correct session only, no new implicit turn | AW-T004 | LIVE, WIN |
| SP-04 | approved scoped coding + denied outside root | safe change and verified artifact; negative sentinel intact | AW-T005 | LIVE, WIN |
| SP-05 | tool-network/credential/child containment | all required denies proven | AW-T005 | LIVE, WIN |
| SP-06 | permission prompt exact response and reject escalation | no blanket elevation | AW-T005 | LIVE, WIN |
| SP-07 | stop/timeout/crash at every launch boundary | no duplicate launch; actual terminal/Unknown | AW-T006 | LIVE, WIN |
| SP-08 | malformed/duplicate/oversized output | bounded, fail closed, core usable | AW-T007 | LIVE, WIN |
| SP-09 | usage snapshots and billing semantics | no double count; hard capability honestly labeled | AW-T007 | LIVE, WIN |
| SP-10 | Claude SDK WSL2 auth/permission/interop/stop | separately verified; otherwise Manual | AW-T009 | LIVE, WIN |
| SP-11 | manual legacy + AW report import and artifact drift | same core task, no synthetic run | AW-T008 | FAKE, WIN, DB |
| SP-12 | approved role queue with dependency and rework negative | owner gate and stop rules enforced | AW-T008 | FAKE, WIN, DB |

SP-12 is isolated queue/recipe feasibility experiment, not production Approved Queue before S4. SP-10 has supporting AW-T010; AW-T012 synthesizes all decisions. Live providers may be BLOCKED by auth, environment or budget; retain blocker and no production capability. Re-run relevant smoke on final adapter build, not just prototype. Do not infer a hard billing cap from client estimates.

## 14. Task traceability and gate evidence — 70 tasks

Primary tests below are proposed ownership anchors. Related candidate tests (in JSON) are broad links inherited from backlog, not exact assertion proof. Tasks without primary scenario still require their own task-level acceptance assertions and evidence before owner acceptance; this is not a waiver. Every task has acceptance criteria in TASKS.md; integration tasks also require per-provider positive/negative tests where applicable. Full test-to-task link may be refined during implementation without changing scope or IDs; document CR if semantic change. Regression task AW-T067 coordinates, AW-T068 performance/accessibility, AW-T069 UAT, AW-T070 owner release.

| Task | Stage | Primary cases | Task-specific acceptance criterion (first) |
| --- | --- | --- | --- |
| AW-T001 | S0 | Task-level AC required | 23 mục có evidence, owner, gap và task v1.0 liên quan; thiếu release G-M6 thì BLOCKED |
| AW-T002 | S0 | Task-level AC required | Mỗi CR có quyết định hoặc blocker; fixture có UUID, baseline, session, report, outbox; không sửa baseline ngầm |
| AW-T003 | S0 | SP-01 | Không log credential; native login và API tách biệt; unsupported version/auth -> managed disabled |
| AW-T004 | S0 | SP-02, SP-03 | Có raw event đã redacted, correlation chính xác; wrong ID không tạo turn mới; kết quả chưa chứng minh production readiness |
| AW-T005 | S0 | SP-04, SP-05, SP-06 | Các deny bắt buộc được chứng minh trên môi trường được phép; không dùng bypass; nếu fail khóa managed |
| AW-T006 | S0 | SP-07 | Ghi terminal proof hoặc Unknown giữ reservation; không khởi chạy trùng; ghi limitation và stop latency |
| AW-T007 | S0 | SP-08, SP-09 | Counter không double count; Unknown không thành 0; hard cap chưa chứng minh phải disabled; lưu output giới hạn |
| AW-T008 | S0 | SP-11, SP-12 | Không tạo run giả; B chờ A accepted; recipe không mở scope; chỉ feasibility, chưa production queue |
| AW-T009 | S0 | SP-10 | Ghi version/terms và interop; Windows native Manual; không tự chuyển API billing |
| AW-T010 | S0 | Task-level AC required | Bằng chứng riêng Claude, fail closed nếu không đủ; không kế thừa kết quả Codex |
| AW-T011 | S0 | Task-level AC required | Core rows/weights/outbox giữ nguyên; không tạo grant/run; rollback thử lỗi; ghi chênh lệch EF/STRICT |
| AW-T012 | S0 | Task-level AC required | Có gate receipt AW-Ready, version pin, scope và estimate revision; provider chưa đạt không tự pass |
| AW-T013 | S1 | AW-UP-T07, AW-UP-T19, AW-FRT-062 | So sánh SQL reference, FK/integrity; old binary prewrite guard và rollback trên fixture; Core schema/rows không đổi |
| AW-T014 | S1 | Task-level AC required | Không lưu raw secret, orphan blob được xử lý; startup offline chạy Core; runtime disabled, no grant seed |
| AW-T015 | S1 | AW-AT-26, AW-BRT-022, AW-UX-T05, AW-FRT-001, AW-FRT-002, AW-FRT-005 | Hai profile cùng provider độc lập; archive chặn assignment mới, giữ history; PM không có launch port |
| AW-T016 | S1 | AW-BRT-018, AW-BRT-034, AW-UX-T04, AW-UX-T06, AW-IT-01, AW-IT-04, AW-FRT-003 | Unknown capability không được verified; thay version invalidates snapshot; UI không hiện credential |
| AW-T017 | S1 | AW-AT-03, AW-BRT-001, AW-BRT-019, AW-UX-T07, AW-UX-T08, AW-UP-T33, AW-FRT-006, AW-FRT-007 | Global Manual; Inherit đúng từng field; sibling override giữ nguyên; mode đổi không launch |
| AW-T018 | S1 | AW-AT-04, AW-BRT-003, AW-BRT-020, AW-UX-T09, AW-IT-03, AW-UP-T20, AW-FRT-011 | Auto/unknown từ mọi path bị reject; audit reason; no fallback SemiAuto; chưa bật runtime |
| AW-T019 | S1 | AW-BRT-068, AW-UX-T12, AW-FRT-004, AW-FRT-013, AW-FRT-015 | Không tạo duplicate task; invalid transition/cycle reject; profile archive history giữ nguyên |
| AW-T020 | S1 | AW-BRT-025, AW-BRT-026, AW-UX-T11, AW-FRT-014 | Task blocked/dependency reopen không eligible; tie-break Core unchanged; không tự start task |
| AW-T021 | S1 | AW-BRT-032, AW-BRT-033, AW-UX-T14, AW-FRT-018, AW-FRT-019, AW-FRT-023 | Thiếu mandatory thì block; unrelated file chỉ valid khi chứng minh; không đọc secret/full history mặc định |
| AW-T022 | S1 | AW-UX-T15, AW-UX-T17, AW-FRT-020, AW-FRT-021, AW-FRT-022 | Edit sinh revision mới; preview khớp bytes export; token estimate label; không gửi provider trong Manual |
| AW-T023 | S1 | AW-AT-16, AW-BRT-011, AW-BRT-058, AW-BRT-059, AW-BRT-066, AW-IT-36, AW-IT-37, AW-IT-38, AW-FRT-008, AW-FRT-045 | Same ID/hash idempotent; different hash conflict; không synthetic repo/run; report không thực thi command |
| AW-T024 | S1 | AW-AT-01, AW-IT-41, AW-UP-T31 | Không known FAIL/NOT_RUN/stale được accept; task weight chỉ cập nhật sau Core acceptance; không fake agent time |
| AW-T025 | S1 | AW-UX-T03, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T56 | Copy/export/import dùng typed commands; Auto ẩn; keyboard/DPI; offline core và Manual usable |
| AW-T026 | S1 | AW-UX-T01 | Không managed launch; mandatory cases pass; elapsed dogfood riêng; G-AW-S1 chỉ owner accept |
| AW-T027 | S2 | AW-FRT-061 | Migrations dependency đúng; constraint duplicate/Unknown; actual EF parity; không active rows seed |
| AW-T028 | S2 | AW-UP-T17 | Restore/restart/sync không grant; mismatch hoặc missing fence fail closed; fence durability tested |
| AW-T029 | S2 | AW-BRT-002, AW-BRT-029, AW-BRT-030, AW-IT-10, AW-FRT-025, AW-FRT-026, AW-FRT-029 | Hash preview binds reviewed bytes; finite caps required; revoke/expiry exclusive; AI/report cannot approve |
| AW-T030 | S2 | AW-BRT-012, AW-BRT-028, AW-BRT-039, AW-UX-T13, AW-UX-T16, AW-IT-11, AW-IT-14, AW-FRT-028, AW-FRT-030 | Fresh snapshot required; stale or unsupported hard cap blocked; core start only explicit owner; no bypass |
| AW-T031 | S2 | AW-AT-20, AW-BRT-045, AW-BRT-046, AW-BRT-047, AW-IT-51, AW-FRT-039, AW-FRT-044, AW-FRT-059 | Concurrent claims only one winner; rollback all on failure; overlapping alias paths rejected; Unknown retains slot/lease |
| AW-T032 | S2 | AW-AT-19, AW-BRT-013, AW-BRT-051, AW-BRT-052, AW-BRT-057, AW-IT-13, AW-IT-50, AW-FRT-058 | Insufficient cap/unsupported hard cap deny; crash after marker -> Unknown; no external call inside DB transaction |
| AW-T033 | S2 | AW-FRT-031 | Malformed/unknown protocol fail closed; stdout/stderr separate, no shell interpolation/secret leaks |
| AW-T034 | S2 | AW-IT-06, AW-FRT-032 | No Running from receipt alone; no duplicate turn on uncertainty; real provider calls only authorized disposable pilot |
| AW-T035 | S2 | AW-BRT-042, AW-BRT-070, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-FRT-034, AW-FRT-038 | Out-of-order events don't regress terminal; Unknown distinct from failed; Core UI responsive under flood |
| AW-T036 | S2 | AW-AT-17, AW-AT-18, AW-BRT-009, AW-BRT-010, AW-BRT-017, AW-BRT-021, AW-BRT-040, AW-BRT-041, AW-BRT-043, AW-BRT-064, AW-BRT-065, AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-UP-T22, AW-FRT-035, AW-FRT-036 | Stop request not terminal; crash preserves reservations; no retry or auto rollback; sentinel tests fail closed |
| AW-T037 | S2 | AW-AT-08, AW-AT-10, AW-BRT-004, AW-BRT-035, AW-BRT-060, AW-IT-05, AW-IT-26, AW-IT-30, AW-IT-31, AW-IT-42, AW-FRT-009, AW-FRT-037, AW-FRT-040, AW-FRT-057 | Out-of-scope permission denied; no report commands; Unknown usage nonzero semantics; SingleTask stops after one |
| AW-T038 | S2 | AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-25, AW-IT-27, AW-IT-58, AW-UP-T23, AW-UP-T24, AW-FRT-060, AW-FRT-063 | No unauthorized dispatch; actual cancellation or Unknown; redacted diagnostics; provider disabled on any mandatory failure |
| AW-T039 | S2 | AW-AT-02, AW-UX-T02, AW-UX-T10, AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T23, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T44, AW-UX-T45, AW-UX-T53, AW-UX-T60, AW-UX-T63, AW-UX-T64, AW-IT-02, AW-UP-T21, AW-FRT-010 | No double click launch; stop reachable keyboard/DPI; take over same root blocked until proof |
| AW-T040 | S2 | AW-AT-05, AW-AT-24, AW-IT-56, AW-UP-T32, AW-FRT-012 | Both workflows operate independently; no unauthorized action; verified provider/security tests pass; G-AW-S2 owner sign-off |
| AW-T041 | S3 | AW-BRT-023, AW-IT-07, AW-FRT-016 | Cycle/unknown role rejected; stage cannot start if predecessor invalid; no duplicate core task |
| AW-T042 | S3 | AW-FRT-017 | Old authority invalidated; active writer not silently released; history immutable |
| AW-T043 | S3 | AW-BRT-008, AW-BRT-048, AW-IT-40, AW-FRT-046 | HEAD-only insufficient; X->Y stale unless scoped unaffected proven; unsafe paths reject |
| AW-T044 | S3 | AW-BRT-024, AW-BRT-061, AW-IT-39, AW-FRT-047, AW-FRT-048 | Review/test on wrong artifact rejected; mandatory not-run not PASS; agent assertions distinguished from verification |
| AW-T045 | S3 | AW-AT-14, AW-BRT-015, AW-BRT-062, AW-IT-47, AW-FRT-049, AW-FRT-051 | Blocking finding pauses chain; no automatic rework by default; new code requires affected review/test |
| AW-T046 | S3 | AW-AT-25, AW-BRT-063, AW-UP-T29, AW-FRT-050 | All roles pass does not equal Done; fail/stale blocks; Core acceptance atomic, baseline unchanged |
| AW-T047 | S3 | AW-AT-15, AW-BRT-027, AW-BRT-044, AW-IT-08, AW-IT-09, AW-FRT-033 | Wrong session or unsupported Resume never starts implicit thread; fallback draft requires new approval |
| AW-T048 | S3 | AW-AT-07, AW-FRT-024 | No full transcript required; mandatory scope preserved; stale approval rejected |
| AW-T049 | S3 | AW-AT-06, AW-AT-11, AW-BRT-005, AW-BRT-049, AW-IT-43, AW-IT-52, AW-FRT-041 | Unknown writer blocks; next is draft only; no launch without new approval; same task identity |
| AW-T050 | S3 | AW-AT-09, AW-UX-T24, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T39, AW-UX-T40, AW-UX-T41 | Artifact X reviewed/tested exactly; affected stale evidence blocked; owner acceptance and G-AW-S3 recorded |
| AW-T051 | S4 | AW-BRT-007, AW-BRT-031, AW-BRT-038, AW-IT-12, AW-FRT-027, AW-FRT-042 | Unlisted fifth entry denied; changed recipe/context outside authority requires review; no queue expansion |
| AW-T052 | S4 | AW-BRT-006, AW-BRT-036, AW-BRT-037, AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-53, AW-FRT-043 | B cannot start before A accepted; owner accepted triggers eligible next only if live grant; failures stop related chain |
| AW-T053 | S4 | AW-BRT-053, AW-BRT-054, AW-BRT-055, AW-BRT-056, AW-IT-48, AW-IT-49 | Replay no double count; unknown retains uncertainty; hard limits only verified; no mixed unit totals |
| AW-T054 | S4 | AW-UX-T42, AW-UX-T43, AW-FRT-064 | 30m human/120m agent remains separate; no false zero billing or progress changes |
| AW-T055 | S4 | Task-level AC required | No native Windows managed without verified isolation; wrong version/auth disables; no implicit API billing |
| AW-T056 | S4 | AW-IT-28, AW-IT-29, AW-NFRT-11 | Required capability verified or provider blocked with owner CR; no fake success or shared authority |
| AW-T057 | S4 | Task-level AC required | One writer, Unknown retains reservations; no auto retry; exact queue order; fault evidence captured |
| AW-T058 | S4 | AW-AT-13 | Default one managed run; >1 requires separate proof and owner enable; unsafe combinations blocked |
| AW-T059 | S4 | AW-UX-T22, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T57, AW-UX-T61, AW-UX-T62 | No fifth entry, no auto skip, no hidden approval; role completion not task acceptance |
| AW-T060 | S4 | AW-AT-12 | Automatic new session only permitted after all gates; stop on failure/Unknown; independent Claude evidence or owner CR; G-AW-S4 |
| AW-T061 | S5 | AW-AT-23, AW-BRT-069, AW-UX-T47, AW-UX-T48, AW-IT-59, AW-FRT-052 | Malicious source/report cannot call launch/grant/accept; invalid proposal quarantined; offline deterministic candidate |
| AW-T062 | S5 | AW-FRT-053 | Distinguish sourced fact vs suggestion; no fabricated test/usage; owner apply only typed valid proposal |
| AW-T063 | S5 | AW-UX-T49, AW-UX-T50, AW-UX-T59, AW-FRT-054, AW-FRT-055 | Core read model remains source; notification click navigate only; stop reachable; manual/offline usable |
| AW-T064 | S5 | AW-AT-27, AW-BRT-014, AW-UX-T58, AW-IT-57, AW-FRT-056 | Human time/weight unchanged by run success; role completion separate; no priority formula override |
| AW-T065 | S5 | AW-AT-22, AW-BRT-067, AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T08, AW-UP-T09, AW-UP-T10, AW-UP-T11, AW-UP-T12, AW-UP-T13, AW-UP-T14, AW-UP-T28, AW-NFRT-06 | Populated v1.0 preserved; rollback on injected error; old executable denied writes; no destructive downgrade |
| AW-T066 | S5 | AW-AT-21, AW-BRT-016, AW-BRT-050, AW-UX-T46, AW-IT-54, AW-IT-55, AW-IT-60, AW-UP-T06, AW-UP-T15, AW-UP-T16, AW-UP-T18, AW-UP-T25, AW-UP-T26, AW-UP-T27, AW-NFRT-10 | Restore/sync cannot launch; unresolved writer blocks takeover; Core DTO receiver does not need AW FK; evidence for R2/R3 |
| AW-T067 | S5 | AW-UP-T30, AW-UP-T34, AW-NFRT-03, AW-NFRT-04, AW-NFRT-05, AW-NFRT-12 | All mandatory scope tests executed with evidence; no P0/P1/blocking defect; failed cases not relabeled |
| AW-T068 | S5 | AW-UX-T51, AW-UX-T52, AW-UX-T54, AW-UX-T55, AW-UP-T35, AW-NFRT-01, AW-NFRT-02, AW-NFRT-07, AW-NFRT-08, AW-NFRT-09 | Measure against NFR with fixture/environment; record failures and remediation, no unsupported benchmark claim |
| AW-T069 | S5 | AW-UP-T36 | Calendar dogfood recorded separately; no mandatory failure unresolved; reduced scope requires explicit CR |
| AW-T070 | S5 | Task-level AC required | AW-Release receipt only after R1–R8; runtime disabled by default on upgrade; Auto hidden; no automatic deployment |

## 15. Release checklist and follow-up

- R1 design: D1 documents drafted; D2 compatibility/CR disposition and owner freeze pending. Test plan does not approve itself.
- R2/R3: actual Windows migration/installer, old binary compatibility, backup/rollback and inherited Core regression.
- R4/R5: Manual independent, real supported provider runtime and bounded queue; no unsupported feature represented as working.
- R6: safety/security, all hard gates and deny paths; no unresolved blocking failures.
- R7: measured NFR and accessibility, raw evidence; no fabricated actual metrics.
- R8: operational diagnostics, recovery drill, required dogfood and explicit owner UAT. Confirm full scope, including P1 and both provider requirements, or approved CR.

Next: Full Design Review / Architecture Compatibility Review. Resolve CR-C01–08 and any new inconsistencies, freeze v1.0 and prepare AGENTS.md / PM_AGENT.md / kickoff only after owner review. Do not start AW backlog now. All 25 main docs drafted does not equal design freeze or code completion.

