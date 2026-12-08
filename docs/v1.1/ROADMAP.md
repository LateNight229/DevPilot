# PROJECT OS — Development Roadmap v1.1

**Version:** 1.0 Draft | **Status:** proposed, NOT_STARTED | **Planning date:** 08/12/2026 | **Owner:** Phạm Quốc Tiến

**Scope:** Human-in-the-loop Agent Workspace; roadmap delta only. `docs/v1.0/ROADMAP.md` remains active until full v1.0 acceptance or explicitly approved rebaseline. All estimates below are new v1.1 work, not re-estimates of T001–T078.
## 1. Authority and prerequisite

Nine v1.1 design inputs, three shared design docs and original v1.0 design are normative. PRD defines scope; Business Rules define gates; ERD defines constraints; Architecture defines ports/transactions; Integration defines wire formats; Upgrade Plan defines compatibility and release. A conflict requires a decision record, not silent interpretation. D1 after 12 drafts; D2 compatibility review and CR disposition before K0/T001. Default G-M6 accepted before v1.1 S0. S0 is explicitly authorized disposable discovery, not production Agent execution; AW-Ready after S0, before S1. G-M4/M5 alternative is only by explicit owner rebaseline, no silent M6 deferral.

Auto remains hidden and rejected; no autonomous acceptance, scope change, push/merge/deploy, private GUI automation, distributed authority, RAG or cloud runtime. Manual works independently. SemiAuto is owner-approved, bounded, and provider-capability gated; queue membership does not waive acceptance. Keep all v1.0 scope and estimates unchanged pending approved CR. No future code during v1.0.
## 2. Estimate assumptions

One developer/owner using AI coding assistance. Hours are net human focused engineering effort including design refinement, implementation, AI supervision/review, local/Windows verification, defects within normal scope, and documentation; not Agent runtime, elapsed provider waits, API charges, external outages, general study or unrelated projects. Estimates are engineering judgment without actual velocity; Low/Base/High are not statistical quantiles. Low assumes clean integration; high assumes difficult provider/OS and migration issues, not unlimited vendor failure. Full scope includes implementing and independently validating Claude as well as Codex; provider inability is a scope decision, not an automatic pass. Re-estimate at AW-Ready, S1 and S2 using recorded actual hours and unresolved risk. No firm dates; capacity is net hours exclusively for PROJECT OS. Dogfood calendar periods are separate from engineering effort; owner observation/review effort is included, elapsed waiting is not.
## 3. Milestones and estimate

| Milestone | Release label | Low h | Base h | High h | Base cumulative h | Gate | Outcome |
|---|---|---:|---:|---:|---:|---|---|
| S0 — Compatibility & Technical Spike | 1.1-discovery | 42 | 70 | 128 | 70 | AW-Ready | Evidence & approved backlog; no real production run |
| S1 — Manual Agent Workspace | 1.1-alpha-manual | 55 | 89 | 150 | 159 | G-AW-S1 | Manual usable independently; no managed runtime |
| S2 — Managed Single Dispatch | 1.1-alpha-managed | 72 | 116 | 204 | 275 | G-AW-S2 | One verified Codex managed run; safe mixed mode |
| S3 — Role Chain & Handoff | 1.1-beta-handoff | 44 | 68 | 118 | 343 | G-AW-S3 | Role sessions, exact Resume, takeover, Auto Prepare Next draft |
| S4 — Approved Queue & Budget | 1.1-beta-queue | 52 | 86 | 154 | 429 | G-AW-S4 | Bounded automatic dispatch; verified provider(s); optional multi-run |
| S5 — Full Integration & Release | 1.1 | 48 | 82 | 144 | 511 | AW-Release | Integrated PM, regression, upgrade, UAT and signed release |
| **Total v1.1** | | **313** | **511** | **898** | **511** | | |

Reserve = ceil(25% × 511) = 128h; planning envelope = **639h**. 25% is proposed for release-level unknown/rework, not hidden feature scope or a second daily buffer. Do not count reserve as scope leaves or earned progress. High scenario 898h does not add reserve again. Scope CRs and external wait require replanning rather than charging reserve without approval.

Original v1.0: 200/310/484h, 62h reserve, 372h envelope. Combined unchanged-base design: 513/821/1382h; envelope 1011h, excluding any approved future CR. Existing documents do not establish actual work completed.
## 4. Dependency, critical path and scheduling

```mermaid
flowchart LR
 D2[Design freeze v1.0] --> K0[T001 to T078]
 K0 --> M6[G-M6 accepted]
 M6 --> S0[S0 disposable spike]
 S0 --> AR[AW-Ready decision]
 AR --> S1[S1 Manual]
 S1 --> S2[S2 Single dispatch]
 S2 --> S3[S3 Role handoff]
 S3 --> S4[S4 Bounded queue]
 S4 --> S5[S5 Release]
 S0 -. provider unsafe .-> F[Manual only / owner CR]
 F -. revised scope or remediation .-> AR
```

All stage gates are mandatory for default release; all work packages in predecessor stage converge at its final gate. Work-package dependency edges are technical prerequisites plus release sequencing, not permission to run work in parallel with one owner. No real provider launch until S2 safety gates and explicit approval. Disposable S0 smoke/negative testing is bounded by owner permission and spend.

Base WP DAG CPM = **427h** with unconstrained engineering resources, zero gate/soak/calendar wait. One calculated longest path: `WP-AW-00-01 → WP-AW-00-02 → WP-AW-00-03 → WP-AW-00-06 → WP-AW-01-01 → WP-AW-01-02 → WP-AW-01-04 → WP-AW-01-05 → WP-AW-01-06 → WP-AW-01-07 → WP-AW-02-01 → WP-AW-02-02 → WP-AW-02-03 → WP-AW-02-04 → WP-AW-02-05 → WP-AW-02-06 → WP-AW-02-07 → WP-AW-03-01 → WP-AW-03-02 → WP-AW-03-03 → WP-AW-03-05 → WP-AW-04-01 → WP-AW-04-02 → WP-AW-04-04 → WP-AW-04-05 → WP-AW-05-02 → WP-AW-05-03 → WP-AW-05-04 → WP-AW-05-05`. Zero-float WPs: WP-AW-00-01, WP-AW-00-02, WP-AW-00-03, WP-AW-00-05, WP-AW-00-06, WP-AW-01-01, WP-AW-01-02, WP-AW-01-04, WP-AW-01-05, WP-AW-01-06, WP-AW-01-07, WP-AW-02-01, WP-AW-02-02, WP-AW-02-03, WP-AW-02-04, WP-AW-02-05, WP-AW-02-06, WP-AW-02-07, WP-AW-03-01, WP-AW-03-02, WP-AW-03-03, WP-AW-03-05, WP-AW-04-01, WP-AW-04-02, WP-AW-04-04, WP-AW-04-05, WP-AW-05-02, WP-AW-05-03, WP-AW-05-04, WP-AW-05-05. This is not the one-developer duration; resource-leveled sequential effort is 511h plus reserve and waiting. Exact task-level CPM must be recalculated in TASKS.md, then calendarized after capacity approval.

| WP | ES | EF | LS | LF | Float (h) |
|---|---:|---:|---:|---:|---:|
| WP-AW-00-01 | 0 | 12 | 0 | 12 | 0 |
| WP-AW-00-02 | 12 | 22 | 12 | 22 | 0 |
| WP-AW-00-03 | 22 | 36 | 22 | 36 | 0 |
| WP-AW-00-04 | 22 | 32 | 26 | 36 | 4 |
| WP-AW-00-05 | 22 | 36 | 22 | 36 | 0 |
| WP-AW-00-06 | 36 | 46 | 36 | 46 | 0 |
| WP-AW-01-01 | 46 | 62 | 46 | 62 | 0 |
| WP-AW-01-02 | 62 | 73 | 62 | 73 | 0 |
| WP-AW-01-03 | 62 | 72 | 63 | 73 | 1 |
| WP-AW-01-04 | 73 | 86 | 73 | 86 | 0 |
| WP-AW-01-05 | 86 | 102 | 86 | 102 | 0 |
| WP-AW-01-06 | 102 | 115 | 102 | 115 | 0 |
| WP-AW-01-07 | 115 | 125 | 115 | 125 | 0 |
| WP-AW-02-01 | 125 | 141 | 125 | 141 | 0 |
| WP-AW-02-02 | 141 | 157 | 141 | 157 | 0 |
| WP-AW-02-03 | 157 | 173 | 157 | 173 | 0 |
| WP-AW-02-04 | 173 | 193 | 173 | 193 | 0 |
| WP-AW-02-05 | 193 | 213 | 193 | 213 | 0 |
| WP-AW-02-06 | 213 | 229 | 213 | 229 | 0 |
| WP-AW-02-07 | 229 | 241 | 229 | 241 | 0 |
| WP-AW-03-01 | 241 | 253 | 241 | 253 | 0 |
| WP-AW-03-02 | 253 | 269 | 253 | 269 | 0 |
| WP-AW-03-03 | 269 | 285 | 269 | 285 | 0 |
| WP-AW-03-04 | 269 | 281 | 273 | 285 | 4 |
| WP-AW-03-05 | 285 | 297 | 285 | 297 | 0 |
| WP-AW-04-01 | 297 | 317 | 297 | 317 | 0 |
| WP-AW-04-02 | 317 | 331 | 317 | 331 | 0 |
| WP-AW-04-03 | 297 | 321 | 307 | 331 | 10 |
| WP-AW-04-04 | 331 | 347 | 331 | 347 | 0 |
| WP-AW-04-05 | 347 | 359 | 347 | 359 | 0 |
| WP-AW-05-01 | 359 | 373 | 377 | 391 | 18 |
| WP-AW-05-02 | 359 | 373 | 359 | 373 | 0 |
| WP-AW-05-03 | 373 | 391 | 373 | 391 | 0 |
| WP-AW-05-04 | 391 | 415 | 391 | 415 | 0 |
| WP-AW-05-05 | 415 | 427 | 415 | 427 | 0 |
## 5. Work packages and release evidence

WP is planning parent only; use AW-Txxx stable display identifiers in TASKS.md, UUID as identity. Do not import WP as an earned leaf alongside its task children. Each package includes code/tests/review/docs; later task split must conserve base estimate or record a change. Primary FR mappings below indicate ownership, not exclusive responsibility; cross-cutting guards must be implemented before first affected operation. No package is complete until acceptance evidence exists. Each stage gate requires build/version, source SHA, applicable test results, actual hours, defects/limitations, updated checkpoint and owner acceptance.

### 5.1 S0 — Compatibility & Technical Spike

**Gate:** AW-Ready | **Effort:** 42/70/128h | **Outcome:** Evidence & approved backlog; no real production run

| WP | Work package | L/B/H (h) | Prerequisites | Primary FR | Deliverable/evidence |
|---|---|---:|---|---|---|
| WP-AW-00-01 | Actual v1.0 compatibility and CR disposition | 8/12/20 | G-M6 + S0 consent | Cross-cutting / gate | Compare accepted binary/schema/ports, C01–C23 and CR-C01–08; baseline disposition and representative backup fixture. |
| WP-AW-00-02 | Provider/auth protocol spike | 6/10/18 | WP-AW-00-01 | Cross-cutting / gate | SP-01/02/03: pinned Codex protocol/version, auth route and exact session identity; disposable repo only. |
| WP-AW-00-03 | Windows isolation and authority spike | 8/14/26 | WP-AW-00-02 | Cross-cutting / gate | SP-04/05/06/07: sentinel deny, child/process stop, fence durability, permission and uncertainty evidence. |
| WP-AW-00-04 | Contract, artifact and usage spike | 6/10/18 | WP-AW-00-02 | Cross-cutting / gate | SP-08/09/11/12: malformed events, usage semantics, manual/legacy mapping, recipe and queue feasibility prototype. |
| WP-AW-00-05 | Claude isolated-host feasibility | 8/14/28 | WP-AW-00-02 | Cross-cutting / gate | SP-10: isolated WSL2/host bridge, auth/terms, permission and stop feasibility; document unsupported modes. |
| WP-AW-00-06 | AW-Ready decision and migration rehearsal | 6/10/18 | WP-AW-00-03, WP-AW-00-04, WP-AW-00-05 | Cross-cutting / gate | Rehearse migration on actual v1.0 fixture, establish provider scope, revise estimates and approve production backlog; no managed runtime authority. |

**Exit gate:** AW-Ready: reconcile actual v1.0 source/schema, CRs and reference contracts; 12 spike dispositions with evidence or explicit blocked status; actual representative migration rehearsal; validate provider auth/terms and minimal safety feasibility. If no safe candidate, no production SemiAuto; owner chooses stop, remediate, or reduced-scope revision. Spike results do not certify production adapter. No runtime grant seeded.

### 5.2 S1 — Manual Agent Workspace

**Gate:** G-AW-S1 | **Effort:** 55/89/150h | **Outcome:** Manual usable independently; no managed runtime

| WP | Work package | L/B/H (h) | Prerequisites | Primary FR | Deliverable/evidence |
|---|---|---:|---|---|---|
| WP-AW-01-01 | AW persistence, schema gate, feature flags | 10/16/26 | WP-AW-00-06 | AW-FR-062 | DB-A/B ordered migrations, actual EF parity, old binary guard, Core data and protected storage preserved; runtime disabled. |
| WP-AW-01-02 | Profiles, provider registry and role templates | 7/11/18 | WP-AW-01-01 | AW-FR-001, AW-FR-002, AW-FR-003, AW-FR-005 | Versioned profile and capability metadata; archive history, credential refs, no execution. |
| WP-AW-01-03 | Mode policy, inheritance and Auto denial | 6/10/16 | WP-AW-01-01 | AW-FR-006, AW-FR-007, AW-FR-011 | Manual default; project/task overrides and invalid values blocked at application boundary. |
| WP-AW-01-04 | Assignments and deterministic eligibility | 8/13/22 | WP-AW-01-02, WP-AW-01-03 | AW-FR-004, AW-FR-013, AW-FR-014, AW-FR-015 | Stable task UUID; one task/acceptance; lifecycle, WIP/dependency and priority checks; single-stage manual chain. |
| WP-AW-01-05 | Context, prompt studio and artifact inputs | 10/16/28 | WP-AW-01-04 | AW-FR-018, AW-FR-019, AW-FR-020, AW-FR-021, AW-FR-022, AW-FR-023 | Required context, pinned sources, immutable revision/hash, redaction, role templates, preview and export; token estimate labeled. |
| WP-AW-01-06 | Manual report and owner workflow | 8/13/22 | WP-AW-01-05 | AW-FR-008, AW-FR-045 | V1/AW report mapping, dedup/quarantine, standalone manual observation, Core evidence/acceptance; no synthetic run. |
| WP-AW-01-07 | Manual UI and dogfood gate | 6/10/18 | WP-AW-01-06 | Cross-cutting / gate | AW-UI-01–05/10/11 manual slices; existing task/Resume/Inbox routes; offline usability and three-workday dogfood evidence. |

**Exit gate:** G-AW-S1: populated upgrade fixture preserved, old-binary reject evidence, Manual default/inheritance and Auto rejection, role-specific packet and legacy/AW report import, owner acceptance, no calls to Start/Resume including stale approval/restore; three actual workdays on own projects with checkpoint/report. All runtime gates disabled. Core offline usable.

### 5.3 S2 — Managed Single Dispatch

**Gate:** G-AW-S2 | **Effort:** 72/116/204h | **Outcome:** One verified Codex managed run; safe mixed mode

| WP | Work package | L/B/H (h) | Prerequisites | Primary FR | Deliverable/evidence |
|---|---|---:|---|---|---|
| WP-AW-02-01 | Runtime persistence and local authority | 10/16/28 | WP-AW-01-07 | AW-FR-061 | DB-C/D minimum FK-ordered runtime tables, designated device and durable external fence, epoch, audit and disabled recovery latch. |
| WP-AW-02-02 | Approval and dispatch eligibility | 10/16/28 | WP-AW-02-01 | AW-FR-025, AW-FR-026, AW-FR-028, AW-FR-029, AW-FR-030 | Typed owner grant, exact packet/scope hashes, generation and final gate; no AI authority or stale launch. |
| WP-AW-02-03 | Atomic claim, lease and minimum budget guard | 10/16/28 | WP-AW-02-02 | AW-FR-039, AW-FR-044, AW-FR-058, AW-FR-059 | Single intent, writer root checks, slot + budget reservation, durable launch marker; runtime caps and hard-cap deny before first live run. |
| WP-AW-02-04 | Codex managed adapter and host bridge | 12/20/36 | WP-AW-02-03 | AW-FR-031, AW-FR-032 | Version-pinned App Server, validated stdio requests, new thread/turn, event parsing, no GUI automation, safe auth routing. |
| WP-AW-02-05 | Observe, stop, reconcile and runtime isolation | 12/20/36 | WP-AW-02-04 | AW-FR-034, AW-FR-035, AW-FR-036, AW-FR-038 | Verified identity, bounded event pump, emergency stop, child/process reconciliation and Unknown retention; core UI responsive. |
| WP-AW-02-06 | Single-run evidence, usage and safety verification | 10/16/28 | WP-AW-02-05 | AW-FR-009, AW-FR-037, AW-FR-040, AW-FR-057, AW-FR-060, AW-FR-063 | Structured output, permission handling, minimal usage, protected logs, deny sentinels, fault injection, single-task gate; actual Codex Windows pilot only on pass. |
| WP-AW-02-07 | Approval/monitor/recovery UX and mixed mode pilot | 8/12/20 | WP-AW-02-06 | AW-FR-010, AW-FR-012 | Preview, run monitor, blocked reason, pause/cancel, mode switch and safe stop-before-takeover minimum; owner Manual A + Agent B dogfood. |

**Exit gate:** G-AW-S2: Codex actual Windows test with pinned protocol/auth/permission/isolation; minimum budget/writer/slot/authority/expiry/fence before launch; replay/crash/stop/Unknown tests; verified session and evidence; one run only; mode toggle never launches; one human project plus isolated Agent on another works; three accepted bounded pilot runs on nonproduction repo (owner-approved spend). No automatic next launch. On failure runtime stays disabled.

### 5.4 S3 — Role Chain & Handoff

**Gate:** G-AW-S3 | **Effort:** 44/68/118h | **Outcome:** Role sessions, exact Resume, takeover, Auto Prepare Next draft

| WP | Work package | L/B/H (h) | Prerequisites | Primary FR | Deliverable/evidence |
|---|---|---:|---|---|---|
| WP-AW-03-01 | Role chain and assignment revision | 8/12/20 | WP-AW-02-07 | AW-FR-016, AW-FR-017 | Coding-only and multi-role graph, reassign/supersede; stage start/stop under explicit authority. |
| WP-AW-03-02 | Artifact pin and role report validation | 10/16/28 | WP-AW-03-01 | AW-FR-046, AW-FR-047, AW-FR-048 | Pin commit/dirty/untracked/test inputs; typed findings and test outcomes; artifact drift invalidation. |
| WP-AW-03-03 | Handoff, rework, evidence and acceptance | 10/16/28 | WP-AW-03-02 | AW-FR-049, AW-FR-050, AW-FR-051 | Same-task rework, stale evidence, owner acceptance, report history; no automatic rework by default. |
| WP-AW-03-04 | Exact Resume and context renewal | 8/12/22 | WP-AW-03-02 | AW-FR-024, AW-FR-033 | Same task/role/session and approval, explicit fallback draft, no implicit new turn. |
| WP-AW-03-05 | Takeover, Auto Prepare Next and dogfood | 8/12/20 | WP-AW-03-03, WP-AW-03-04 | AW-FR-041 | Full checkpoint handover, next context draft only, old writer verified stopped; role chain UX; independent new sessions on owner approval. |

**Exit gate:** G-AW-S3: same-task role chain with new sessions for distinct roles; exact Resume only if verified, fallback draft otherwise; artifact pin and changed input invalidation; review/test FAIL/NOT_RUN block acceptance; Human Takeover verifies stop before same-root write. Auto Prepare Next creates draft, never starts it. At least one end-to-end role chain with intentional rework on safe repository.

### 5.5 S4 — Approved Queue & Budget

**Gate:** G-AW-S4 | **Effort:** 52/86/154h | **Outcome:** Bounded automatic dispatch; verified provider(s); optional multi-run

| WP | Work package | L/B/H (h) | Prerequisites | Primary FR | Deliverable/evidence |
|---|---|---:|---|---|---|
| WP-AW-04-01 | Bounded grant membership and queue scheduling | 12/20/34 | WP-AW-03-05 | AW-FR-027, AW-FR-042, AW-FR-043 | Explicit approved members/recipe, deterministic dispatch, owner dependency gate, stop conditions and expiry; no queue expansion. |
| WP-AW-04-02 | Budget ledger and usage analytics | 8/14/24 | WP-AW-04-01 | AW-FR-064 | Complete DB-D budget settlement, unknown coverage, per-project/provider accounting; no false actual billing. |
| WP-AW-04-03 | Claude managed adapter and isolated bridge | 14/24/44 | WP-AW-03-05 | Cross-cutting / gate | Production Claude Agent SDK bridge (not just spike), exact session/permission/cancel, isolated host tests, separate auth approval; fail closed if unsupported. |
| WP-AW-04-04 | Queue recovery, concurrency and stress | 10/16/30 | WP-AW-04-02, WP-AW-04-03 | Cross-cutting / gate | Fault injection and race tests, one writer, Unknown holds resources, controlled multi-run validation; >1 remains disabled until owner gate. |
| WP-AW-04-05 | Queue UX, role-chain automatic continuation pilot | 8/12/22 | WP-AW-04-04 | Cross-cutting / gate | Approve bounded queue, automatic new session on validated next member; pause at owner acceptance; re-probe and provider-specific regression. |

**Exit gate:** G-AW-S4: explicit bounded queue and recipe, same-task role handoff, next dependent task only after Core owner acceptance; revalidate grant and current context before launch, stop on failure/Unknown, no blanket permission; budget settle/replay and recovery tests. Codex and Claude production verification independent; Claude unsupported -> owner CR or release blocked, not success. Pilot default one run; >1 only after stress and owner enable, keep disabled otherwise. Verify two dependent tasks plus independent approved intents on isolated roots; no automatic merge/push.

### 5.6 S5 — Full Integration & Release

**Gate:** AW-Release | **Effort:** 48/82/144h | **Outcome:** Integrated PM, regression, upgrade, UAT and signed release

| WP | Work package | L/B/H (h) | Prerequisites | Primary FR | Deliverable/evidence |
|---|---|---:|---|---|---|
| WP-AW-05-01 | AI PM proposal/synthesis | 8/14/24 | WP-AW-04-05 | AW-FR-052, AW-FR-053 | Structured proposal validation, consent, source refs, no execution or approval privilege; deterministic fallback. |
| WP-AW-05-02 | Core integration and analytics | 8/14/24 | WP-AW-04-05 | AW-FR-054, AW-FR-055, AW-FR-056 | Today, Resume, Inbox, tray, priority/progress/forecast integration; separate human/agent time and workload. |
| WP-AW-05-03 | Upgrade, installer, backup, sync and old-client drills | 10/18/32 | WP-AW-05-02 | Cross-cutting / gate | Complete DB-A–D parity, protected payload/restore fence, actual old binary gate, Core sync allowlist, rollback/forward recovery. |
| WP-AW-05-04 | Full regression, security, performance and accessibility | 14/24/42 | WP-AW-05-01, WP-AW-05-03 | Cross-cutting / gate | Core and AW test plan, real provider negatives, Windows DPI, resource tests, release diagnostics; no unresolved blocking defects. |
| WP-AW-05-05 | Owner UAT, operational handover and release | 8/12/22 | WP-AW-05-04 | Cross-cutting / gate | Five-workday mixed-mode dogfood, accepted evidence, known limitations, versioned installer/runbook; R1–R8 owner sign-off. |

**Exit gate:** AW-Release: all R1–R8 Upgrade Plan gates, approved full scope, real Windows/EF/installer/old client/backup drills, Core regression, AW test suite, provider-specific negatives, actual NFR benchmarks, security and accessibility, ≥5 workdays mixed-mode dogfood and owner UAT. No blocking or P0/P1 unresolved in approved release scope; all mandatory tests executed and passed. Unsupported capability visible; reduced scope needs explicit CR and label.
## 6. Feature availability and usable checkpoints

| Feature | Earliest accepted gate | Default/constraint |
|---|---|---|
| Manual, context, profiles, report | S1 | Manual; runtime disabled |
| Single Codex dispatch, new session | S2 | Explicit approval, verified provider, one managed run |
| Human Manual A + Agent B | S2 | Separate workspaces; core WIP unchanged |
| Full Human Takeover, exact Resume, handoff | S3 | Verified stop or exact identity and fresh permission |
| Auto Prepare Next | S3 | Draft only; owner approval before run |
| Automatic next role/task within approved queue | S4 | Dependency accepted, exact scope, fresh context recipe, caps and stop conditions |
| Claude managed | S4 | Verified isolated host and separate provider gate; otherwise Manual |
| Multiple concurrent managed Agents | S4 | Disabled by default; independent isolation/stress/owner enable |
| AI PM assistant, integrated views | S5 | Separate consent; proposals only |
| Auto | Never in v1.1 | Hidden, rejects direct config/command/import |

Manual/SemiAuto policy independent of SingleTask / AutoPrepareNext / ApprovedQueue and New/Resume strategy. Task > Project > Global preference; no preference grants authority. Feature flag and authority check are backend rules, not UI hiding. Any provider/version/auth/isolation change invalidates affected capability; re-probe before launch.
## 7. Capacity scenarios (not calendar commitments)

All durations below are arithmetic net working weeks = effort / weekly hours, excluding external waiting, calendar gaps, gate delays and dogfood minimum elapsed workdays. Starting S means actual accepted v1.0, not today. Owner should plan human focus hours, not count Agent execution as parallel developer capacity.

| Net h/week | S1 usable from v1.1 start (base) | S2 single (base) | S4 queue (base) | v1.1 base | v1.1 + reserve | Both versions + reserve |
|---:|---:|---:|---:|---:|---:|---:|
| 10 | 15.9 | 27.5 | 42.9 | 51.1 | 63.9 | 101.1 |
| 15 | 10.6 | 18.3 | 28.6 | 34.1 | 42.6 | 67.4 |
| 20 | 8.0 | 13.8 | 21.4 | 25.6 | 31.9 | 50.5 |
| 25 | 6.4 | 11.0 | 17.2 | 20.4 | 25.6 | 40.4 |
| 30 | 5.3 | 9.2 | 14.3 | 17.0 | 21.3 | 33.7 |
| 40 | 4.0 | 6.9 | 10.7 | 12.8 | 16.0 | 25.3 |
## 8. Risk and reserve policy

| Risk | Early evidence / trigger | Response |
|---|---|---|
| Provider contract/auth/terms change | S0 SP-01/10, then version upgrade | Recheck official docs and supported route; no silent subscription-to-API fallback |
| Sandbox escape, unknown writer or child process | SP-05/07, S2 sentinel failure | Disable managed provider; keep reservation and reconcile, no unsafe workarounds |
| Authority fence/old binary failure | actual EF/restore/previous binary check | Block upgrade/dispatch, repair compatibility before release |
| Artifact drift or legacy mapping ambiguous | SP-11, S1/S3 | Quarantine, no synthetic IDs, rebuild context or explicit decision |
| Budget/usage unknown | SP-09 and S2/S4 | Enforce available caps; label unknown, block required hard cap if unsupported |
| Overcomplex 41-table model | S0 actual code comparison | Approved simplification only with invariant, migration and tests parity |
| Resource / queue race | S2 and S4 fault injection | Keep pilot one Agent; no blind retry, retain Unknown reservation |
| Claude infeasible | SP-10 and production gate S4 | Owner chooses remediation or explicitly reduced provider scope; do not relabel full scope |
| PM context costs higher than expected | dogfood usage coverage | Measure actual token/time where available; improve context without dropping mandatory AC |
| Scope creep delays usable v1.0 | D2/K0 | Keep v1.1 docs future-only, no new AW implementation in T001–078 |

Reserve usage: record risk ID, effort requested, evidence, impact on remaining envelope and owner approval. Review weekly and at milestone gates. If forecast exceeds envelope, re-estimate or change scope with owner; no automatic task weight change. No API budget is included in effort reserve. Actual usage may be unknown, not zero.
## 9. Traceability and tests for downstream TASKS/TEST_PLAN

64 FR primary ownership is enumerated in §5, exactly once. Cross-cutting FRs (especially safety/acceptance) must also be referenced by all dependent tasks. 12 NFR, 27 AT, 61 BR/70 BR vectors, 24 WF, 18 workspace decision vectors, 64 UX cases, 60 integration cases, 36 upgrade cases, 12 spikes, 15 TX, 41 AW tables, 16 ADR and 10 workers retain their source IDs. Do not sum duplicate test scenarios as unique executed tests. Source reference validators are not product tests. Test plan shall map source ID → canonical test → task and stage, keep statuses NOT_RUN until real evidence. Core 169 reference tests and all applicable extended v1.0 suites must regress.

| Coverage | Earliest focus | Release proof |
|---|---|---|
| AW-NFR-01,02,06,07,12 | S1 baseline | S5 Windows performance/accessibility/compatibility |
| AW-NFR-03,04,05,08,09,11 | S0 discovery/S2 safety | S2 actual provider and S4 stress, S5 final regression |
| AW-NFR-10 | S0 rehearsal/S1 migration | S5 real installer/backup/restore |
| AW-AT-01,03,04,16,22,24,26 | S1 | Manual and upgrade checks; repeat on S5 |
| AW-AT-02,05,06,07,08,10,17,18,19,20,21 | S2 | Single dispatch safety; repeat with queue on S4/S5 |
| AW-AT-09,11,14,15,25 | S3 | Role chain manual approvals, rework, Resume and evidence; AT-09 automatic continuation finalized S4 |
| AW-AT-12,13 | S4 | Approved queue and concurrency |
| AW-AT-23,27 | S5 | AI proposal injection and metrics separation |

This is earliest test focus, not full test mapping or certification; AT-22 actual old-client/installer and AT-27 integrated analytics finalized S5. Security regressions repeated on each affected gate. TASKS must map all C01–C23, CR-C01–08 and SP-01–12 with explicit disposition. SP-12 S0 feasibility is not actual bounded production queue test; rerun in S4. SP-10 discovery is not proof of Claude production implementation.
## 10. Operational policy and release control

Owner approves each milestone and any change to estimate, scope, baseline or feature availability. At each gate attach artifact/version, actual hours, test IDs and results, source SHA, migrations and backup where relevant, provider version/auth route, capability evidence, known limitations and next action. Gate states NotStarted/InProgress/Review/Failed/Accepted; regressions open defects and block release, never erase history.

R1–R8: design and scope; real migration/rollback; Core regression; Manual independence; SemiAuto provider verification; security; NFR/UX; operational handover and UAT. Before release, compare actual version against roadmap baseline, resolve or explicitly approve limitations under CR. A Manual-only build can be an interim release with explicit label, not full promised v1.1. No guarantee of provider cancellation, hard billing caps or GUI conversation visibility without verified capability. Release notes describe exact support matrix.

Current status: roadmap draft; all work packages and runtime tests NOT_STARTED/NOT_RUN. No code delivered. Roadmap/task design work is not implementation progress. No date commitment and no owner approval inferred from this document.
## 11. Source integrity and planning reference

The nine input documents were read and hashed. Original 10 v1.0 and 3 shared docs match their ZIP members byte-for-byte in this session. Both ZIP CRC checks pass. Primary FR coverage and DAG calculations checked by script. The JSON companion is a planning reference, not a production manifest or approved baseline.

| Input | SHA-256 |
|---|---|
| PRODUCT_REQUIREMENTS_DELTA.md | `aaed325ee25d54bf917a91c8dbb75c16c31689585666616e1a185e10459c19e2` |
| AGENT_WORKSPACE_SPEC.md | `92c21c8cab04e0417ad54a82441d10740c3ed01008b3881a3b7fcccf1da6a927` |
| USER_WORKFLOW_DELTA.md | `b8bc784d77f7e8c2e6456e83de29173b12680f67c0453a90fbfb960c03438be7` |
| BUSINESS_RULES_DELTA.md | `a85a44b4e8b86d079da426b54755f771bccc196462cdd62181ea002c0ff0a82a` |
| ERD_EXTENSION.md | `572d719576d8cacfb4951144f0c8c126e933836f0359bf8148b79abdb12b73d8` |
| ARCHITECTURE_EXTENSION.md | `2770c66fef72f4711937069e77dd82e293f12f5759c046e3250eb9ff1677236e` |
| UI_UX_EXTENSION.md | `7239fe2a4ac9e4a5f674ca6367388c03077395317c9ed4b90205ddeb32618e75` |
| INTEGRATION_EXTENSION.md | `fb7e721fc3dff84de507995c1a5f01625b6565ba448501f062f5472b6500556a` |
| UPGRADE_PLAN.md | `90d4c448548332e3b8ba88d89469de0187a184f64f00c74ecf4369c89197c527` |

## 12. Next document

TASKS.md: split each WP into scoped testable AW-Txxx, prerequisites, estimate, acceptance criteria, changed modules, trace IDs, expected evidence and handoff. Preserve parent totals; calculate task-level CPM and one-owner capacity, keep v1.0 T001–T078 separate. TEST_PLAN follows. Full design review and freeze remain pending.
