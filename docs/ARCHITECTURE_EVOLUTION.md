# PROJECT OS — Architecture Evolution

**Document revision:** 1.0 · **Date:** 2026-12-08 · **Status:** Preliminary compatibility review and proposed extension direction  
**Inputs:** v1.0 SYSTEM_ARCHITECTURE, ERD_DETAIL, INTEGRATION_SPEC, BUSINESS_RULES, TASKS and PRODUCT_REQUIREMENTS; PRODUCT_VISION and VERSION_STRATEGY.  
**Non-goal:** This is not v1.1 physical ERD, production migration, provider API spec or implementation approval.

## 1. Architecture principles to preserve

Keep .NET 10/WPF/MVVM modular monolith, single local SQLite database per workspace, Domain/Application/Persistence/Infrastructure/Contracts/Desktop split, deterministic business engines, single-writer command path, revisioned aggregates, approved acceptance, transactional audit/outbox and optional cloud. Keep all v1.0 business rules and NFR; future runtime must not override project priority or readiness.

Use one aggregate identity for project/task/milestone. Task is a deliverable with status and acceptance; Assignment is a responsibility; Run is an attempt to execute; Session is a provider conversation/execution identity; Handoff is a transfer packet; Report is a claimed result; Evidence is a validated reference. Human WorkSession is a different concept, never overloaded to represent agent runtime. Agent role completion is not task completion.

## 2. Logical architecture evolution

```mermaid
flowchart TD
  U[Owner / WPF] --> P[Existing Application Commands and Queries]
  P --> D[Existing Domain: Portfolio Planning Execution Intelligence]
  P --> AW[Agent Workspace Application - v1.1]
  AW --> C[Context and Prompt Builder]
  AW --> G[Mode / Eligibility / Approval / Budget Policies]
  G --> Q[Durable Dispatch Queue]
  Q --> W[Runtime Worker - outside DB transaction]
  W --> A[Provider Adapter Port]
  A --> CX[Codex Adapter - feasibility gate]
  A --> CL[Claude Adapter - feasibility gate]
  C --> M[Manual export / import - no launch]
  CX --> R[Run Events and Report Collector]
  CL --> R
  M --> R
  R --> P
  P --> S[Single Writer / SQLite / Audit]
  P --> E[Existing Evidence Acceptance and Evaluation Pipeline]
  S -. optional metadata .-> SY[Existing Cloud Sync]
```

Arrows are runtime flow, not compile-time dependency directions. Domain does not import adapters, WPF, EF or vendor SDKs. AI PM proposes typed operations to Application; only validated owner commands can persist approval, and only runtime worker with a valid intent can invoke provider. No external process, HTTP or filesystem I/O while holding SQLite writer transaction. Existing evaluator observes committed task/acceptance facts only.

## 3. Proposed module ownership

| Component | Responsibility | Layer |
|---|---|---|
| AgentWorkspace | Profile, assignment, workflow policy, run/handoff lifecycle | Domain/Application |
| ModePolicy | Resolve task > project > global, eligibility and denial reasons | Domain |
| ContextPacketBuilder | Select revision-pinned task scope, AC, evidence, checkpoint and safe excerpts | Application; I/O via ports |
| PromptTemplateRenderer | Deterministic role-specific template, version/hash, preview | Application |
| DispatchApprovalPolicy | Validate approval hash, exact revision, scope, expiry, permissions | Domain/Application |
| DispatchQueue | Durable intent, lease, retries/reconciliation, idempotency | Application/Persistence |
| AgentExecutionManager | New/resume/cancel/observe, adapter routing, events, timeouts | Infrastructure workers |
| AgentProviderAdapter | Capability probing, session, process/API, usage normalization | Infrastructure |
| ReportCollector | Validate/schema/quarantine, associate run/report, evidence proposal | Existing Integration + extension |
| HandoffManager | Bind coding artifact to Review/Test, versioned packet, result aggregation | Application |
| Usage/BudgetPolicy | Known usage and estimated bounds, hard/soft cap, unknown handling | Domain/Application |
| WorkspaceIsolation | Approved repo root/worktree, writer lease, artifact verification | Infrastructure |
| AgentWorkspace views | Mode config, assignment board, prompt/approval, run history | Desktop |

Potential domain extension is a feature module within existing solution, not a mandatory new microservice. Runtime isolation may require helper process or OS sandbox later; decision follows feasibility/security testing. Do not claim a worktree alone is a security sandbox.

## 4. Mode config contract direction

Owner-confirmed Manual/SemiAuto/future Auto hidden. Proposed storage: global default setting, nullable/inherit project override, nullable/inherit task override; separate version and updated-by metadata. Effective policy derived, not duplicated as independently writable task status. Only Manual and SemiAuto supported by v1.1 command validators; reserve Auto in conceptual product taxonomy, do not implement live policy. If storage enum needs unknown representation for forward compatibility, preserve opaque raw value for review and block dispatch. No silent downgrade to execution mode.

```text
resolve(task, project, global):
    choice = first explicitly configured value(task, project, global)
    if choice not in supported modes: return BLOCKED_UNSUPPORTED_MODE
    return choice plus source and config revision

can_launch(intent, current):
    require supported SemiAuto effective policy
    require valid local approval for exact packet / scope / provider / device
    require matching task + plan + relevant source revisions
    require readiness, dependencies, no blocker, allowed task state and WIP
    require provider capability, network/permission policy, budget and isolation
    require queue/lease valid and no emergency stop or revocation
    otherwise deny with actionable reason; never auto broaden scope
```

This pseudocode is design intent, not executable implementation. Recheck at dispatch and before each new role/session; freeze approval and mode version on run. Manual always uses export/import, no provider launch. Switching effective mode to Manual blocks further dispatch for affected intent/chain; active run handling is explicit and cancellation verified. Startup, restore, sync, migration and import do not grant authority. Auto hidden at UI and denied in application/adapter entry point; no feature flag to bypass it. Test corrupted config and direct command attempts.

## 5. Preliminary compatibility audit of v1.0

Categories: **Keep** = existing design supports seam; **Clarify** = specify in existing task design/review, no new product behavior; **Later** = implement only in v1.1; **CR** = if actual design/code requires extra work, owner-approved change request and estimate adjustment before modifying v1.0. This is document-level audit, not source-code review. Task IDs are from original TASKS.md.

| Area | Existing basis and task(s) | Recommendation | Category |
|---|---|---|---|
| Identity | ERD work_node + task UUID; T011 | Keep stable ID, task_code display only, do not attach mandatory agent FK | Keep |
| State & acceptance | BR, ERD acceptance/invalidation; T012–T013 | Run/role states separate; existing owner-only Done and dependency gate remain | Keep |
| Baseline | plan_revision/plan_head; T014–T017 | No assignment/run counted as scope weight; no rewrite B0 | Keep |
| Human time | work_session/segment; T020–T021 | Do not use human time for provider elapsed/token metrics | Clarify |
| Checkpoint & evidence | checkpoint_revision/evidence; T022–T023, T041, T046 | Preserve provenance, immutable revisions and artifact references; no new run FK in v1.0 | Clarify |
| Planning / WIP | T028–T033 | Existing priority/capacity not based on agent count; future agent eligibility checks separate from personal schedule | Keep |
| Tray / lifecycle | T003–T004, T026 | No vendor child process or run tracker in v1.0; extension hook via host composition, not speculative service | Keep |
| DB write coordination | T005–T007 | Preserve short writer transaction, idempotent command receipt, audit, backup | Keep |
| File paths & Git | T039–T041 | Keep repository identity and device binding separate from path; Git read-only policy; future worktree creation requires explicit approved action | Clarify |
| Manifest / source authority | T042–T043, T047–T048 | One technical master per entity, approved writeback. Future runtime doesn't directly change manifest/task state | Keep |
| Context export | T044 | Keep reusable Application context projection, deterministic file serializer separate from WPF; include version and source refs according to existing contract | Clarify; CR if unmet by actual code |
| Report ingest | T045–T046 | Keep V1 portable report parser, dedup and quarantine; no requirement for future run/assignment identifiers in V1 | Keep |
| AI provider | T058–T061 | Existing IAiProvider proposal port remains separate from execution provider port; no attempt to reuse freeform response as authorization | Clarify |
| Cloud & device | T064–T072 | Versioned contracts, local-only paths/secrets; future assignment metadata optional, runtime authority device-bound | Clarify |
| Installer and migration | T073–T078 | Existing backup/upgrade tests must not assume future database shape; no agent runtime packaged in v1.0 | Keep |
| Agent profile/run/approval/session/worktree | Not present in v1.0 | Add after v1.1 activation, do not create dormant DB tables or services | Later |

Existing inconsistencies worth tracking before v1.0 freeze: early documents mention split manifest files and examples using task code as task_id; INTEGRATION_SPEC §22 identifies canonical single `project.json`, UUID task_id, `status_proposal` and examples needing cross-doc reconciliation. Earlier ERD/architecture explicitly exclude multi-agent and integration §9 excludes app launch; keep exclusions for v1.0, mark as extended only in v1.1 delta. Resolve any actual source-ownership conflict by documented authority and owner approval. No silent edits made here. Detailed ERD migration order and v1.0 contract drift still require compatibility review after deltas.

## 6. Candidate v1.1 logical entities (not physical schema)

| Entity | Role and relationships | Ownership direction |
|---|---|---|
| AgentProfile | Role/provider/capability settings, no plaintext credentials | Workspace metadata; credentials separate local store |
| AgentModeOverride | Project/task policy, inheritance, revision | Owner config, no launch authority |
| AgentAssignment | One task + role + intended provider/profile, many attempts | Task identity retained |
| TaskContextPacket | Immutable task/revision/source refs, selected excerpts, packet hash | Redacted metadata; raw packet local by default |
| PromptTemplateRevision | Role/locale/template revision and hash | Versioned metadata |
| DispatchApproval | Exact intent/scope/hash/device, permission/budget limits, expiry/revocation | Local, never restored as live authority |
| DispatchIntent | Durable request and lease, idempotency key, linked approval | Device local |
| AgentRun | Attempt, adapter, session ref, timing, status, failure reason | Device-local live state; optional historical summary |
| ProviderSessionRef | Provider-specific opaque ID and capability, scoped task/repo | Local; not assumed desktop chat ID |
| AgentHandoff | Source run/report/artifact hash, target role, packet revision | Immutable handoff history |
| AgentReview | Findings, result, evidence refs, target artifact | Candidate review evidence, not acceptance |
| AgentUsageRecord | Observed or estimated input/output tokens, cost/currency, provenance | Optional redacted aggregate; unknown allowed |
| WorkspaceLease | Repo/worktree/device lock, owner/run, lease and recovery | Local; never a guarantee across offline devices |

Reuse v1.0 project/task/work_node/evidence/agent_report/checkpoint_revision/change_proposal/audit_event. Add versioned relationships instead of rewriting v1.0 report rows. Actual tables, FKs, unique constraints, indexes, tombstones, retention, state definitions and migration order belong in ERD_EXTENSION; this list is not a fixed table count.

## 7. Dispatch and session lifecycle direction

```mermaid
sequenceDiagram
  participant O as Owner
  participant P as PM / Application
  participant DB as SQLite Writer
  participant W as Runtime Worker
  participant A as Provider Adapter
  O->>P: Preview and approve exact packet/scope
  P->>DB: Validate, save approval + intent + audit
  DB-->>P: Commit
  W->>DB: Claim eligible intent with lease
  W->>W: Recheck mode, revision, budget, permission and workspace
  W->>A: Start new or resume approved session
  A-->>W: Events, session ID, terminal result (if supported)
  W->>DB: Persist run events and report candidate via commands
  P->>P: Validate evidence and prepare next role/task
  P-->>O: Review, failures, next approval / acceptance
  O->>P: Accept task if AC satisfied
  P->>DB: Existing acceptance + audit + progress invalidation
```

Launching an external process and committing SQLite are not atomic. Persist intent before side effect. Provider idempotency if available; otherwise correlate local launch token/PID/session safely and treat uncertain launch as Unknown/NeedsReview. Never blindly retry when process might still be running or duplicate external costs. On crash/restart reconcile with verified provider/process identity; PID alone insufficient due to reuse. Never auto-start old pending intents after restore or restart without fresh valid explicit owner continuation; proposed safe default pause and show recovery. Distinguish queued, launching, running, waiting approval, interrupted, failed, cancelled, completed, unknown; final state names belong in delta. Cancellation result does not mean rollback of changed files. No general promises about provider APIs until tested.

New session proposed for new task or new role; resume only when same task, expected repo artifact, compatible context and approval remain valid. If resume unavailable, create a new draft context from confirmed checkpoint, request approval if not covered. Review/Test get exact artifact references and minimized evidence, not entire old conversation. Terminal exit success is not acceptance. Untrusted stdout/log can contain prompt injection; treat only structured allowlisted events/reports as candidate data.

## 8. Provider integration boundary and feasibility gate

Prefer supported CLI/SDK/official interfaces over GUI clicking or scraping private chats. Candidate adapters: Manual, Codex, Claude Code. Actual commands/SDK versions, Windows support, provider auth, quota, usage and cancellation are **not verified in this shared-design step**. Before final INTEGRATION_EXTENSION and activation, consult official current docs and run a controlled non-production spike. Record version, OS, auth type, terms, tested capabilities, cost basis and known limitations. No access to actual provider accounts or paid calls here.

| Capability probe | Required result for SemiAuto |
|---|---|
| Start with scoped prompt and known working directory | Verified launch and correlation |
| Permission/sandbox policy | Enforce allowed reads/writes/network/tool boundary or block unsafe dispatch |
| Output / terminal status | Observable result, no false completion |
| Session resume | Supported if tested; otherwise new-session fallback with review |
| Cancellation / process recovery | Verified stop or explicit Unknown, no duplicate launch |
| Structured report | Validatable report or manual import fallback |
| Usage and budget | Report actual usage if available; if hard cap cannot be enforced, block hard-budget unattended run or require explicit bounded alternative |

Do not assume a ChatGPT/Claude subscription covers API calls or that app-launched sessions appear in provider GUI history. Provider-specific differences are exposed as capabilities. PM suggestion cannot directly call provider, and prompt text never substitutes for runtime permission enforcement.

## 9. Security, isolation and concurrency

- Explicit allowlisted repository root and path validation; guard symlinks/reparse points, traversal, argument injection and unsafe config. Never execute commands found in agent reports, repo text or AI proposal. No unrestricted shell escape; provider invocation uses structured arguments, not concatenated shell strings.
- Default one writer per mutable worktree. Parallel coding runs require separately approved isolated worktrees/branches and safe integration workflow; no auto merge/push/deploy. A worktree isolates Git changes, not secrets/filesystem permissions; enforce OS/provider sandbox separately and block if unsupported. Review/test read exact pinned artifact by default; testing side effects confined to approved test environment.
- Approval binds provider, role, prompt/packet hash, task and relevant revisions, repo/device/workspace, permitted paths/tools/network, budget/time, permitted chain and expiry. Validate immediately before launch. Any scope or permission expansion requires owner review. Do not store bearer tokens in DB reports or context; use protected local credential store from v1.0.
- Agent concurrency independent of human WIP and personal capacity. Existing task eligibility still applies. No new execution on invalid dependency, stale acceptance or known blocker. Explicit queue may run independent tasks within limits; dependent task cannot start until prerequisite owner-accepted. Emergency stop blocks future dispatch and exposes current active runs/cancel outcome.
- Keep output size bounds, redacted logs, retention and source consent. Raw prompts, reports, local paths and provider session refs stay device-local by default. AI PM is advisory; no implicit authorization from model text or user-editable repo instructions.

## 10. Persistence and cloud evolution

Keep single-writer and local-first. New tables additive where possible, no destructive migration or renumbering. Use compatible nullable links or separate relation tables for future report-run association. Old V1 report import stays supported, new V2 envelope (name provisional) can include assignment/run/role/artifact references; exact schemas and mapping later. Do not change old schema meaning or require synthetic IDs for old reports.

Existing cloud sync metadata contract is typed and versioned. Decide allowed v1.1 metadata during upgrade design; default no executable approval, intent, active lease, raw prompt, credential or provider session ID sync. Remote changes/restore can update displayed assignment history but **cannot launch work on a device**. Cloud conflict resolution does not recreate authority. Offline multi-device editing still may conflict; no cross-device global lock claim. If duplicate provider run risk across devices cannot be ruled out, require owner review/one active dispatch device or validated coordination before enabling parallel dispatch. Stale client compatibility gates preserve data; test upgrade and downgrade/read-only boundaries.

Backups retain project identity, baseline, scope, history and accepted evidence; run restore converts runtime authorization to non-executable historical state and requires review. Existing v1.0 app must not open newer incompatible database for writes. Migration and rollback strategy must account for data created after migration; rollback via verified backup can discard later changes, so export/reconcile first with explicit owner confirmation.

## 11. Required compatibility evidence before v1.1 activation

| Check | Evidence |
|---|---|
| Existing v1.0 contract compatibility | Old fixtures and 169 reference tests mapped; v1.0 regression PASS on actual build |
| Migration preservation | Fixture with projects, IDs, B0/current scope, accepted task, checkpoint, sessions, reports and audit; before/after semantic comparison |
| Mode safety | Manual never calls launch; SemiAuto requires valid approval; Auto/unknown rejected even outside UI |
| Acceptance separation | Agent completion and report cannot increase earned weight without owner sign-off |
| Stale dispatch | Revision/permission/budget/lease change blocks pending intent; no automatic broadening |
| Crash ambiguity | Fault between intent/launch/session persistence/response; no duplicate launch without resolution |
| Workspace isolation | Concurrent writer denial, no path escape, artifact-bound review/test |
| Human vs agent time | Existing human session/forecast metrics not polluted by agent elapsed time or token usage |
| Sync/restart/restore | No dispatch as side effect; stale approval not replayed; conflict UI preserves data |
| Provider fallback | Unsupported/unavailable adapter shows Manual option; core remains usable |

These are candidate release gate checks, not executed tests. Detailed fixtures and test IDs to follow in v1.1 TEST_PLAN. Full v1.0 release remains subject to original TEST_PLAN gates.

## 12. Architecture decisions and trade-offs (proposed)

| ID | Decision | Benefit | Trade-off |
|---|---|---|---|
| EVO-01 | Add feature module to modular monolith | Reuse task/evidence/transaction | More runtime coordination in desktop host |
| EVO-02 | Separate agent execution from AI proposal provider | Clear authority and testing | Additional adapter interfaces |
| EVO-03 | Explicit modes, Manual default, Auto unavailable | Owner participation and safe migration | More config and approval UX |
| EVO-04 | Durable intent + external launch reconciliation | Crash recovery and traceability | No true cross-system exactly-once; ambiguity handling |
| EVO-05 | Task/assignment/run/session/evidence distinct | Accurate metrics and acceptance | Additional state modeling |
| EVO-06 | Context snapshot + artifact binding | Repeatable handoff and scope limits | Storage, redaction, stale revision handling |
| EVO-07 | Local executable authority | No sync-triggered dispatch | Multi-device orchestration requires extra design |
| EVO-08 | Additive migration, no speculative v1.0 code | Preserve scope and ease upgrade | Some migration/refactoring still unavoidable |

## 13. What Codex should do in v1.0

Read this shared document as compatibility guidance only. Implement approved existing task AC first. Do not create AgentWorkspace module, provider CLI runtime, session manager, queue, mode selector or agent tables in v1.0. If a compatibility requirement is already covered, satisfy via existing implementation and tests. If not, create CR with impact and alternatives; owner decides whether to amend v1.0 or defer. No changes to v1.0 reference DDL, task JSON or schema in this step. Do not claim zero future refactoring: actual implementation choices, provider capabilities and migration tests determine that.

## 14. Next step

Start PRODUCT_REQUIREMENTS_DELTA with stable AW requirement groups and mode acceptance criteria, then Agent Workspace Spec. Complete delta design before final D2 compatibility review and v1.0 freeze. The architecture decisions here are preliminary, not evidence that either version has been built or tested on Windows.
