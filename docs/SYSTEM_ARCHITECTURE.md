# PROJECT OS — System Architecture Specification

**Version:** 1.0 (draft for owner review) | **Date:** 2026-12-07 | **Owner:** Phạm Quốc Tiến

**Upstream:** `PRODUCT_REQUIREMENTS.md`, `USER_WORKFLOW.md`, `BUSINESS_RULES.md`, `ERD_DETAIL.md` v1.0; `ERD_REFERENCE_SQLITE.sql` (reference only).
**Downstream:** `UI_UX_DESIGN.md`, `INTEGRATION_SPEC.md`, `ROADMAP.md`, `TASKS.md`, `TEST_PLAN.md`.

## 1. Architecture goals and scope

Xây dựng desktop app Windows local-first cho một owner quản lý nhiều dự án. Khi mở máy, owner thấy tình hình, deadline, milestone, next action và thứ tự ưu tiên; khi đổi dự án, khôi phục context; khi kế hoạch lệch, thấy nguyên nhân và phương án phục hồi. Core hoạt động offline, không phụ thuộc AI hoặc Git remote. Phần tính toán phải deterministic, explainable, có version và kiểm thử được mà không cần UI/DB.

Giữ đầy đủ 56 FR, 10 NFR, 22 workflow và phạm vi M0–M6 đã thống nhất. Không thêm multi-agent orchestration, AI tự quyết định ưu tiên, mobile, web dashboard, team management, keylogging, RAG/vector DB, Gantt nâng cao. Basic milestone timeline vẫn thuộc scope. Không tạo 70 bảng ngay M0; reference DDL là hướng dẫn, không chạy toàn bộ như migration đầu tiên. Không thay đổi upstream một cách âm thầm.

### 1.1 Quality attributes

| Attribute | Architecture response | Acceptance evidence |
|---|---|---|
| Usability | Today/Resume/Portfolio projection, tray, shortcut, inbox | Owner nắm tình hình trong 30s, resume target 3 phút; usability test |
| Correctness | Hard-rule gates, expected revision, one writer, owner approval, audit | Business rule vectors và integration scenarios |
| Availability | Offline SQLite, adapter isolation, safe mode | Disconnect AI/Git/cloud vẫn CRUD và planner được |
| Performance | Lazy UI, indexed read projection, bounded workers | 20 projects/10,000 tasks; warm ≤2s, cold ≤5s; idle CPU ≤1%, RAM ≤150MB (targets) |
| Maintainability | Layer dependency, feature namespaces, typed ports, ADR | Architecture tests, no circular dependency |
| Evolvability | Stable UUIDs, revisioned contracts, separate provider migrations | Upgrade and old-schema compatibility tests |
| Security | Local OS ACL, protected secrets, untrusted inputs, optional consent, RLS | Threat tests, two-account isolation M6 |
| Recoverability | Transaction + receipt, startup reconciliation, verified backup | Crash injection, restore verification, no loss of committed data under supported storage assumptions |

## 2. Architecture decisions (ADR register)

| ADR | Decision | Alternatives / tradeoff | Status |
|---|---|---|---|
| ADR-001 | WPF + C# .NET 10 LTS, Windows 11 x64 | Tauri/Electron add frontend/runtime boundary; WinUI adds packaging complexity. WPF familiar C#, Windows only | Proposed |
| ADR-002 | Modular monolith, one desktop process | Microservices/Windows service add IPC, deployment, consistency cost | Proposed |
| ADR-003 | Clean Architecture dependency inversion; feature folders within layers | Project per feature increases solution overhead; single flat project weak boundaries | Proposed |
| ADR-004 | MVVM + CommunityToolkit.Mvvm | Custom boilerplate or full reactive framework not needed | Proposed |
| ADR-005 | Generic Host + explicit command/query handlers | No ASP.NET host/local HTTP service, no mandatory MediatR or event broker | Proposed |
| ADR-006 | EF Core 10 + SQLite, one DB/workspace, serialized writes | JSON-only lacks constraints; Postgres local requires server | Inherited ERD, implementation proposed |
| ADR-007 | Current state + immutable business history + derived projections | Full event sourcing unnecessary; history cannot be discarded | Inherited ERD |
| ADR-008 | Pure domain engines, snapshot evaluation + coalescing | UI calculations or scheduled brute force cause inconsistency | Proposed |
| ADR-009 | Git read-only CLI, manifest/report adapter, approved writeback | No automatic commit/push/checkout, no command execution from report | Inherited scope |
| ADR-010 | Owner-approved AI proposals, no tool access in inference adapter | Autonomous coding agent not in scope | Inherited scope |
| ADR-011 | Optional Supabase Auth + validated sync endpoint, separate server DB | Direct generic CRUD into 70 tables is unsafe/conflict-prone | Proposed M6 |
| ADR-012 | DPAPI CurrentUser for secrets; encrypted full backup opt-in | No plaintext API key, no claim SQLite encryption | Proposed |
| ADR-013 | Self-contained Windows x64 publish, per-user signed installer before distribution | MSIX vs unpackaged to spike; avoid auto-update until recovery verified | Proposed |
| ADR-014 | Explicit feature release gates, dogfood M1–M2 | Big-bang foundation delays value | Inherited PRD |

ADR changes require owner approval if affect product behavior, schema, compatibility or risk; document reason, alternatives, migration and rollback. Technical spikes may adjust library choice without scope drift.

## 3. System context and runtime topology

```mermaid
flowchart LR
    U[Owner] --> UI[WPF Command Center and Tray]
    UI --> APP[Application Use Cases]
    APP --> D[Pure Domain Rules]
    APP --> DB[(Local SQLite)]
    BG[Hosted Background Workers] --> APP
    BG --> G[Git and Manifest Adapters]
    G --> R[Owner-linked repositories]
    R --> A[Codex or Claude report files]
    A --> G
    BG --> N[Windows Notification Adapter]
    APP --> AI[Optional LLM Provider]
    APP --> SY[Optional Sync Transport]
    SY --> C[Supabase Auth and Validated API]
    C --> P[(Cloud PostgreSQL)]
```

One interactive user process, started by user or opt-in Windows login startup; close main window hides to tray, Exit stops process. No separate Windows Service, daemon with elevated privileges, localhost port, scheduler that runs while app exited, or background promises while PC off. App catches up after startup/wake. One active workspace in process v1; workspace switch, if implemented later, must stop workers and close old DB first. Multiple devices do not share a SQLite file. Repository data accessed read-only by default; approved manifest writeback is a narrow exception.

### 3.1 Deployment/runtime boundary

- UI thread: WPF Dispatcher, input, rendering, navigation, tray and notification activation marshalled to UI thread.
- Process host: dependency injection, structured logging, cancellation, lifecycle coordination, singleton queues (not singleton DbContext).
- Background: command writer, evaluation worker, clock/lifecycle worker, integration workers, notifications, backup, optional sync/AI. Workers may be logical jobs on same scheduler; not one thread per project.
- Local database and secrets: separate per-user storage; filesystem paths local to device. Network: only enabled integrations use HTTPS or local Git subprocess; no auto background uploads before consent.
- External agent: Codex/Claude runs independently under owner control; Project OS reads reports, does not launch agent autonomously.

## 4. Solution structure and dependency rules

```text
ProjectOS/
  ProjectOS.sln
  global.json
  Directory.Build.props
  Directory.Packages.props
  AGENTS.md
  README.md
  docs/
    PRODUCT_REQUIREMENTS.md
    USER_WORKFLOW.md
    BUSINESS_RULES.md
    ERD_DETAIL.md
    ERD_REFERENCE_SQLITE.sql
    SYSTEM_ARCHITECTURE.md
    UI_UX_DESIGN.md
    INTEGRATION_SPEC.md
    ROADMAP.md
    TASKS.md
    TEST_PLAN.md
    adr/
  src/
    ProjectOS.Domain/
      Shared/                 # IDs, enums, value objects, clock-free primitives
      Portfolio/              # project, work nodes, dependencies, acceptance
      Planning/               # scope, baseline, calendar, daily plan
      Execution/              # session, checkpoint, review, activity
      Intelligence/           # pure progress/health/priority/planner/forecast
      Integration/            # source ownership and proposal rules
      System/                 # notification policy, configuration rules
      Synchronization/        # conflict/merge policy, no HTTP
    ProjectOS.Application/
      Abstractions/           # ports, transaction, clock, queries, external adapters
      Common/                 # command/query pipeline, result, authorization
      Portfolio/Commands/     # handlers grouped by feature
      Planning/Commands/
      Execution/Commands/
      Intelligence/Evaluation/
      Integration/
      System/
      Synchronization/
      Queries/                # read DTOs, screen projections
    ProjectOS.Contracts/
      Manifest/V1/
      AgentReport/V1/
      Sync/V1/
      AiProposal/V1/
      JsonSchemas/
    ProjectOS.Persistence/
      Sqlite/
      Configurations/         # EF mappings by domain
      Repositories/
      Projections/
      Migrations/
      Backup/
    ProjectOS.Infrastructure/
      Git/
      Files/
      AI/
      Cloud/
      Security/
      Windows/
      Logging/
      Hosting/                # worker adapters and job scheduling
    ProjectOS.Desktop/
      App.xaml
      Bootstrap/
      Shell/
      Features/               # Views and ViewModels grouped by screen
      Controls/
      Resources/
      Services/               # UI dispatcher, navigation, dialogs
  tests/
    ProjectOS.Domain.Tests/
    ProjectOS.Application.Tests/
    ProjectOS.Persistence.Tests/
    ProjectOS.Integration.Tests/
    ProjectOS.Architecture.Tests/
    ProjectOS.Desktop.Tests/
    fixtures/                  # synthetic repos, rule vectors, schemas, old DBs
  tools/                       # dev scripts, benchmark seeds; no runtime secrets
  packaging/
  cloud/                       # only at M6: server functions, migrations, RLS tests
```

```mermaid
flowchart TD
    Desktop --> Application
    Desktop --> Infrastructure
    Desktop --> Persistence
    Application --> Domain
    Application --> Contracts
    Infrastructure --> Application
    Infrastructure --> Contracts
    Persistence --> Application
    Persistence --> Domain
```

Arrows mean compile-time project references; Infrastructure/Persistence may reference Domain where needed for implementation (explicit exception to simplified diagram), no Infrastructure↔Persistence dependency. Composition root Desktop registers implementations. Domain and Contracts have no project references to outer layers or each other. No WPF/EF/HTTP/Git SDK reference in Domain. Application sees interfaces, not DbContext, Process or Windows APIs. Contracts contains transport DTOs and schema versions only, not EF/domain entities. Infrastructure Windows-specific types behind ports; if needed isolate Windows-targeted adapter project without changing dependencies. Domain can target plain `net10.0`; Desktop/Windows adapters `net10.0-windows` with explicit minimum supported OS and x64 packaging.

| Layer | Responsibility | Forbidden |
|---|---|---|
| Domain | Entities, invariants, state transitions, pure calculators | DB, filesystem, UI, wall clock, network, DI container |
| Application | Use cases, orchestration, permission/ownership, transaction boundaries, ports, result mapping | Direct SQL/EF types, Dispatcher, provider SDK |
| Contracts | Versioned external schemas, DTOs | Mutable tracked entities, business authority |
| Persistence | EF Core mappings, constraints, read queries, migrations, consistent backup | UI logic, scoring algorithms, HTTP |
| Infrastructure | Process/files/network/Windows integrations, workers | Direct canonical mutations outside application command pipeline |
| Desktop | Shell, views, VM state, presentation, composition root | Rule formulas, write SQL, execute external report instructions |

Do not create generic repository CRUD for each of 70 tables. Use aggregate repositories with domain semantics, read queries separately, use feature-specific handler names. Prefer explicit methods to reflection/auto-registration magic. Architecture tests inspect assembly references and namespace dependencies; cross-module writes only through use cases/coordinator. Keep module boundaries logical at first; extract project only for measured benefit.

## 5. Module ownership and cross-module collaboration

| Module | Owns behavior | Physical tables (ERD names, grouped) | Exposes |
|---|---|---|---|
| Portfolio | Lifecycle, goal, node, task, dependency, AC, blocker, readiness | project, goal, work_node, milestone, phase, task, dependency, criterion, criterion_revision, acceptance, acceptance_result, acceptance_invalidation, blocker, action_item, readiness_check | Project commands, graph/readiness snapshot, sign-off |
| Planning | Scope/revision, calendar, allocation, daily plan, override | plan_revision, plan_head, plan_milestone, plan_leaf, baseline_mapping, baseline_mapping_member, calendar_rule, calendar_exception, allocation_revision, allocation_item, priority_override, daily_plan, daily_plan_revision, daily_plan_item, daily_plan_slot, plan_item_outcome | Plan commands, approved schedule and capacity facts |
| Execution | Session timing, checkpoint, review, meaningful activity | work_session, session_segment, session_adjustment, session_overlap, checkpoint, checkpoint_revision, review_record, meaningful_activity | Session/Context commands, activity facts |
| Intelligence | Derived calculations, history, what-if | evaluation_run, progress_snapshot, engine_result, recovery_scenario | Evaluate(snapshot), result DTOs, recovery proposals |
| Integration | Binding, Git evidence, report, source changes, AI request | repository, repository_binding, source_binding, git_observation, git_activity, evidence, agent_report, change_proposal, writeback_intent, ai_request | Adapter ports, reconciliation and proposal commands |
| System | Workspace/device, rule settings, notifications, receipts, audit, backup | workspace, device, rule_set, workspace_settings, device_settings, notification_episode, notification_delivery, audit_event, command_receipt, backup_record | Config, audit, notification, backup use cases |
| Synchronization | Device binding, delivery, conflict, deletion propagation | sync_binding, sync_outbox, sync_entity_version, sync_cursor, sync_inbox, sync_conflict, tombstone | Push/Pull/Resolve/Bind commands |

Physical ownership count 70. Some use cases span modules; orchestrator obtains aggregate state via ports and commits all local mutations in one transaction, without direct cross-module table writes by feature code. Example AcceptTask touches Portfolio, System, Execution meaningful activity and optional Sync; each contributes changes to same unit of work. Intelligence subscribes to committed invalidation, not uncommitted callbacks. System owns receipt/audit lifecycle, writer enforces it centrally.

### 5.1 Source of truth and trust

- Standalone technical data: SQLite owner-approved. Linked technical data: selected repo manifest or remote master, SQLite last accepted projection with provenance. One owner per field; no dual master. Imported absence is not deletion. Personal priority/calendar/session/checkpoint/review remain SQLite-owned. Git activity is observed fact, not acceptance/time.
- `plan_head` points original B0/selected baseline/current plan; immutable revisions/membership. No update of B0 weights when current estimate changes. Derived output cannot update baseline or status.
- Rules/AI/agent/report proposals are read models or pending changes, never authoritative mutations. Owner confirmation is needed where BR requires; read-only Git scans may update observations and freshness without owner confirmation.
- Local canonical state includes history and accepted projection; cloud replicates allowlisted data, not repository content, local paths, raw logs/reports or secrets. Cloud never becomes prerequisite for local commands.

## 6. Technology stack and package policy

| Concern | Choice | Implementation notes |
|---|---|---|
| Runtime | .NET 10 LTS, C#, WPF | Microsoft support policy lists .NET 10 LTS; pin supported patch/SDK at M0; don't choose preview SDK |
| UI | WPF + CommunityToolkit.Mvvm | ObservableObject, async commands; custom theme/resources, keyboard and DPI tests |
| Host | Microsoft.Extensions.Hosting / DI / Options / Logging | Host integrated into WPF lifecycle; no web server |
| Persistence | EF Core 10 SQLite provider + Microsoft.Data.Sqlite | Same EF major across packages; explicit mapping and migration; SQLite reference constraints tested |
| Data parsing | System.Text.Json, Markdig | Strict DTO validation; Markdown preview no active HTML/remote resource loading by default |
| Scheduling | PeriodicTimer, TimeProvider, bounded Channels | No Quartz/Hangfire required v1; no busy loop |
| Git | Installed Git CLI | Version/capability probe, restricted args, timeout, output caps; missing Git graceful |
| Tray | System.Windows.Forms.NotifyIcon wrapper or WPF-compatible adapter | Dispose on exit; use UI message loop; spike activation/visibility |
| Notification | Windows App SDK AppNotificationManager wrapper | Verify packaged/unpackaged registration and cold activation; fallback in-app inbox |
| Secret | Windows DPAPI CurrentUser + ACL-protected store | Alias in DB, never actual secret; no auto cloud copy |
| Network | IHttpClientFactory + typed adapter | Timeout, cancellation, retry policy, TLS; do not retry unsafe writes without idempotency |
| Cloud | Supabase Auth, Postgres, validated API (M6) | SDK/HTTP selection and version at M6; no hosted DB in M0–M5 |
| Tests | xUnit + real SQLite + fake clocks/providers | Windows UI test runner; temp repos; no InMemory DB substitute for relational tests |
| Logging | Microsoft.Extensions.Logging + rotating local sink | Choose maintained sink in M0; structured, sanitized, no telemetry by default |

Package versions exact in central package management and lockfile; SDK in global.json; CI restore locked, vulnerability scan, licenses. Native Windows SDK/runtime/packaging spike before pinning. Avoid trimming/AOT for WPF unless tested; publish self-contained x64. No current package installation or dependency compatibility build performed by this design. References §24.

## 7. Application command/query architecture

Separate mutation (Command) from read (Query) in-process, not separate CQRS services or databases. Explicit command dispatcher (typed handlers DI) and one writer; all commands carry `command_id`, `workspace_id`, actor/source, correlation_id, expected aggregate revision(s), reason where needed. Stable IDs generated once, retries use same command ID. Hash canonical normalized command payload excluding retry metadata; same ID/different payload is conflict. Owner approval is persisted intent tied to exact proposal hash and revision, not an arbitrary `approved=true` from external report.

```csharp
// Illustrative contracts — implementation names may be refined; not compiled code.
public interface ICommand<T> { Guid CommandId { get; } }
public interface ICommandHandler<TCommand, TResult> where TCommand : ICommand<TResult>
{
    Task<CommandResult<TResult>> HandleAsync(TCommand command, CancellationToken ct);
}
public interface IQueryHandler<TQuery, TResult>
{
    Task<TResult> HandleAsync(TQuery query, CancellationToken ct);
}
public interface IClock { DateTimeOffset UtcNow { get; } }
public interface IEvaluationEngine<TInput, TOutput> { TOutput Evaluate(TInput snapshot); }
```

Use typed `CommandResult` with success receipt, validation reasons, conflict (expected/current), not eligible, transient failure or unavailable. `Unknown` is a data status, not generic exception. UI never infers Done from success of an unrelated command. User cancel before queue acceptance means not executed; after commit may be unknown-to-caller until receipt lookup, never promise rollback on cancellation. Do not wrap user interaction in DB transaction.

### 7.1 Writer transaction protocol

```mermaid
sequenceDiagram
    participant VM as ViewModel or Worker
    participant Q as Command Queue
    participant H as Handler/UoW
    participant DB as SQLite
    participant E as Evaluation Coordinator
    VM->>Q: Submit command id + expected revisions
    Q->>H: Dequeue with fresh DI scope
    H->>DB: BEGIN; check receipt and revisions
    H->>H: Validate ownership + domain invariants
    H->>DB: Mutation + audit + receipt + optional outbox
    alt Validation or storage failure
        H->>DB: ROLLBACK
        H-->>VM: Typed failure (no committed mutation)
    else success
        H->>DB: COMMIT
        H-->>VM: Committed receipt
        H->>E: Invalidate affected projections
    end
```

All semantic writes including sync apply, proposal approval, restore bookkeeping, notification episode state go through serialized writer or explicit exclusive maintenance. Background heartbeat/technical cache writes use same physical writer arbitration, but don't increase workspace semantic revision unless relevant to committed facts per ERD. Queue bounded (proposed 256 commands; backpressure, never drop accepted command silently). User commands prioritized over coalescible background jobs without starvation; no queued handler waits for another writer command (deadlock). No network/long process/AI/file operation while transaction held. Snapshot read and computational work outside write lock; revalidate revisions in final command. SQLite transient busy retry bounded; no blind retry validation errors. Return receipt only after commit, no UI optimistic completion except labelled pending.

Idempotency across crash: durable receipt included in transaction. Queue itself is volatile; a command not committed is not guaranteed to survive exit. Durable report files/outbox/writeback intent replay from DB or source; interactive command can be resubmitted using same ID. Startup reconstructs invalidated projections from committed facts; no required in-memory event survives crash.

### 7.2 Read side

Read models: `PortfolioOverview`, `ProjectDetail`, `RoadmapTimeline`, `TodayPlan`, `ResumeContext`, `Inbox`, `ReviewSummary`, `SettingsStatus`. Include snapshot revision, as_of, rule version, freshness/coverage/reason, source refs and permissions. Queries use separate short-lived read context (AsNoTracking), stable paging and filtering, no lazy N+1. UI loads small shell immediately, then last-known dashboard (stale label) + refresh. Do not query all history on dashboard. Projection refresh preserves last valid state on errors; no zero placeholders interpreted as real values.

### 7.3 Major use cases

| Command family | Validation/atomic scope | Follow-up |
|---|---|---|
| RegisterProject/Activate/Pause/Archive | Lifecycle, stable IDs, source ownership, plan head, active session gate | Portfolio refresh, planning action |
| ApproveScopeRevision/SetBaseline | AC, leaf memberships, graph, mapping, expected head; freeze revision | Progress/forecast/health/priority invalidation |
| MarkTaskReady/SetBlocker/Reopen | 7 clarity checks, dependency, state, invalidation and downstream review | Candidate regeneration |
| Start/Pause/Resume/Stop/SwitchSession | Device session constraint, eligibility/WIP, segment/checkpoint | Timer/context, activity/calibration |
| ConfirmCheckpoint | Stream revision + origin and next action | Resume projection |
| AcceptTask/AcceptMilestone | Current AC, evidence, owner, acceptance result; Done + remaining=0 atomic | Progress and downstream gate |
| ApproveDailyPlan/CarryOver | Capacity, pins, actual outcomes, stable daily item IDs | Today projection, no double copy |
| ApproveRecovery | Revalidate what-if inputs, scope and deadline revision | Plan proposal or approved change according to consent |
| ImportReport/ApproveProposal | Schema/hash, master source, expected revisions, no execution | Pending inbox or intent/verified projection |
| ResolveSyncConflict | Base/local/remote expected versions, validation across aggregates | Outbox + re-evaluation |

### 7.4 Events and invalidation

Domain events are in-process facts raised by successful command; typed immutable envelope with event ID, causation/correlation, workspace, affected IDs, revision and UTC. Events published after commit, no external broker. Not source of truth. Handler can only enqueue derived work, not silently mutate status. For necessary external effects use durable intent/outbox instead of relying on event delivery. Audit records are explicit business history, not event sourcing. Example `TaskAccepted`, `PlanRevisionApproved`, `SessionConfirmed`, `CheckpointConfirmed`, `GitObserved`, `RuleSetActivated`, `DateRolledOver`, `SyncConflictResolved`. Coalesce by workspace + affected scope; recompute full workspace if queue overflow or dependency expansion unknown. Distinguish fact mutation from cache-updated event to avoid feedback loop.

## 8. Domain engines and evaluation pipeline

Authoritative formulas remain in BUSINESS_RULES.md. Implement each rule as pure deterministic domain function on an immutable snapshot; no DateTime.Now, database query, provider call, random ranking, or hidden global rule defaults. Clock injected at snapshot boundary. Decimal/rational for decision precision, ppm for persisted projection only. Unknown/NotApplicable/NotEligible/Conflict distinct. Every output records version, as_of, input revision, reasons, coverage, assumptions and source references. Domain tests consume BR-T01–64 before UI integration.

```mermaid
flowchart TD
    S[Committed snapshot and rule version] --> V[Ownership validation and graph readiness]
    V --> P[Actual and expected progress and activity facts]
    P --> F[Forecast with approved allocation or static fallback]
    F --> H[Health and risk flags]
    H --> C[Eligible execution or clarification or unblock or review candidates]
    C --> R[Priority rank and explainability]
    R --> D[Capacity and daily plan proposal]
    D --> O[Owner review and approval command]
    D --> N[Focus guard and notification evaluation]
    O --> S
```

Forecast uses approved allocation/order from snapshot or effective due + stable ID fallback, never newly computed forecast-dependent score. Capacity facts prepared before forecast where needed; Planner then uses same capacity snapshot. Avoid fixed-point loop and double-booking across projects. Notification checks consume health and activity regardless of owner approving Today. Rule-set activation creates version; old results stay reproducible as far as retained inputs allow. Do not claim replay of a historical calculation from incomplete historical inputs; preserve recorded snapshot and its provenance.

| Engine class (proposed) | Inputs | Outputs / key gate | Rule group |
|---|---|---|---|
| LifecyclePolicy | current state, owner intent, session, acceptance | allowed transition, reasons | 010–015 |
| TaskStatePolicy | status, AC, owner, WIP | allowed transitions | 020–027 |
| DependencyGraph | nodes/edges, acceptance | topology, cycle path, unmet prereq | 028–030 |
| ScopePolicy | frozen heads/membership/mapping | valid new revision, original preserved | 031–035 |
| TaskClarityEngine | 7 checks, source freshness | missing fields, Ready eligibility, clarify action | 040–049 |
| ProgressEngine | plan leaves, effective acceptance, mapping | baseline/current actual, coverage | 050–053 |
| ExpectedProgressEngine | planned completions, calendar, as_of | expected, gap same revision | 054–056 |
| RollupPolicy | valid milestone results, weights | project progress / unknown | 057–059 |
| HealthEngine | due, gaps, blockers, forecast | primary health and reasons, independent lifecycle | 060–069 |
| PriorityEngine | eligible actions, U/D/V/N/I, overrides | score, coverage, rank, reasons | 070–079 |
| CapacityEngine | calendar, commitments, reserve, elapsed | schedulable intervals + allocation facts | 080–089 |
| DailyPlanner | candidates, slots, WIP, pins, priority | proposal, unscheduled reasons | 080–089 |
| ForecastEngine | remaining estimates, throughput, approved schedule, graph | dates/range/confidence/unknown | 090–099 |
| RecoveryEngine | scenario deltas and frozen snapshot | what-if comparisons, proposal | 090–099 |
| SessionPolicy | segment/time facts, device, clock changes | elapsed and valid state | 100–109 |
| ContextPolicy | confirmed/pending checkpoints, source revisions | resume bundle freshness | 100–109 |
| FocusGuard | meaningful activity, review and allocations | neglect/imbalance episodes | 110–119 |
| NotificationPolicy | episodes, quiet hours, severity, delivery history | suppress/dispatch/update | 120–129 |
| SourceReconciliationPolicy | source ownership, manifest/report/evidence | import candidate/conflict | 130–139 |
| AiProposalPolicy | consent, output schema, source/owner rules | safe proposal only | 140–145 |
| SyncConflictPolicy | base/local/remote, versions, tombstone | conflict/validated merge | 150–159 |

### 8.1 Snapshot and publication contracts

`EvaluationSnapshot` contains workspace ID and revision, snapshot UTC/as_of, local timezone and date/calendar, active rule version, plan heads, leaf memberships + acceptance, graph and blockers, estimates, sessions/meaningful activity, approved daily/weekly allocations, relevant settings and conflicts. Collect in one consistent read transaction; materialize DTOs and close quickly. Explicitly bound memory for large history via windowed facts, no EF proxy in snapshot. One global workspace evaluation can be simpler than incremental invalidation until benchmarks show need. Engine results include `ResultKind`, target ID, input revision, rule version, as_of, status/value, coverage/confidence, reasons, assumptions, source refs and recommendation refs (BR §16).

Coordinator coalesces dirty requests, single active run/workspace; cancel stale compute at safe boundaries, no task-per-project unbounded. New semantic revision invalidates old run; additionally date rollover, due-boundary crossing, rule activation, source freshness and settings affecting evaluation may invalidate without semantic revision change. Use evaluation generation and time-sensitive key (as_of validity window) in addition to workspace revision; do not publish stale run as current. Writer persists coherent evaluation_run + required snapshots/results atomically or marks incomplete; last-known results explicitly stale if failure. No workspace revision bump merely for calculation cache. Persist business history at approved change/daily snapshot according to BR/ERD; repeated identical refreshes can update current projection without unbounded history. Run refresh at startup, committed changes, wake, date boundary and due/freshness checks. Never perform expensive forecast per keystroke.

### 8.2 Worked end-to-end example (synthetic)

E-commerce baseline weights 600, accepted weight 300; new current revision adds 400 unaccepted weight. Actual B0 50%, current 30%; expected current depends on scheduled completion weights. Past due + no milestone sign-off => Overdue even if all tasks accepted. Candidate task blocked by dependency is not executable; generate Unblock/Recovery action if valid. Score uses configured weights and coverage, not hard-coded priority. Planner considers actual owner capacity, e.g. available 480m less commitment 60m and 15% reserve on 420m = 357m. Owner sees proposal and unscheduled tasks. Approval checks all revisions; if scope changed between evaluation and approval, reject stale proposal and regenerate rather than silently applying. Git commit during session only updates facts; AcceptTask with evidence and AC earns weight after commit. New evaluation may propose replan, not overwrite approved plan.

## 9. Windows host, background lifecycle and concurrency

### 9.1 Startup / exit state machine

```mermaid
stateDiagram-v2
    [*] --> Starting
    Starting --> SafeMode: DB or migration failure
    Starting --> Running: bootstrap and recovery complete
    Running --> TrayHidden: close main window
    TrayHidden --> Running: tray or hotkey activation
    Running --> Suspending: power suspend
    TrayHidden --> Suspending: power suspend
    Suspending --> Running: resume and reconcile
    Running --> Stopping: explicit exit or logoff
    TrayHidden --> Stopping: explicit exit or logoff
    SafeMode --> Stopping: exit
    Stopping --> [*]
```

State diagram omits OS forced kill; on next start detect unclean session. Wake restores prior visibility, never opens dashboard automatically unless configured; suspend is an event, not reliable pre-shutdown hook. Start: acquire per-Windows-user single-instance mutex (consider multi-login sessions using same DB; protect DB migration/maintenance with separate lock), establish local named pipe ACL for activation of already-running instance, parse only allowed activation tokens, initialize logging/config/paths, open DB/version, verify/migrate with backup, recover interrupted session/intent/outbox, start host/worker gates, register tray/notifications/hotkey, show first-launch or tray based on settings. Secondary launch only forwards validated Show/Resume/notification ID request, never opens DB; no command/file execution over pipe. Handle stale mutex/abandoned ownership, timeouts gracefully.

Close window defaults hide; explicit Exit asks about active session, save/stop or pending checkpoint as BR dictates; stop accepting new work, cancel/finish external calls with timeouts, drain accepted writes within bounded shutdown, persist safe state, dispose tray/notifications/host/DB/mutex. OS shutdown cannot guarantee dialog/flush; rely on committed heartbeat/segment and startup recovery. No automatic resume of interrupted work or count sleep downtime. If DB invalid, Safe Mode permits diagnostics/export verified backup/restore only; no domain write or sync. Migration failure blocks workers; never delete DB to recover.

### 9.2 Logical background workers

| Worker/job | Trigger/default cadence | Behavior and safety |
|---|---|---|
| CommandWriter | queue arrival | serialized physical DB writer, bounded backlog; cancellation/receipt rules §7 |
| EvaluationCoordinator | invalidation + startup/wake/clock | debounce proposed 250ms for bursts, coalesce by workspace, generation guard |
| SessionHeartbeat | active segment, default 30s per BR | persist monotonic elapsed, wall-clock anchors; no tick when no running segment; configurable 10–120s |
| Clock/Lifecycle | power/lock/resume/time change; low-cost tick proposed 60s | local date rollover, deadline/freshness/quiet hours catch-up; no reliance on exact timer |
| GitReconciliation | watcher hints, manual refresh, startup/wake, BR 10m periodic | only linked repos; bounded concurrency proposed 2, cache last success; scan active before inactive |
| AgentReportIngestion | watched allowlisted folder, startup/reconcile | settle debounce 750ms BR; strict parse, dedup/quarantine; no auto code execution |
| WritebackRecovery | durable intent, owner-approved, startup | verify source hash and postimage, retry/review; no arbitrary repo writes |
| NotificationDispatch | episode ready, quiet hours end, wake | cooldown 24h BR; dispatch best effort, record attempt; in-app inbox canonical |
| BackupCoordinator | daily/weekly when due, idle/manual, pre-migration | consistent snapshot, retention 7/4 BR; no backup if disk constraints unsafe |
| SyncCoordinator (M6) | outbox/pull, reconnect/manual, proposed 2m idle poll | bounded push/pull, retry, conflict; local-only off by default |
| AIRequestWorker (M5) | explicit owner request | bounded one request by default; no recurring paid calls; cancel/budget/consent |

Values marked proposed are operational defaults, not upstream business rules; store device settings/validated options and revisit with profiling. `PeriodicTimer`/event-driven workers use cancellation token, no tight loop; no task-per-repo polling while disabled. Do not start optional workers before feature flags/schema migration gates. One job fault isolated and logged, preserve last known; critical writer or database integrity failure enters safe mode and stops writes. Supervisor uses bounded backoff, not infinite rapid retry. Generic Host fatal behavior configured deliberately; per-worker exception handler distinguishes transient adapter failures vs fatal invariant faults. UI continues if remote adapter unavailable.

### 9.3 Threading / clock discipline

WPF Dispatcher owns UI-bound collections; callbacks from background, named pipe, power/notification events dispatch only short updates. No `.Result`/`.Wait()` on UI; no async void except UI framework callbacks with explicit error boundary. DB work scheduled off UI (SQLite provider may execute synchronously even via async API). DbContext per operation/DI scope; no shared context, concurrent use, or tracked model in VM. Domain pure engines can compute off-thread on immutable DTOs. Cancellation across host/job/command, bounded queue and no lock across external await. TimeProvider for wall clock; elapsed uses monotonic ticks scoped to process/segment, never compare monotonic across boots. On sleep/lock policy pause with last known valid timestamp; if event missed, gap detection triggers Interrupted and review, not guessed credit. Store UTC milliseconds and local date/timezone for historical attribution per ERD; IANA-to-Windows mapping verified on Windows; DST tests even if default Asia/Ho_Chi_Minh no DST. Clock jump invalidates due/freshness calculations.

## 10. Persistence architecture — EF Core / SQLite

### 10.1 Data access

Use one SQLite DB per workspace in local profile, not synced drive/network share. EF mapping configuration per table, migrations centralized; write UnitOfWork owns explicit transaction, short-lived context and affected repositories, query contexts separate. `foreign_keys=ON` each connection (verify), WAL on supported local disk, `synchronous=FULL` proposed for durability target (benchmark, don't weaken silently), bounded busy timeout (proposed 2s + at most 2 retries with jitter outside transaction). WAL permits concurrent readers but one writer, not multiwriter. Ensure long readers don't block checkpoint indefinitely; monitor WAL growth and checkpoint on safe idle, no destructive forced checkpoint. Disk-full/I/O error rollback, surface recovery; no fake success. Configure optimistic concurrency using application-managed revision compare (SQLite no SQL Server rowversion). Use conditional update / EF concurrency token and affected row check, reload on conflict. Foreign key and partial unique indexes match ERD; domain ensures cross-row/graph/subtype/approval invariants. Don't use EF EnsureCreated for production. Do not run reference SQL on top of migrations.

| Logical value | Mapping / caveat |
|---|---|
| Stable ID | Guid ↔ canonical lowercase TEXT UUID, same UUID cloud; not path/code |
| UTC | DateTimeOffset ↔ Unix milliseconds INTEGER; avoid DateTime kind ambiguity |
| Local date | DateOnly ↔ ISO string; keep timezone in associated facts |
| Effort | Integer minutes; elapsed seconds integer; no per-segment rounding |
| Derived ratio | Decimal computation, persist ppm integers; threshold uses unrounded |
| Priority | Decimal strings in versioned JSON per ERD, not float compare |
| Revision | long app-managed, local and server separate; composite keys where needed |
| JSON | versioned typed serializer, validation before persistence; no polymorphic unsafe deserialization |

Store source references as safe IDs/relative paths; device bindings separately. No shadow field that conflicts with master. Index/read plan review for Portfolio, Today, Resume, notifications, outbox and dependency adjacency. Query tests use actual SQLite incl file DB WAL, FK, busy and transaction rollback; avoid relying on EF InMemory provider.

### 10.2 Migration strategy

Migration runner before host writes; exclusive maintenance lock, close other contexts, verify free disk and consistent backup, record schema version, migrate in order, verify integrity/FK + semantic checks, release lock only on success. SQLite provider has migration limitations/rebuild operations; explicit mapping checks preserve constraints/indexes/triggers and history; test abandoned EF migration lock recovery, don't drop lock without proving no migration process and checking DB. Newer schema than app => read-only recovery/export or require upgrade, no downgrade writes. Rollback is tested previous binary + verified pre-upgrade backup (warn unsynced changes after migration), not blindly execute down migration. Server migrations separate M6. Phase migration plan from ERD §12; maintain old fixture for each supported release. Schema drift test compares reference design constraints/table names with generated migration for released scope; intentional differences ADR and ERD update.

### 10.3 Local paths and retention

```text
%LOCALAPPDATA%/ProjectOS/
  config/                 # device bootstrap, not credential values
  workspaces/<uuid>/projectos.db   # -wal/-shm managed by SQLite
  secrets/                # DPAPI-encrypted blobs, user ACL, excluded from backup
  backups/<workspace>/    # versioned manifests and verified snapshots
  logs/                   # rotated sanitized diagnostics
  quarantine/             # bounded, redacted report metadata/payload if safe
  temp/                   # staging, cleanup only app-owned files
```

Portable export excludes secrets, local paths, raw agent data and logs by default. Full local backup with device paths explicit opt-in + encryption, as ERD §10. Default sanitized backup must preserve necessary canonical/history, strip bindings and local-only sensitive content with referential consistency and require relink after restore; no claim it is byte-for-byte full DB. Technical retention per ERD proposals, business history never auto-pruned. File ACL is not protection against malware in same user session; SQLite plaintext at rest unless separately approved encryption, recommend OS disk encryption.

## 11. Presentation architecture — WPF / MVVM

Feature-oriented views/viewmodels: Shell + Portfolio, Project Detail, Roadmap, Task Detail, Today, Resume, Session, Inbox, Review, Intelligence/Recovery, Settings. Detailed layout/navigation in UI_UX_DESIGN. ViewModel consumes query DTOs and dispatches commands through Application; no direct EF entity binding. Each feature owns loading/empty/error/stale/conflict states, cancellation on navigation and request generation to avoid late responses overwriting current view. `ObservableObject`, `AsyncRelayCommand` or equivalent; CanExecute is presentation hint, not business authority. Handle errors centrally and display localized reason codes; unknown displays `—` + reason, not 0%. Use virtualized lists and paging for large tasks/history; no chart rebuild every heartbeat. Status has text/icon in addition to color; keyboard focus, 100–200% DPI, Vietnamese text, screen reader labels. Main window not required for tray operations.

| UI service | Responsibility |
|---|---|
| NavigationService | Typed route and stable IDs, deep link allowlist; no arbitrary path/shell |
| DialogService | Confirm scope/acceptance/recovery/proposal, preview before destructive action |
| UiDispatcher | Marshal immutable read model updates to UI |
| ShellState | Current page, last known health, running session summary, connectivity indicators |
| TrayController | Show, Today, Resume, pause/stop session, notification center, exit; command gates still apply |
| HotkeyAdapter | Configurable Ctrl+Shift+P default proposal; collision fallback, no keyboard tracking |
| Localization | Resource keys and reason-code mapping, date/number formatting distinct from stored schema |

No direct cross-view mutable entity sharing; share read models via scoped subscriptions, unsubscribe on close. Approved plan is read-only until user explicitly starts a revision. Pending and confirmed checkpoints separate. Provide preview, reject, refresh and compare for stale proposals. For tasks with unresolved dependencies, UI offers Unblock/Clarify rather than misleading Start. Local paths opened only after validated owner action; launch IDE/folder via registered handler/known executable arguments, not arbitrary command embedded in data.

## 12. Git, manifest, agent integration and writeback

### 12.1 Ports and adapters

`IGitReader`, `IRepositoryWatcher`, `IManifestReader`, `IAgentReportReader`, `IRemoteIssueReader`, `IApprovedManifestWriter`, `IPathPolicy`. Adapters normalize observations into versioned DTOs; Application validates and maps to canonical commands/proposals. Git CLI calls read-only allowlisted subcommands, e.g. rev-parse, status --porcelain=v2 -z, log with controlled format; stable argument list (no shell interpolation), disable optional locks where supported, no automatic hooks or external diff, no fetch/push/checkout/reset/clean, no commands copied from reports. Probe Git executable/version at configuration; trusted installation path, timeout, kill child process tree, output bounds, no inherited unnecessary secrets; sanitize remote URLs and errors. Use repository root canonicalization and reparse point/symlink policy, no reading arbitrary files outside linked roots. Avoid full source diff by default. Remote GitHub/GitLab adapters optional read-only with least scope, pagination/rate limits and explicit binding. No remote credential requirement for local Git.

### 12.2 Watcher + reconciliation

FileSystemWatcher is a hint, not event ledger: duplicate/out-of-order/missing events and overflow expected. Watch selected directories/files `.projectos/` and relevant Git metadata, account for worktree `.git` indirection; exclude build output/dependency folders, do not watch whole disk. Debounce 750ms; coalesce by repo, verify current file hash and stable length/read with bounded retries, then parse. Full bounded reconciliation on startup/wake/manual/10m cadence and watcher overflow. If repo unavailable, keep last known facts + stale status, never delete project. Source path relink explicit. No repeated scan when feature disabled. Commit history facts use repo ID + object ID (do not hard-code SHA-1 length), provenance, branch and observed timestamp. Same commit reachable across branches does not create duplicate earned progress.

### 12.3 Manifest and report import

Canonical manifest structure and JSON schemas specified later in INTEGRATION_SPEC; previous sample `.projectos/project.json`, `milestones.json`, `tasks.json`, `checkpoints/`, `reports/` is supported design direction, not final schema. Markdown plan import staged as candidate; unknown table/heading format requires preview and mapping, never assume missing items deleted. Agent receives task context and emits report with schema version, stable report ID, project/task identity, source revision, status suggestion, completed/remaining/blockers/next action, evidence refs. No actual command execution or task acceptance from report. ID + canonical payload hash dedup, same ID/different hash conflict, stale input flagged. Validate file size, schema, string lengths, nested depth, type and references; quarantine sanitized invalid content or hash/error only. Never deserialize arbitrary type or load HTML/script. Agent output is untrusted; prompt injection text treated as data.

```mermaid
sequenceDiagram
    participant A as Agent
    participant W as Watcher/Reconcile
    participant P as Parser and Validator
    participant DB as Application Writer
    participant O as Owner
    A->>W: Atomic report file published
    W->>P: Read stable allowlisted file
    P->>DB: Import report metadata and candidate
    DB-->>O: Inbox proposal with evidence and reasons
    O->>DB: Approve specific hash and revision
    alt Standalone SQLite-owned change
        DB->>DB: Validate and commit accepted fields
    else Repo-owned technical change
        DB->>DB: Persist writeback intent, leave pending
        DB-->>W: Process approved intent
        W->>W: Verify source hash and atomic replace
        W->>DB: Re-read and reconcile actual postimage
    end
```

Agent Done is candidate InReview until owner acceptance rules satisfied. Agent may propose checkpoint content; latest confirmed remains canonical until explicitly confirmed. Accept/reject only approved fields; approval for one report does not authorize future reports. Source provenance travels with verified projection. No scraping agent chat logs as dependency; owner can attach explicit checkpoint. Local agent works independently; no orchestrating multiple agents.

### 12.4 Filesystem and database cannot share ACID transaction

For linked repo writeback: approval creates `writeback_intent` with base content hash/revision, allowed paths, desired postimage hash, bounded patch and intent ID, plus owner approval; no premature canonical state change. Worker verifies root/path and current base, stages temp file same volume, flushes and atomic replace where supported. Re-read target and parse, then commit projection/intent status/receipt atomically in DB. Crash after replace but before DB commit: recovery recognizes desired hash and reconciles; crash before replace: retry only if base still matches; third-party edit => Conflict, no overwrite. For multiple files there is no atomic multi-file replace: prefer single manifest envelope or explicit journal per file, verify whole group and mark pending until complete; never claim all-or-nothing filesystem operation. Owner preview and restore original staged copy where safe; if concurrent edit no rollback overwrite. Writeback does not commit/push Git. Exact contract/locking and atomic rename limitations reviewed in Integration Spec.

## 13. AI Assistant architecture (M5)

AI adds clarification, breakdown, review summaries, recovery explanations, alternative suggestions; deterministic engines remain authority. `IAiProvider` abstraction (provider-specific HTTP/SDK), `IAiContextBuilder`, `IAiOutputValidator`, `IAiBudgetPolicy`. Owner selects provider/model and enters own credential via protected storage; consumer subscriptions not assumed to include API billing. Provider failure/quota/rate limit/malformed output -> explicit error and manual flow. No recurring paid AI request or automatic provider fallback without consent. Bound input/output tokens, timeout, per-request and optional daily/monthly budget limits, provider usage/cost recorded if provided; estimate labelled estimate. Cancel and retry explicitly; retry paid calls only when safe or owner agrees unknown billing. Feature works without any AI key.

Flow: select task/recovery -> build minimal allowlisted context (IDs, scope, estimates, rule reasons, selected docs; no secrets/raw source default) -> preview data + provider/estimated cost -> owner consent -> async request -> strict JSON proposal schema and semantic validation -> compare changes/assumptions -> approve specific proposal -> same command pipeline and revision validation as manual changes. If inputs changed during inference, mark stale. Do not let provider tool-call, run code, write files or call database. Treat project/report text as untrusted content, do not follow embedded instructions. Prompt template/schema version/hash tracked; store request metadata and accepted proposal only, raw prompt/response opt-in and redaction if policy permits. AI cannot override capacity, dependency, baseline, acceptance or priority hard rules. What-if scenario uses domain engine, AI can explain result but cannot invent date or confidence.

## 14. Cloud sync architecture (M6)

No cloud connection required for M0–M5. Do not set up hosted database in foundation. Stable local IDs/revisions, transaction boundaries and source ownership prepared now. Supabase Auth identity maps existing workspace to dataset only after owner preview/confirmation; logout/disconnect leaves local data available. Cloud sync transports sanitized, eligible aggregates/history; local-only paths/raw reports/AI prompts/logs/secrets excluded. Two devices each maintain own SQLite. Remote technical projection mismatch with manifest is review conflict, not auto source rewrite.

```mermaid
flowchart LR
    L1[(PC SQLite)] --> O1[Outbox and Sync Worker]
    L2[(Laptop SQLite)] --> O2[Outbox and Sync Worker]
    O1 --> API[Validated Sync API]
    O2 --> API
    API --> AUTH[Auth and device check]
    AUTH --> PG[(Postgres aggregates and change log)]
    PG --> API
    API --> I1[Inbox and conflict review]
    API --> I2[Inbox and conflict review]
    I1 --> L1
    I2 --> L2
```

### 14.1 Server boundaries and contracts

Server logical model follows ERD §9: cloud_dataset, cloud_device, cloud_aggregate, cloud_change, device_ack, cloud_tombstone, optional owner_session_lease. Define narrow authenticated endpoints `RegisterDevice`, `PushChanges`, `PullChanges`, `AcknowledgeCursor`, `FetchSnapshot`, `RevokeDevice`, `ResolveConflict` (logical names; exact wire contract later). Proposed implementation: Supabase Edge Function or authenticated thin API validates typed command, calls restricted transactional Postgres function for CAS/atomic multi-aggregate changes. **Critical invariant enforcement server-side is non-negotiable**: Edge validation alone can race; DB transaction validates current revisions, ownership, dependency/acceptance/scope and state for affected aggregates before commit. Server cannot trust client-calculated Done or plan; design parity tests using BR vectors and relational projections where necessary. Decide M6 spike whether SQL validation or separate server domain runtime best fits complex rules; if unable to implement parity, do not expose write sync, keep cloud disabled rather than ship unsafe generic JSON last-write-wins. No service-role/secret key in desktop; authenticated owner token + publishable key. If privileged backend necessary, private schema, scoped function, verified auth/device, explicit least grants, fixed search_path and no direct arbitrary CRUD. RLS all exposed tables, two-account negative tests, no user-editable metadata authorization. Validate payload sizes, rate limits, version and allowlist. No actual Supabase deploy performed here.

### 14.2 Push / pull / conflict protocol

- Local command commits domain + sanitized outbox atomically if sync enabled. Separate local revision from base server revision. One inflight per aggregate, idempotent change ID + payload hash; group cross-aggregate changes as single validated unit. Never collapse historical approval records or reorder dependencies.
- Push obtains auth, sends bounded batch; server checks ownership, device and expected server revisions under lock, validates invariants, commits changes and monotonic per-dataset sequence + response. Same change ID/hash returns prior result, mismatch conflict. If ack lost, retry same ID, not new mutation. Local ack applied by writer with receipt/version; never mark Synced on request sent.
- Pull after cursor, paginated ordered sequence; apply envelope parents before children in one transaction. If overlaps unsent local changes, persist base/local/remote conflict + inbox and advance cursor only after durable capture. Unknown schema stops at first unsupported record (or explicit durable quarantine per future contract); never skip silently. Ack highest durably stored sequence; remote ack after local commit. Realtime optional hint, polling/reconciliation authoritative.
- Conflict UI shows base/local/remote, impacted scope and proposed options. Critical fields require owner selection and validation, no timestamp-wins. Independent append-only history merge by ID if valid. Resolution creates new version and outbox; if remote moved since preview, refresh. Delete visibility wins with conflicting edit retained; restore explicit, not auto resurrection. Freeze affected automatic execution, other projects continue.
- Offline sessions can overlap; retain both, union elapsed for analytics, require owner attribution/correction. Optional online lease advisory, expiry and token; cannot guarantee global single-session offline. Local device constraint still hard. Conflict does not erase historical time.
- Retry exponential with jitter (proposed 2s initial, max 5m, honor Retry-After), pause when auth fails/revoked, no busy loop. On restart Sending→Pending via receipt check. Restore pauses sync, verifies dataset/cursor/revisions, stale device requires full snapshot; tombstone ≥90d and all active ack or explicit revocation, no automatic history purge. Rebind different account requires explicit mapping/new workspace.

### 14.3 Network state and observable status

Disabled/Offline/Pending/Syncing/Synced/Conflict/Error independent of project health. Synced requires all relevant outbox acknowledged and pull caught up to known server watermark; UI shows last success and pending counts. Offline remains valid even after token expired for local features; auth refresh protected, revoked device prevented server-side. API compatibility min client/schema version; unsupported write disabled, allow safe read/export. No manual copy of live DB into OneDrive as sync mechanism.

## 15. Notification, Focus Guard and review orchestration

Health/Focus/Context engines generate reasoned episodes, not raw repeated toasts. Application upserts by stable project/rule/episode key, stores state in `notification_episode`, adapter attempts in `notification_delivery`; evaluate severity escalation/cooldown/snooze/quiet hours per BR. Notification center canonical even if OS disabled toasts; clicking validated notification ID routes to relevant detail, not command execution. On wake/startup aggregate missed alerts into actionable briefing; do not flood. Paused project suppresses routine neglect but review due/health remains visible. Closing tray/process means no monitoring until start. Daily/weekly review uses approved vs actual plans, session corrections, accepted facts; carry-over stable IDs, no duplicate. Focus guard uses meaningful activity and allocation windows, not editor foreground time, keylogging or commit count. For stale data show reason, do not penalize unknown.

Delivery is best-effort; Windows toast acknowledgement isn't proof owner saw it. Record attempt and OS result, not false delivery certainty. Crash between send and attempt record may duplicate; stable toast tags/group and cooldown best effort, inbox idempotent. Notification registration/activation must be tested on installed app and with OS focus settings; fallback to in-app indicators. Power/time changes trigger reevaluation independent of UI visibility.

## 16. Security, privacy and threat model

| Threat | Mitigation / residual risk |
|---|---|
| Stolen local disk | OS ACL, recommend BitLocker; full backup encrypted, SQLite not encrypted by default |
| Malware in same user session | DPAPI CurrentUser not a sandbox against same-user malware; no guarantee against compromised machine |
| Report path traversal/reparse point | Allowlisted canonical root and path components, no outside symlinks; validate at access time; bounded size |
| Command injection | Git executable + argument list, no shell, no report-driven exec; safe URI allowlist, no file opener auto-run |
| Prompt injection | Treat input as data, no tool permissions, strict schema/owner approval, minimal context |
| Secret leak in logs/Git/export/cloud | Allowlist log fields, redaction, protected credential alias only, tests with synthetic sentinel secrets |
| Malicious cloud client/cross-owner data | Auth.uid owner check, registered device, RLS/grants, server CAS + domain validation, two-account tests |
| Replay/stale approval | command receipt/hash, expected revisions, owner approval bound to exact payload, sync idempotency |
| Malicious backup/manifest | Hash + version + bounded parse + semantic validation, temp restore; checksum is corruption check not authenticity |
| Update supply-chain | Locked packages, dependency scanning, signed installer/release checks, trusted source; no unsigned silent updater |

Default no telemetry to remote. Diagnostics export preview/redaction. No tracking keyboard or screen capture. Credential setup/rotation/removal explicit; DPAPI blobs never Git or cloud/export; separate secret store ACL. Protected secret retrieval only inside adapter, no VM logging or command payload. Local auth not required single Windows user; no false app lock security promise. Cloud user token stored protected; publishable key not secret but config controlled. TLS standard validation; no accept-any-certificate. AI consent per scope/provider, show what sent, optional cost cap. Redaction not sole security: allowlist payload and exclude unknown fields. Do not store raw source code by default. Privacy policy/retention decisions owner review before M6.

## 17. Backup, restore, fault tolerance and observability

### 17.1 Backup/restore protocol

Use SQLite backup API or supported consistent snapshot, never copy live .db only in WAL mode. Default portable sanitized snapshot/export preserves all required business rows and references, strips local bindings, local-only sensitive/raw rows and aliases as policy; verify restore and relink requirements. Full backup including paths opt-in encrypted. Proposed encryption envelope AES-GCM with random nonce + strong passphrase KDF (implementation library/security review required), no home-grown crypto; if using DPAPI wrapping, mark machine/user portability limitation. No secrets even in full DB backup; encrypted backup key recovery UX must be designed. Daily 7 / weekly 4 per BR, don't delete last verified good, pre-migration verified backup. Manifest has schema/app version, timestamp, workspace ID, backup type and checksum. Restore stage temp, verify hash/decrypt/integrity_check/FK/semantic checks, schema supported; preview impact, stop workers/exclusive lock/close connections, swap safely with rollback copy and recover WAL state, then relink/reconcile/recompute. Do not overwrite current good DB on partial restore/disk full. Sync paused until explicit reconciliation against server; cannot replay old outbox blindly. Test restore, not just backup creation.

### 17.2 Error handling and recovery matrix

| Failure | Detection | Recovery / user-visible status |
|---|---|---|
| Domain validation | typed result + reasons | no commit; actionable correction |
| Stale command/proposal | expected revision mismatch | preserve both, refresh/review |
| SQLite busy | provider error | bounded retry outside transaction, report Busy |
| Disk full/I/O | failed write/backup | rollback, safe mode if DB unhealthy; free space/restore |
| Crash before/after commit | receipt + unclean session | retry same ID; no double action; reconstruct derived state |
| Sleep/clock jump | power events + heartbeat gap | pause/interrupted, no downtime credit; catch-up |
| Git process hangs | timeout/exit | kill process tree, last-known stale, retry manually/periodic |
| File watcher overflow | Error event | full reconcile, no data delete |
| Invalid report | schema/hash/path validation | quarantined reason, preserve last accepted |
| Writeback partial/crash | durable intent + base/postimage hashes | reconcile or conflict, no premature completion |
| AI/network outage | adapter timeout/auth/429 | manual fallback, no auto mutation; consent for retry |
| Sync ack lost | idempotent ID | retry, prior receipt returned |
| Sync conflict | version/overlap | capture versions, affected auto-plan gate, review |
| Migration failure | version/integrity | block workers, verified backup/upgrade recovery |
| OS notification blocked | registration/send failure | inbox remains available, no claimed delivery |

### 17.3 Logging and diagnostics

Structured local logs with UTC, level, component, operation, correlation ID, safe workspace/project ID, duration, outcome/error code; never raw prompts, tokens, credentials, full paths/remote URL secrets, report contents. Redact exception messages and process stderr; retain sanitized trace for debug with opt-in export. Audit vs diagnostics separated: business mutations immutable audit in SQLite, technical logs rotated outside DB. Suggested rotation 10MB/file, max 5 active files plus configurable 30d retention (whichever tighter); benchmark. Health screen includes DB/migration version, worker last run/success/error, queue backlog, cache freshness, last backup verified, repo scan and sync pending/conflicts; no remote telemetry default. Performance measurements cold/warm start, query/eval duration, worker idle CPU/memory, queue latency, WAL size. Do not log every heartbeat at Info. Correlation trace across command -> audit -> evaluation -> notification/intent.

## 18. Deployment and Windows lifecycle installation

Development: `dotnet restore`, build/test on Windows x64 CI, run WPF from IDE/CLI; lock SDK and package versions. First release self-contained x64 folder for dogfood; no auto-start unless owner opts in. Production installer choice spike MSIX vs per-user unpackaged signed installer: test startup registration, toast activation, upgrade, uninstall/retain data, non-admin install and runtime prerequisites. Prefer minimal per-user privilege, no background service. Store program files separately from %LOCALAPPDATA% data; uninstall prompts preserve/export data, never silently delete workspace. Startup registration via supported per-user mechanism matching chosen packaging; remove only own registration on disable/uninstall. Default close hides to tray with first-use explanation. Hotkey registration collision safe. Update manual signed package initially, stop app, pre-upgrade backup/migration and smoke; later automatic updater only if explicit scope review, signature/checksum/rollback tested. No forced restart while session active. Build version + schema version + rule version visible; app version distinct from manifest/sync schema versions. Release note known issues and rollback steps. No production installer or build created by architecture document.

## 19. Testing strategy and CI gates

| Test layer | Focus | Release gate |
|---|---|---|
| Domain unit | BR-T01–64, deterministic clock, unknown, graph cycles, state transitions, threshold precision | All released rules pass |
| Application | handlers, ownership, approval, stale revision, idempotency, failure/cancel, event ordering | No mutation outside gates |
| Persistence | real SQLite constraints, FK, partial unique, transactions, migrations and restore | Released schema and historical fixtures valid |
| Integration | temp Git repo, malicious paths/report JSON, watcher overflow, timeout, writeback crash stages, fake HTTP/AI | No untrusted execution/secret leaks |
| Sync (M6) | two devices offline, push/pull replay, CAS, cursor, tombstone, overlap, RLS/two users, server parity | Cloud disabled until passing |
| Desktop | dispatcher, tray/close/exit/hotkey, startup/sleep/crash, accessible navigation, error states | Windows target test machine |
| Performance | seeded 20 projects/10k tasks + representative history, 10min idle, warm/cold timings | NFR thresholds or documented owner-approved adjustment |
| Architecture | allowed assembly dependencies, no EF/UI in Domain, canonical write routes | CI fails circular/forbidden dependencies |

CI pipeline: restore locked -> build warnings policy -> unit and architecture -> relational integration (temp file) -> security fixtures/static scan -> Windows UI smoke -> package/sign/release verification. Cloud tests only M6 with isolated local/test project, never production credentials; no paid AI live calls in standard CI. Store test logs sanitized. Coverage target proposed ≥85% critical domain rule branches, not blanket percent replacing business vectors. Fault injection points: before commit, after commit before receipt delivery, before/after external write, before/after cursor commit, during migration/restore. Use synthetic fixtures; no owner's actual source/secrets. Detailed test IDs and steps in TEST_PLAN. NFR results not measured here; ERD reference smoke tests only prior artifact.

## 20. Delivery architecture and vertical slices

| Milestone | First useful slice / components | Explicit exit gate |
|---|---|---|
| M0 Foundation | Host, shell/tray, SQLite migration infrastructure, settings, receipt/audit, backup, safe mode | Start/hide/reopen/exit/restart, migration+restore, no optional adapter needed |
| M1 Portfolio | Project/goal/milestone/task/AC, baseline revision, basic dashboard/progress, minimal manual planning action | Create/import 3 projects, calculate scope gap, accept task/milestone, dashboard useful |
| M2 Continuity | Session segments, checkpoint/Resume, clarity/dependency, blocker/action | Switch between projects, resume after restart, Pending/Confirmed; dogfood managing Project OS |
| M3 Personal PM | Health/priority/capacity, Today approval, daily review, notifications, forecast unknown handling | Plan within capacity, hard gates, carry-over, no overwrite |
| M4 Developer Automation | Git watcher/reconcile, report inbox, source binding/writeback, weekly review/focus | Git facts never Done, replay/invalid reports safe, neglect/allocation alerts |
| M5 Forecast & AI | Forecast/what-if/recovery, confidence, optional AI provider/clarify | Shared capacity, unknown cases, owner approval, privacy/AI fallback |
| M6 Cloud & Full Release | Sync outbox/inbox, server validation/RLS, backup/restore conflicts, packaging/performance | Offline+multi-device tests, all FR/NFR and release checklist |

M1 basic progress and health warnings do not pretend full forecast exists; unavailable outputs labelled not yet supported/Unknown. M0 migration includes only foundation tables required by first slices; new tables introduced in next release with reviewed migration dependency order. Feature flags distinguish NotImplemented, Disabled, Available, Degraded, not silent no-op success. Early vertical slices include actual UI, persistence, unit/integration tests, not only infrastructure. M1/M2 dogfood before optimizing integrations. Roadmap/tasks later define concrete estimates/dependencies. No 34–54h commitment for full product.

## 21. Traceability matrix (PRD / workflow / architecture)

| Requirement IDs | Workflow(s) | Primary architecture sections / owner | Milestone |
|---|---|---|---|
| FR-001–006 | WF-01–03 | §5,7,10,11 Portfolio | M1 |
| FR-010–016 | WF-04–05,11–12 | §5,7,8,10 Scope/Portfolio/Planning | M1 |
| FR-020–025 | WF-06,12,19 | §8,10,11 Intelligence | M1/M5 |
| FR-030–035 | WF-09–10,15 | §7,9,10,12 Execution | M2/M4 |
| FR-040–045 | WF-06–08,17–18 | §7,8,11,15 Planning/Execution | M3/M4 |
| FR-050–053 | WF-07–08,18 | §8,11 Priority/Planner | M3/M4 |
| FR-060–065 | WF-02,13–14 | §12 Integration | M4 |
| FR-070–073 | WF-15–16 | §9,15 System | M3/M4 |
| FR-080–085 | WF-05,19–20 | §8,13 Domain/AI | M2/M5 |
| FR-090–094 | WF-21–22 | §9,10,14,16–18 System/Sync | M0/M6 |

NFR-01 Windows startup/single-instance §9,18; NFR-02/03 performance §1,8–11,17,19; NFR-04 recovery §7,10,17; NFR-05 offline §3,12–14; NFR-06 security §14,16; NFR-07 diagnostics §17; NFR-08 untrusted input §12,13,16; NFR-09 accessibility §11; NFR-10 tests/release §18–20. WF-01–22 mapped; acceptance scenario exact mappings inherited from USER_WORKFLOW and BR, test plan will expand. This matrix provides architectural coverage, not completed implementation.

## 22. Maintainability, scalability and trade-offs

| Decision | Benefit | Cost / mitigation |
|---|---|---|
| Modular monolith | Easy deploy, local transactions, low operations overhead | Boundaries can erode; architecture tests and explicit owners |
| WPF/.NET | Familiar C#, mature desktop controls, no browser runtime | Windows-only; UI bindings/test complexity; keep core portable |
| SQLite one writer | Predictable consistency, simple backup | Serialized writes bottleneck; short transaction, read snapshots, no network inside writer |
| Revision history | Baseline preserved, audit explainability | More tables/queries; index and explicit retention, no history rewrite |
| Pure engines | Reproducible test vectors, no LLM dependency | Need snapshot loading and invalidation; profile before incremental complexity |
| Git file protocol | Agent-agnostic, offline, no mandatory token | Event loss/format drift/source races; reconcile and schema version |
| Optional sync | Multi-device without core network dependency | Hardest feature: server validation + conflicts; isolate M6 and gate release |

Easy to extend: new provider, Git adapter, rule version, UI view, report schema version. Moderate: task types, forecast algorithm, new scope rules (must preserve historical semantics). Hard: split Portfolio/Planning into separate services or DBs because atomic acceptance/scope/graph and cross-project planning; distributed transactions/sagas would change failure model. No claim microservice-ready without refactor. If later need server compute, pure Domain/Application ports help reuse, but C# domain vs SQL/Edge parity and authorization need explicit design. If RAM/CPU fail targets, first profile startup services, lazy UI, snapshot/query cost, watcher cadence and allocations; avoid changing correctness for speed. Scale 20 projects/10k tasks is target not max; benchmark more only when real need. Avoid premature generic abstractions, dynamic plugin loading, message bus, event sourcing, background daemon.

## 23. Open decisions, implementation notes and owner approval

| Decision | Proposed default / required spike | Latest decision stage |
|---|---|---|
| Exact .NET SDK, package versions | .NET 10 LTS / compatible EF10, lock verified versions | M0 |
| WPF tray/notification packaging | NotifyIcon wrapper + Windows App SDK; test installed activation | M0/M3 |
| DB durability and worker tuning | WAL + FULL, bounded queue/retry/cadence, benchmark NFR | M0/M3 |
| Backup format / encryption / key recovery | Sanitized portable default, full encrypted opt-in; verify roundtrip and restore | M0 |
| UI navigation and notification UX | Typed routes and reason messages, final interaction in UI_UX | Next document |
| External schema/manifest layout | Final JSON schemas, canonical hashing, writeback locking, remote API contracts | INTEGRATION_SPEC |
| AI provider and pricing/budget | Opt-in BYOK; no recurring AI | M5 |
| Cloud server validation design | Edge/RPC vs dedicated validated service; parity and RLS gates | M6 spike |
| Installer / signing and upgrade | Per-user, self-contained, signed before distribution, manual update | M6 |
| Timelines and estimates | Re-estimate by vertical slice, not earlier prototype hours | ROADMAP/TASKS |

Design draft, not implemented. No compilation, Windows benchmark, EF migration generation, remote API test, cloud deployment or end-to-end test claimed. New architectural choices (single writer queue, .NET 10, Toolkit MVVM, Generic Host, DPAPI, packaging, suggested operational thresholds) require owner review and prototype validation. Full scope unchanged; feature delivery staged. If later spec conflicts with upstream, document ADR and revise both, don't let coding agent silently decide. Treat ERD reference as schema baseline, not migration. Exact names/pseudocode are intended for implementation guidance, not compilable production code. No access to actual repositories; examples synthetic.

## 24. Technical references and verification

Official docs checked 2026-12-07 (architecture-level decisions, recheck versions at implementation):

- .NET support policy: https://dotnet.microsoft.com/en-us/platform/support/policy — .NET 10 LTS supported; choose supported patch.
- Generic Host: https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host — host/service lifecycle.
- WPF threading: https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model — Dispatcher/thread affinity.
- EF Core DbContext: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/ — operation-scoped context, no concurrent operations.
- SQLite provider limits: https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations — migrations/type limitations.
- EF migration application: https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying — migration considerations.
- SQLite WAL: https://sqlite.org/wal.html — local disk WAL and concurrency/busy.
- SQLite backup API: https://www.sqlite.org/backup.html — consistent backup.
- FileSystemWatcher overflow: https://learn.microsoft.com/en-us/dotnet/api/system.io.internalbufferoverflowexception — reconcile missed events.
- Windows notifications: https://learn.microsoft.com/en-us/windows/apps/develop/notifications/ — desktop notification approach.
- .NET app notification registration: https://learn.microsoft.com/windows/apps/develop/notifications/app-notifications/app-notifications-dotnet — WPF activation spike.
- Supabase changelog: https://supabase.com/changelog.md — SDK/API evolution; recheck M6.
- Supabase API keys: https://supabase.com/docs/guides/getting-started/api-keys — publishable client key, secret server-only.
- Supabase RLS: https://supabase.com/docs/guides/database/postgres/row-level-security — ownership policies and grants.
- Supabase functions: https://supabase.com/docs/guides/database/functions — invoker/definer and execute grants.

## 25. Definition of Done — System architecture design

- [x] Scope M0–M6 and exclusions preserved; source ownership follows PRD/ERD.
- [x] Layer dependencies, solution folders, module ownership, runtime and data boundaries defined.
- [x] Command/transaction/receipt, pure engines, evaluation freshness and deterministic pipeline specified.
- [x] Windows lifecycle, background jobs, offline, Git/AI/Sync fault handling and privacy addressed.
- [x] EF SQLite mapping, migration, backup/restore and cloud contract boundary defined.
- [x] Performance, architecture tests, deployment gates, maintainability and trade-offs documented.
- [x] FR/NFR/WF architectural traceability and unresolved decisions identified.
- [ ] Owner review of proposed choices.
- [ ] Implementation spikes and real Windows profiling; actual tests in downstream milestones.

**Next:** UI_UX_DESIGN.md — screen inventory, navigation, component/state patterns, dashboard/Today/Resume/inbox/roadmap/forecast/review wireframes and accessibility; then INTEGRATION_SPEC.md, ROADMAP.md, TASKS.md, TEST_PLAN.md.
