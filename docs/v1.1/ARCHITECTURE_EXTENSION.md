# PROJECT OS — ARCHITECTURE_EXTENSION v1.1

**Document revision:** 1.0 Draft | **Product target:** v1.1 | **Status:** design, owner review pending

**Authority:** Extension của `SYSTEM_ARCHITECTURE.md` v1.0, đọc cùng ba shared docs và năm tài liệu v1.1 đã soạn. Không thay đổi 56 FR, 78 task, 70 core tables hoặc release scope v1.0. Mọi compatibility change có chi phí phải được owner phê duyệt bằng CR trước khi cập nhật baseline. Kiến trúc, tên class và port trong tài liệu là thiết kế đề xuất, không phải source code đã build. Provider-specific wire DTO/CLI, phiên bản SDK, Windows isolation và giới hạn thực tế phải được xác minh ở INTEGRATION_EXTENSION và technical spikes. Auto hidden/disabled; không có đường thực thi Auto ở v1.1.

## 1. Goals, non-goals and architectural invariants (AWA-01)

- Local-first, WPF .NET 10 LTS, MVVM, Generic Host, EF Core/SQLite; kế thừa lựa chọn v1.0, không nâng framework chỉ vì agent feature.
- Một task UUID, một acceptance authority, một human work session model, một nguồn dữ liệu technical master theo core. Không duplicate task/progress/priority/capacity để phục vụ Agent Workspace (AW).
- Manual hoạt động không cần provider runtime, không cần API credential, không cần cloud. SemiAuto là điều phối có owner approval hữu hạn, không phải autonomous agent. Mode là preference, không phải authorization.
- Giữ app responsive khi agent chạy lâu, treo, mất mạng hoặc output lớn. Không giữ database writer lock qua subprocess, network, UI prompt hay đọc/hash repo.
- Runtime authority local, không được tạo từ sync, restore, import, notification hoặc AI proposal. State không xác minh được => Unknown + retain reservations; fail closed cho managed dispatch, không chặn core/Manual an toàn.
- Không tự chạy shell command từ prompt/report, không UI automation riêng tư của vendor, không blanket permissions, không tự merge/push/deploy, không tự rollback source. Worktree chỉ là isolation thay đổi code, không phải security sandbox.
- Chưa thực hiện C# build, EF migration, Windows provider test, sandbox escape test, hay cloud rollout. Reference schema đã có bộ kiểm tra riêng; không suy ra runtime an toàn từ SQL PASS.

Quality scenarios: một lỗi adapter không làm Today/Portfolio mất khả năng đọc; double-click/replay không tạo thêm attempt; crash giữa marker và provider response không tự chạy lại; Manual takeover chỉ cho phép ghi sau xác minh writer an toàn; task Done chỉ từ core owner acceptance; old DB restore không tự kích hoạt queue; Auto bị chặn ở config, command, persistence và execution boundary.

## 2. System context and deployment topology (AWA-02)

```mermaid
flowchart TD
    O[Owner] --> W[WPF Shell and tray]
    W --> A[Core and AW Application]
    A --> D[(SQLite single local database)]
    A --> B[Protected payload store]
    A --> P[Existing AI proposal port]
    A --> C[Local execution coordinator]
    C --> R[Verified provider adapter]
    R --> X[Owned provider process or official service]
    X --> F[Approved worktree or snapshot]
    X --> E[Bounded events and report collector]
    E --> A
    O --> M[External Manual IDE or chat]
    M --> E
    A --> S[Existing core sync only]
```

Một interactive user process chạy trong Windows session, không cần elevated Windows Service, không web server/port riêng, không distributed agent scheduler. Main window hide giữ host sống; Exit kết thúc host theo quy trình §12. Agent provider subprocess/service là external side effect, không có chung transaction/lifecycle với host. Một designated dispatch device theo policy; không coi SQLite hoặc cloud core sync là distributed lock. Không hỗ trợ auto failover sang laptop khi PC offline/không xác minh được state. Nếu sau spike cần helper process để sandbox/contain process tree thì đưa ADR riêng, không thêm daemon mặc định. Provider remote execution chỉ được bật nếu capability chứng minh quyền, stop, correlation và isolation phù hợp; nếu không Manual.

Không kỳ vọng Agent session do app tạo xuất hiện trong GUI vendor. UI chỉ hiện ID/summary/output do adapter xác minh, hoặc Manual do owner ghi nhận. Không scraping lịch sử chat cá nhân. Không tự sign in/đổi account/upgrade subscription hoặc phát sinh phí ngoài grant. AI proposal client khác execution client; proposal client không sở hữu runtime permission.

## 3. Solution structure and dependency directions (AWA-03)

Giữ sáu production projects hiện tại. Bổ sung feature folders ở v1.1, không tạo chúng khi thực hiện T001 chỉ để dự phòng.

```text
src/
  ProjectOS.Domain/
    AgentWorkspace/
      Configuration/          # ModePolicy, PolicyRevision, Capability facts
      Assignment/             # Chain, Stage, Assignment, stage outcome
      Context/                # Packet identity, Recipe constraints, Artifact facts
      Authority/              # Grant, member, validity, denial reasons
      Dispatch/               # Queue, Intent, Run, Session, transition guards
      Resources/              # Budget arithmetic, Slot, WriterLease policy
      Handoff/                # Report verification facts, result, acceptance gate
      Recovery/               # Stop precedence, recovery rules
  ProjectOS.Application/
    AgentWorkspace/
      Abstractions/           # Ports, scoped read/write contracts
      Configuration/Commands/
      Assignment/Commands/
      Preparation/            # PM selection, context assembler, renderer
      Authority/Commands/
      Dispatch/Commands/      # Claim, mark, observe, settle, stop
      Reports/                # Adapter -> core inbox, role validation
      Handoff/Commands/
      Recovery/Commands/
      Queries/                # Read models, reason/provenance
  ProjectOS.Contracts/
    AgentWorkspace/V1/        # future pinned DTO/schema at integration step
    AgentReport/V1/           # unchanged legacy decoder
  ProjectOS.Persistence/
    AgentWorkspace/           # mapping, repo, projections, local-only policy
    Migrations/               # additive staged migrations
  ProjectOS.Infrastructure/
    AgentWorkspace/
      Hosting/                # scheduler, execution coordinator, worker loops
      Providers/Codex/        # official integration after spike
      Providers/Claude/       # official integration after spike
      Process/                # owned child tracking, cancel, bounded IO
      Workspace/              # canonical paths, locks, artifact snapshots
      Storage/                # protected blobs, local fence, retention
      Security/               # enforcement, capability probing, redaction
  ProjectOS.Desktop/
    Features/AgentWorkspace/  # board, settings, queue, monitor, review, recovery
    Features/...              # extend existing Today, Resume, Portfolio
tests/
    ProjectOS.Domain.Tests/AgentWorkspace/
    ProjectOS.Application.Tests/AgentWorkspace/
    ProjectOS.Persistence.Tests/AgentWorkspace/
    ProjectOS.Integration.Tests/AgentWorkspace/
    ProjectOS.Architecture.Tests/
    ProjectOS.Desktop.Tests/AgentWorkspace/
    fixtures/agent-workspace/ # synthetic reports, repo, race fixtures
```

```mermaid
flowchart TD
    Desktop --> Application
    Desktop --> Infrastructure
    Desktop --> Persistence
    Application --> Domain
    Application --> Contracts
    Persistence --> Domain
    Persistence --> Application
    Infrastructure --> Application
    Infrastructure --> Contracts
```

Arrows ở đây là **compile-time reference direction** (composition root có thể tham chiếu concrete adapter). Domain không tham chiếu WPF/EF/vendor/OS, không I/O. Contracts không phụ thuộc runtime SDK/DB; Infrastructure không write core tables trực tiếp; Persistence không biết provider. Application không tham chiếu Infrastructure/Persistence/Desktop. UI nhận immutable DTOs và gửi typed commands; không có `Process.Start` hoặc DB connection trong ViewModel. Worker là Infrastructure orchestration với quyền gọi các command use case đã định nghĩa, không gọi thẳng EF repository. Core không phụ thuộc AW namespace cho engine tính toán. Điểm mở rộng acceptance dùng guard port ở Application composition (v1.1 registration; core semantics preserved, no-op only when AW truly not applicable). Không tạo một `AgentWorkspaceService` khổng lồ.

Architecture tests: kiểm tra project graph, forbidden namespace dependencies, không vendor types trong Domain/Application/Contracts, không AW table access từ Core Intelligence, không adapter registration ở Manual-only host, không direct launch entry ngoài coordinator, không sync serialize AW entities theo convention. Các test compile/source và review DI graph bổ sung nhau; không tuyên bố namespace test bảo đảm sandbox.

## 4. Module ownership and shared core seams (AWA-04)

| Module | Authority / owned behavior | Reused core | Physical ownership (ERD) |
|---|---|---|---|
| Configuration & capability | effective mode, profiles, runtime device, fences, observations | Workspace/device, audit | aw_schema_info, aw_runtime_control, aw_policy_revision, aw_task_fence, aw_profile, aw_profile_revision, aw_capability_snapshot |
| Assignment & role workflow | stage DAG, assignment revisions, manual observation | work_node/task identity, readiness/WIP | aw_chain, aw_stage, aw_stage_dependency, aw_assignment, aw_manual_observation |
| Preparation | prompt/template revisions, packet sources, pinned artifact | task context, Git, checkpoint, document refs | aw_prompt_template, aw_prompt_revision, aw_context_packet, aw_context_source, aw_artifact, aw_artifact_entry |
| Authority & dispatch | grant, exact members, ordered queue, intent and claim | owner command receipts, audit | aw_grant, aw_grant_member, aw_queue, aw_intent |
| Runtime & isolation | session/run, events/control, workspace writer | local paths, system host | aw_session, aw_run, aw_run_event, aw_run_control, aw_workspace_binding, aw_writer_lease |
| Resource accounting | cap, reservation, usage | core human time read only | aw_budget_limit, aw_budget_reservation, aw_usage_event |
| Result & handoff | reports, stage result, evidence invalidation, owner acceptance links | agent_report, evidence, acceptance, checkpoint, proposal | aw_report_link, aw_stage_result, aw_result_invalidation, aw_handoff, aw_evidence_link, aw_acceptance_link, aw_checkpoint_link, aw_pm_proposal_link |
| Recovery & diagnostics | uncertainty reconciliation, protected refs | backup, notifications, audit | aw_recovery_case, aw_diagnostic_blob |

41 bảng có một logical owner; cross-feature writes thông qua transaction orchestrator, không direct cross-table write bởi UI/worker. Core modules vẫn giữ ownership toàn bộ 70 bảng. Use case AcceptTask dùng chung unit of work để commit core acceptance và aw_acceptance_link; không tạo second acceptance record hay bypass existing mandatory AC. Một task không có active/applicable AW workflow vẫn được nghiệm thu theo core. Với task có approved role chain, guard kiểm tra required stages/artifact/evidence trước core commit; app không được xóa chain nhằm bỏ qua guard. Owner-authorized chain revision được audit, vẫn không cho accept known fail. Core Task state transitions, revisions, reopened dependents, plan scopes/B0, technical source ownership giữ nguyên. Không ghi status execution vào technical manifest v1.

Cross-module ports đọc snapshot theo task UUID, source revision, accepted prerequisite facts, plan head, current artifact and readiness. Core command APIs giữ owner authority; service identity của worker chỉ có quyền thực hiện exact preapproved start/rework ở claim (AW-TX-05), không có AcceptTask. AI/agent output là untrusted facts/proposals. Existing notification dedup, settings, backup, audit được tái sử dụng; AW không tự gửi notification trên mỗi token/event.

## 5. Domain model and state machines (AWA-05)

Aggregate boundaries đề xuất theo transaction/invariant, không ánh xạ một table thành một aggregate mặc định.

| Aggregate / root | Child data and invariants |
|---|---|
| RuntimeControl | device epoch, enabled flag, emergency/recovery latch; no Auto; current fence |
| PolicyRevision / Profile | immutable revision facts; preference separate from grant; archive preserves history |
| RoleChain | stage graph no cycles; mandatory stages and roles pinned; assignment generation |
| ContextPacket / Artifact | immutable bytes reference, source hashes, approved recipe/lineage; no in-place edit |
| Grant | finite members, allowed roles/tasks/workspaces, caps, expiry, approval hash; terminal state monotone |
| Queue / DispatchIntent | explicit order; generation and attempt identities; only approved members; no retry after possible effect |
| Run / Session | one run per attempt; correlated provider identity; verified terminal vs writer safe; separate resource release |
| BudgetLedger | known spend + held reservations; no negative arithmetic; unknown hold |
| StageResult / Handoff | role evidence tied to exact artifact; invalidation append-only; acceptance package separate |
| RecoveryCase | unknown side effect, evidence, owner decision, resolution; no arbitrary release |

Value objects: TaskRef(ProjectId,TaskId,Revision), StageRef(ChainId,StageId,Generation), ArtifactRef, PacketDigest, RecipeDigest, AuthorityFence(DeviceId,Epoch,TaskGeneration,GrantRevision,ClaimGeneration), ProviderSessionRef, CanonicalWorkspaceKey, PermissionSet, UsageAmount(Unit,Value,Quality,Currency,Source), TimeBounds, DenialReason. All persisted IDs stable UUID; display Txxx not keys. UTC for expiry and events, TimeProvider monotonic duration while measurable; clock rollback/untrusted -> block expiry-sensitive dispatch, never extend grant silently. Numeric units align ERD (seconds, tokens integers, cost micros conservative, actual decimals/currency provenance). Checked arithmetic; no mixing currencies or token subsets.

State machines are normative in AW-BR-016–018, 028, 033–034, 039–040, 050–054 and ERD constraints; do not invent simplified enums from UI. Examples: Intent `Claimed` -> `Launching` only after preflight and durable marker; `NeedsReconciliation` not retryable absent proof; terminal run doesn't necessarily release slot. Assignment lifecycle distinct from report validation (quarantine/review). Manual observation is owner-supplied fact, not a managed Run. Stage pass ≠ acceptance. Model tests should reject every unlisted transition and verify no side effects on denial.

## 6. Application commands, queries and authority (AWA-06)

Use core command envelope (command ID, actor/source, expected revision, correlation, reason, workspace) plus AW scope/task/generation where applicable. Actor derived from trusted app interaction or narrowly scoped worker identity, never from arbitrary JSON `owner=true`. IDs/immutable digest set once, duplicate same payload returns receipt; different payload same ID conflict. Result reasons per AW-BR-061, not generic success/fail boolean. Commands below are proposed names, map to existing handlers where possible.

| Command family | Caller / guard | Side effect or persistence |
|---|---|---|
| ConfigurePolicy, EnableRuntime, DisableRuntime, ArchiveProfile | Owner, supported modes and capability | AW-TX-01/02; fence/pause; no launch |
| CreateChain, Assign, Reassign, RecordManualObservation | Owner, eligible role/workflow | AW-TX-02; no managed run for manual |
| BuildPacket, EditPacket, ExportPacket | Owner or approved preparation worker; selected sources only | AW-TX-03; protected blob and immutable packet; export user chosen |
| ProposeAssignment, AnalyzeReport | AI PM or deterministic candidate service; typed proposal | existing proposal inbox, AW link; no execution rights |
| ApproveDispatch, ApproveQueue | Owner exact preview/recipe, finite bounds | AW-TX-04; persist members/caps and owner receipt |
| ContinueQueue | Owner (normal dependency gate exception only under active grant) | revalidate, no implicit permission expansion |
| ClaimAndReserve | Runtime worker only, eligible current candidate | AW-TX-05 all-or-none; optionally authorized core start/rework |
| MarkLaunching | Runtime coordinator after volatile preflight | AW-TX-06 before provider request |
| ObserveRun, ReconcileRun | adapter observations via normalized event handler | AW-TX-07; verify ownership/event provenance |
| RecordTerminal, SettleReservations | reconciler, verified evidence | AW-TX-08; release proofs separate |
| IngestReport, ReviewReport | bounded collector / owner reviewer | AW-TX-09, core dedup and aw link |
| ValidateStage, PrepareHandoff | owner or deterministic approved stage gate | AW-TX-10; creates draft or approved member candidate only |
| AcceptTask, ReopenTask | owner core command | AW-TX-11, owner-only; no worker accept |
| PauseQueue, RevokeGrant, EmergencyStop, ResetStop | owner; safety worker may fence/stop only | AW-TX-12; cancel outside writer; reset ≠ continue |
| TakeOver, ConfirmManualRelease, ResolveRecovery | owner; verified stop or external attestation as applicable | AW-TX-13; no fake terminal state |
| RecoverStartup, Restore, Migrate | lifecycle host, maintenance owner approval | AW-TX-14; disabled fence first |
| RecordUsage | verified normalized adapter event | AW-TX-15; reserve/spend, stop flag |

Query models: `AgentWorkspaceOverview`, `EffectivePolicyView`, `AssignmentBoard`, `PacketPreview`, `GrantPreview`, `QueueDetail`, `RunDetail`, `RecoveryInbox`, `ArtifactComparison`, `AcceptancePackage`, `UsageCoverage`, `ProviderCapabilityView`, `CoreAgentActivitySummary`. All expose source/observed time, revision, stale/unknown and reason. Projection is read-only, not authority for launch. UI must re-read command result on optimistic concurrency conflict. Query paging and virtualized lists, no full raw log retrieval on board. Never send provider token secrets through DTO/UI diagnostics.

## 7. Ports and adapter contracts (AWA-07)

Illustrative C# signatures (not compilable standalone and not final vendor SDK). All I/O async, cancellable; `CancellationToken` cancellation of request doesn't prove child stopped. Domain methods use explicit time/snapshot; typed provider results classify `VerifiedStarted`, `VerifiedNoEffect`, `Uncertain`, not just bool. Start and resume consume a validated launch ticket, not a string command. Ticket cannot be minted by UI/AI/report; validated against durable current authority on coordinator boundary. Strong typing protects app design, not security against compromised OS process.

```csharp
public interface ICoreWorkSnapshotReader {
    Task<CoreWorkSnapshot> ReadAsync(TaskRef task, CancellationToken ct);
}
public interface IContextSourceReader {
    Task<BoundedSource> ReadPinnedAsync(SourceRequest request, CancellationToken ct);
}
public interface IArtifactVerifier {
    Task<ArtifactCheck> VerifyAsync(ArtifactRef artifact, CancellationToken ct);
}
public interface IProviderCapabilityProbe {
    Task<CapabilitySnapshot> ProbeAsync(ProviderBinding binding, CancellationToken ct);
}
public interface IManagedAgentAdapter {
    Task<LaunchOutcome> StartAsync(ValidatedLaunchTicket ticket, CancellationToken ct);
    Task<LaunchOutcome> ResumeAsync(ValidatedLaunchTicket ticket,
                                    ProviderSessionRef session, CancellationToken ct);
    IAsyncEnumerable<ProviderObservation> ObserveAsync(RunCorrelation run, CancellationToken ct);
    Task<StopRequestOutcome> RequestStopAsync(RunCorrelation run, CancellationToken ct);
    Task<ReconcileObservation> ReconcileAsync(RunCorrelation run, CancellationToken ct);
}
public interface IWorkspaceEnforcer {
    Task<PreflightResult> VerifyAsync(WorkspaceSpec workspace,
                                    PermissionSet permissions, CancellationToken ct);
}
public interface IProtectedPayloadStore {
    Task<PayloadRef> PublishAsync(BoundedPayload bytes, CancellationToken ct);
    Task<BoundedPayload> ReadVerifiedAsync(PayloadRef reference, CancellationToken ct);
}
public interface IDeviceFenceStore {
    Task<FenceSnapshot> ReadAsync(CancellationToken ct);
    Task<FenceSnapshot> AdvanceDisabledAsync(FenceReason reason, CancellationToken ct);
}
```

Additional ports: `IUsageNormalizer`, `IReportDecoder`, `IProviderPermissionResponder` optional capability, `IOwnedProcessSupervisor`, `IContextTokenEstimator` (quality labeled), `IWorkerClock`, `ICoreAcceptanceGuard`, `IRuntimeDiagnostics`. `IManualContextExchange` export/import only; **does not implement IManagedAgentAdapter**, so no accidental Manual Start call. `IAiProvider` existing proposal adapter kept separate. Adapter registration allowlisted, capability snapshot keyed provider/adapter version, auth identity ref, host/OS, model, tested features, observation expiry. No arbitrary plugin executable string loaded from profile. Runtime coordinator obtains adapter by verified binding; unknown/unavailable -> fail closed. Provider session ID opaque and scoped; never use display title as identity.

Provider port capability matrix to verify (not assume): official headless/new session, exact resume, output/event schema, request correlation, liveness/reconcile, cancel including descendants or remote work, interactive approval response, authenticated identity/quota, write/read boundaries, network/tool restrictions, verified usage and hard caps. Codex CLI/SDK/App Server and Claude Code CLI/SDK are candidates only; choose one supported integration per provider after spike. No API key/subscription equivalence assumed. No live provider verification in this design step. Integration document must pin versions, supported flags/wire contract, failure semantics and Windows smoke evidence; absence of any required safety enforcement disables managed provider, Manual remains available.

## 8. PM, context builder and approval architecture (AWA-08)

```mermaid
flowchart LR
    S[Core consistent snapshot] --> E[Deterministic eligibility and priority]
    E --> P[Candidate assignment draft]
    P --> B[Context builder]
    P --> AI[Optional AI PM proposal]
    AI --> V[Typed proposal validation]
    V --> B
    B --> R[Role template renderer]
    R --> U[Owner preview]
    U --> G[Grant and intent commit]
    G --> Q[Dispatch coordinator]
```

PM Engine reuses v1.0 readiness/dependency, health/priority and task clarity facts; no new independent priority score or human forecast recalculation from agent time. Filter eligible task first, then propose agent role/profile matching capability. If blocked, offer clarify/unblock actions rather than launch. Draft for future dependent task may be created early, but actual acceptance gate rechecked at claim. AI PM can propose ranked assignments, breakdown, blocker summaries and next steps through existing consent/budget/schema boundary, cannot invoke dispatcher. Invalid/timeout proposal falls back deterministic/manual. AI does not silently mutate approved plan or queue order.

Context pipeline: (1) capture core revisions/read snapshot; (2) identify mandatory task objective/scope/out of scope/input/output/AC/dependencies/next action/estimate/checkpoint/rule/test refs; (3) select role-specific relevant sources with allowlist, revision/hash/provenance and reason; (4) read bounded bytes outside writer with safe canonical paths, redact sensitive values, pin artifact; (5) deterministic template render with mandatory variable validation, distinguish data sections from instruction; (6) calculate UTF-8 bytes and labeled token estimate, reject if mandatory material exceeds configured cap; (7) owner preview exact bytes/data destinations or recipe; (8) publish protected blobs then commit immutable packet/source refs only if revisions still match. No RAG/vector DB required. No copying full chat histories by default. No token reduction guarantee; agent tool reads/caching/output may add cost. Report raw untrusted strings must never become template commands or permission settings. Approved context can contain references rather than full file bodies only if recipient may safely read the pinned source within granted rights. Hash verified bytes at delivery; no unlogged provider-specific prompt expansion that changes approved data or instructions.

Packet approval: exact packet/prompt hash for a single run. For downstream stages not yet produced, owner can approve bounded recipe (task/stage/order, source allowlist, renderer/template version, predecessor artifact lineage, exact permissions/destination, caps/freshness); actual bytes generated and validated after predecessor, digest audited before each claim. Material changes outside recipe require new approval; cannot approve arbitrary `next prompt`. No hidden task additions, unapproved role changes or silently expanded source set. Approval preview includes all grants/limits, unknown usage basis, provider/model, workspace, new/resume, read/write/test, external network/data destination, attempts, expiry, stop rules. Runtime checks current mode separate from grant. Owner changes scope/config -> generation fence for affected pending starts, no implicit approval recreation.

## 9. Execution coordinator, queue and launch protocol (AWA-09)

**Single writer ≠ single runtime coordinator ≠ single provider process.** SQLite writer serializes local durable mutations. One local coordinator is authority for managed launch/resume and stop fence ordering. Provider process runs outside both DB lock and UI thread; multiple isolated runs only after pilot verification and owner limits. No second agent launcher in notification, retry loop or AI handler.

```mermaid
sequenceDiagram
    participant U as Owner UI
    participant A as App writer
    participant C as Coordinator
    participant P as Provider adapter
    U->>A: Approve exact packet or bounded recipe
    A-->>U: Grant and intent committed
    C->>A: Claim and reserve current attempt
    A-->>C: Starting run + lease + budget receipt
    C->>C: Volatile preflight outside DB
    C->>A: Persist Launching / MayHaveEffect
    A-->>C: Durable marker
    C->>C: Final local fence check
    C->>P: Typed start or resume
    alt Verified start
        P-->>C: Correlated session/process identity
        C->>A: Observation / Dispatched
    else Verified no effect
        P-->>C: Proof of no side effect
        C->>A: Block and reconcile resources
    else Uncertain
        C->>A: Unknown / NeedsReconciliation
    end
    P-->>C: Verified terminal observation if available
    C->>A: Settle only proven resources
    C->>A: Ingest report and stage result
```

Detailed protocol (AW-BR-036–037, AW-TX-05–08):

1. Candidate selection outside writer using consistent read snapshot. Scheduler only scans explicit ordered approved entries, head block related chain, independent skip only if owner-approved order policy and no global/security/resource issue. Manual never claims. SingleTask one dispatch; AutoPrepareNext only creates draft; ApprovedTaskQueue only exact authorized members. A completed agent is not a prerequisite acceptance. Queue may continue normally after owner accepts dependency and live grant still valid; restart/security/user pause/failure requires explicit recovery.
2. Short writer TX: re-read all authoritative revisions and effective caps; dedup ID, reserve attempts/time/budget, WIP and one writer, create Starting run, claim generation; commit audit. Any denial rolls back all claims. Check task start/rework core authorization from exact grant; never assume claim implies task Done. If core command succeeds but launch fails, task state follows core audited recovery, not automatic deletion.
3. Outside writer: verify capabilities, artifact/current paths, isolation boundary, protected prompt bytes, ownership, clock, workspace and resource facts. No provider start in probe. Re-check stop/epoch. On preflight failure, settle only proof of no effect.
4. Writer TX: durable intent Launching, `effect_state=MayHaveEffect`, attempt/correlation. If marker write fails, no external call. Record before possible external process/network request.
5. Coordinator serializes final check and issuance against local stop/config barriers. Do not await entire provider start/run while holding global control gate. Use local launch critical section around initiating typed call (or OS process creation), register in-flight correlation before release; stop increments fence and sets cancellation signal, persists latch before external stop requests. If revoke/stop arrives between check and external effect or before response, in-flight launch marked uncertain; reconcile and request correlated stop, no further dispatch. Can't atomically fence external provider by DB or claim generation alone. Do not claim race-free exactly-once or no side effect. Security requirement: if adapter cannot safely coordinate issuance/stop, disable managed launch. After crash, marker is proof of possible effect, not proof of actual start.
6. Persist correlated provider session/process identity and observation; verified started -> Dispatched/Running (state based on evidence), lost response -> Unknown, verified no effect -> Blocked/recover. Provider idempotency only if official contract tested; default zero launch retry. Late observations dedup and audit without resurrecting terminal run or granting authority.
7. Terminal outcome, slot release, writer release and usage settlement may require different proof. Keep writer until verified no write effects; retain budget uncertainty separately. Report absent/invalid blocks stage even if process exit success. Queue continuation goes through all gates again.

No external side effect retries on ambiguous timeout. A claimed-but-no-marker attempt can be released only after verifying protocol no-effect and worker no longer capable of launch. Retried proven no-effect attempt requires new attempt generation and owner-bounded policy; prior attempt audit/spend remains. At-most-one local claim per intent generation is enforceable; exactly-once across SQLite and provider is not promised.

## 10. Concurrency, workspace and runtime isolation (AWA-10)

Three independent controls: human WIP (existing core), agent active/reserved slot global/project, unique mutable-root writer. Pilot defaults one managed run globally and per project; owner may increase only after real isolation/concurrency tests. Count Starting, Running, WaitingOwner, Cancelling, Unknown and prelaunch reservations once per attempt; terminal with unresolved release still counts as appropriate. Reserve under single writer atomically. Unknown is not free slot. One writer per canonical mutable workspace invariant, not configurable to two.

Workspace identity includes device, repo UUID, root identity, worktree/branch, base artifact and allowed paths. Normalize Windows path with platform APIs, resolve aliases/case/reparse points/junctions/symlink and reject ambiguous or overlapping roots. Check containment not string prefix, prevent traversal, check target handle/final path and race exposure. Validate dirty/untracked manifest; owner approve exact preservation/write scope or choose separate isolated root. Worktree metadata and shared Git refs/common dir may be shared: separate worktree does not isolate `.git`, global git config, credentials, caches, processes or network. Don't automatically create/remove/reset/clean/checkout/stash/merge/push worktree or branch; any managed preparation side effect needs explicit scope and tested adapter. No cleanup unknown root. Review uses read-only artifact view; Test writes only approved isolated output/scratch, no source changes unless separately authorized coding role; changed artifact forces evidence review.

OS enforcement: typed least privilege, verified read/write/tool/network boundary, no elevation. Candidate Windows containment via restricted process identity/sandbox plus process tree tracking (e.g. Job Object only after spike); not assert Job Object restricts filesystem/network or stops remote service. Constrain environment, temp paths, config discovery, child processes, credentials and external connectors. If default provider can execute arbitrary tools or reach data outside grant and cannot enforce requested scope, SemiAuto disabled, not silently downgrade. Worktree lease is cooperative application lock, not OS security control. External Manual sessions owner controlled, record attestation plus checks; app cannot reliably know all external writers. If ambiguous deny managed writer. Device transfer old dispatch disabled/reconciled, new local epoch/grant; unreachable old device blocks affected workspace/task, independent work only with explicit owner and verified separation.

Human takeover: fence affected future dispatch, owner chooses finish or correlated stop; verify terminal plus writer safety before giving same-root write access. Create preserved diff/checkpoint proposal and manual observation; no auto revert. Returning SemiAuto rebuild packet/artifact, validate manual writer release and new approval. App can't cancel a Manual session it didn't launch; UI show external/uncontrolled. Never kill arbitrary process by PID; require owned correlation, process creation time and relevant provider proof.

## 11. Runtime workers and scheduling (AWA-11)

Logical worker roles hosted inside existing Generic Host; not one thread per worker/project. Bounded Channels, async I/O, cancellation, explicit pressure policy. Core writer queue retained, short urgent stop command can be prioritized with fairness and no reordering across conflicting mutations; implementation spike must demonstrate stop isn't starved by logs/normal events. WPF Dispatcher only UI updates, never blocking wait `.Result`/`.Wait()` on runtime tasks.

| Logical worker | Trigger / behavior | Failure containment |
|---|---|---|
| AW Queue Scheduler | committed queue/acceptance/config signal + bounded catchup scan | one scheduler, only claims explicit eligible items; no startup dispatch |
| AW Execution Coordinator | claimed ticket, stop/control signals | single control plane, per-run async execution; fail closed if fence unavailable |
| AW Provider Event Pump | bounded async stream per run | drain stdout/stderr concurrently, normalize typed events; no deadlock on full pipe |
| AW Report Collector | verified report event or core watcher | debounce/dedup, bounded parse; invalid quarantine; missing report blocks handoff |
| AW Reconciliation Worker | startup, uncertain state, stale observation, cancel | observe/reconcile only; no implicit resume/launch |
| AW Budget Watchdog | usage event + supported elapsed timers | fence and request stop when limits cross; unknown retained |
| AW Capability Refresh | owner setup/probe, stale TTL or relevant version/auth change | no execution permission from probe; unknown unavailable |
| AW Artifact Monitor | repo change notifications + bounded reconciliation | mark affected pins/evidence stale; never auto amend/merge |
| AW Preparation Worker | explicit prepare-next signal or approved queue recipe | deterministic draft; AI only existing consent, no direct launch |
| AW Retention/Diagnostics | maintenance, idle bounded work | protected refs, redaction, never purge active/unknown evidence |

Reuse core Git watcher/report scan where applicable (v1.0 debounce/reconcile constraints), no duplicated polling of same repo. Use cancellation-aware exponential backoff only for safe observation/read operations and bounded timers, no retry launch on uncertain. ObservationStale/ClaimTimeout/StopGrace values from AW-BR registry proposed (60s/30s/15s), not fake heartbeat for unsupported capability. Event stream distinguish durable critical state/usage/report/stop from droppable display telemetry; critical events persisted/dedup or mark observation uncertain, not discard. Coalesce progress display and log lines, bound raw storage; if disk full or event stream cannot keep up, fence new work, stop or reconcile owned run safely, keep core usable, mark missing evidence. Avoid blocking child pipes: independently drain to bounded buffer/spool, discard only permitted noncritical raw display output with truncation marker. Do not buffer entire stdout in memory. Timer wake cannot launch without active approved runtime and no recovery latch.

## 12. Process lifecycle, external fence and recovery (AWA-12)

Local runtime control DB and protected **device-local fence outside restorable database** are required to prevent stale authority restore. Proposal: per-user/device protected ACL store, random epoch UUID (not reuse rolled-back counter), durable disabled marker written atomically (temp file/flush/replace + verify), current runtime incarnation and device binding. DPAPI CurrentUser for protected sensitive payloads; integrity and durability of fence must be tested on target Windows. Restore package does not restore active external fence; old DB grants bind old epoch. If fence missing/corrupt/mismatch, fail closed, create disabled recovery state only after owner validation, never reconstruct authority from DB. A second process blocked by existing per-workspace single-instance lock plus coordinator ownership; process mutex loss is not proof child stopped. Fence and SQLite are not ACID together: conservative mismatch means disabled; boot reconciliation handles half-completed update. EmergencyStop: in-memory stop signal closes issuance immediately, durable disabled fence/latch + epoch invalidation as applicable before correlated external cancellation. If persistence fails, keep local stop/dispatch disabled, surface incident, best-effort stop owned processes; no claim latch durable. Restart always enters recovery disabled irrespective of old state. Scope-specific mode/revoke generation in SQLite retains audit; no cross-device remote stop guarantee.

```mermaid
stateDiagram-v2
    [*] --> Disabled
    Disabled --> Recovering: startup/restore/uncertain
    Recovering --> Disabled: observe and reconcile
    Disabled --> Enabled: owner local enable plus valid capability
    Enabled --> Paused: pause/exit request
    Enabled --> Stopped: emergency or safety incident
    Paused --> Enabled: explicit continuation and valid grant
    Stopped --> Disabled: owner reset after safe reconciliation
    Enabled --> Recovering: uncertainty requiring device recovery
    Paused --> Recovering: restart
```

Runtime control diagram is lifecycle projection, not new persisted enum superseding BR/ERD. Startup order: establish single instance and stop fence; open/validate core DB and schema; if incompatible safe mode, no runtime; AW-TX-14 pause nonterminal queues/invalidate restored authority, reconstruct recovery cases; verify correlated live/terminal observations and protected blobs; expose UI; Manual/Core usable if safe; only explicit owner enable/continue and valid grant permit future dispatch. Normal startup conservatively invalidates managed authority tied to previous incarnation if external fence advanced; UI must say fresh grant needed. This is stricter proposed recovery default, owner review required before freeze. No silent queue resume from notification, wake, startup, sync or restore.

Exit: hide-to-tray doesn't stop runtime; explicit Exit shows active managed runs and chooses finish then exit or stop then exit; stop requests bounded and verified. If forced shutdown or host timeout, persist uncertainty where possible and preserve reservations; on restart reconcile. No promise job runs when host exited, user logged out, or PC off. Sleep/network loss not proof process termination; elapsed unknown if no reliable timestamps, expiry rechecked on wake; no automatic start/resume. Terminal cancellation may actually succeed/fail before stop processed; record true outcome. Manual process not owned; don't stop it.

| Failure boundary | Recovery command / expected outcome |
|---|---|
| Grant commit failed | no launch; lookup receipt if caller uncertain |
| Claim commit, no marker | verify no effect and coordinator stopped; release proven holds, owner recovery |
| Marker committed, no response | NeedsReconciliation + Unknown, retain holds, no blind retry |
| PID/session known, host crash | verify creation time/account/correlation, reattach observation only |
| PID recycled / ambiguous provider identity | do not attach/kill; Unknown + recovery |
| Terminal before report persisted | idempotent observation and re-ingest; no stage pass without required report |
| Cancel timeout | Cancelling or Unknown as evidence supports, retain writer |
| Permission request unsupported | deny/stop/reconcile, Manual fallback |
| Artifact changes after review | invalidate affected evidence, rebuild draft/reapprove |
| Disk full/blob missing | disable affected runtime, preserve core if safe, restore verified refs or mark unavailable |
| Restore/old app restart | epoch fence, block incompatible writes, no old authority execution |
| Cross-device metadata | display only if allowlisted later, no launch or remote kill |

## 13. Persistence, transactions and event architecture (AWA-13)

Single existing SQLite store, WAL, short writer transactions, DbContext scoped per operation; existing core command receipt/audit service, optimistic revisions. EF mapping uses ERD 41 additive `aw_` reference tables, 26 explicit indexes, STRICT/partial unique constraints/defensive triggers only after actual EF SQLite compatibility verification. No independent database connection writing outside writer queue; no long-lived tracked aggregate across provider calls. Reader snapshot and external path hash are different consistency domains; check revision at commit and fresh artifact/preflight before effect. SQLite DB cannot protect external writes or enforce distributed lock. Use migrations in v1.1 only, test against real populated EF v1.0 DB not merely reference DDL.

| Boundary | Commit contents / owner | Outside transaction |
|---|---|---|
| AW-TX-01 | config revision, affected generation, pending invalidation, audit | active-run owner decision/stop |
| AW-TX-02 | profile revision, role graph, assignment generation | no launch |
| AW-TX-03 | packet/source/artifact refs | build/redact/hash/publish bytes first |
| AW-TX-04 | grant, members, queue order, caps, receipt | no side effect |
| AW-TX-05 | gate, claim, run Starting, reservations, writer, authorized core start | provider preflight |
| AW-TX-06 | durable marker, correlation, MayHaveEffect | final fence then typed call |
| AW-TX-07 | dedup event, session/run/intent revision, uncertainty | observation/reconcile |
| AW-TX-08 | terminal outcome, proven releases, usage settlement | verify process and writer separate |
| AW-TX-09 | legacy core inbox/dedup + aw link/evidence proposal | bounded validation and artifact checks |
| AW-TX-10 | stage result, invalidation, handoff/next draft | prepare derived recipe packet; claim separately |
| AW-TX-11 | core acceptance/AC/checkpoint/invalidation + aw link, approved core outbox only | artifact verify and owner review before tx; commit revalidation |
| AW-TX-12 | latch/fence/invalidate, pause, stop controls | external fence and correlated cancellation (fail closed mismatch) |
| AW-TX-13 | release proof/recovery resolution, manual lease/checkpoint proposal | verify stop/attestation and filesystem |
| AW-TX-14 | schema/control/recovery reconstruction, dispatch disabled | verified backup and external fence before migration/restore |
| AW-TX-15 | dedup usage, checked ledger, overrun/stop state | stop request, provider usage query |

Committed domain notifications are in-process hints, not execution authority and not an additional source of truth. Events examples: `PolicyChanged`, `CoreTaskChanged`, `AcceptanceInvalidated`, `PacketPrepared`, `GrantCommitted`, `IntentClaimed`, `RunObserved`, `RunTerminalObserved`, `ReportReviewed`, `ArtifactInvalidated`, `StageValidated`, `UsageChanged`, `StopLatched`, `RecoveryResolved`. Persist authoritative state, audit and relevant AW run events first; publish invalidations after commit. Notifications may be duplicated/lost on crash; worker rebuilds candidate projections from persisted state with generation/sequence, never launches based solely on event. For any durable external effect use intent protocol; no in-memory event-to-provider shortcut. No new generic event bus/message broker or outbox for AW runtime. Core sync outbox remains for allowed core postimages only. Core task/plan/dependency changes trigger affected AW staleness/fence; revalidation authoritative even if notification delayed. No recursive core priority evaluation from AW projection.

Read models may use indexed joins/paging and in-memory bounded cache keyed revision; no mandatory additional tables beyond ERD unless CR. Rebuild projections after crash, avoid synchronous repo scans on UI. Partial unique indexes protect duplicate attempt/writer at DB level; path overlap/OS process lifetime, role DAG, grant recipe and actual budget enforcement remain application/OS responsibility.

## 14. Report, artifact, handoff and acceptance architecture (AWA-14)

```mermaid
flowchart TD
    X[Provider event or Manual import] --> V[Bounded schema and provenance validation]
    V -->|invalid or conflict| Q[Quarantine and owner inbox]
    V -->|valid| I[Core report receipt and AW link]
    I --> A[Independent artifact verification]
    A --> S[Stage result and evidence validation]
    S -->|blocking fail or stale| R[Rework proposal]
    S -->|verified stage pass| H[Handoff draft or approved next member]
    H --> G[Full dispatch gate]
    S -->|all required stages and AC| P[Acceptance package]
    P --> O[Owner core acceptance command]
    O --> C[Core progress invalidation]
```

Use existing V1 report decoder and dedup; legacy manual reports imported with no synthetic run/attempt. AW-managed envelope extension in INTEGRATION_EXTENSION carries assignment/stage/run/artifact/revision refs; normalize into core proposal/evidence plus AW linkage atomically, do not create duplicate core report on same identity/hash. Same ID differing hash conflict; unknown version/malformed/path traversal/excess size quarantine. Agent output, Markdown, logs and reports are untrusted text, never instructions to execute; no active HTML, arbitrary tool callback or link fetch. Report size cap 1 MiB, preserve raw protected refs and redacted summary. Capture origin (managed verified observation vs external owner report), report hash, event IDs, source revisions. Provider exit code zero, structured report valid, stage result verified and task accepted are separate facts.

ArtifactVerifier independently pins repository/workspace and revision/commit plus complete relevant dirty/untracked manifest, file hashes and required fixture/toolchain/config inputs. Git HEAD alone insufficient. Review and Test consume same immutable artifact or verify exact snapshot before and after; source change during stage invalidates affected evidence. Hash manifest algorithm/version defined by integration, never accept agent-declared hash alone. Immutable snapshot/read-only view preferred, temporary test outputs separate. At final accept, verify pinned evidence still applies; if external writes cannot be ruled out, require a verified immutable artifact or owner review on the correct artifact, do not present stale review as current. Core accept uses expected revision and same unit of work; cannot make arbitrary external filesystem edits atomic with DB, record which artifact was accepted. Subsequent drift/reopen creates new invalidation/review event, never rewrites historical acceptance. Core dependency revalidation remains mandatory. Test PASS must have required evidence and test commands/results; NOT_RUN, BLOCKED, FAIL distinguish, no PM summary hides conflicting findings.

Handoff key includes predecessor stage/generation/attempt/result/artifact and target generation; immutable append, replay dedup. Coding output -> Review findings -> Test on pinned artifact; coding-only allowed when chosen and no required review/test omitted. If blocking failure: pause chain, propose same-task rework; default no automatic rework, owner recovery and grant revalidation; never infinite retry. Role transition generates new session by default. Same-role rework may resume only exact identity with valid authorization; unavailable resume creates new draft, no implicit launch fallback. New artifact requires affected stage verification again; independent unaffected evidence reuse only documented owner review per AW-BR-052. Owner acceptance package collects mandatory AC coverage, stage outcomes, artifact, test status, remaining blockers, report provenance and checkpoint proposal; owner confirms with core semantics. Role chain revision cannot be used to hide a known fail.

## 15. Resource accounting, budgets and agent analytics (AWA-15)

Human working time from existing confirmed segments only. Agent elapsed from verified monotonic measurement or reliable timestamp bounds with provenance, summed per attempt (parallel additive) separate from wall-span display; no provider usage drives accepted scope, human capacity/priority/forecast. Human review/approval time counted only when core session/planner records it; do not auto-credit agent activity as meaningful human work. Portfolio view shows separate coverage for agent activity and human activity.

Budget ledger per enabled dimension: attempts, wall seconds, optional hard tokens/cost. Atomic claim checks `spent + outstanding_reservations + requested_bound <= approved_cap` with checked integer arithmetic, no negative amount, no mixed units/currency. Exact bound must fit intersection of device/project/profile/task/grant caps; override cannot enlarge permission. Attempts charge once by attempt ID including uncertain; when usage known settle delta and reduce outstanding reserve, never count known spend twice. Unknown usage remains held/unresolved; terminal process proof alone not settlement proof. Usage dedup by run/provider event identity + hash; unique delta events or monotonic cumulative snapshots within counter epoch; do not combine both for same usage stream, overlapping token categories not additive. Provider reset or conflicting snapshot -> review, not negative credit. Actual, Estimated, Unknown explicit; cost currency/price version/estimate basis. Distinguish PM proposal API usage (existing ai_request path) from coding-agent usage (aw_usage_event), and aggregate only like-for-like verified dimensions by project, role, provider and run. Owner coordination time remains core-confirmed human activity; do not compare token counts across different models/providers as equivalent units of work. Subscription entitlement is not API billing or guaranteed execution quota. Cost micros conservative for cap, exact decimal for recorded telemetry. If no pricing or usage available, unknown, not zero.

Hard token/cost ceiling requires verified provider enforcement over descendants/tools/requests. Polling estimates/timeouts do not guarantee spend limit. Unsupported hard cap blocks; owner may separately choose finite time/attempt with disclosed soft cost risk under approved policy, no automatic conversion. On soft threshold or actual overrun: persist true usage, fence subsequent dispatch, request stop as policy, retain uncertain reservation until reconciled. Per-run elapsed cap requests cancellation, not guaranteed instant stop. Cap equality allowed; lowering cap below live reservation blocks new claims rather than arbitrary process kill. Budget watchdog uses bounded event processing, no unverified synthetic tokens. Core NFR measured separately from process-tree usage while agent active.

## 16. Security, privacy and threat model (AWA-16)

Default deny managed runtime. Threat model includes untrusted repository instructions (including local agent instruction files), malicious report, prompt injection, provider events replay, unsafe tools/child processes, path aliases, stale grant, restored authority, token leaks, dependency supply chain and compromised external process. Owner approval is not permission to bypass platform restrictions. App cannot guarantee isolation from malicious program running under same Windows identity; use tested enforcement boundary or keep provider Manual. No elevated process/service, auto accept permission prompt, arbitrary shell, broad home-directory access, credential export, unattended production operation.

| Threat | Controls / enforcement | Verification required |
|---|---|---|
| Prompt/report asks for new permission | typed authority boundary, validate proposal, ignore commands from text | injection negative tests, no runtime call |
| Agent reads outside approved root | resolved path/handle checks + verified OS/provider restrictions, minimal env | Windows symlink/junction/race and actual denied read |
| Write outside scope or multiple writers | canonical lease + actual restricted writer, external manual attestation | concurrent claim and real write attempts |
| Network/tool escape | approved destinations/tool allowlist, verified child enforcement, deny default | provider-specific real negative tests |
| Replayed/stale grants | local device epoch + task generation + expiry + exact member/recipe/hash | replay, restart, stale context, corrupted config |
| Process spoof/PID reuse | correlation, process creation identity, owned tree, adapter verification | unrelated process cannot be killed |
| Unknown launch duplicates | durable marker + no automatic retry + holds | fault injection before/after every boundary |
| Secrets/raw logs leaked | minimal env, protected refs, redact previews/diagnostics, no sync of raw payload | fixtures with canary secrets and export/backup checks |
| Untrusted provider update | version/capability expiry, signed/verified install source, package lock and scan | changed adapter/CLI invalidates capability, explicit reverify |
| AI summary fabricates PASS | independent schema/evidence/artifact validation, owner acceptance | known fail/NOT_RUN cannot become accepted via AI |
| Unauthorized cross-device launch | designated device + local enable, fresh grant, no restore authority | offline old device, restore, stale metadata |
| Cost/resource exhaustion | finite grants, bounded queue/output/concurrency/time, actual verified hard-cap capability | oversized stream, stalled adapter, unknown usage |

Provider process start uses trusted configured executable or official client selected after probe, typed argument vector (no shell string interpolation), fixed safe working dir, explicit env allowlist and secret refs. No provider-supplied command line from report or prompt, no arbitrary CLI flags from profile. Repository source may contain scripts; test commands approved as bounded purpose and actual enforcement, not untrusted report auto-execution. User permission requests display exact scope and reason; only supported correlated interactive response within verified policy, otherwise deny/stop/fresh approval. No auto-answer from PM. Network consent includes source destinations and data categories. Redaction is defense-in-depth, not guarantee no secrets; if required sensitive input can't be safely handled, block managed dispatch. DPAPI CurrentUser plus ACL limits casual disk access; does not isolate same-user malicious processes. Security spike must test enforcement under supported Windows version, provider update and child processes.

## 17. Protected blob lifecycle, sync, backup and upgrade (AWA-17)

AW raw prompt/output/manifest/log/report content stays local by default. Store references and digest in DB, protected blob store in approved per-user app data path with bounded size/retention, no secrets in filenames/logs. Suggested mechanism: versioned payload type, random opaque ID, authenticated protection (DPAPI or envelope encryption selected by spike), hash verified on read; no plaintext fallback if protection unavailable. Staged temp write and flush, atomic publish, verify before DB commit. If DB commit fails, unreferenced blob becomes orphan candidate only after grace/reconcile and no active staging; if reference exists but blob unavailable, mark unavailable, block dependent execution/acceptance, never substitute current content. GC checks committed references, active/unknown runs, audit/evidence and backup manifests, not just age. Actual TTL/log retention owner review later; keep security and acceptance history per core policy. No auto deletion of evidence needed for unresolved recovery. Redact and bound diagnostics export, user consent for external share.

Backup must snapshot SQLite consistently (existing backup API) and referenced protected blob manifest/checksums; coordinate publication/GC for snapshot consistency, not copy live WAL blindly. Verify restored references/decryptability; cross-user/device DPAPI material may be unreadable, don't silently regenerate approved packet or migrate secrets; safe missing-data state with restore report. Backup may include local history, never reusable runtime authority. External device fence not overwritten by backup. During restore: stop/resolve local managed work or retain explicit safe isolation, disable runtime/fence, pause sync, verify temp DB+blobs and schema, swap with rollback path, rebuild projections and recover disabled. If can't prove old writer safe, refuse affected takeover/restore that would lose recovery facts. No destructive SQL downgrade after real v1.1 writes; pre-upgrade backup restore with explicit loss-of-new-history warning and preserved export, old client blocked from writing new DB by version gate. Exact migration/versioning, installer compatibility and rollback procedure in UPGRADE_PLAN.

Cloud: keep current core allowlisted sync, no `aw_*` automatic outbox serialization. All 41 AW tables local by default; optional future metadata sync needs explicit typed contract/server validation/RLS and owner consent, not required to run v1.1. Never sync grant, intent, run controls, local session identifiers, lease, raw context, credentials, external fence or protected blob content as authority. Core acceptance/report/evidence links may refer to local AW details; sync existing safe core DTO only, ensure receiver can display provenance without needing AW local FK/secret, do not expose raw report via linked metadata. Receiver cannot infer live Agent state from old snapshot. V1.0 clients remain compatible with allowed core cloud data only if contract parity verified; reject incompatible shared payloads, no generic sync of AW. No distributed lock or remote stop promise. Device transfer uses owner procedure §10; if old machine unreachable, blocked affected work unless safe isolation actually verified.

## 18. Presentation and host integration (AWA-18)

WPF/MVVM feature views reuse shell, navigation, themes, localization (vi), keyboard and DPI accessibility. New AW board, profile/provider setup, policy editor, context/prompt preview, approval dialog, queue, run/session detail, handoff/evidence, budget/usage, recovery/stop; exact screen IDs/layout in UI_UX_EXTENSION. Existing Portfolio/Today/Resume/Task detail get separate AW summaries/actions, not overwrite progress or human session status. `Mode` preference at global/project/task with Inherit only child levels; Auto absent, invalid imported config shows recovery reason and no launch. Provider disabled shows Manual fallback and capability reason, not greyed error with no path forward.

UI commands: prepare and preview -> owner Approve & Run / approve queue -> persisted receipt -> worker starts after gate; button disabled while command pending for UX, DB dedup authoritative. Approval changes show exact before/after and invalidate affected grants. Show unknown/observed/manual source and freshness; Running only verified observation, Cancelling not Stopped, Succeeded not Done. Owner acceptance uses separate explicit command with evidence. Emergency Stop persistent accessible action in board/tray, immediate visible stop requested and result only when verified; manual external session unaffected and label shown. Queue pause differs from cancel/revoke; reset stop doesn't resume. Takeover action requires verified writer release; no one-click hidden rollback. UI views query projections asynchronously, page logs, never expose credentials, avoid rendering untrusted Markdown as active content. Restore/sync/notification activation only navigates or prepares draft, never dispatches.

## 19. Observability, error and performance design (AWA-19)

Structured log fields correlation_id, task UUID, assignment/stage/intent/attempt/run IDs, source, adapter version, state transition, reason, UTC and elapsed quality, revision/generation, no raw prompt/credential/auth token. Record command receipts and durable critical events separately from rotating redacted debug logs. Reason codes normative from AW-BR-061; show affected scope, severity, retry class, observed facts and next action. Expected business rejection is not crash. Dedup notification by episode/severity, core quiet hours except visible stop/security state; no repeated alert per token. For support export, redact paths/identity/source content and only include user-approved scope. No default telemetry upload.

Performance target inherited: idle app RAM <=150 MB, CPU <=1%, warm dashboard <=2s, cold start <=5s under v1.0 defined idle conditions; AW-NFR-02 packet preview p95 <=2s on bounded representative fixture, needs benchmark. Measure Core idle with AW disabled and enabled-but-idle, separately measure app and provider process tree during active run; no claim active agent fits idle budget. Use bounded async streams, incremental summary, paged queries/virtualization, no full repo or all logs on startup, no O(projects*events) scans. Proposed caps from BR (queue 20 entries, packet 256 KiB, report 1 MiB, log 10 MiB per run) are limits not benchmark, owner review. Measure response of emergency stop while output flood and writer under load; stop intent must not starve, show actual cancellation latency distribution. Core dashboard usable offline/adapter failure. Resource thresholds with unknown support fail closed for dispatch, not disable unrelated human work.

## 20. Delivery architecture and feasibility gates (AWA-20)

No v1.1 task IDs/effort or release dates locked here. Sequence is architectural dependency guidance for later ROADMAP, not alternative v1.0 backlog. Complete v1.0 first by default; compatibility review and CR before implementation if seam missing. At M4/M5 review readiness without silently reordering M6.

| Slice | Deliverable | Gate before next slice |
|---|---|---|
| S0 — Compatibility / technical spikes | compare actual v1.0 schema/core ports, verify candidate provider official interfaces on synthetic Windows repo | migration/fence strategy, provider capability and enforcement evidence; no production execution |
| S1 — Manual Workspace | additive configuration/profile/assignment, role packet export, V1 report import, owner review | Manual usable with no managed adapter/credentials/cloud; original 70-table data preserved |
| S2 — Managed single dispatch | grant/intent/reservation, adapter start/observe/stop, recovery latch | per-provider positive + negative safety tests, no duplicate launch on replay/uncertainty; default one run |
| S3 — Role chain/handoff | artifact pin, report/evidence, new/resume, takeover | required stage checks and pinned artifact; owner acceptance regression |
| S4 — Bounded queue and usage | exact approved membership/recipe, normal dependency continuation, caps, stop/recovery | fault injection, no unauthorized next run, budgets and writer isolation |
| S5 — Integrated v1.1 release | AI PM proposals, Today/Resume, support diagnostics, upgrade and release | all P0/P1 approved scope gates, real Windows provider checks, core regression, owner UAT |

Provider spike should precede irreversible design/runtime integration choice. Test both Codex and Claude Code independently against supported official interface, actual installed auth/quota/model, New/Resume, correlation, structured event/report, cancel descendants, permission and filesystem/network enforcement, usage telemetry, hard cap availability. Use disposable non-production repo, no personal secrets or real financial/deploy actions. Record version/OS/config/date, observed result, limitations, commands sanitized, PASS/FAIL/BLOCKED/NOT_RUN. If provider fails safety gates, Manual fallback remains; v1.1 full promised provider coverage not silently declared complete — owner review scope/blocked release. No dependency on unverified vendor private APIs. New SDK versions require capability invalidation/retest; do not pin guessed command syntax here. No automatic mode, scheduling across devices, remote orchestration or background operation with PC off.

## 21. Test architecture and verification strategy (AWA-21)

| Test layer | What to test | Fixture / evidence |
|---|---|---|
| Domain | mode inheritance, state guards, grant expiry, recipe, eligibility, budget, role DAG | AW-BRT-001–070 with fake clock; boundary/property tests and no forbidden mutations |
| Application | command authority, receipts, approval binding, chain, owner acceptance, recovery | fake ports + real SQLite where transactions matter; reject worker/AI accept |
| Persistence | 41 tables, 26 explicit indexes, FK/strict/partial unique constraints, migration/rollback | ERD reference checks + actual EF migration on populated v1.0 fixture |
| Contract | packet/report/event/recipe/usage version and size/hash, V1 compatibility | canonical fixtures; malformed/replayed/unknown version quarantine |
| Architecture | project graph, module boundaries, DI permissions, no direct launch from UI | source/compile graph and review |
| Fault injection | every TX/effect boundary, double click, uncertain launch, crash, stop/revoke race, disk full | controlled fake adapter; inject before/after marker and response; persisted state + no duplicate |
| Real Windows isolation | canonical roots, overlap, junction/symlink, child process, PID reuse, network/write restrictions, stop | actual supported Windows/provider test, non-production synthetic repo |
| Provider feasibility | official auth, start/resume/reconcile, usage/permission capabilities | provider version, logs, exact supported operations, blocked unsupported |
| UI/E2E | 24 workflows, mixed modes, approval/recovery, keyboard/DPI, user decision | Windows screen/action evidence, all 27 AW-AT and 12 NFR mapped |
| Performance/security | idle/active resources, bounded streams, stop latency, redaction, stale authority, restore | documented environment, repeat measurements, negative canary tests |
| Core regression | weighted progress, B0, scope, dependency reopen, human time, legacy report, sync | v1.0 169 reference tests and relevant existing suite, no core behavior changes |

Fault matrix explicitly inject: before/after AW-TX-04 approval, AW-TX-05 claim, AW-TX-06 marker, provider request before response, observation before commit, terminal before settlement, report before link commit, handoff packet before next claim, owner acceptance, emergency latch write, restore fence. Assert both absence of forbidden launch/accept and conservation of holds/receipt/audit. Test partial unique writer against canonical aliases, not just identical strings; verify external Manual cannot claim managed telemetry. Tests on Linux/SQLite/fake cannot certify WPF/Windows permissions/cancellation; real provider/OS gate mandatory. Security negative test failures block managed enable; core/Manual not forced to stop unless shared data integrity compromised. Application tests status all NOT_RUN at design time. Reference SQL validation 45/45 previous result, rerun if schema changes; no extrapolation.

## 22. Architecture Decision Records (proposed) (AWA-22)

| ADR | Decision / alternatives | Consequence and validation |
|---|---|---|
| AW-ADR-01 | Extend existing modular monolith; reject separate service/microservices now | simple deployment; enforce module boundaries via architecture tests |
| AW-ADR-02 | Keep one core task and owner acceptance; no duplicate agent tasks | existing progress correct; additive acceptance guard integration test |
| AW-ADR-03 | Manual default; SemiAuto explicit local enable; Auto disabled | no implicit authority; negative config/import/runtime tests |
| AW-ADR-04 | Separate preference, grant, intent, run, session and stage outcome | more state machines, clearer audit; transition coverage |
| AW-ADR-05 | Single writer + one local execution coordinator, external effect outside TX | no long DB lock, uncertain launch modeled; fault injection |
| AW-ADR-06 | Durable marker + correlation, no blind retry | may need owner recovery, avoids duplicate cost; crash tests |
| AW-ADR-07 | Official capability-probed adapters; no private GUI automation | provider-specific limitations; real Windows spike |
| AW-ADR-08 | Immutable context/recipe and pinned artifact | reliable handoff, storage/hash overhead; drift tests |
| AW-ADR-09 | Local-only authority, protected external device fence | restore safe, no seamless cross-device agent failover; epoch tests |
| AW-ADR-10 | One canonical mutable writer + verified enforcement; worktree not sandbox | concurrency limited pilot; actual isolation test |
| AW-ADR-11 | Separate budget reservations and usage facts from human time | no inflated progress; unknown spend may hold cap; ledger tests |
| AW-ADR-12 | Protected blob store with DB refs and recoverable staged publication | bounded data/backup complexity; missing blob/orphan tests |
| AW-ADR-13 | Explicit approved queue with finite recipe; no dynamic auto append | fewer owner clicks, bounded automation; membership/expiry tests |
| AW-ADR-14 | AI PM suggestion-only, deterministic gates | prompt injection can't authorize by design; negative tests |
| AW-ADR-15 | Additive EF migrations at v1.1, no future runtime in v1.0 | avoid speculative code; real upgrade and regression tests |
| AW-ADR-16 | In-process committed invalidation hints, no broker | rebuild from persisted facts after crash; replay/lost notification tests |

All ADRs draft pending owner freeze. Candidate provider implementation and OS enforcement remain open until spike; don't mistake ADR for verified capability. If stricter external-fence policy invalidates grants on every restart, confirm UI/UX and BR wording at freeze; safety default is no startup launch either way. If core acceptance guard or receipt seams not present in actual implementation, propose targeted CR, not broad rewrite.

## 23. Compatibility review and open decisions (AWA-23)

| Core seam | Existing task anchor | Before v1.0 implementation / future action |
|---|---|---|
| UUID identity, work node, dependency, acceptance | T011–T013 | preserve stable ID and owner-only transitions; no Agent FK required |
| Baseline and progress | T014–T017 | preserve immutable denominator/acceptance semantics; AW no weight |
| Human time/checkpoint | T020–T023 | separate telemetry and confirmed checkpoint provenance |
| Priority/planner | T028–T035 | reusable read model, no AW priority override or inflated forecast |
| Git/manifest | T039–T043 | keep read-only facts, protected source ownership, no agent writeback as implicit permission |
| Context/report integration | T044–T048 | legacy version decoder, stable source refs, dedup, evidence proposals; no managed runtime in v1.0 |
| AI provider | T058–T062 | proposal adapter independent of future execution client |
| SQLite/host/backup | T003, T005–T007 | short writer, scoped DB context, migration/version gates; future AW fence not build now |
| Sync/installer | T064–T075 | explicit typed whitelist, local-only data, incompatible client guard; no AW sync in v1.0 |

Compatibility assessment here is document-level, not actual code review. Keep existing v1.0 ZIP untouched. No new pre-emptive table, queue, helper, sandbox, agent SDK or auto mode in T001–T078. At actual compatibility freeze use evidence from implementation, distinguish clarify-only acceptance criteria vs real effort CR. No full refactor recommended without evidence.

Open decisions before detailed integration and freeze: (a) provider official integration choice/version/auth and cost semantics; (b) actual Windows security boundary and process tree cancellation, including remote effects; (c) protected blob/fence format and durability across shutdown/restore; (d) canonical artifact/hash/recipe schema version and precise source allowlist; (e) EF migrations exact order and STRICT/trigger support, any mismatch between reference DDL and actual core; (f) cap/expiry/retention/stop timing default approval; (g) UI screens and accessible stop/recovery; (h) optional redacted sync metadata excluded until separately approved; (i) release estimates and implementation task breakdown. No runtime capability verified here, no deadline/effort estimate set.

## 24. Traceability and downstream handoff (AWA-24)

Architecture coverage matrix follows; all mapping refers to requirements and design sections, not implementation/test PASS. Cross-cutting security/authority tests apply to all managed dispatch features. Business rules remain authoritative; any contradictory architecture detail raises CR, no silent override.

### 24.1 Functional requirements

| Source ID | Architecture sections |
|---|---|
| AW-FR-001 | AWA-04, AWA-05, AWA-06, AWA-07, AWA-18 |
| AW-FR-002 | AWA-04, AWA-05, AWA-06, AWA-07, AWA-18 |
| AW-FR-003 | AWA-04, AWA-05, AWA-06, AWA-07, AWA-18 |
| AW-FR-004 | AWA-04, AWA-05, AWA-06, AWA-07, AWA-18 |
| AW-FR-005 | AWA-04, AWA-05, AWA-06, AWA-07, AWA-18 |
| AW-FR-006 | AWA-05, AWA-06, AWA-09, AWA-10, AWA-12, AWA-18 |
| AW-FR-007 | AWA-05, AWA-06, AWA-09, AWA-10, AWA-12, AWA-18 |
| AW-FR-008 | AWA-05, AWA-06, AWA-09, AWA-10, AWA-12, AWA-18 |
| AW-FR-009 | AWA-05, AWA-06, AWA-09, AWA-10, AWA-12, AWA-18 |
| AW-FR-010 | AWA-05, AWA-06, AWA-09, AWA-10, AWA-12, AWA-18 |
| AW-FR-011 | AWA-05, AWA-06, AWA-09, AWA-10, AWA-12, AWA-18 |
| AW-FR-012 | AWA-05, AWA-06, AWA-09, AWA-10, AWA-12, AWA-18 |
| AW-FR-013 | AWA-04, AWA-05, AWA-06, AWA-08, AWA-10, AWA-14 |
| AW-FR-014 | AWA-04, AWA-05, AWA-06, AWA-08, AWA-10, AWA-14 |
| AW-FR-015 | AWA-04, AWA-05, AWA-06, AWA-08, AWA-10, AWA-14 |
| AW-FR-016 | AWA-04, AWA-05, AWA-06, AWA-08, AWA-10, AWA-14 |
| AW-FR-017 | AWA-04, AWA-05, AWA-06, AWA-08, AWA-10, AWA-14 |
| AW-FR-018 | AWA-07, AWA-08, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-019 | AWA-07, AWA-08, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-020 | AWA-07, AWA-08, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-021 | AWA-07, AWA-08, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-022 | AWA-07, AWA-08, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-023 | AWA-07, AWA-08, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-024 | AWA-07, AWA-08, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-025 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-13, AWA-14, AWA-16 |
| AW-FR-026 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-13, AWA-14, AWA-16 |
| AW-FR-027 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-13, AWA-14, AWA-16 |
| AW-FR-028 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-13, AWA-14, AWA-16 |
| AW-FR-029 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-13, AWA-14, AWA-16 |
| AW-FR-030 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-13, AWA-14, AWA-16 |
| AW-FR-031 | AWA-02, AWA-07, AWA-09, AWA-10, AWA-11, AWA-12, AWA-16, AWA-20 |
| AW-FR-032 | AWA-02, AWA-07, AWA-09, AWA-10, AWA-11, AWA-12, AWA-16, AWA-20 |
| AW-FR-033 | AWA-02, AWA-07, AWA-09, AWA-10, AWA-11, AWA-12, AWA-16, AWA-20 |
| AW-FR-034 | AWA-02, AWA-07, AWA-09, AWA-10, AWA-11, AWA-12, AWA-16, AWA-20 |
| AW-FR-035 | AWA-02, AWA-07, AWA-09, AWA-10, AWA-11, AWA-12, AWA-16, AWA-20 |
| AW-FR-036 | AWA-02, AWA-07, AWA-09, AWA-10, AWA-11, AWA-12, AWA-16, AWA-20 |
| AW-FR-037 | AWA-02, AWA-07, AWA-09, AWA-10, AWA-11, AWA-12, AWA-16, AWA-20 |
| AW-FR-038 | AWA-02, AWA-07, AWA-09, AWA-10, AWA-11, AWA-12, AWA-16, AWA-20 |
| AW-FR-039 | AWA-05, AWA-09, AWA-10, AWA-11, AWA-12, AWA-13, AWA-15 |
| AW-FR-040 | AWA-05, AWA-09, AWA-10, AWA-11, AWA-12, AWA-13, AWA-15 |
| AW-FR-041 | AWA-05, AWA-09, AWA-10, AWA-11, AWA-12, AWA-13, AWA-15 |
| AW-FR-042 | AWA-05, AWA-09, AWA-10, AWA-11, AWA-12, AWA-13, AWA-15 |
| AW-FR-043 | AWA-05, AWA-09, AWA-10, AWA-11, AWA-12, AWA-13, AWA-15 |
| AW-FR-044 | AWA-05, AWA-09, AWA-10, AWA-11, AWA-12, AWA-13, AWA-15 |
| AW-FR-045 | AWA-04, AWA-06, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-046 | AWA-04, AWA-06, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-047 | AWA-04, AWA-06, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-048 | AWA-04, AWA-06, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-049 | AWA-04, AWA-06, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-050 | AWA-04, AWA-06, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-051 | AWA-04, AWA-06, AWA-13, AWA-14, AWA-16, AWA-17 |
| AW-FR-052 | AWA-04, AWA-08, AWA-14, AWA-15, AWA-18 |
| AW-FR-053 | AWA-04, AWA-08, AWA-14, AWA-15, AWA-18 |
| AW-FR-054 | AWA-04, AWA-08, AWA-14, AWA-15, AWA-18 |
| AW-FR-055 | AWA-04, AWA-08, AWA-14, AWA-15, AWA-18 |
| AW-FR-056 | AWA-04, AWA-08, AWA-14, AWA-15, AWA-18 |
| AW-FR-057 | AWA-10, AWA-12, AWA-13, AWA-15, AWA-16, AWA-17, AWA-19, AWA-20 |
| AW-FR-058 | AWA-10, AWA-12, AWA-13, AWA-15, AWA-16, AWA-17, AWA-19, AWA-20 |
| AW-FR-059 | AWA-10, AWA-12, AWA-13, AWA-15, AWA-16, AWA-17, AWA-19, AWA-20 |
| AW-FR-060 | AWA-10, AWA-12, AWA-13, AWA-15, AWA-16, AWA-17, AWA-19, AWA-20 |
| AW-FR-061 | AWA-10, AWA-12, AWA-13, AWA-15, AWA-16, AWA-17, AWA-19, AWA-20 |
| AW-FR-062 | AWA-10, AWA-12, AWA-13, AWA-15, AWA-16, AWA-17, AWA-19, AWA-20 |
| AW-FR-063 | AWA-10, AWA-12, AWA-13, AWA-15, AWA-16, AWA-17, AWA-19, AWA-20 |
| AW-FR-064 | AWA-10, AWA-12, AWA-13, AWA-15, AWA-16, AWA-17, AWA-19, AWA-20 |

### 24.2 Business rules

| Source ID | Architecture sections |
|---|---|
| AW-BR-001 | AWA-01, AWA-04, AWA-05, AWA-06, AWA-09, AWA-12 |
| AW-BR-002 | AWA-01, AWA-04, AWA-05, AWA-06, AWA-09, AWA-12 |
| AW-BR-003 | AWA-01, AWA-04, AWA-05, AWA-06, AWA-09, AWA-12 |
| AW-BR-004 | AWA-01, AWA-04, AWA-05, AWA-06, AWA-09, AWA-12 |
| AW-BR-005 | AWA-01, AWA-04, AWA-05, AWA-06, AWA-09, AWA-12 |
| AW-BR-006 | AWA-01, AWA-04, AWA-05, AWA-06, AWA-09, AWA-12 |
| AW-BR-007 | AWA-01, AWA-04, AWA-05, AWA-06, AWA-09, AWA-12 |
| AW-BR-008 | AWA-01, AWA-04, AWA-05, AWA-06, AWA-09, AWA-12 |
| AW-BR-009 | AWA-05, AWA-06, AWA-08, AWA-09, AWA-12, AWA-18 |
| AW-BR-010 | AWA-05, AWA-06, AWA-08, AWA-09, AWA-12, AWA-18 |
| AW-BR-011 | AWA-05, AWA-06, AWA-08, AWA-09, AWA-12, AWA-18 |
| AW-BR-012 | AWA-05, AWA-06, AWA-08, AWA-09, AWA-12, AWA-18 |
| AW-BR-013 | AWA-05, AWA-06, AWA-08, AWA-09, AWA-12, AWA-18 |
| AW-BR-014 | AWA-05, AWA-06, AWA-08, AWA-09, AWA-12, AWA-18 |
| AW-BR-015 | AWA-05, AWA-06, AWA-08, AWA-09, AWA-12, AWA-18 |
| AW-BR-016 | AWA-04, AWA-05, AWA-07, AWA-08 |
| AW-BR-017 | AWA-04, AWA-05, AWA-07, AWA-08 |
| AW-BR-018 | AWA-04, AWA-05, AWA-07, AWA-08 |
| AW-BR-019 | AWA-04, AWA-06, AWA-08, AWA-09 |
| AW-BR-020 | AWA-04, AWA-06, AWA-08, AWA-09 |
| AW-BR-021 | AWA-04, AWA-06, AWA-08, AWA-09 |
| AW-BR-022 | AWA-04, AWA-06, AWA-08, AWA-09 |
| AW-BR-023 | AWA-07, AWA-08, AWA-14, AWA-17 |
| AW-BR-024 | AWA-07, AWA-08, AWA-14, AWA-17 |
| AW-BR-025 | AWA-07, AWA-08, AWA-14, AWA-17 |
| AW-BR-026 | AWA-07, AWA-08, AWA-14, AWA-17 |
| AW-BR-027 | AWA-07, AWA-08, AWA-14, AWA-17 |
| AW-BR-028 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-16 |
| AW-BR-029 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-16 |
| AW-BR-030 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-16 |
| AW-BR-031 | AWA-06, AWA-08, AWA-09, AWA-12, AWA-16 |
| AW-BR-032 | AWA-05, AWA-09, AWA-11, AWA-13 |
| AW-BR-033 | AWA-05, AWA-09, AWA-11, AWA-13 |
| AW-BR-034 | AWA-05, AWA-09, AWA-11, AWA-13 |
| AW-BR-035 | AWA-05, AWA-09, AWA-11, AWA-13 |
| AW-BR-036 | AWA-09, AWA-12, AWA-13, AWA-21 |
| AW-BR-037 | AWA-09, AWA-12, AWA-13, AWA-21 |
| AW-BR-038 | AWA-07, AWA-09, AWA-12, AWA-14 |
| AW-BR-039 | AWA-07, AWA-09, AWA-12, AWA-14 |
| AW-BR-040 | AWA-07, AWA-09, AWA-12, AWA-14 |
| AW-BR-041 | AWA-10, AWA-12, AWA-16, AWA-17 |
| AW-BR-042 | AWA-10, AWA-12, AWA-16, AWA-17 |
| AW-BR-043 | AWA-10, AWA-12, AWA-16, AWA-17 |
| AW-BR-044 | AWA-10, AWA-12, AWA-16, AWA-17 |
| AW-BR-045 | AWA-10, AWA-12, AWA-16, AWA-17 |
| AW-BR-046 | AWA-10, AWA-13, AWA-15, AWA-19 |
| AW-BR-047 | AWA-10, AWA-13, AWA-15, AWA-19 |
| AW-BR-048 | AWA-10, AWA-13, AWA-15, AWA-19 |
| AW-BR-049 | AWA-10, AWA-13, AWA-15, AWA-19 |
| AW-BR-050 | AWA-04, AWA-06, AWA-13, AWA-14 |
| AW-BR-051 | AWA-04, AWA-06, AWA-13, AWA-14 |
| AW-BR-052 | AWA-04, AWA-06, AWA-13, AWA-14 |
| AW-BR-053 | AWA-04, AWA-06, AWA-13, AWA-14 |
| AW-BR-054 | AWA-04, AWA-06, AWA-13, AWA-14 |
| AW-BR-055 | AWA-09, AWA-11, AWA-12, AWA-16 |
| AW-BR-056 | AWA-09, AWA-11, AWA-12, AWA-16 |
| AW-BR-057 | AWA-09, AWA-11, AWA-12, AWA-16 |
| AW-BR-058 | AWA-08, AWA-13, AWA-15, AWA-17, AWA-19 |
| AW-BR-059 | AWA-08, AWA-13, AWA-15, AWA-17, AWA-19 |
| AW-BR-060 | AWA-08, AWA-13, AWA-15, AWA-17, AWA-19 |
| AW-BR-061 | AWA-08, AWA-13, AWA-15, AWA-17, AWA-19 |

### 24.3 User workflows

| Source ID | Architecture sections |
|---|---|
| AW-WF-01 | AWA-06, AWA-07, AWA-12, AWA-17, AWA-18 |
| AW-WF-02 | AWA-06, AWA-07, AWA-12, AWA-17, AWA-18 |
| AW-WF-03 | AWA-06, AWA-07, AWA-12, AWA-17, AWA-18 |
| AW-WF-04 | AWA-06, AWA-08, AWA-18 |
| AW-WF-05 | AWA-06, AWA-08, AWA-18 |
| AW-WF-06 | AWA-06, AWA-08, AWA-18 |
| AW-WF-07 | AWA-04, AWA-07, AWA-08, AWA-14, AWA-18 |
| AW-WF-08 | AWA-06, AWA-07, AWA-09, AWA-11, AWA-12, AWA-16, AWA-18 |
| AW-WF-09 | AWA-06, AWA-07, AWA-09, AWA-11, AWA-12, AWA-16, AWA-18 |
| AW-WF-10 | AWA-06, AWA-07, AWA-09, AWA-11, AWA-12, AWA-16, AWA-18 |
| AW-WF-11 | AWA-06, AWA-07, AWA-09, AWA-11, AWA-12, AWA-16, AWA-18 |
| AW-WF-12 | AWA-06, AWA-07, AWA-09, AWA-11, AWA-12, AWA-16, AWA-18 |
| AW-WF-13 | AWA-13, AWA-14, AWA-18 |
| AW-WF-14 | AWA-13, AWA-14, AWA-18 |
| AW-WF-15 | AWA-13, AWA-14, AWA-18 |
| AW-WF-16 | AWA-10, AWA-12, AWA-15, AWA-18 |
| AW-WF-17 | AWA-10, AWA-12, AWA-15, AWA-18 |
| AW-WF-18 | AWA-09, AWA-11, AWA-12, AWA-15, AWA-16 |
| AW-WF-19 | AWA-09, AWA-11, AWA-12, AWA-15, AWA-16 |
| AW-WF-20 | AWA-09, AWA-11, AWA-12, AWA-15, AWA-16 |
| AW-WF-21 | AWA-08, AWA-15, AWA-18, AWA-19 |
| AW-WF-22 | AWA-08, AWA-15, AWA-18, AWA-19 |
| AW-WF-23 | AWA-10, AWA-12, AWA-16, AWA-17, AWA-20 |
| AW-WF-24 | AWA-10, AWA-12, AWA-16, AWA-17, AWA-20 |

### 24.4 Non-functional requirements

| Source ID | Architecture sections |
|---|---|
| AW-NFR-01 | AWA-02, AWA-11, AWA-19 |
| AW-NFR-02 | AWA-08, AWA-11, AWA-19 |
| AW-NFR-03 | AWA-09, AWA-12, AWA-13, AWA-16, AWA-21 |
| AW-NFR-04 | AWA-09, AWA-12, AWA-13, AWA-16, AWA-21 |
| AW-NFR-05 | AWA-07, AWA-10, AWA-16, AWA-17 |
| AW-NFR-06 | AWA-04, AWA-13, AWA-14, AWA-17 |
| AW-NFR-07 | AWA-18, AWA-21 |
| AW-NFR-08 | AWA-15, AWA-18, AWA-19 |
| AW-NFR-09 | AWA-10, AWA-11, AWA-15, AWA-19 |
| AW-NFR-10 | AWA-12, AWA-13, AWA-17, AWA-21 |
| AW-NFR-11 | AWA-07, AWA-10, AWA-16, AWA-20, AWA-21 |
| AW-NFR-12 | AWA-03, AWA-07, AWA-18, AWA-19, AWA-20 |

### 24.5 Acceptance scenarios

| Source ID | Architecture sections |
|---|---|
| AW-AT-01 | AWA-04, AWA-06, AWA-07, AWA-08, AWA-18 |
| AW-AT-02 | AWA-04, AWA-06, AWA-07, AWA-08, AWA-18 |
| AW-AT-03 | AWA-05, AWA-06, AWA-10, AWA-12, AWA-18 |
| AW-AT-04 | AWA-05, AWA-06, AWA-10, AWA-12, AWA-18 |
| AW-AT-05 | AWA-05, AWA-06, AWA-10, AWA-12, AWA-18 |
| AW-AT-06 | AWA-05, AWA-06, AWA-10, AWA-12, AWA-18 |
| AW-AT-07 | AWA-08, AWA-09, AWA-16 |
| AW-AT-08 | AWA-08, AWA-09, AWA-16 |
| AW-AT-09 | AWA-09, AWA-10, AWA-14, AWA-15 |
| AW-AT-10 | AWA-09, AWA-10, AWA-14, AWA-15 |
| AW-AT-11 | AWA-09, AWA-10, AWA-14, AWA-15 |
| AW-AT-12 | AWA-09, AWA-10, AWA-14, AWA-15 |
| AW-AT-13 | AWA-09, AWA-10, AWA-14, AWA-15 |
| AW-AT-14 | AWA-07, AWA-12, AWA-14 |
| AW-AT-15 | AWA-07, AWA-12, AWA-14 |
| AW-AT-16 | AWA-07, AWA-12, AWA-14 |
| AW-AT-17 | AWA-09, AWA-12, AWA-13, AWA-21 |
| AW-AT-18 | AWA-09, AWA-12, AWA-13, AWA-21 |
| AW-AT-19 | AWA-10, AWA-15, AWA-16 |
| AW-AT-20 | AWA-10, AWA-15, AWA-16 |
| AW-AT-21 | AWA-12, AWA-17, AWA-21 |
| AW-AT-22 | AWA-12, AWA-17, AWA-21 |
| AW-AT-23 | AWA-07, AWA-08, AWA-16, AWA-19 |
| AW-AT-24 | AWA-07, AWA-08, AWA-16, AWA-19 |
| AW-AT-25 | AWA-14, AWA-21 |
| AW-AT-26 | AWA-04, AWA-05, AWA-06 |
| AW-AT-27 | AWA-04, AWA-15, AWA-19 |

### 24.6 Downstream deliverables

| Next document | Required output / inputs |
|---|---|
| UI_UX_EXTENSION | Map workflow and state to screen/interaction, mode inheritance, exact approval preview, run source and stop/recovery, manual fallback, owner acceptance |
| INTEGRATION_EXTENSION | Verified provider integration contracts/spike plan, capability probes, canonical packet/recipe/report/event/usage DTO, artifact hash rules, official version constraints and negative tests |
| UPGRADE_PLAN | Actual EF v1.0 compatibility, additive staged migration, protected fence/blob/backup, restore safety, release gates, rollback |
| ROADMAP | Vertical slices S0–S5 or refined approved sequence, dependencies, capacity and estimated effort, provider feasibility gate and CR |
| TASKS | Stable extension IDs separate from T001–T078, module/port/TX mapping, AC, effort, test refs |
| TEST_PLAN | 70 BR vectors, 18 AWS decision vectors, 24 workflows, 27 AW-AT, 12 NFR, 45 SQLite reference checks, actual application and Windows/provider security gates |

## 25. Definition of done — design only (AWA-25)

- [x] Document-level extension architecture, compile-time dependencies, module ownership and state boundaries.
- [x] Typed command/port design, all 15 transaction mappings, worker responsibilities, launch marker/recovery and local fence design.
- [x] Security, isolation, privacy, accounting, handoff, migration and core compatibility direction.
- [x] Requirement/workflow/rule/acceptance traceability and ADR register.
- [ ] Owner review and freeze of defaults and open architecture decisions.
- [ ] Provider capability and Windows isolation validation; actual EF migration, C# build/test, real process stop and recovery, benchmark and full UAT.

No C# source is included or compiled. Diagrams are Mermaid source, not rendered validation. Trace coverage means IDs mapped, not proof of correct implementation. The reference SQL test is separate from runtime/application testing. The next document is `UI_UX_EXTENSION.md`.

## Appendix A — Source integrity

Source fingerprints (SHA-256), current design inputs; originals not modified. Paths relative to artifact bundle, not runtime paths.

| Source | SHA-256 |
|---|---|
| `PRODUCT_REQUIREMENTS.md` | `7729a20a0ed91a8798db3fd25f7f3c16797982d6882025c07e880e532fe4c9d2` |
| `USER_WORKFLOW.md` | `2f537d05cdbd8057b275abede3f65ddff35b19147576e6e86a3c3ce4b04abdd7` |
| `BUSINESS_RULES.md` | `92cab6609655e4bd106a9c5b7619a3a820bd6a5859e53e49cb8372ff1f056ed6` |
| `ERD_DETAIL.md` | `b4c40ccaf6acfb392b717fe3a48a03f0bc317e17afd38a5246b8db84d6e987a2` |
| `SYSTEM_ARCHITECTURE.md` | `0da2b1372776a69d9c1d5381aa94001b7a66b1b51209326883d62067cfa94a5a` |
| `UI_UX_DESIGN.md` | `dda48dde7c3366256b3e8e47da9652165fe49b32bdf260f639de8f062bae0c62` |
| `INTEGRATION_SPEC.md` | `972b0015652d0635dc6021cc247642932025ab5ccbf969c063f90147a05b2387` |
| `ROADMAP.md` | `48377d5c0da01124a04a513279adf0f58decc965c8b3db400acecc4a4330165f` |
| `TASKS.md` | `2d9d834c8f7742ccd0c0c0bfed9030e8dc91d33e55bac2948f071ebf668d61f5` |
| `TEST_PLAN.md` | `e868e08e5be73c7e8afa2fab1546036822ee25e2a03bc857e714621c98eb3ba4` |
| `projectos_shared_design/PRODUCT_VISION.md` | `74624c829255f82aa252ff4ee6e060c5aad2da5c0f288f29bdd00af59aa3d66e` |
| `projectos_shared_design/VERSION_STRATEGY.md` | `4dea8ecab2533b85a1e752b57d4ae07fb8584eab7ff5a534458551061440a224` |
| `projectos_shared_design/ARCHITECTURE_EVOLUTION.md` | `a9b44f887585b96c1cc1d3318441dcde60d6d3c4852411cc7e1603997e9c7b11` |
| `projectos_v1.1/PRODUCT_REQUIREMENTS_DELTA.md` | `aaed325ee25d54bf917a91c8dbb75c16c31689585666616e1a185e10459c19e2` |
| `projectos_v1.1/AGENT_WORKSPACE_SPEC.md` | `92c21c8cab04e0417ad54a82441d10740c3ed01008b3881a3b7fcccf1da6a927` |
| `projectos_v1.1/USER_WORKFLOW_DELTA.md` | `b8bc784d77f7e8c2e6456e83de29173b12680f67c0453a90fbfb960c03438be7` |
| `projectos_v1.1/BUSINESS_RULES_DELTA.md` | `a85a44b4e8b86d079da426b54755f771bccc196462cdd62181ea002c0ff0a82a` |
| `projectos_v1.1/ERD_EXTENSION.md` | `572d719576d8cacfb4951144f0c8c126e933836f0359bf8148b79abdb12b73d8` |
| `projectos_v1.1/ERD_EXTENSION_SQLITE.sql` | `49ca988d0b7073822fa28280943b6245545193f9175a7be1b0c9ef2cfcc01773` |
| `projectos_v1.1/ERD_EXTENSION_VALIDATION.json` | `ebef121d5e96fc2218c6469dc9868b69d93543931f2e64ae1d9c03addc7ebd18` |

Document validation executed: original v1.0 ZIP intact and all 10 docs byte-identical; shared ZIP intact and all three shared docs byte-identical; AW-FR 64/64, AW-NFR 12/12, AW-AT 27/27, AW-BR 61/61, AW-WF 24/24 mapped with valid architecture section references; 41/41 extension tables assigned exactly once; 15/15 transaction IDs; 26 explicit SQL indexes counted; 16 ADR IDs and 10 logical workers; task anchor IDs exist in original backlog. No application or provider test executed in this step.
