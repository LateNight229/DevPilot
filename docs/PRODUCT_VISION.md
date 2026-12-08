# PROJECT OS — Product Vision

**Document revision:** 1.0 · **Date:** 2026-12-08 · **Status:** Shared direction; detailed design and compatibility review pending  
**Audience:** Owner, PM agent, implementation/review/test agents  
**Baseline:** PROJECT_OS_DESIGN_V1.zip (10 design documents, v1.0 draft). This document does not authorize implementation or amend the v1.0 backlog.

## 1. Product identity

PROJECT OS is a personal, local-first Windows operating center for a developer managing multiple projects and AI-assisted development. It combines portfolio visibility, personal execution, durable project memory and, from v1.1, human-controlled agent dispatch. It is not an IDE, source-control replacement, general autonomous agent platform or team management suite.

The product should make the next useful decision obvious: what is late, what is blocked, what was left unfinished, what can be delegated, and what evidence is still needed before a deliverable can be accepted. It should reduce coordination overhead without taking away the owner's ability to understand, learn and implement a task personally.

## 2. Problem and jobs to be done

| ID | Problem | Desired outcome |
|---|---|---|
| PV-J01 | Attention concentrated on one project while others are neglected | See health, neglect, deadlines and feasible next actions across projects |
| PV-J02 | Returning to a project requires reading old chat or code history | Restore confirmed context, unfinished work, decisions and next action |
| PV-J03 | A vague task is hard to start | Expose missing readiness inputs and produce a bounded clarification action |
| PV-J04 | Hours and commits are mistaken for completion | Measure accepted deliverables against frozen baseline and current scope |
| PV-J05 | Every coding chat needs a repeated explanation | Build a compact, task-specific, versioned context packet with provenance |
| PV-J06 | Owner manually tracks coding, review and test chats | Track assignments, sessions, handoffs, evidence and pending decisions |
| PV-J07 | Some tasks are for learning, others can be delegated | Choose Manual or SemiAuto at task/project level without losing shared state |
| PV-J08 | Uncontrolled AI usage risks unwanted changes, costs or unsafe actions | Require scoped authorization, enforce limits and keep owner acceptance |

The first four are primarily v1.0; J05 has a v1.0 foundation and becomes richer in v1.1; J06–J08 are v1.1 extensions. These are product outcomes, not new task IDs or implementation authorization.

## 3. Product pillars

| Pillar | Core capabilities | Version |
|---|---|---|
| Portfolio Management | Project, goal, milestone, task, dependency, progress, baseline, health | v1.0 |
| Personal Execution | Capacity, priority, daily plan, session, review, focus and recovery | v1.0 |
| Project Memory | Confirmed checkpoint, evidence, decisions, context export/import | v1.0; extended in v1.1 |
| AI Development Management | Agent roles, assignment, prompt, bounded execution, session, handoff, usage and review | v1.1 |

A single project/task identity and acceptance history is shared across all four. Agent Workspace must not become a second task system. The product is single-owner; agent profiles are execution roles, not human team membership.

## 4. Product evolution and boundaries

### 4.1 v1.0 — Personal Project Manager

Keep the 56 FR, 10 NFR, 22 workflows, 20 screens, 78 tasks, M0–M6 and 169 reference tests in the existing design. It includes Git observation, portable task context, manual Codex/Claude reports, explicit AI assistant proposals, forecast and optional cloud sync. It does **not** launch or control coding agents. First usable M1, dogfood M2, developer integration M4, local complete M5 and full v1.0 M6 retain their existing meaning. The 310h base + 62h reserve estimate is not a commitment or measure of code delivered.

### 4.2 v1.1 — Human-in-the-loop Agent Orchestration

Retain all v1.0 capabilities. Add a cohesive Agent Workspace to prepare, authorize, dispatch and observe agent work across projects. The app becomes the manager of agent execution, not the authority for product acceptance. The owner can switch between hands-on development and delegation.

Required product capability groups (provisional group codes, not final FR IDs):

| Group | Scope |
|---|---|
| AW-P01 | Agent profiles, roles, provider capabilities, assignment board |
| AW-P02 | Mode settings, inheritance, task-level overrides, preview and audit |
| AW-P03 | Context selection, source refs, revision pins, prompt templates, export |
| AW-P04 | Approval, bounded dispatch, queue, run status, new/resume/cancel/recovery |
| AW-P05 | Coding → Review → Test role handoffs, report validation, evidence aggregation |
| AW-P06 | AI PM suggestions, task breakdown, assignment/rework suggestions, summaries |
| AW-P07 | Usage metrics where supported, cost/time/concurrency limits and manual fallback |
| AW-P08 | Workspace isolation, least privilege, safety, local recovery, migration and sync boundary |

### 4.3 Future Auto — reserved, not committed

Owner explicitly requests a Manual / Semi-auto / Auto mode model and that Auto remain hidden while unavailable. v1.1 ships Manual and SemiAuto. Auto is only a conceptual reserved mode; no active execution policy, launch capability, API bypass, visible toggle or hidden user-enable flag. A later approved release must specify authority, risk, testing and rollback before exposing it. A new release identifier is TBD; v2.0 was previously mentioned as a possible direction, not a commitment.

## 5. Owner-approved mode intent and proposed implementation defaults

**Owner-confirmed 2026-12-08:** offer Manual, Semi-auto and future Auto; choose Manual when owner wants to work directly with Codex or participate deeply; choose Semi-auto for work that does not require that level of participation; temporarily hide unavailable Auto. Earlier conversation also established approval, session launch and bounded orchestration as the intended v1.1 direction. The details below are proposed defaults pending the v1.1 requirements and business rules review.

| Capability | Manual | SemiAuto | Auto (future only) |
|---|---|---|---|
| Prepare context and prompt | Yes | Yes | Design later |
| Owner chooses or changes prompt/agent | Yes | Yes, before approval | Design later |
| Open provider session / dispatch | Owner does it | App does it after valid approval | Unavailable |
| Start new / resume approved session | Owner does it | App chooses proposed strategy, owner authorizes scope | Unavailable |
| Read/report import | Yes | Yes | Unavailable |
| Prepare next eligible task | Yes | Yes | Unavailable |
| Chain roles inside approved scope | Owner does it | Allowed only in bounded approved workflow | Unavailable |
| Cross-task execution | Owner dispatches | Separate approval by default; optional explicit bounded queue cannot bypass acceptance | Unavailable |
| Accept task / milestone | Owner only | Owner only | Not specified |

Manual is the proposed safe global default, not a permanently imposed user preference. Manual may still use context builder, prompt export, AI PM suggestions when explicitly requested and report import; it never starts/resumes a provider process. A human coding without AI can also use the ordinary v1.0 session/checkpoint flow.

### 5.1 Mode hierarchy and switching

Proposed precedence: explicit task override > project override > application default. Project and task may inherit; global default cannot inherit. Mode is a **dispatch policy**, not task status, priority, role, permission grant or owner acceptance. Effective mode and its source should be visible before execution. Eligibility and safety gates always win over overrides; even SemiAuto may be unavailable on a given device/provider.

Changing mode is not approval. Manual → SemiAuto generates a reviewable dispatch proposal; it never starts existing queued work merely because mode changed. SemiAuto → Manual prevents new launches for that task and pauses its queued chain; existing run is displayed with explicit keep-running or cancel action. Cancellation is best-effort, does not undo edits, and must not be recorded as stopped without evidence. An emergency stop blocks new dispatches across projects and offers cancellation of active runs. In-flight approved run retains its frozen authorization; revocation, expiry or safety stop cannot be bypassed by inheritance. Exact transitions to be formalized in BUSINESS_RULES_DELTA.

Auto is hidden in the v1.1 selector, rejected at command/API/config import boundaries, and never silently converted to SemiAuto. Unsupported or malformed mode from newer version results in explicit safe blocked state and requires owner review before fallback. Manual fallback is available by explicit action; do not reinterpret unknown settings as execution consent.

## 6. Experience flows

### 6.1 Hands-on task (Manual)

1. Select task via existing Today/Portfolio/Resume flow. App checks readiness and dependencies.
2. Choose Manual override if needed; preview context, select relevant source excerpts, generate role-specific prompt.
3. Owner opens Codex/Claude (or IDE without agent), pastes or provides packet, drives implementation directly.
4. Owner/agent exports report, app validates and displays proposed checkpoint and evidence; owner reviews.
5. Owner accepts task through existing acceptance flow only if criteria are satisfied; progress updates via v1.0 engine. Next task is prepared, not launched.

### 6.2 Delegated task (SemiAuto)

1. Select eligible task and role/provider; app builds packet from exact task/repository/revision and confirmed checkpoint.
2. Owner previews context, prompt, execution mode, working directory, write/network/tool permissions, allowed role chain, limits and approval expiry.
3. Owner presses Approve & Run; app persists authorization and dispatch intent, rechecks readiness, capability, revision, budget and isolation, then invokes supported provider adapter.
4. App records provider session ID when available, run status, output and evidence candidate. Unsupported provider capability stays Manual; do not fake launch or success.
5. Coding completes → validate report → optional preapproved Review/Test sessions get fresh, scoped packets. Any need for additional permission or unapproved scope pauses the chain.
6. PM aggregates review/test results, failures, remaining work and checkpoint proposal. Task is at most InReview until owner acceptance. No use of provider success exit code alone as completion.
7. After owner acceptance, app recomputes progress, readiness and next candidate. Auto Prepare Next creates draft. App may dispatch next eligible task under a valid explicit bounded queue approval, but cannot accept a predecessor on the owner's behalf.

### 6.3 Mixed mode across projects

Illustration only: E-commerce/T010 Manual (owner wants to learn migrations), SHIKILIB/T025 SemiAuto (delegate routine implementation), Trading Bot test task Manual (owner wants to inspect tests). The app can retain a running approved isolated agent for SHIKILIB while the owner works on E-commerce if concurrency/isolation limits allow. Human capacity and agent elapsed time remain separate. User can find one place to see pending approvals, blockers and resume context. Example IDs are not verified task state.

## 7. Responsibility model

| Actor | Allowed responsibilities | Cannot decide |
|---|---|---|
| Owner | Product scope, plan, budget, permissions, mode, approval, acceptance, exceptions | N/A; domain validation still applies |
| Deterministic PM Engine | Eligibility, priority, capacity, queue guards, state transitions | Invent missing facts, bypass owner acceptance |
| AI PM Assistant | Suggest assignment, summarize, propose breakdown, draft prompt | Approve, launch directly, mutate accepted state or permissions |
| Agent Execution Manager | Execute approved intents through adapters, observe, cancel, reconcile | Create its own approval, run untrusted report commands |
| Coding Agent | Implement authorized scope; report changed files, tests and remaining work | Accept task or expand authorization |
| Review/Test Agent | Review exact code artifact, run authorized checks, report evidence | Approve milestone; change code unless expressly assigned |
| Git/Manifest/Remote | Supply technical definitions or verified facts per existing source ownership | Replace acceptance, owner planning or runtime approval |

## 8. Product guarantees and non-goals

- No mandatory Internet or AI API for the v1.0 core or v1.1 Manual workflow. A provider may require network for actual inference; adapter failure never blocks core.
- No automatic credential sharing between agent providers. No unrestricted shell bridge, silent elevation, disabling approval gates, broad filesystem monitoring, automatic push/merge/deploy or unattended production side effects.
- Context and report contents are untrusted inputs, not executable commands. Owner consent and allowlists gate external context transfer. Agent permission guarantees depend on adapter and OS enforcement; unsupported enforcement blocks unattended dispatch.
- No parallel agents on the same mutable worktree by default. Review/Test bind to a specific artifact, commit or captured diff hash. Agent changes remain unaccepted until owner review; do not silently merge.
- New sessions are the default proposal for new task or role, resume for approved same-task rework when valid. New session does not guarantee lower token usage. No claim to access chat history or display identical threads in provider desktop UI.
- No fake live monitoring of manually launched chats; report time/source and freshness shown. No invented usage totals, forecast or completion. Manual logs and agent runtime separate.
- Full autonomous orchestration, mobile/web dashboard, team management, keylogging, RAG/vector DB, advanced Gantt remain out of scope. Basic milestone timeline stays.

## 9. Success measures (proposed, not benchmarks)

Existing KPI/NFR in PRD v1.0 are preserved. Additional candidate metrics for v1.1:

| Metric | Proposed target / interpretation |
|---|---|
| Dispatch preparation | Median ≤60 seconds from eligible task to reviewed packet in representative dogfood sample; track owner interaction separately |
| Resume/handoff | Median ≤3 minutes to understand next action and pinned evidence; measure after interruption |
| Owner overhead | Fewer manual copy/paste/coordination steps than Manual baseline; record before/after on comparable tasks |
| Context efficiency | Compare input token count for equivalent task when provider returns usage; record missing usage as Unknown; no target savings claim until measured |
| Report traceability | 100% accepted agent-derived evidence links to task and immutable run/report/artifact reference |
| Unauthorized launches | Zero in acceptance suite, including Manual, hidden Auto, restore, sync and restart |
| Acceptance correctness | Zero dependency bypass or automatic task acceptance in regression suite |
| Core availability | Dashboard and existing workflows work when agent runtime unavailable |

Record sample size, provider/model, task type, elapsed owner time, missing metrics and environment. These are planning targets, not measured performance or guarantees.

## 10. Decisions and open questions

Confirmed: preserve personal PM, add human-controlled agent orchestration in v1.1, selectable Manual/SemiAuto, Auto hidden until future supported release, owner chooses how deeply to participate. Proposed: Manual default, hierarchy, per-dispatch default approval, bounded queue option, mode switch semantics, metrics above. Needs technical validation: provider capability/auth/license/quota, Windows child-process isolation and cancellation, output contracts, usage availability, workflow concurrency and server sync compatibility. No real repository, provider account or production environment was accessed or modified.

## 11. Source and next documents

Read with VERSION_STRATEGY.md and ARCHITECTURE_EVOLUTION.md. Product Requirements Delta will assign stable extension FR/NFR IDs; Agent Workspace Spec will define functional behavior; workflow/rules/ERD/architecture/UI/integration/upgrade/roadmap/tasks/test deltas follow. Existing v1.0 design remains canonical for v1.0. Where a future requirement conflicts, raise a change record, not an implicit edit to old scope.
