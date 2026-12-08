# PROJECT OS v1.1 — UI/UX Extension Specification

- **Version:** 1.0 draft for owner review (product target v1.1).
- **Platform:** Windows 11 x64, WPF/MVVM, local-first, Vietnamese default / English-ready.
- **Scope:** extension of `../v1.0/UI_UX_DESIGN.md`; no rewrite of the 20 core screens, no Auto selector or autonomous runtime.
- **Status:** interaction design, not implemented WPF, not usability-tested. All UX test cases below NOT_RUN.
- **Upstream:** Shared Product Vision, Version Strategy, Architecture Evolution; six v1.1 design documents and v1.0 core design. BR and product requirements govern behavior; UI never grants authority.

## 1. Experience goals and non-goals

- Người dùng phải nhìn thấy ngay project nào cần mình trực tiếp xử lý, Agent nào đang thực thi, Agent nào đang chờ duyệt, task nào chưa nghiệm thu. Không biến app thành công cụ quản lý AI phức tạp hơn chính quá trình code.
- Manual là một trải nghiệm đầy đủ: chuẩn bị context, copy prompt, tự làm với Codex/Claude/IDE, import report và checkpoint; không cần auth provider hoặc runtime. Semi-auto giảm thao tác mở chat, paste và điều phối, nhưng luôn có authority gate. Auto reserved, hidden và rejected ở mọi input path.
- Một task UUID, một Core acceptance, một Progress Engine. Agent stages, assignment, intent, run, report, queue và manual observation là các dimension độc lập. Không dùng số agent hoàn thành để thay cho tiến độ.
- Target usability đề xuất (chưa đo): từ board tìm việc cần owner quyết định ≤30s; từ task đã Ready mở preview prompt ≤3 thao tác; chuyển Manual không phải tạo lại task; tìm checkpoint/next action ≤3 phút. Không giảm số thao tác bằng cách bỏ preview quyền hoặc nghiệm thu.
- Không dựng vendor chat clone, không screen scraping, không terminal arbitrary command, không live transcript nếu provider không hỗ trợ; không thêm mobile/web/team dashboard, autonomous dispatch, RAG, production deploy tự động.

## 2. Navigation and desktop layout

Giữ shell UI-01–20: sidebar, header, content, inspector, status bar. Thêm nhóm Agent Workspace khi feature available. Primary navigation chỉ 5 điểm vào: Agent Workspace, Profiles, Queue, Usage, Recovery; Context, Approval, Run, Handoff, Takeover, History mở theo context. Evidence, PM, Settings dùng lại Core. Không thêm 15 mục sidebar. Route typed IDs, filter allowlist, no arbitrary path/command in links. Navigation/notifications only open details, never launch. Auto hidden even when future config imported.

| Layout | Desktop spec |
|---|---|
| Reference | 1440×900 DIPs; compact 1024×640; 1366×768 physical at 125% |
| Shell | Reuse 224/56 sidebar, 52 header, 28 status bar, 24/12 outer padding from v1.0 |
| ≥1280 DIPs | board/list + optional 320–380 inspector, main content ≥680 |
| 960–1279 | collapsed nav, inspector as drawer, table primary columns retained |
| <960 | single column, detail as page, sticky action bar; overflow via scroll |
| 100–200% DPI | no clipped approval limits or Stop; reflow to one column, monitor bounds; test high contrast |
| Status strip | device/runtime state, last verified observation, independent Core/Git/Cloud health, stop latch; no false global healthy badge |

Default startup stays Core Overview or saved safe route; runtime startup/recovery latch is prominent, no automatic launch. On navigation back preserve filters, scroll and selected IDs if still valid. Missing target opens safe fallback; no synthetic record. Agent count not calculated from manual observations. Board summary refresh does not steal keyboard focus.

```mermaid
flowchart TD
  Core[Core Overview / Today / Task] --> Board[AW-UI-01 Agent Workspace]
  Board --> Assign[AW-UI-04 Assignment]
  Assign --> Context[AW-UI-05 Context Studio]
  Context -->|Manual| Manual[External IDE / chat]
  Context -->|Semi-auto| Approval[AW-UI-06 Approval]
  Approval --> Queue[AW-UI-07 Queue]
  Queue --> Run[AW-UI-08 Run]
  Run --> Handoff[AW-UI-09 Handoff]
  Manual --> Evidence[AW-UI-10 Evidence]
  Handoff --> Evidence
  Evidence --> Accept[Core owner acceptance]
  Accept --> Core
  Run --> Takeover[AW-UI-11 Takeover]
  Run --> Recover[AW-UI-13 Recovery]
  Board --> Setup[AW-UI-02 Profiles]
  Board --> Policy[AW-UI-03 Policy]
  Board --> Usage[AW-UI-12 Usage]
  Board --> PM[AW-UI-14 AI PM]
  Board --> History[AW-UI-15 History]
```

## 3. Screen and surface catalogue

15 logical surfaces (not 15 new top-level pages). Page/overlay implementation shares components and query models; release slice S0–S5 is architecture guidance, not a schedule or task estimate.
| ID | Route | Surface | Form | Slice |
|---|---|---|---|---|
| AW-UI-01 | `/agents` | Agent Command Center | Page | S1→S5 |
| AW-UI-02 | `/agents/setup` | Provider & Agent Profiles | Page | S1→S2 |
| AW-UI-03 | `/agents/policy?scope&id` | Execution Policy & Mode | Page / reused editor | S1→S4 |
| AW-UI-04 | `/agents/assign?taskId` | Assignment & Role Chain | Page / drawer | S1→S3 |
| AW-UI-05 | `/agents/context/{packetId}` | Context & Prompt Studio | Page / drawer | S1→S3 |
| AW-UI-06 | `/agents/approval/{intentId}` | Execution Approval | Modal / full page compact | S2→S4 |
| AW-UI-07 | `/agents/queue/{queueId}` | Dispatch Queue | Page | S2→S4 |
| AW-UI-08 | `/agents/runs/{runId}` | Live Run & Session Monitor | Page | S2→S3 |
| AW-UI-09 | `/agents/handoff/{chainId}` | Role Chain & Handoff Center | Page | S3 |
| AW-UI-10 | `/agents/evidence?taskId` | Agent Evidence & Owner Acceptance | Core Inbox tab + inspector | S1→S3 |
| AW-UI-11 | `/agents/takeover/{assignmentId}` | Human Takeover & Manual Work | Modal / drawer | S1→S3 |
| AW-UI-12 | `/agents/usage` | Usage, Budget & Resource Limits | Page | S2→S4 |
| AW-UI-13 | `/agents/recovery` | Runtime Recovery & Safety Center | Page + stop dialog | S2→S5 |
| AW-UI-14 | `/agents/pm?targetId` | AI PM Assistant & Proposal Review | Core AI tab / page | S5 |
| AW-UI-15 | `/agents/history?targetId` | Session History & Diagnostics | Page | S2→S5 |

## 4. Design system and status semantics

Reuse v1.0 resource dictionaries and typography. Neutral surfaces, indigo selected actions, green only verified success, amber waiting/stale/unknown, red failure/stop/security. Use semantic brushes (`AwStatusPending`, `AwStatusUnknown`, `AwStatusVerified`, `AwStatusStop`) mapped to existing theme resources, high contrast system brushes. No hardcoded hex in XAML. Status always text + icon; tooltips keyboard accessible. Dense row 36 DIP optional; default 44, target 32+ action hit area, label and focus outline. No charts without numeric/text fallback. Unknown shows `— / Chưa xác định`, not 0. Avoid progress animation implying external work when only queued.

| Dimension | Canonical values / UI presentation |
|---|---|
| Core Task | Backlog, Ready, InProgress, Blocked, InReview, Done, Cancelled (unchanged) |
| Assignment | Draft, AwaitingApproval, Assigned, Active, AwaitingReview, ReworkRequired, Closed, Cancelled, Blocked; show outcome separately |
| Dispatch Intent | Draft, AwaitingApproval, Queued, Claimed, Launching, Dispatched, Paused, Blocked, Cancelled, NeedsReconciliation, Finished |
| Managed Run | Starting, Running, WaitingOwner, Cancelling, Succeeded, Failed, Cancelled, Interrupted, Unknown; verified source and observed_at |
| Queue | Draft, Approved, Active, Paused, Blocked, Completed, Cancelled; pause reason separate |
| Manual observation | NotStarted, ReportedActive, ReportReceived, Unknown; explicitly owner-reported, no managed Running badge |
| Evidence | Report: Received, Validated, Invalid, Conflict, Stale, NeedsReview; stage outcome per BR; test PASS, FAIL, BLOCKED, NOT_RUN, DEFERRED; stale/coverage separate |
| Approval | Draft, Active, Revoked, Expired, Exhausted, Invalidated; expiry exclusive; matching scope separate; never derive authority from color or checkbox |

State text examples: `Đã nhận yêu cầu chạy` ≠ `Agent đang chạy`; `Đang yêu cầu dừng` ≠ `Đã dừng`; `Run thành công` ≠ `Task hoàn thành`; `Chờ owner nghiệm thu` is not task Done. Do not silently conflate UI state with domain transitions. Display last observation and source, even when terminal; use configured owner timezone plus explicit UTC in audit; durations from normalized data, not difference of unrelated timestamps.

## 5. Shared components and interaction contract

| Component | Required fields / behavior |
|---|---|
| EffectiveModeChip | effective mode, scope source, override, disabled reason; open editor, never toggles execution directly |
| AgentActivitySummary | managed verified running/unknown, manual observations, pending owner decisions; separate from progress |
| DispatchEligibilityList | reason codes and target IDs, observed revision, all mandatory gates; each reason has safe action |
| AssignmentRow | task UUID/display code, stage, profile revision, assignment state, mode, latest run/observation, next action |
| PacketSourceList | source ref/revision/hash, selected/required, omission reason, bytes, consent and redaction indicator |
| ArtifactPinCard | artifact identity, commit + dirty/untracked/relevant inputs, verified time, current vs pinned, affected evidence |
| GrantScopeSummary | exact members/recipe, finite caps, expiry, permissions, device and invalidation reason |
| RunStateStrip | state, source, observed time, stop pending, stale/unknown, correlated run ID; no fake progress |
| QueueEntryRow | order, stage/task, eligibility, grant match, reservation, blocker and continuation rule |
| BudgetCoverageStrip | metric/unit/currency, spent/reserved/available/overrun, actual/estimated/unknown and enforcement quality |
| EvidenceMatrix | AC → evidence, artifact/revision, status/provenance, required missing or fail, owner review receipt |
| SafetyBanner | stop latch/recovery/device invalid, affected scope, safe next action; not dismissible until resolved |
| DiagnosticEventList | paged/virtualized redacted events; truncation marker, timestamps and correlation; plain text |

Every query projection has revision, source and freshness. Mutations use typed commands with expected revision, idempotency command ID, actor derived from trusted interaction, correlation and reason. UI disables pending button but does not rely on UI for dedup. Show success only on durable receipt; distinct submitted/committed/launching/observed states. Stale receipt causes reload/compare not automatic replay. All provider I/O outside WPF UI thread and DB transaction. Loading/refresh preserves selected row, errors inline + top summary; keyboard focus moves to first invalid input after validation. Read-only state still permits safe navigation/export. Long operations show cancel only if it cancels that specific operation (cancel preview ≠ stop agent). Use bounded pages, never fetch raw logs at startup. AI/reports/Markdown rendered inert, no executable HTML or links to arbitrary commands. Path open only after allowlist/normalization.

## 6. Detailed screen specifications

Each surface below defines proposed view contract. FR/WF/BR references are design traceability, not executed tests. Query/command names are architectural families, not a new independent API.

### AW-UI-01 — Agent Command Center

- **Route / placement:** `/agents` · Page · S1→S5.
- **Goal and layout:** Header: workspace/device, runtime enabled/disabled, last observed time, Stop; KPI: running verified, unknown, awaiting approval, owner review. Body: next decisions above assignment list; filter by project, role, mode, assignment state, run state. Inspector: selected task and reason/next action.
- **Controls:** Open task; Prepare assignment; Open approval; View run; Take over; Emergency Stop; clear filters. No bulk launch from card selection.
- **Primary interaction:** Open board → identify highest actionable decision → inspect reason → navigate to typed target; read current state again on return. Mixed-mode displays manual observation distinct from managed runs. Show Core project progress separately from stage completion and runtime elapsed.
- **Exception / empty / stale behavior:** First use: create profile or Manual packet; offline: retain core and last observed data with timestamp; unknown run retains reservation; disabled runtime gives setup action; empty filter gives clear filter.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-004, AW-FR-012, AW-FR-014, AW-FR-034, AW-FR-035, AW-FR-043, AW-FR-050, AW-FR-054, AW-FR-055, AW-FR-056, AW-FR-057, AW-FR-063, AW-FR-064; AW-WF-04, AW-WF-17, AW-WF-18, AW-WF-22; AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-019, AW-BR-020, AW-BR-021, AW-BR-022, AW-BR-039, AW-BR-040, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061.


### AW-UI-02 — Provider & Agent Profiles

- **Route / placement:** `/agents/setup` · Page · S1→S2.
- **Goal and layout:** Two tabs Provider and Profiles. Provider rows: detected adapter/version, auth readiness, capability probe state/time, supported New/Resume/Observe/Cancel, effective permission enforcement, quota/usage support. Profile form: name, role, provider, model preference, template revision, suggested permissions, limits, project scope.
- **Controls:** Probe capability (non-executing unless explicitly authorized test); configure authentication using provider-supported flow; create/edit/archive profile; review impact; enable managed runtime on designated device only after gates.
- **Primary interaction:** Setup → inspect support and limitations → save draft profile → review capability → explicitly enable runtime. Profile edits create revision; archive blocks new assignments and shows references and active-run finish/stop decision. A capability spike involving code is a separate approved synthetic-repo action.
- **Exception / empty / stale behavior:** No credentials in logs/forms beyond protected input; missing auth/unsupported version → Manual fallback. Probe status is not execution authority; unverified security capability blocks Semi-auto. Archive preserves history.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-001, AW-FR-002, AW-FR-003, AW-FR-004, AW-FR-005, AW-FR-017, AW-FR-031, AW-FR-037, AW-FR-060, AW-FR-061, AW-FR-062, AW-FR-063; AW-WF-01, AW-WF-02, AW-WF-24; AW-BR-007, AW-BR-008, AW-BR-015, AW-BR-016, AW-BR-017, AW-BR-018, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-038, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-060, AW-BR-061.


### AW-UI-03 — Execution Policy & Mode

- **Route / placement:** `/agents/policy?scope&id` · Page / reused editor · S1→S4.
- **Goal and layout:** Scope selector Global / Project / Task; inherited value and source next to every effective field. Mode options Global Manual/Semi-auto; child Inherit/Manual/Semi-auto. Dispatch Policy and Session Strategy separate. Runtime/device switch separate from mode; limit form and changes-impact preview.
- **Controls:** Save policy revision; reset child to Inherit; compare affected grants/queues/runs; select finish or stop for active run when permitted; designate device; edit caps; view capability restriction.
- **Primary interaction:** Preview → validate → save revision → show impacted descendants and fence receipt. Manual→SemiAuto produces draft only. SemiAuto→Manual blocks affected launches; active run choice explicit; same-root takeover requires verification. Setting or increasing caps never grants permission.
- **Exception / empty / stale behavior:** Auto absent from selector; invalid imported value quarantined with MODE_BLOCKED and explicit choose Manual. If conflict or unknown writer, keep policy intent but show takeover pending. Unsupported capability: reason + Manual fallback.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-006, AW-FR-007, AW-FR-008, AW-FR-009, AW-FR-010, AW-FR-011, AW-FR-012, AW-FR-025, AW-FR-028, AW-FR-029, AW-FR-035, AW-FR-042, AW-FR-044, AW-FR-058, AW-FR-059, AW-FR-061; AW-WF-03, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-20, AW-WF-23, AW-WF-24; AW-BR-007, AW-BR-008, AW-BR-009, AW-BR-010, AW-BR-011, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-015, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-055, AW-BR-056, AW-BR-057.


### AW-UI-04 — Assignment & Role Chain

- **Route / placement:** `/agents/assign?taskId` · Page / drawer · S1→S3.
- **Goal and layout:** Task summary (UUID/code, lifecycle, milestone, readiness, AC, dependency, priority reason); stage list with role, profile revision, objective, input/output, required flag, predecessors, binding and session recommendation. Coding-only or ordered Coding/Review/Test; approved templates are suggestions.
- **Controls:** Add/edit/remove draft stages; select profile; choose artifact/workspace; create assignment; reassign; Build Packet; clarify/unblock through core.
- **Primary interaction:** Select eligible task → inspect reason → choose chain and profile → preview stage scope → commit assignment/draft. Existing assignment history stays visible; changes create generation and invalidate affected approval. Core task start is separate owner-authorized command.
- **Exception / empty / stale behavior:** Blocked prerequisite → clarify/unblock card, no launch. Archived profile unavailable for new assignment. Changed role/provider/workspace shows reapproval; existing running writer cannot be reassigned for execution until safe.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-001, AW-FR-002, AW-FR-004, AW-FR-005, AW-FR-008, AW-FR-009, AW-FR-013, AW-FR-014, AW-FR-015, AW-FR-016, AW-FR-017, AW-FR-024, AW-FR-041, AW-FR-049, AW-FR-052; AW-WF-04, AW-WF-05, AW-WF-07, AW-WF-14, AW-WF-16, AW-WF-21; AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-015, AW-BR-016, AW-BR-017, AW-BR-018, AW-BR-019, AW-BR-020, AW-BR-021, AW-BR-022, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-058.


### AW-UI-05 — Context & Prompt Studio

- **Route / placement:** `/agents/context/{packetId}` · Page / drawer · S1→S3.
- **Goal and layout:** Left: selected sources (type, path/section, revision/hash, reason, required/optional, inclusion). Center tabs task packet and rendered prompt, plain text. Right: UTF-8 byte count, token estimate quality, required fields, stale/missing, secret/redaction warning, destination/provider and export target; compare revisions.
- **Controls:** Build/rebuild; add optional source, remove optional, edit draft, redact with preview; open trusted local source through validated path; Copy prompt; Export JSON/text; prepare approval; view immutable approved version.
- **Primary interaction:** Snapshot core task/AC/dependencies + confirmed checkpoint + role template → select refs → review omissions and transfer → save immutable revision. Manual copy/export does not launch. Editing any material field generates new digest and invalidates affected grant; preserve original approved packet.
- **Exception / empty / stale behavior:** Missing mandatory AC/dependency/permission blocks ready packet; oversize shows bytes vs cap and which optional refs may be removed; no silent truncation. Stale or unreadable source shows rebuild; pending checkpoint labeled proposal. Secret discovery blocks unsafe transfer; no executable rendered content.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-018, AW-FR-019, AW-FR-020, AW-FR-021, AW-FR-022, AW-FR-023, AW-FR-024, AW-FR-026, AW-FR-028, AW-FR-033, AW-FR-045, AW-FR-046, AW-FR-047, AW-FR-048, AW-FR-049, AW-FR-052, AW-FR-053, AW-FR-060, AW-FR-063; AW-WF-06, AW-WF-07, AW-WF-08, AW-WF-09, AW-WF-11, AW-WF-13, AW-WF-14, AW-WF-16, AW-WF-21, AW-WF-24; AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-038, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061.


### AW-UI-06 — Execution Approval

- **Route / placement:** `/agents/approval/{intentId}` · Modal / full page compact · S2→S4.
- **Goal and layout:** Review exact task, assignment, role, profile/adapter version, packet hash or approved deterministic recipe and constraints, session strategy, artifact/root, device, permissions read/write/tool/network, transfer destination, expected artifacts, limits and expiry. Queue tab exact finite members, order, skip policy, caps and stop rules. Show eligibility reasons separately.
- **Controls:** Approve & Run (one dispatch); Approve Queue / Run approved queue explicit; Reject; Edit draft; compare revisions; open packet and capability details; enter required expiry/attempts/per-run/total wall bounds and optional token/cost caps.
- **Primary interaction:** Preview pinned revision → choose finite limits and permission → confirm side effects → command receipt committed → display Queued/Claimed/Launching only when observed. Double click dedup by command ID; if rejected keep draft. Exact packet changes require new grant; recipe-derived member can proceed only within exact approved constraints.
- **Exception / empty / stale behavior:** Hard cap not enforceable, invalid scope, stale revision, unknown budget, workspace conflict → block with reason. Expiry exclusive at now; default focus Cancel/Back; no approval from notification, import, setting, AI or sync. Do not imply cancellation of existing run from rejecting draft.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-009, AW-FR-025, AW-FR-026, AW-FR-027, AW-FR-028, AW-FR-029, AW-FR-030, AW-FR-031, AW-FR-032, AW-FR-033, AW-FR-037, AW-FR-039, AW-FR-040, AW-FR-041, AW-FR-042, AW-FR-043, AW-FR-044, AW-FR-057, AW-FR-058, AW-FR-059, AW-FR-060, AW-FR-061, AW-FR-063; AW-WF-08, AW-WF-10, AW-WF-11, AW-WF-12, AW-WF-18, AW-WF-20, AW-WF-24; AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061.


### AW-UI-07 — Dispatch Queue

- **Route / placement:** `/agents/queue/{queueId}` · Page · S2→S4.
- **Goal and layout:** Queue list: grant scope, expiry, remaining attempts/wall budget, state and pause reason; ordered member table with task/stage, dependency, intent state, grant match, workspace and next action. Separate running/unknown reservations. Show exact approved member count vs draft proposals.
- **Controls:** Create draft; reorder draft only; approve queue; explicit continue; pause; cancel pending; revoke grant; inspect dependency/approval; view recovery; no unapproved append/reorder.
- **Primary interaction:** SingleTask stops after one dispatch; AutoPrepareNext creates draft only; ApprovedTaskQueue may advance within member allowlist after all gates. Normal dependency wait can resume after owner accepts predecessor with live grant; recovery/user pause/security/budget/stop needs explicit continuation. Skip unrelated item only if approved skip policy.
- **Exception / empty / stale behavior:** Queue paused does not mean running process stopped; cancelled queue retains run histories. Unknown launch retains reservation; no blind retry. Expired/revoked/member drift stops affected chain, show new approval action. Recovery latch cannot be cleared by sync or reset stop alone.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-025, AW-FR-027, AW-FR-028, AW-FR-029, AW-FR-032, AW-FR-035, AW-FR-036, AW-FR-039, AW-FR-040, AW-FR-041, AW-FR-042, AW-FR-043, AW-FR-044, AW-FR-049, AW-FR-058, AW-FR-059, AW-FR-061, AW-FR-063; AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-14, AW-WF-15, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-24; AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-055, AW-BR-056, AW-BR-057.


### AW-UI-08 — Live Run & Session Monitor

- **Route / placement:** `/agents/runs/{runId}` · Page · S2→S3.
- **Goal and layout:** Header: run ID, assignment/task, role, provider, session ref (redacted as needed), workspace, mode at launch, state + observed UTC/local + source. Tabs overview/events/output/report/usage; event stream virtualized bounded, no active markup; output redacted with truncation marker. Persistent controls for stop and pending owner input.
- **Controls:** Request Stop; view permission/input/auth request; deny or owner review supported request; inspect approval; reconcile; copy safe diagnostic ID; navigate report. New/Resume prepared separately; no arbitrary terminal command entry.
- **Primary interaction:** Event arrives → normalize/commit → update snapshot; show Starting until verified live. WaitingOwner shows requested action, scope and time; response only through validated authority. Cancel request shows Cancelling until verified outcome; late success is actual terminal outcome, not task acceptance.
- **Exception / empty / stale behavior:** Heartbeat unavailable → show observability limitation, not fabricated stale threshold; unknown process → recovery, retain slots/writer. No private GUI transcript access claim. Logs may be partial; exit code zero not evidence PASS. If app loses connection, keep last seen with timestamp.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-031, AW-FR-032, AW-FR-033, AW-FR-034, AW-FR-035, AW-FR-036, AW-FR-037, AW-FR-038, AW-FR-043, AW-FR-044, AW-FR-045, AW-FR-051, AW-FR-057, AW-FR-058, AW-FR-059, AW-FR-060, AW-FR-061, AW-FR-063; AW-WF-08, AW-WF-11, AW-WF-12, AW-WF-13, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-24; AW-BR-006, AW-BR-007, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061.


### AW-UI-09 — Role Chain & Handoff Center

- **Route / placement:** `/agents/handoff/{chainId}` · Page · S3.
- **Goal and layout:** Stage timeline with assignment generations, outcomes, artifact identity and report validation; compare source revision, changed/untracked inputs, findings and test results. Distinguish pinned artifact, current artifact, stale evidence and missing evidence.
- **Controls:** Review report; inspect safe diff; prepare next role packet; propose rework; request new/Resume draft; mark stage result via authorized validation; open acceptance package.
- **Primary interaction:** Coding result → validate report/artifact → Review reads exact pin → Test uses verified pin and relevant inputs → collect evidence. Coding-only allowed if required AC checks still satisfied. New role defaults New Session; same role rework may resume with valid binding/authority.
- **Exception / empty / stale behavior:** Blocking finding or required FAIL → pause affected chain, draft rework only until recovery review. Artifact change invalidates affected evidence; unknown scope of change requires conservative revalidation. Stage Closed not PASS by itself. No automatic acceptance.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-013, AW-FR-014, AW-FR-015, AW-FR-016, AW-FR-017, AW-FR-024, AW-FR-030, AW-FR-033, AW-FR-041, AW-FR-042, AW-FR-043, AW-FR-045, AW-FR-046, AW-FR-047, AW-FR-048, AW-FR-049, AW-FR-050, AW-FR-051, AW-FR-053; AW-WF-11, AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-16, AW-WF-21; AW-BR-016, AW-BR-017, AW-BR-018, AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-058.


### AW-UI-10 — Agent Evidence & Owner Acceptance

- **Route / placement:** `/agents/evidence?taskId` · Core Inbox tab + inspector · S1→S3.
- **Goal and layout:** Reuse UI-14 inbox; groups report candidates, invalid/conflict/quarantine, findings/tests, pending checkpoint and acceptance review. Detail shows report ID/hash/source/run optional, task and revision, artifact match, AC checklist, evidence and freshness; verified vs reported/manual; links to core acceptance history.
- **Controls:** Import report V1 and future contract only when supported; review/associate candidate; quarantine or resolve conflict; attest allowed evidence; request rework; open core AcceptTask dialog; reopen through core.
- **Primary interaction:** Receive report → validation/dedup → owner review or authorized stage verification → collect package → owner explicitly accepts using existing Core command. Display updated task/progress only after committed receipt; next queue evaluation separate. Manual report can have no run.
- **Exception / empty / stale behavior:** Same ID/hash dedup; different hash conflict; unknown target, unsupported schema or untrusted paths quarantine. Required FAIL or stale/missing evidence prevents acceptance. Test NOT_RUN/BLOCKED ≠ PASS. No auto Done from PM summary/exit code.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-008, AW-FR-024, AW-FR-030, AW-FR-045, AW-FR-046, AW-FR-047, AW-FR-048, AW-FR-049, AW-FR-050, AW-FR-051, AW-FR-053, AW-FR-055, AW-FR-056, AW-FR-062, AW-FR-063; AW-WF-07, AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-21, AW-WF-22, AW-WF-23; AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061.


### AW-UI-11 — Human Takeover & Manual Work

- **Route / placement:** `/agents/takeover/{assignmentId}` · Modal / drawer · S1→S3.
- **Goal and layout:** Current mode and proposed Manual; active/unknown runs, workspace roots, grants and affected queue; finish-under-pinned-authority or stop choice; handover summary (done, remaining, diff, checkpoint, next action), writer safety proof or external observation.
- **Controls:** Fence new dispatch; choose finish or request stop; verify safe release/reconcile; export current packet; record manual observation; confirm manual release; later prepare fresh Semi-auto draft.
- **Primary interaction:** Owner chooses takeover → mode change fence persisted → handle active run → wait for verified safe writer release → handover context and manual binding → owner works in IDE/CLI. If not same root, other independently safe manual work may continue. Return to Semi-auto with fresh approval and current artifact.
- **Exception / empty / stale behavior:** Unknown run blocks takeover of same mutable root; no force release from timer or button. Manual external process not controlled by app; owner attestation is labeled external, not live proof. No auto revert files or close third-party sessions.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-008, AW-FR-010, AW-FR-012, AW-FR-017, AW-FR-024, AW-FR-029, AW-FR-035, AW-FR-036, AW-FR-038, AW-FR-044, AW-FR-045, AW-FR-055, AW-FR-059, AW-FR-061; AW-WF-07, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-19, AW-WF-22, AW-WF-24; AW-BR-011, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-015, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-055, AW-BR-056, AW-BR-057.


### AW-UI-12 — Usage, Budget & Resource Limits

- **Route / placement:** `/agents/usage` · Page · S2→S4.
- **Goal and layout:** Filter date/project/profile/provider/grant. Separate human minutes, agent elapsed, summed run seconds, attempts, input/output token categories, cost currency and measurement quality. Per-budget cap/spent/reserved/available/overrun + unknown coverage. Show provider hard vs soft enforcement and stale telemetry.
- **Controls:** Inspect reservation and usage events; edit proposed limits in policy/grant flow; pause queue; request stop; open unknown accounting case; export redacted summary.
- **Primary interaction:** Show available = limit − spent − reserved by same metric/unit/scope; display signed overrun and nonnegative grantable amount; actual vs estimated vs unknown with coverage. Increasing limits creates new revision, not silent authority. Unknown reservation remains until settlement evidence.
- **Exception / empty / stale behavior:** No mixed currencies/estimated cost presented as actual; quota unavailable Unknown not zero. Hard cap unsupported blocks corresponding launch; soft cap not guarantee. No agent elapsed added to owner time/forecast calibration.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-027, AW-FR-028, AW-FR-034, AW-FR-043, AW-FR-044, AW-FR-057, AW-FR-058, AW-FR-059, AW-FR-060, AW-FR-063, AW-FR-064; AW-WF-17, AW-WF-20, AW-WF-22, AW-WF-24; AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061.


### AW-UI-13 — Runtime Recovery & Safety Center

- **Route / placement:** `/agents/recovery` · Page + stop dialog · S2→S5.
- **Goal and layout:** Persistent banner runtime disabled/stop latched/recovery required; case list by severity and affected device/task/root. Timeline of claim, launch marker, process/session observation, stop requests and proofs. Show reservations, uncertainty and next safe action. Separate local authority epoch vs restored metadata.
- **Controls:** Emergency Stop; inspect scope; request correlated stop; Reconcile; view evidence; Reset Stop (does not continue); explicit recovery/continue or Manual fallback; navigate core Recovery Mode for DB issues.
- **Primary interaction:** Stop action fences new dispatch immediately before cancellation side effect. Show requested/verified stop separately. Startup/restore opens paused recovery review; verify no prior external effect or actual terminal + safe writer, settle and require valid continuation. Device change requires old device proof and new authority.
- **Exception / empty / stale behavior:** Cannot prove stop → Unknown and keep lease/slot. Reset not restart. External manual session unaffected. No global distributed lock claim; device unavailable → block conflicting managed writer. Safe mode prevents mutation; core read/export/verified restore only as allowed.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-010, AW-FR-011, AW-FR-028, AW-FR-029, AW-FR-035, AW-FR-036, AW-FR-038, AW-FR-039, AW-FR-043, AW-FR-044, AW-FR-059, AW-FR-060, AW-FR-061, AW-FR-062, AW-FR-063; AW-WF-16, AW-WF-18, AW-WF-19, AW-WF-23, AW-WF-24; AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-013, AW-BR-014, AW-BR-015, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061.


### AW-UI-14 — AI PM Assistant & Proposal Review

- **Route / placement:** `/agents/pm?targetId` · Core AI tab / page · S5.
- **Goal and layout:** Reuse UI-16 proposal view; question/intent, context preview and consent, candidate rationale, source refs, assumptions, current revision, proposed changes and impacted tasks; compare recommendation against deterministic eligibility. Show PM analysis cost separately.
- **Controls:** Analyze blocker; propose next assignment; summarize report; build draft packet; preview affected plan/role; apply allowed proposal through owner command; reject/defer.
- **Primary interaction:** Owner requests analysis → review selected context and transfer → typed proposal validation → show actionable suggestions and missing facts → owner applies permitted draft. PM may suggest context/role/plan but cannot directly execute or accept.
- **Exception / empty / stale behavior:** Untrusted repo text or malformed proposal quarantined, no executable action. AI timeout/offline → deterministic PM candidate and Manual continue. No confident invented evidence, no AI override of priority/dependency or baseline.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-014, AW-FR-018, AW-FR-019, AW-FR-020, AW-FR-021, AW-FR-022, AW-FR-023, AW-FR-024, AW-FR-041, AW-FR-049, AW-FR-050, AW-FR-052, AW-FR-053, AW-FR-054, AW-FR-055, AW-FR-056, AW-FR-060, AW-FR-063; AW-WF-04, AW-WF-06, AW-WF-09, AW-WF-14, AW-WF-21, AW-WF-22, AW-WF-24; AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-019, AW-BR-020, AW-BR-021, AW-BR-022, AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061.


### AW-UI-15 — Session History & Diagnostics

- **Route / placement:** `/agents/history?targetId` · Page · S2→S5.
- **Goal and layout:** Filter by project/task UUID, role, profile version, time, source, device and outcome. Show correlated assignment/intent/run/session/report/acceptance links, immutable histories, audit reason and correlation ID. Diagnostics tab adapter/capability status, safe log excerpts and retention indicators.
- **Controls:** Open linked record; compare events and revision; copy diagnostic ID; export redacted diagnostics with explicit scope preview; inspect archived profile; open recovery case.
- **Primary interaction:** Navigate from task → timeline → run/report/evidence/owner acceptance. Page/virtualize; show source quality and timestamps; preserve history on archive or reassign. Export separate explicit user action with preview and no credentials.
- **Exception / empty / stale behavior:** Missing/purged blob shows metadata and reason; no invented transcript. Conflict or unknown terminal evidence preserved. Unsupported provider session link not clickable; no assumptions about vendor desktop history.
- **Accessibility:** Label all controls and state text; Tab order header → primary content → inspector → footer, return focus on close; preserve action and reason at 200% DPI; no state by color alone.
- **Traceability:** AW-FR-004, AW-FR-017, AW-FR-034, AW-FR-036, AW-FR-038, AW-FR-045, AW-FR-051, AW-FR-057, AW-FR-061, AW-FR-062, AW-FR-063, AW-FR-064; AW-WF-12, AW-WF-13, AW-WF-19, AW-WF-20, AW-WF-22, AW-WF-23, AW-WF-24; AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-015, AW-BR-016, AW-BR-017, AW-BR-018, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-060, AW-BR-061.


## 7. Wireframes (text layout, not final screenshots)

All sample project names and values below are illustrative. UI uses real projection at runtime.

### 7.1 AW-UI-01 — Agent Command Center

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│ PROJECT OS / Agent Workspace     Device: PC • runtime enabled   [STOP]     │
│ Running verified 1 | Unknown 0 | Need approval 2 | Owner review 1           │
├─────────────────────────────────────────────────────────────────────────────┤
│ OWNER NEXT ACTION             │ NEXT DISPATCH (draft)                        │
│ T016 — inspect acceptance      │ T017 • Codex / Coding • Semi-auto            │
│ SHIKILIB — approve context     │ dependency T016: pending                     │
│                                │ [Preview packet] [Approve & Run disabled]  │
├────────────────────────────────┴────────────────────────────────────────────┤
│ Filter: All projects  | All roles  | Mode: All  | State: All  | Search     │
│ Project       Task  Mode       Assignment     Managed / Manual    Action   │
│ E-commerce    T010  Manual     Active         Owner reported      Resume   │
│ SHIKILIB      T025  Semi-auto  Active         Running • 09:04      Monitor  │
│ PROJECT OS    T016  Semi-auto  AwaitingReview Succeeded           Review   │
│ Trading Bot   T015  Semi-auto  AwaitApproval  No run              Preview  │
├─────────────────────────────────────────────────────────────────────────────┤
│ Core ready | Last observed 09:04 | Queue active | Human session 00:30       │
└─────────────────────────────────────────────────────────────────────────────┘
```

Cards show counts with definitions; clicking filters list, no launch. In compact width next action becomes first card, table switches to rows with same ID/status/action. Stop persistent, not hidden in inspector.

### 7.2 AW-UI-03 — Mode and policy editor

```text
Scope [Global | Project | Task]     Project: SHIKILIB / Task T025
Execution Mode        [Inherit v]  Effective: Semi-auto (Project)
Dispatch Policy       [Inherit v]  Effective: Approved Task Queue
Session Strategy      [New v]      Effective: New (Task)
Managed Runtime       Enabled on designated PC • capability verified
Limits               [View / propose changes]   Authority: NOT GRANTED
Impact if saved: 1 queued entry invalidated; 1 active run unchanged
[Compare affected records]                           [Cancel] [Save revision]
```

Global selectors lack Inherit. Only Manual/Semi-auto visible as modes; policy controls in Manual are saved preference or hidden with explicit explanation, never used for managed dispatch. Device safety restrictions cannot be overridden by task setting. Changing mode always shows effective source before and after; no approval implicit.

### 7.3 AW-UI-05 — Context Studio

```text
T016 / Coding      Packet r3 • draft • source revision R8 • digest pending
Sources                      | Rendered prompt                | Validation
[✓] Task objective (required) | Implement only T016 ...        | AC: complete
[✓] AC (required)             | Input ... Output ...            | Dependency: accepted
[✓] Rules section             | Constraints ...                | 18 KiB / cap 256 KiB*
[✓] Checkpoint confirmed      | Evidence contract ...          | Tokens: estimated
[ ] Old chat (optional)       |                                | Secrets: review
[+] Optional ref              | [Compare r2] [Redact draft]     | Destination: selected
[Copy prompt] [Export JSON/text]                    [Save draft] [Review approval]
```

* Cap proposed in BR. Mandatory ref cannot be removed to make packet fit; unresolved source blocks dispatch. Copy and export are explicit actions with sensitivity warning, no provider call. Show exact final payload, not only summary.

### 7.4 AW-UI-06 — Approval review

```text
Approve execution — T016 / Coding / Codex / New Session
Packet r3 hash ... | Task r8 | Artifact X | Workspace root W | Device PC
[View prompt] [View diff] [View approved context recipe if queue]
Permissions: READ approved root | WRITE scoped files | TEST allowed tools
Network: deny by default | Push/Merge/Deploy: not authorized
Expiry [date/time + timezone]  Attempts [ ]  Per-run seconds [ ]
Total wall seconds [ ]   Token/cost optional [ ]  Hard-cap support: verified?
[Queue tab: exact members, order, skip policy, stop conditions]
Eligibility: 1 blocker — missing expiry                         No launch yet
[Reject] [Edit draft]                              [Approve & Run (disabled)]
```

No default blanket approve. Review action accessible without scrolling away from limits. On submit show durable receipt and runtime state separately. If launch is blocked after approval, display current reason, do not retry blindly.

### 7.5 AW-UI-07/08 — Queue and run monitor

```text
Queue Q1 • approved 4 members • expires 15:00 • wall 40/120m (example)
1 T016 Coding  Finished     Artifact X       Run R1 verified terminal
2 T016 Review  Finished     Artifact X       Report accepted as stage evidence
3 T016 Test    Dispatched   Artifact X       Run R3 Running (observed 09:20)
4 T017 Coding  Blocked      DependencyWait   T016 owner acceptance pending
[Pause new dispatch] [Revoke grant] [View reservations]             [STOP]
--------------------------------------------------------------------------
Run R3: Running • Codex • Test • session ref ... • source provider event
Tabs Overview | Events | Output | Report | Usage
Output: redacted text, tail view [Pause scrolling] [Load older page]
[Request stop] [Inspect permission] [Open report] [Reconcile if unknown]
```

Stop latch affects device; queue pause only new dispatch. Unknown state keeps slots and lease. Scroll follow is opt-in; pause scrolling does not pause agent.

### 7.6 AW-UI-09/10 — Handoff and acceptance

```text
T016 • InReview • Core earned weight 0 • artifact X (current match)
Coding: result validated      Review: PASS     Test: FAIL (required)
AC                      Evidence            Freshness             Status
AC-01 weighted result   test run R3         X verified            PASS
AC-02 missing weight    test run R3         X verified            FAIL
AC-03 owner review      none                missing               NOT_RUN
[Open report] [Compare artifact] [Prepare rework draft] [Accept disabled]
Next: review blocking finding; queue paused for failure, no next launch.
```

Owner acceptance opens Core command, shows affected dependencies and actual earned weight; not a bulk stage approval. If all AC pass but current artifact changes, show stale and disable acceptance until relevant evidence is valid.

### 7.7 AW-UI-11/13 — Takeover and recovery

```text
Take Over T016                     Current mode: Semi-auto → Manual
New dispatch: fenced               Active run R3: Cancelling
Workspace W: lease Held/Unknown    Safe writer release: NOT VERIFIED
[Finish under existing authority (if valid)] [Request stop] [Reconcile]
Handover: latest confirmed checkpoint, changed files, remaining work, next action
[Open same workspace for editing disabled]  [Export safe context] [Close]
--------------------------------------------------------------------------
Recovery case RC1: launch marker persisted; process identity unknown
No auto retry. Reserved slot 1; writer W retained. Last observation 09:12.
[Inspect evidence] [Reconcile] [Request correlated stop if available]
[Reset stop] does not resume; [Continue queue] separately revalidates authority.
```

Do not present a force-unlock action that bypasses safety proof. External manual processes are not controlled by Emergency Stop; owner must stop them separately.

## 8. End-to-end interaction contracts

| Journey | UI sequence | Durable result / safe boundary |
|---|---|---|
| Manual deep work | Core task → Assignment → Context → Copy/Export → external session → import report → Core acceptance | no managed intent launch; manual observation labeled; one task |
| Semi-auto single | Ready → packet → grant preview → Approve & Run → queue/run → report → review | one approved dispatch; no second role auto launch |
| Auto Prepare Next | terminal + report → draft next role/task → preview → fresh approval | draft may exist before dependency accepted, launch cannot |
| Approved Queue | exact members and limits → approve/run → stage results → dependency wait → owner accepts → revalidate → next session | only listed members/recipe; no new grant by acceptance itself |
| Mixed mode | manual human session project A + approved run project B | separate time, WIP and isolation checks |
| Takeover | stop new dispatch → finish/stop → verify root → handover → Manual | no same-root second writer, no rollback |
| Recovery | crash → paused startup → inspect uncertainty → reconcile → owner continue | no blind retry or restored grant activation |
| PM proposal | preview consent → structured analysis → owner review → apply draft | no autonomous launch or acceptance |

### 8.1 Stop and cancellation interaction matrix

| Action | Immediate UI receipt | Effect on existing run | Next safe action |
|---|---|---|---|
| Pause Queue | queue paused with scope/reason | existing run may continue | inspect run; explicit continue |
| Cancel pending intent | cancelled only if no-effect verified | independent run unchanged | review queue |
| Revoke grant | new dispatch fenced | correlated stop when required; outcome separate | fresh grant after recovery |
| Request Stop | Cancelling / requested | verified terminal or Unknown | reconcile, keep reservations until safe |
| Emergency Stop | device latch + block new launch | request stop for managed runs, not external manual | monitor verification, reset separately |
| Reset Stop | latch reset receipt, runtime still gated | does not restart | explicit enable/continue as required |
| Exit app | show active/unknown runs and supported choices | no promise of continued orchestration | confirm safe shutdown or stay in tray |

Emergency Stop is immediately reachable without modal navigation; safety fence is not delayed by a confirmation. Follow-up status panel explains scope and requests. Cancellation verification is asynchronous and UI never labels Stopped prematurely. Keyboard-accessible stop button, no accidental global shortcut assigned by default. User-initiated destructive actions (archive, revoke, cancel pending queue) use clear scope confirmation, safe default. Closing dialog never silently approves.

## 9. Core UI extension mapping (no duplicate core screens)

| Existing surface | AW addition | Preserved behavior |
|---|---|---|
| UI-01 Onboarding | optional post-upgrade Manual workspace tour, setup later | local-first works without provider |
| UI-02 Command Center | owner decision count, verified managed/unknown summary, next draft | core priority and health unchanged |
| UI-03 Projects | effective mode chip, active assignment summary | lifecycle/health independent |
| UI-04 Project Detail | Agent tab, inherited policy, recent handoffs | same project UUID/source ownership |
| UI-05 Roadmap | link to relevant assignments, separate stage summary | baseline/scope immutable, no agent-run earned weight |
| UI-06 Task List | mode/stage/owner-review filter optional columns | core statuses and dependency graph unchanged |
| UI-07 Task Detail | Assignment, role chain, context, artifact/evidence links, Takeover | existing clarity/start/accept gates |
| UI-08 Today | human plan vs agent candidate panel; review time as owner action | no agent minutes counted toward capacity |
| UI-09 Resume | confirmed context + current artifact + pending handoff/recovery | manual/agent evidence provenance separate |
| UI-10 Session | human session controls separate from run monitor | no human timer based on agent events |
| UI-11 Analytics | separate agent usage/coverage link | calibration and actual/expected progress unchanged |
| UI-12 Recovery | project recovery vs runtime recovery links clearly distinguished | baseline changes owner-only |
| UI-13 Reviews | agent outcomes, pending owner decisions and next actions | immutable review history, no auto acceptance |
| UI-14 Inbox | report, evidence, permission and runtime case filters | V1 report import remains supported |
| UI-15 Notifications | approval needed, failure/unknown/stop, budget, evidence stale | notification click only navigates; dedup by episode |
| UI-16 AI Assistant | PM proposals with source and consent | structured proposal owner review |
| UI-17 Settings | Agent policies/provider/device, limits, local-only data and backup warning | core settings still usable offline |
| UI-18 Search | local IDs/profile/run/report search, bounded index; no raw secrets | typed route only |
| UI-19 Recovery Mode | managed disabled; link to reconcile when DB safe | no runtime launch in safe mode |
| UI-20 Tray | active verified/unknown count, open workspace, pause queue, Emergency Stop | human session and agent controls labeled separately |

## 10. Commands, queries and state presentation mapping

UI consumes Application projection, does not call runtime adapter directly. Example mapping follows AWA-06; final signatures belong to implementation. Commands with provider effects only through coordinator, not UI.

| Surface | Read model | Command family / allowed caller |
|---|---|---|
| AW-UI-01 | AgentWorkspaceOverview, AssignmentBoard, CoreAgentActivitySummary | ProposeAssignment / owner draft; EmergencyStop owner |
| AW-UI-02 | ProviderCapabilityView | ConfigurePolicy, EnableRuntime, ArchiveProfile owner |
| AW-UI-03 | EffectivePolicyView | ConfigurePolicy, DisableRuntime owner |
| AW-UI-04 | AssignmentBoard | CreateChain, Assign, Reassign owner |
| AW-UI-05 | PacketPreview | BuildPacket, EditPacket, ExportPacket owner/preparation worker (draft only) |
| AW-UI-06 | GrantPreview | ApproveDispatch, ApproveQueue owner |
| AW-UI-07 | QueueDetail | ContinueQueue, PauseQueue, RevokeGrant owner |
| AW-UI-08 | RunDetail | stop/input via validated owner commands; ObserveRun worker only |
| AW-UI-09 | ArtifactComparison, AcceptancePackage | ValidateStage, PrepareHandoff under authorized stage policy |
| AW-UI-10 | AcceptancePackage | ReviewReport, AcceptTask, ReopenTask owner; IngestReport collector only |
| AW-UI-11 | RunDetail, EffectivePolicyView | TakeOver, ConfirmManualRelease owner |
| AW-UI-12 | UsageCoverage | configure proposed limits owner; RecordUsage verified worker only |
| AW-UI-13 | RecoveryInbox | EmergencyStop, ResetStop, ResolveRecovery owner; ReconcileRun via coordinator |
| AW-UI-14 | PacketPreview, structured proposals | ProposeAssignment, AnalyzeReport draft only; owner applies through typed command |
| AW-UI-15 | RunDetail, ProviderCapabilityView, audit projections | safe export owner; history read-only |

ClaimAndReserve, MarkLaunching, RecordTerminal, SettleReservations are worker commands, never exposed as UI RPC or shortcut. UI can request reconciliation only through constrained command; cannot set terminal outcome. Query read model is not launch authority. On command conflict show before/after and require re-review, no silent reapply. Approval recipe, exact packet hash, artifact, revision, capability and device must be revalidated in Application before every launch.

## 11. Failure reason and recovery copy

Use localized reason key with canonical code and affected object; show cause + next safe action, not just disabled button. Error details sanitized. Retry buttons only where allowed by BR.

| Code | User-facing Vietnamese copy / action |
|---|---|
| MODE_BLOCKED | Chế độ này không cho app khởi chạy Agent. → Chọn Manual hoặc Semi-auto hợp lệ. |
| DEVICE_NOT_AUTHORIZED | Thiết bị chưa được cấp quyền điều phối. → Kiểm tra thiết bị và bật runtime sau xác minh. |
| STOP_LATCHED / RECOVERY_REVIEW | Đang khóa điều phối để bảo đảm an toàn. → Mở Recovery Center. |
| APPROVAL_MISSING / EXPIRED / REVOKED / MISMATCH | Quyền thực thi thiếu, hết hạn hoặc không còn khớp. → Review và duyệt mới. |
| TASK_NOT_ELIGIBLE / DEPENDENCY_PENDING | Task chưa đủ điều kiện hoặc phụ thuộc chưa nghiệm thu. → Mở task/dependency. |
| REVISION_STALE / CONTEXT_STALE / PAYLOAD_OUT_OF_SCOPE | Context hoặc phạm vi đã thay đổi. → So sánh và tạo packet mới. |
| CAPABILITY_UNAVAILABLE / PERMISSION_UNENFORCEABLE | Provider chưa xác minh khả năng hoặc không bảo đảm quyền yêu cầu. → Kiểm tra / Manual. |
| WORKSPACE_BUSY / ARTIFACT_STALE | Workspace đang được giữ hoặc artifact không còn khớp. → Kiểm tra lease / pin lại. |
| LIMIT_REACHED / BUDGET_UNKNOWN | Hết giới hạn hoặc chưa xác định ngân sách. → Usage / review. |
| DUPLICATE / CLAIM_STALE | Lượt yêu cầu đã được ghi nhận hoặc generation đã cũ. → Xem receipt hiện tại. |
| LAUNCH_UNCERTAIN | Chưa xác định Agent đã khởi chạy hay chưa. → Reconcile, không Run lại. |
| REPORT_CONFLICT / INVALID / EVIDENCE_MISSING | Báo cáo xung đột, không hợp lệ hoặc thiếu bằng chứng. → Inbox review. |
| TEST_FAILED / REWORK_LIMIT | Test bắt buộc lỗi hoặc vượt giới hạn sửa lại. → Review rework. |
| CLOCK_UNTRUSTED | Không xác định được thời hạn quyền/ngân sách. → Kiểm tra thời gian, không dispatch. |

## 12. Privacy, accessibility, localization, notifications

- Vietnamese labels, English canonical enums in detail/diagnostics, resource keys `Aw.*` and culture-sensitive number/date formatting. UTC storage; expiry displays timezone and countdown as advisory, gate uses actual trusted UTC. Avoid ambiguous `00:00` at boundary.
- Keyboard Tab/Shift+Tab, Ctrl+K existing typed search, Esc close safe modal, Enter never defaults to grant/stop/revoke/accept; approval requires explicit focus/action. Visible focus, AutomationProperties.Name/HelpText for all icon buttons, announce important state changes once, not each token. Screen reader can read queue order and reason. Test NVDA/Narrator on Windows; high contrast uses system colors, no color-only status.
- Notifications reuse core dedup/cooldown/quiet hours; show stop/security persistent immediately; no raw prompt/file content in OS toast. Clicking toast only opens detail. Dismiss ≠ acknowledge safety resolution; snooze does not disable stop gate.
- Redacted outputs and bounded logs; user preview before clipboard/export/transfer; never show token/credential in profile view or copy diagnostic. Clipboard cannot guarantee external confidentiality; warn about sensitive payload and offer safe redacted export. No automatic clipboard polling, screenshots, keystroke monitoring, private GUI automation. Do not launch shell from text or link. Raw blobs local by default; retention deletion only through authorized lifecycle, keep provenance metadata and show unavailable reason.
- Async loading and paging; 20 projects/10k tasks representative fixture; local packet p95 ≤2s proposed, no external model time counted; app idle goals inherited. Active process tree measured separately. No fake heartbeat. Pause scroll, virtualized events and bounded buffer; stop action remains responsive under output flood.

## 13. Release readiness and scope management

| Slice | UI gate | Must not expose yet |
|---|---|---|
| S0 compatibility/spike | verify core shell, DTO, provider capability and isolation; design-only diagnostics | no managed launch on unverified provider |
| S1 Manual | AW-UI-01/02/03/04/05/10/11 manual paths; no provider credential required | managed run buttons hidden or explicitly unavailable; Auto absent |
| S2 Single dispatch | AW-UI-06/07/08/12/13/15 minimal, verified single run with limits and recovery | unverified resume/queue/concurrency unavailable |
| S3 Handoff | AW-UI-09 plus pin/evidence, role chain, takeover, validated New/Resume | no unsafe same-root takeover |
| S4 Queue & usage | finite approved member chain, exact approval scope, budget coverage and continuation | no unlimited queue, no Auto |
| S5 Integrated | AW-UI-14 PM + Today/Resume/analytics, accessibility, regression, UAT | no provider coverage claim without per-provider evidence |

Feature flags only expose implemented verified functionality. S1 Manual useful even if provider spike fails. Full v1.1 release remains blocked for missing required capability unless owner approves explicit scope revision. Do not silently reduce scope or change v1.0 M0–M6. No estimates or fixed deadlines in this document.

## 14. UX acceptance test catalogue (all NOT_RUN)

Tests are design cases with fixtures, actions and observable expected result. Final TEST_PLAN adds environment, task IDs, implementation test names, automation/manual split, evidence and execution status. IDs stable `AW-UX-T01` onward. Each row exercises UI behavior; runtime safety also requires backend/fault injection tests. 
| ID | Surface | Fixture / precondition | Steps | Observable expected result | Status |
|---|---|---|---|---|---|
| AW-UX-T01 | AW-UI-01 | Mixed projects, manual active + verified managed running | Open board and filter Manual | Only manual observations labeled owner-reported; verified running count unchanged; next action visible. | NOT_RUN |
| AW-UX-T02 | AW-UI-01 | Run Unknown with reservation | Refresh board | Unknown has timestamp and recovery action; not counted as verified running or free slot. | NOT_RUN |
| AW-UX-T03 | AW-UI-01 | No projects / no filtered rows | Open then clear filter | Distinct empty-state copy; no auto creation or dispatch. | NOT_RUN |
| AW-UX-T04 | AW-UI-02 | Unsupported adapter / missing auth | Probe then inspect profile | Capability reason + Manual path, managed enable blocked. | NOT_RUN |
| AW-UX-T05 | AW-UI-02 | Profile with historical assignments | Archive and inspect old run | New assignments blocked, old revision readable; active run handling explicit. | NOT_RUN |
| AW-UX-T06 | AW-UI-02 | Provider supports New but not Resume | Open capability details | Distinct capability flags/source; no Resume claim or enabled action. | NOT_RUN |
| AW-UX-T07 | AW-UI-03 | Global Manual, project Semi-auto, task Inherit | Change task override to Manual | Effective source Task; affected pending grants fenced, no launch. | NOT_RUN |
| AW-UX-T08 | AW-UI-03 | Manual→Semi-auto with old grant | Save mode change | Draft only, old authority not reactivated. | NOT_RUN |
| AW-UX-T09 | AW-UI-03 | Import Auto or invalid value | Open policy and try enable | Auto absent, invalid quarantined; explicit Manual fallback, no launch. | NOT_RUN |
| AW-UX-T10 | AW-UI-03 | Active run when changing to Manual | Preview and save policy | Affected queue paused; finish/stop choice, same-root takeover pending proof. | NOT_RUN |
| AW-UX-T11 | AW-UI-04 | Task dependency not accepted | Try prepare coding assignment | Clarify/unblock reason; cannot launch. | NOT_RUN |
| AW-UX-T12 | AW-UI-04 | Ready task, coding-only | Create chain and inspect task | One task; no forced review/test stage; required AC remains. | NOT_RUN |
| AW-UX-T13 | AW-UI-04 | Change profile after approval | Reassign draft | New generation/history and reapproval; no old grant reuse. | NOT_RUN |
| AW-UX-T14 | AW-UI-05 | Packet missing required AC | Try save ready packet | Missing field highlighted; no silent deletion/truncation. | NOT_RUN |
| AW-UX-T15 | AW-UI-05 | Packet oversized; optional refs present | Remove optional, rebuild | Bytes updated; mandatory refs retained; new digest. | NOT_RUN |
| AW-UX-T16 | AW-UI-05 | Approved packet edited / stale source | Edit or refresh source | New revision; old approval marked mismatch; no hidden dispatch. | NOT_RUN |
| AW-UX-T17 | AW-UI-05 | Manual packet with sensitive source | Preview redaction and copy/export | Exact safe payload preview, explicit transfer warning; no runtime call. | NOT_RUN |
| AW-UX-T18 | AW-UI-06 | Missing expiry/attempt/wall limits | Try Approve & Run | Inline required error, disabled approval; no implicit default infinite scope. | NOT_RUN |
| AW-UX-T19 | AW-UI-06 | Hard cap unsupported | Request hard cost limit | Capability reason blocks; no claim cap enforceable. | NOT_RUN |
| AW-UX-T20 | AW-UI-06 | Valid exact approval double click | Submit twice while command pending | One durable intent receipt, no duplicate run/reservation. | NOT_RUN |
| AW-UX-T21 | AW-UI-06 | Permission scope or revision drift after preview | Submit old preview | Conflict with affected change; no launch; re-review. | NOT_RUN |
| AW-UX-T22 | AW-UI-06 | Queue includes four entries | Approve then inspect fifth suggested entry | Exact allowlist; fifth not authorized; no auto append. | NOT_RUN |
| AW-UX-T23 | AW-UI-07 | SingleTask grant | Finish first role | Queue stops; next role draft only if requested, no launch. | NOT_RUN |
| AW-UX-T24 | AW-UI-07 | AutoPrepareNext policy | Complete valid report | Draft next context; fresh approval required. | NOT_RUN |
| AW-UX-T25 | AW-UI-07 | Approved queue, B depends A | Finish A run, then owner accepts A | B blocked until acceptance, continues only if valid live grant and normal DependencyWait. | NOT_RUN |
| AW-UX-T26 | AW-UI-07 | UserPause/Recovery latch with accepted dependency | Accept predecessor | No resume until explicit valid continuation. | NOT_RUN |
| AW-UX-T27 | AW-UI-07 | Head blocked and independent item not approved skip | Attempt continue | No silent reorder or skip. | NOT_RUN |
| AW-UX-T28 | AW-UI-08 | Start receipt, no provider observation | Open monitor | Starting/Launching, no Running until verified. | NOT_RUN |
| AW-UX-T29 | AW-UI-08 | Permission request beyond scope | Try respond | Denied or new review path, no auto-answer or grant escalation. | NOT_RUN |
| AW-UX-T30 | AW-UI-08 | Stop request without terminal confirmation | Click Stop then lose connection | Cancelling/Unknown, no stopped claim, reservation retained. | NOT_RUN |
| AW-UX-T31 | AW-UI-08 | Large output with redacted secret and late events | Scroll/pause follow/stop | Bounded log marker, redacted, UI responsive; terminal not regressed. | NOT_RUN |
| AW-UX-T32 | AW-UI-09 | Coding artifact X; Review/Test X | Inspect stage timeline | Pins and role results match X; next role New by default. | NOT_RUN |
| AW-UX-T33 | AW-UI-09 | Review pass X; current artifact Y | Open handoff | Affected evidence stale; revalidation needed, no accept. | NOT_RUN |
| AW-UX-T34 | AW-UI-09 | Mandatory test FAIL | Prepare rework | Affected chain paused; no auto retry; owner recovery review. | NOT_RUN |
| AW-UX-T35 | AW-UI-09 | Resume unsupported same-role rework | Select Resume strategy | Draft New from checkpoint, requires valid approval; no wrong session. | NOT_RUN |
| AW-UX-T36 | AW-UI-10 | Legacy V1 manual report without run | Import and review | Report candidate associated to existing task, no synthetic managed run. | NOT_RUN |
| AW-UX-T37 | AW-UI-10 | Same report ID/hash and then different hash | Import each | Duplicate existing receipt; conflict/quarantine for different hash. | NOT_RUN |
| AW-UX-T38 | AW-UI-10 | All stages passed, task InReview | Inspect before and after owner acceptance | Earned weight unchanged before; only committed core acceptance updates it. | NOT_RUN |
| AW-UX-T39 | AW-UI-10 | NOT_RUN / stale or missing required evidence | Try acceptance | Acceptance blocked, actual reason visible; no stage success bypass. | NOT_RUN |
| AW-UX-T40 | AW-UI-11 | Takeover active writer | Choose stop, inspect before terminal proof | New dispatch fenced; same-root takeover blocked until safe release. | NOT_RUN |
| AW-UX-T41 | AW-UI-11 | Manual work then Semi-auto | Save checkpoint and switch | Fresh packet and grant, same task identity; no history lost. | NOT_RUN |
| AW-UX-T42 | AW-UI-12 | Spent 30, reserved 50, cap 120, request 40 minutes | Inspect budget then request 41 | 40 available, 41 blocked; units match; not guaranteed hard stop. | NOT_RUN |
| AW-UX-T43 | AW-UI-12 | Unknown usage / mixed currency | Open analytics | Unknown not zero; no combined currency without explicit supported conversion; coverage shown. | NOT_RUN |
| AW-UX-T44 | AW-UI-13 | Emergency Stop during launch | Click stop, observe unknown outcome | Latch visible and blocks new dispatch; correlated stop/reconcile, no auto rollback. | NOT_RUN |
| AW-UX-T45 | AW-UI-13 | Restart / restore with previously approved queue | Open app then reset stop | No launch on startup/reset; recovery and fresh/valid authority required. | NOT_RUN |
| AW-UX-T46 | AW-UI-13 | PC writer unresolved, laptop has synced core | Open runtime setup on laptop | No inherited authority, conflicting writer blocked until reconciled. | NOT_RUN |
| AW-UX-T47 | AW-UI-14 | AI proposal includes instruction to bypass grant | Review proposal | Quarantine/reject unauthorized action, no runtime command. | NOT_RUN |
| AW-UX-T48 | AW-UI-14 | AI offline | Request next task suggestion | Deterministic candidate available; Manual still usable. | NOT_RUN |
| AW-UX-T49 | AW-UI-15 | Archived profile, missing raw blob | Open run history | Immutable IDs/history, unavailable blob reason; no fabricated transcript. | NOT_RUN |
| AW-UX-T50 | AW-UI-15 | Diagnostic export with secret marker | Preview and export | Redaction and scope confirmation; no credential/raw prompt by default. | NOT_RUN |
| AW-UX-T51 | AW-UI-06 | Keyboard-only approval dialog at 200% DPI | Navigate fields and dismiss | All fields/actions reachable, visible focus; Enter/Esc do not approve inadvertently. | NOT_RUN |
| AW-UX-T52 | AW-UI-01 | Screen reader and high contrast | Navigate status cards, filters and Stop | Text+icon accessible names; no color-only meaning; Stop reachable. | NOT_RUN |
| AW-UX-T53 | AW-UI-08 | Provider offline while Core session active | Use Today and Resume during run error | Core responsive, human session unchanged; runtime error scoped. | NOT_RUN |
| AW-UX-T54 | AW-UI-05 | Bounded large source fixture | Measure local preview and cancel | No UI blocking, target p95 ≤2s measured separately; cancel preview not stop agent. | NOT_RUN |
| AW-UX-T55 | AW-UI-13 | Output flood while stop requested | Invoke Emergency Stop from tray | Fence request responsive; observed cancellation latency separately recorded. | NOT_RUN |
| AW-UX-T56 | AW-UI-01 | Populated v1.0 upgrade with old reports | Open Agent Workspace first launch | Manual default, runtime disabled; old data and progress unchanged. | NOT_RUN |
| AW-UX-T57 | AW-UI-07 | Notification links to pending approval | Click notification | Navigate only, no approval or launch. | NOT_RUN |
| AW-UX-T58 | AW-UI-12 | Human 30m, Agent 120m, task not accepted | Open Core analytics and AW usage | Human time 30m; agent elapsed separate; progress unchanged. | NOT_RUN |
| AW-UX-T59 | AW-UI-15 | Unsupported provider GUI session link | Inspect history | No false link/transcript promise; safe diagnostic navigation. | NOT_RUN |
| AW-UX-T60 | AW-UI-03 | Child policy Inherit and parent changed, sibling override unchanged | Save parent revision | Only affected effective descendants show invalidation; no hidden grant expansion. | NOT_RUN |
| AW-UX-T61 | AW-UI-07 | Two approved independent intents, one managed slot | Claim first then inspect second | First reservation occupies slot; second remains blocked by limit, no oversubscription; distinct workspaces shown. | NOT_RUN |
| AW-UX-T62 | AW-UI-07 | Second candidate writer same canonical root as active run | Try dispatch second | WORKSPACE_BUSY and existing lease visible; choose separately approved isolated root or wait. | NOT_RUN |
| AW-UX-T63 | AW-UI-13 | Persisted launch marker; crash before start observation | Restart and inspect recovery case | NeedsReconciliation, no auto retry; slot/budget/lease held until proof. | NOT_RUN |
| AW-UX-T64 | AW-UI-06 | Approval expires exactly at current trusted time | Try launch from preview | Expiry exclusive; blocked, fresh approval action, no grace. | NOT_RUN |

## 15. Traceability and design validation

The following matrices are generated from the screen catalogue. A reference indicates planned design coverage; it does not prove implementation or test execution. FR and WF titles are from authoritative upstream files. BR mapping is many-to-many, broad where a screen depends on a gate. Detailed test case coverage must be refined in TEST_PLAN.

### 15.1 FR → surfaces

| ID | Source title | UI surfaces |
|---|---|---|
| AW-FR-001 | Agent Profile | AW-UI-02, AW-UI-04 |
| AW-FR-002 | Role model | AW-UI-02, AW-UI-04 |
| AW-FR-003 | Provider capability registry | AW-UI-02 |
| AW-FR-004 | Assignment Board | AW-UI-01, AW-UI-02, AW-UI-04, AW-UI-15 |
| AW-FR-005 | Agent profile preferences | AW-UI-02, AW-UI-04 |
| AW-FR-006 | Mode configuration | AW-UI-03 |
| AW-FR-007 | Mode inheritance | AW-UI-03 |
| AW-FR-008 | Manual workflow | AW-UI-03, AW-UI-04, AW-UI-10, AW-UI-11 |
| AW-FR-009 | SemiAuto workflow | AW-UI-03, AW-UI-04, AW-UI-06 |
| AW-FR-010 | Mode switching | AW-UI-03, AW-UI-11, AW-UI-13 |
| AW-FR-011 | Unsupported mode handling | AW-UI-03, AW-UI-13 |
| AW-FR-012 | Mixed-mode portfolio | AW-UI-01, AW-UI-03, AW-UI-11 |
| AW-FR-013 | Stable assignment identity | AW-UI-04, AW-UI-09 |
| AW-FR-014 | Eligibility and next assignment | AW-UI-01, AW-UI-04, AW-UI-09, AW-UI-14 |
| AW-FR-015 | Assignment lifecycle | AW-UI-04, AW-UI-09 |
| AW-FR-016 | Role chain | AW-UI-04, AW-UI-09 |
| AW-FR-017 | Reassign and take over | AW-UI-02, AW-UI-04, AW-UI-09, AW-UI-11, AW-UI-15 |
| AW-FR-018 | Versioned task packet | AW-UI-05, AW-UI-14 |
| AW-FR-019 | Relevant context selection | AW-UI-05, AW-UI-14 |
| AW-FR-020 | Context preview and editing | AW-UI-05, AW-UI-14 |
| AW-FR-021 | Role-specific prompt template | AW-UI-05, AW-UI-14 |
| AW-FR-022 | Export / copy | AW-UI-05, AW-UI-14 |
| AW-FR-023 | Context size and freshness | AW-UI-05, AW-UI-14 |
| AW-FR-024 | Resume/handoff packet | AW-UI-04, AW-UI-05, AW-UI-09, AW-UI-10, AW-UI-11, AW-UI-14 |
| AW-FR-025 | Explicit approval | AW-UI-03, AW-UI-06, AW-UI-07 |
| AW-FR-026 | Approval preview | AW-UI-05, AW-UI-06 |
| AW-FR-027 | Approval policy types | AW-UI-06, AW-UI-07, AW-UI-12 |
| AW-FR-028 | Revalidation | AW-UI-03, AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-12, AW-UI-13 |
| AW-FR-029 | Revocation and expiry | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-11, AW-UI-13 |
| AW-FR-030 | Human acceptance boundary | AW-UI-06, AW-UI-09, AW-UI-10 |
| AW-FR-031 | Execution adapter | AW-UI-02, AW-UI-06, AW-UI-08 |
| AW-FR-032 | New session | AW-UI-06, AW-UI-07, AW-UI-08 |
| AW-FR-033 | Resume strategy | AW-UI-05, AW-UI-06, AW-UI-08, AW-UI-09 |
| AW-FR-034 | Run status and event collection | AW-UI-01, AW-UI-08, AW-UI-12, AW-UI-15 |
| AW-FR-035 | Pause/cancel and emergency stop | AW-UI-01, AW-UI-03, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-13 |
| AW-FR-036 | Crash/restart reconciliation | AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-13, AW-UI-15 |
| AW-FR-037 | Interactive provider requests | AW-UI-02, AW-UI-06, AW-UI-08 |
| AW-FR-038 | Runtime isolation from core | AW-UI-08, AW-UI-11, AW-UI-13, AW-UI-15 |
| AW-FR-039 | Durable queue | AW-UI-06, AW-UI-07, AW-UI-13 |
| AW-FR-040 | Single Task policy | AW-UI-06, AW-UI-07 |
| AW-FR-041 | Auto Prepare Next policy | AW-UI-04, AW-UI-06, AW-UI-07, AW-UI-09, AW-UI-14 |
| AW-FR-042 | Approved Task Queue policy | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-09 |
| AW-FR-043 | Stop conditions | AW-UI-01, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-09, AW-UI-12, AW-UI-13 |
| AW-FR-044 | Concurrency controls | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-FR-045 | Report association | AW-UI-05, AW-UI-08, AW-UI-09, AW-UI-10, AW-UI-11, AW-UI-15 |
| AW-FR-046 | Coding handoff | AW-UI-05, AW-UI-09, AW-UI-10 |
| AW-FR-047 | Review handoff | AW-UI-05, AW-UI-09, AW-UI-10 |
| AW-FR-048 | Test handoff | AW-UI-05, AW-UI-09, AW-UI-10 |
| AW-FR-049 | Rework cycle | AW-UI-04, AW-UI-05, AW-UI-07, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-FR-050 | Evidence aggregation and owner inbox | AW-UI-01, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-FR-051 | History and handoff navigation | AW-UI-08, AW-UI-09, AW-UI-10, AW-UI-15 |
| AW-FR-052 | PM suggestion boundary | AW-UI-04, AW-UI-05, AW-UI-14 |
| AW-FR-053 | PM report synthesis | AW-UI-05, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-FR-054 | Portfolio and Today integration | AW-UI-01, AW-UI-14 |
| AW-FR-055 | Resume integration | AW-UI-01, AW-UI-10, AW-UI-11, AW-UI-14 |
| AW-FR-056 | Progress and forecast continuity | AW-UI-01, AW-UI-10, AW-UI-14 |
| AW-FR-057 | Usage telemetry | AW-UI-01, AW-UI-06, AW-UI-08, AW-UI-12, AW-UI-15 |
| AW-FR-058 | Budget guard | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-12 |
| AW-FR-059 | Workspace isolation | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-FR-060 | Permission and secret protection | AW-UI-02, AW-UI-05, AW-UI-06, AW-UI-08, AW-UI-12, AW-UI-13, AW-UI-14 |
| AW-FR-061 | Local-only execution authority | AW-UI-02, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-13, AW-UI-15 |
| AW-FR-062 | Upgrade and backward compatibility | AW-UI-02, AW-UI-10, AW-UI-13, AW-UI-15 |
| AW-FR-063 | Audit and diagnostics | AW-UI-01, AW-UI-02, AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-10, AW-UI-12, AW-UI-13, AW-UI-14, AW-UI-15 |
| AW-FR-064 | Usage analytics | AW-UI-01, AW-UI-12, AW-UI-15 |
### 15.2 WF → surfaces

| ID | Source title | UI surfaces |
|---|---|---|
| AW-WF-01 | Upgrade và lần đầu mở Agent Workspace | AW-UI-02 |
| AW-WF-02 | Thiết lập provider và Agent Profile | AW-UI-02 |
| AW-WF-03 | Cấu hình mode, policy và session strategy | AW-UI-03 |
| AW-WF-04 | Morning Briefing và phân công đề xuất | AW-UI-01, AW-UI-04, AW-UI-14 |
| AW-WF-05 | Tạo assignment và chọn role chain | AW-UI-04 |
| AW-WF-06 | Tạo, kiểm tra và xuất Context Packet | AW-UI-05, AW-UI-14 |
| AW-WF-07 | Manual development từ đầu đến nghiệm thu | AW-UI-04, AW-UI-05, AW-UI-10, AW-UI-11 |
| AW-WF-08 | SemiAuto — Approve & Run một lượt | AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-08 |
| AW-WF-09 | Auto Prepare Next — chuẩn bị lượt tiếp | AW-UI-05, AW-UI-07, AW-UI-14 |
| AW-WF-10 | Approved Task Queue — role chain và nhiều task | AW-UI-06, AW-UI-07 |
| AW-WF-11 | New Session, Resume và rework session selection | AW-UI-05, AW-UI-06, AW-UI-08, AW-UI-09 |
| AW-WF-12 | Run monitor và yêu cầu quyền/input | AW-UI-06, AW-UI-08, AW-UI-15 |
| AW-WF-13 | Nhận Agent Report và kiểm tra artifact | AW-UI-05, AW-UI-08, AW-UI-09, AW-UI-10, AW-UI-15 |
| AW-WF-14 | Bàn giao Coding → Review → Test và Rework | AW-UI-04, AW-UI-05, AW-UI-07, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-WF-15 | Owner Acceptance và chuyển task tiếp theo | AW-UI-07, AW-UI-09, AW-UI-10 |
| AW-WF-16 | Chuyển SemiAuto → Manual và Human Takeover | AW-UI-03, AW-UI-04, AW-UI-05, AW-UI-09, AW-UI-11, AW-UI-13 |
| AW-WF-17 | Mixed-mode và chuyển giữa nhiều project | AW-UI-01, AW-UI-03, AW-UI-11, AW-UI-12 |
| AW-WF-18 | Pause Queue, Revoke và Emergency Stop | AW-UI-01, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-13 |
| AW-WF-19 | Crash, restart, sleep và launch uncertainty | AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-13, AW-UI-15 |
| AW-WF-20 | Budget, usage và resource limit | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-12, AW-UI-15 |
| AW-WF-21 | AI PM Assistant: đề xuất, tổng hợp và blocker | AW-UI-04, AW-UI-05, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-WF-22 | Resume Center và Daily/Weekly Review | AW-UI-01, AW-UI-10, AW-UI-11, AW-UI-12, AW-UI-14, AW-UI-15 |
| AW-WF-23 | Đổi máy, sync, backup và restore | AW-UI-03, AW-UI-10, AW-UI-13, AW-UI-15 |
| AW-WF-24 | Permission violation, context drift và Manual fallback | AW-UI-02, AW-UI-03, AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13, AW-UI-14, AW-UI-15 |

### 15.3 Non-functional requirements → UI verification topics

| NFR | Surface and planned checks |
|---|---|
| AW-NFR-01 | AW-UI-01/08 + Core Today; offline, idle/active measured separately, UI responsiveness |
| AW-NFR-02 | AW-UI-05 bounded local packet preview, p95 target and cancel |
| AW-NFR-03 | AW-UI-06/07/08/13 receipt, dedup and uncertain launch recovery |
| AW-NFR-04 | AW-UI-03/06/07/13 unauthorized dispatch negative cases |
| AW-NFR-05 | AW-UI-02/05/06/08/15 redaction, consent, bounded output, enforcement |
| AW-NFR-06 | AW-UI-02/10/13/15 V1 reports, migration and revision history |
| AW-NFR-07 | all surfaces; DPI, keyboard, screen reader, high contrast, vi localization |
| AW-NFR-08 | AW-UI-01/03/07/08/12/15 source, state and coverage |
| AW-NFR-09 | AW-UI-06/07/08/12/13 caps, resource bounds, unknown |
| AW-NFR-10 | AW-UI-01/13 + UI-19 upgrade/restore, core preserved |
| AW-NFR-11 | AW-UI-02/06/08/13 per-provider capability and Windows smoke |
| AW-NFR-12 | AW-UI-02/05/14/15 templates, fallback, diagnostics; no private GUI automation |

### 15.4 Product acceptance scenarios → UX tests

These are UI subsets of product scenarios, not replacements for runtime/business verification.

| Scenario | Source title | Planned UI checks |
|---|---|---|
| AW-AT-01 | Manual deep work | AW-UX-T17, AW-UX-T36, AW-UX-T38 |
| AW-AT-02 | SemiAuto dispatch | AW-UX-T08, AW-UX-T20, AW-UX-T28 |
| AW-AT-03 | Mode precedence | AW-UX-T07, AW-UX-T60 |
| AW-AT-04 | Hidden Auto | AW-UX-T09 |
| AW-AT-05 | Mixed work | AW-UX-T01, AW-UX-T58, AW-UX-T62 |
| AW-AT-06 | Switch to Manual mid-run | AW-UX-T10, AW-UX-T30, AW-UX-T40 |
| AW-AT-07 | Context stale | AW-UX-T16, AW-UX-T21 |
| AW-AT-08 | Scope permission escalation | AW-UX-T29 |
| AW-AT-09 | Role chain | AW-UX-T32, AW-UX-T38 |
| AW-AT-10 | Single Task | AW-UX-T23 |
| AW-AT-11 | Auto Prepare Next | AW-UX-T24, AW-UX-T25 |
| AW-AT-12 | Bounded queue | AW-UX-T22, AW-UX-T25, AW-UX-T26 |
| AW-AT-13 | Independent queue | AW-UX-T27, AW-UX-T61, AW-UX-T62 |
| AW-AT-14 | Rework | AW-UX-T33, AW-UX-T34, AW-UX-T39 |
| AW-AT-15 | Resume and fallback | AW-UX-T06, AW-UX-T35 |
| AW-AT-16 | Duplicate/invalid report | AW-UX-T37 |
| AW-AT-17 | Crash at launch boundary | AW-UX-T63, AW-UX-T02, AW-UX-T45 |
| AW-AT-18 | Emergency stop | AW-UX-T44, AW-UX-T55 |
| AW-AT-19 | Budget unavailable | AW-UX-T19, AW-UX-T43 |
| AW-AT-20 | Same mutable workspace | AW-UX-T62, AW-UX-T40 |
| AW-AT-21 | Cross-device/restore | AW-UX-T45, AW-UX-T46 |
| AW-AT-22 | Upgrade v1.0 | AW-UX-T56, AW-UX-T36 |
| AW-AT-23 | AI PM injection | AW-UX-T47 |
| AW-AT-24 | Provider offline | AW-UX-T04, AW-UX-T48, AW-UX-T53 |
| AW-AT-25 | Pinned evidence | AW-UX-T33, AW-UX-T39 |
| AW-AT-26 | Agent role archive | AW-UX-T05, AW-UX-T13 |
| AW-AT-27 | Usage and progress separation | AW-UX-T58, AW-UX-T38 |

### 15.5 Business rule coverage and test ownership

| Rule ID | UI surfaces |
|---|---|
| AW-BR-001 | AW-UI-01, AW-UI-04, AW-UI-10, AW-UI-15 |
| AW-BR-002 | AW-UI-01, AW-UI-04, AW-UI-10, AW-UI-15 |
| AW-BR-003 | AW-UI-01, AW-UI-04, AW-UI-10, AW-UI-14, AW-UI-15 |
| AW-BR-004 | AW-UI-01, AW-UI-04, AW-UI-10, AW-UI-14, AW-UI-15 |
| AW-BR-005 | AW-UI-01, AW-UI-04, AW-UI-10, AW-UI-13, AW-UI-14, AW-UI-15 |
| AW-BR-006 | AW-UI-01, AW-UI-08, AW-UI-13, AW-UI-15 |
| AW-BR-007 | AW-UI-01, AW-UI-02, AW-UI-03, AW-UI-08, AW-UI-13, AW-UI-15 |
| AW-BR-008 | AW-UI-01, AW-UI-02, AW-UI-03, AW-UI-13 |
| AW-BR-009 | AW-UI-03 |
| AW-BR-010 | AW-UI-03 |
| AW-BR-011 | AW-UI-03, AW-UI-11 |
| AW-BR-012 | AW-UI-03, AW-UI-11 |
| AW-BR-013 | AW-UI-03, AW-UI-11, AW-UI-13 |
| AW-BR-014 | AW-UI-03, AW-UI-11, AW-UI-13 |
| AW-BR-015 | AW-UI-02, AW-UI-03, AW-UI-04, AW-UI-11, AW-UI-13, AW-UI-15 |
| AW-BR-016 | AW-UI-02, AW-UI-04, AW-UI-09, AW-UI-15 |
| AW-BR-017 | AW-UI-02, AW-UI-04, AW-UI-09, AW-UI-15 |
| AW-BR-018 | AW-UI-02, AW-UI-04, AW-UI-09, AW-UI-15 |
| AW-BR-019 | AW-UI-01, AW-UI-04, AW-UI-14 |
| AW-BR-020 | AW-UI-01, AW-UI-04, AW-UI-14 |
| AW-BR-021 | AW-UI-01, AW-UI-04, AW-UI-14 |
| AW-BR-022 | AW-UI-01, AW-UI-04, AW-UI-14 |
| AW-BR-023 | AW-UI-05, AW-UI-06, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-BR-024 | AW-UI-05, AW-UI-06, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-BR-025 | AW-UI-05, AW-UI-06, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-BR-026 | AW-UI-05, AW-UI-06, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-BR-027 | AW-UI-05, AW-UI-06, AW-UI-09, AW-UI-10, AW-UI-14 |
| AW-BR-028 | AW-UI-02, AW-UI-03, AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-08 |
| AW-BR-029 | AW-UI-02, AW-UI-03, AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-08 |
| AW-BR-030 | AW-UI-02, AW-UI-03, AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-08 |
| AW-BR-031 | AW-UI-02, AW-UI-03, AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-08 |
| AW-BR-032 | AW-UI-03, AW-UI-04, AW-UI-06, AW-UI-07, AW-UI-09, AW-UI-14 |
| AW-BR-033 | AW-UI-03, AW-UI-04, AW-UI-06, AW-UI-07, AW-UI-09, AW-UI-14 |
| AW-BR-034 | AW-UI-03, AW-UI-04, AW-UI-06, AW-UI-07, AW-UI-09, AW-UI-14 |
| AW-BR-035 | AW-UI-03, AW-UI-04, AW-UI-06, AW-UI-07, AW-UI-09, AW-UI-14 |
| AW-BR-036 | AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-09, AW-UI-13, AW-UI-15 |
| AW-BR-037 | AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-09, AW-UI-13, AW-UI-15 |
| AW-BR-038 | AW-UI-02, AW-UI-05, AW-UI-06, AW-UI-08, AW-UI-09, AW-UI-11, AW-UI-13, AW-UI-15 |
| AW-BR-039 | AW-UI-01, AW-UI-08, AW-UI-09, AW-UI-11, AW-UI-13, AW-UI-15 |
| AW-BR-040 | AW-UI-01, AW-UI-08, AW-UI-09, AW-UI-11, AW-UI-13, AW-UI-15 |
| AW-BR-041 | AW-UI-02, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-BR-042 | AW-UI-02, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-BR-043 | AW-UI-02, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-BR-044 | AW-UI-02, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-BR-045 | AW-UI-02, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-BR-046 | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-12, AW-UI-15 |
| AW-BR-047 | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-12, AW-UI-15 |
| AW-BR-048 | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-12, AW-UI-15 |
| AW-BR-049 | AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-12, AW-UI-15 |
| AW-BR-050 | AW-UI-04, AW-UI-05, AW-UI-07, AW-UI-08, AW-UI-09, AW-UI-10, AW-UI-11, AW-UI-14, AW-UI-15 |
| AW-BR-051 | AW-UI-04, AW-UI-05, AW-UI-07, AW-UI-09, AW-UI-10, AW-UI-11, AW-UI-14, AW-UI-15 |
| AW-BR-052 | AW-UI-04, AW-UI-05, AW-UI-07, AW-UI-09, AW-UI-10, AW-UI-11, AW-UI-14, AW-UI-15 |
| AW-BR-053 | AW-UI-04, AW-UI-05, AW-UI-07, AW-UI-09, AW-UI-10, AW-UI-11, AW-UI-14, AW-UI-15 |
| AW-BR-054 | AW-UI-04, AW-UI-05, AW-UI-07, AW-UI-09, AW-UI-10, AW-UI-11, AW-UI-14, AW-UI-15 |
| AW-BR-055 | AW-UI-01, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-BR-056 | AW-UI-01, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-BR-057 | AW-UI-01, AW-UI-03, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-11, AW-UI-12, AW-UI-13 |
| AW-BR-058 | AW-UI-01, AW-UI-04, AW-UI-05, AW-UI-06, AW-UI-08, AW-UI-09, AW-UI-10, AW-UI-12, AW-UI-13, AW-UI-14 |
| AW-BR-059 | AW-UI-01, AW-UI-05, AW-UI-06, AW-UI-08, AW-UI-10, AW-UI-12, AW-UI-13, AW-UI-14 |
| AW-BR-060 | AW-UI-01, AW-UI-02, AW-UI-05, AW-UI-06, AW-UI-08, AW-UI-10, AW-UI-12, AW-UI-13, AW-UI-14, AW-UI-15 |
| AW-BR-061 | AW-UI-01, AW-UI-02, AW-UI-05, AW-UI-06, AW-UI-08, AW-UI-10, AW-UI-12, AW-UI-13, AW-UI-14, AW-UI-15 |

## 16. Proposed decisions, blockers and design DoD

- 15 logical surfaces (some reuse Core screens/drawers/modal), five primary nav entries. Reuse existing shell/resource system. This is a proposed UX organization, not a requirement to add 15 independent top-level pages.
- Proposed defaults inherited from BR: Manual, SingleTask, Recommended session, managed disabled until verified, one managed run pilot, one writer invariant, no auto rework/retry, max queue 20, required finite expiry/attempt/time bounds. Numeric defaults pending owner approval and technical spike. UI does not expose Auto. Do not create any v1.1 UI or database before v1.0 unless compatibility change explicitly approved.
- Open issues: actual provider capability/auth/permissions, process/session event and cancellation, hard cap enforcement, actual WPF DPI/a11y/performance, safe paths/artifact preview, clipboard/retention policy, exact localization wording. Integration Extension and Upgrade Plan will finalize contracts; Roadmap/Tasks/Test Plan allocate actual work. No provider benchmark, code, live session, Windows UI or UAT performed here.
- DoD design: all new screens/routes identified, all 64 FR/24 WF/61 BR/12 NFR/27 AT references mapped, all core screen touchpoints explicit, mode/approval/recovery boundaries consistent, no future Auto authority, sample wireframes and test catalogue present. Owner review still required; traceability validation is not behavioral test.

## Appendix A — Source integrity

SHA-256 of input documents used for design. This document is additive; originals not changed.

| Source | SHA-256 |
|---|---|
| v1.0/PRODUCT_REQUIREMENTS.md | `7729a20a0ed91a8798db3fd25f7f3c16797982d6882025c07e880e532fe4c9d2` |
| v1.0/USER_WORKFLOW.md | `2f537d05cdbd8057b275abede3f65ddff35b19147576e6e86a3c3ce4b04abdd7` |
| v1.0/BUSINESS_RULES.md | `92cab6609655e4bd106a9c5b7619a3a820bd6a5859e53e49cb8372ff1f056ed6` |
| v1.0/ERD_DETAIL.md | `b4c40ccaf6acfb392b717fe3a48a03f0bc317e17afd38a5246b8db84d6e987a2` |
| v1.0/SYSTEM_ARCHITECTURE.md | `0da2b1372776a69d9c1d5381aa94001b7a66b1b51209326883d62067cfa94a5a` |
| v1.0/UI_UX_DESIGN.md | `dda48dde7c3366256b3e8e47da9652165fe49b32bdf260f639de8f062bae0c62` |
| v1.0/INTEGRATION_SPEC.md | `972b0015652d0635dc6021cc247642932025ab5ccbf969c063f90147a05b2387` |
| v1.0/ROADMAP.md | `48377d5c0da01124a04a513279adf0f58decc965c8b3db400acecc4a4330165f` |
| v1.0/TASKS.md | `2d9d834c8f7742ccd0c0c0bfed9030e8dc91d33e55bac2948f071ebf668d61f5` |
| v1.0/TEST_PLAN.md | `e868e08e5be73c7e8afa2fab1546036822ee25e2a03bc857e714621c98eb3ba4` |
| shared/ARCHITECTURE_EVOLUTION.md | `a9b44f887585b96c1cc1d3318441dcde60d6d3c4852411cc7e1603997e9c7b11` |
| shared/PRODUCT_VISION.md | `74624c829255f82aa252ff4ee6e060c5aad2da5c0f288f29bdd00af59aa3d66e` |
| shared/VERSION_STRATEGY.md | `4dea8ecab2533b85a1e752b57d4ae07fb8584eab7ff5a534458551061440a224` |
| v1.1/PRODUCT_REQUIREMENTS_DELTA.md | `aaed325ee25d54bf917a91c8dbb75c16c31689585666616e1a185e10459c19e2` |
| v1.1/AGENT_WORKSPACE_SPEC.md | `92c21c8cab04e0417ad54a82441d10740c3ed01008b3881a3b7fcccf1da6a927` |
| v1.1/USER_WORKFLOW_DELTA.md | `b8bc784d77f7e8c2e6456e83de29173b12680f67c0453a90fbfb960c03438be7` |
| v1.1/BUSINESS_RULES_DELTA.md | `a85a44b4e8b86d079da426b54755f771bccc196462cdd62181ea002c0ff0a82a` |
| v1.1/ERD_EXTENSION.md | `572d719576d8cacfb4951144f0c8c126e933836f0359bf8148b79abdb12b73d8` |
| v1.1/ARCHITECTURE_EXTENSION.md | `2770c66fef72f4711937069e77dd82e293f12f5759c046e3250eb9ff1677236e` |
