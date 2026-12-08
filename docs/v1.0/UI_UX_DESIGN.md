# PROJECT OS — UI/UX Design Specification

- **Version:** 1.0 — Draft for owner review
- **Platform:** Windows 11 x64, WPF / MVVM, local-first
- **Audience:** Product Owner, UX/UI designer, Codex/Claude implementation agents, QA
- **Upstream:** `PRODUCT_REQUIREMENTS.md`, `USER_WORKFLOW.md`, `BUSINESS_RULES.md`, `ERD_DETAIL.md`, `SYSTEM_ARCHITECTURE.md`
- **Status:** interaction and visual specification, not implemented UI or validated usability results.

## 1. Product experience and scope

Project OS is an execution command center, not another generic task board. Its primary job is to restore orientation, show the cost of delaying work, and lead the owner to the next feasible action. It must be possible to use it for short reviews without spending more time managing the app than developing projects.

| Experience target | UX strategy | Measurement target (not benchmark) |
|---|---|---|
| See portfolio health | Single-screen summary, actionable risks, compact list | Understand active projects and top risk in ≤30 seconds |
| Choose next work | Ranked feasible action, reason, available minutes | Start an approved task in ≤3 interactions from Today |
| Resume after 2 weeks | Confirmed checkpoint + current changes + next action | Restore useful context in ≤3 minutes |
| Reduce ambiguity | Definition of Ready, actionable gaps, clarify timebox | ≥90% active tasks have a concrete next action |
| Avoid extra admin | Automatic Git facts, agent reports, quick checkpoint | Target ≤10 min/day administration excluding substantive planning |
| Keep owner in control | Draft → diff → approval, explicit source and revision | No invisible modification of approved plans or baseline |

### 1.1 Scope boundaries

All FR requirements remain in full product scope (M0–M6). No autonomous multi-agent orchestration, AI-owned priorities, mobile app, web dashboard, multi-user team management, keystroke monitoring, RAG/vector DB, advanced Gantt. Basic milestone timeline, What-if, session analytics, GitHub/GitLab adapters, AI proposals and Supabase sync remain included. Use Vietnamese by default with consistent English technical terms and an English-ready resource system. No claim of psychological diagnosis; the UX is based on owner-reported preference for concrete tasks and continuity.

### 1.2 UX decision hierarchy

1. Safety and data integrity: hard rules cannot be bypassed through buttons or shortcuts.
2. Next action and reasons: present a specific action, not merely a progress number.
3. Source, freshness, baseline and owner-approved state must remain visible.
4. Reduce navigation and data entry; progressive disclosure for advanced details.
5. Calm, compact desktop UI; reserve red for risks/errors, not visual decoration.

## 2. Information architecture and routes

Navigation groups: **Thực thi** (Today, Resume, Session), **Quản lý** (Overview, Projects, Roadmap, Tasks), **Đánh giá** (Analytics, Recovery, Reviews), **Hộp thư** (Inbox, Notifications), **Hệ thống** (AI, Settings). Default startup route is Overview/Briefing if no session is running; otherwise restore session summary and previous route without auto-starting work. User can opt to open Today at launch.

| Screen ID / route | Primary job | Default action | Release |
|---|---|---|---|
| UI-01 `/onboarding` | First launch, workspace, first project | Create/import | M0–M1 |
| UI-02 `/overview` | Portfolio + Morning Briefing | Review top action | M1, expand M3/M5 |
| UI-03 `/projects` | Filter/search all projects | New project | M1 |
| UI-04 `/projects/{projectId}` | Project detail, next action and source | Resume/review | M1–M4 |
| UI-05 `/roadmap?projectId` | Timeline + revision comparison | Edit draft plan | M1 |
| UI-06 `/tasks?projectId` | List/backlog, status, dependencies | Open task | M1 |
| UI-07 `/tasks/{taskId}` | Readiness, AC, evidence, next step | Start/clarify/unblock/review | M1–M2 |
| UI-08 `/today?date` | Draft/approved plan and capacity | Approve/start | M3 |
| UI-09 `/resume?projectId` | Confirmed context and current state | Resume or review | M2 |
| UI-10 `/session` | Current session, timer and checkpoint | Pause/stop | M2 |
| UI-11 `/analytics?range` | Progress and time allocation | Inspect variance | M1/M3–M5 |
| UI-12 `/recovery?milestoneId` | Forecast, options, What-if | Compare scenario | M5 (basic risk/replan M3) |
| UI-13 `/review?period&date` | Daily/weekly review | Confirm decisions | M3/M4 |
| UI-14 `/inbox?kind` | Agent reports, pending checkpoints, conflicts | Review item | M2/M4/M6 |
| UI-15 `/notifications` | Alert history and snoozed rules | Open target | M0/M3–M4 |
| UI-16 `/ai?targetId` | Structured proposal and PM Q&A | Preview context/send | M5 |
| UI-17 `/settings/{section}` | Preferences, rule versions, backup, integrations | Save validated draft | M0–M6 |
| UI-18 `/search?q` | Search local project/task/decision IDs | Open result | M1 |
| UI-19 `/recovery-mode` | Failed migration, crash, restore | Restore verified backup | M0–M6 |
| UI-20 `tray` | Quick actions without opening full app | Open/Today/Pause | M0–M3 |

Routes are typed (stable IDs, date and filter allowlist), never arbitrary command or local path. Route permissions depend on workspace and target existence. Deleted/missing targets open a safe fallback with breadcrumb. Back/forward retains search, selection and scroll when possible. Feature flags hide unreleased actions (not silently simulate them). UI-18 is a local entity search, not external or vector search.

```mermaid
flowchart TD
  Launch --> Onboarding{Workspace exists?}
  Onboarding -->|No| Setup[First launch / create workspace]
  Onboarding -->|Yes| Shell[Command Center]
  Setup --> Shell
  Shell --> Today[Today]
  Shell --> Portfolio[Projects]
  Shell --> Resume[Resume]
  Portfolio --> Detail[Project detail]
  Detail --> Roadmap[Roadmap / scope]
  Detail --> Tasks[Task detail]
  Today --> Tasks
  Resume --> Session[Work session]
  Tasks --> Session
  Session --> Checkpoint[Checkpoint / stop]
  Checkpoint --> Today
  Shell --> Recovery[Recovery / Analytics]
  Shell --> Inbox[Inbox / Notifications]
  Shell --> Review[Daily / weekly review]
  Shell --> Settings[Settings / AI]
```

## 3. Desktop shell and adaptive layout

Design direction: quiet, professional developer tool, neutral surfaces, indigo accent, thin separators, compact data tables, no oversized decorative hero, no dependence on illustrations. Persistent left navigation, top context bar, main workspace, optional right inspector. The default window is resizable, remembers valid last size/position per device and restores inside visible monitor bounds.

| Layout property | Proposed value in WPF DIPs |
|---|---|
| Reference design | 1440 × 900 available client area |
| Compact reference | 1024 × 640; check 1366×768 physical display at 125% scaling |
| Sidebar | 224 expanded / 56 collapsed |
| Header / status bar | 52 / 28 |
| Content outer padding | 24 normal / 12 compact |
| Inspector | 320–380; hide into overlay below 1280 width |
| Standard row / compact row | 44 / 36 (only non-touch dense views) |
| Content layout | Grid star sizing, no fixed absolute positions |

At ≥1280 DIPs display full nav and optional inspector if content ≥680; 960–1279 collapse nav and use drawer; below 960 single column + icon rail/menu. Minimum proposed logical window 680×460 subject to monitor work area, including 200% scaling; clamp to work area if smaller; use scroll, not clipped actions. At 200% on a small screen no mandatory two-column form; modal buttons stay accessible. Reflow KPI cards 4→2→1 and show task details in full page when necessary. Tables may scroll horizontally for optional columns, but ID/title/status/action remain available; user can select columns. Date/time display uses configured owner timezone, not storage format; show explicit timezone where cross-device or deadlines ambiguous.

```text
┌─────────────┬────────────────────────────────────────────────────────────┐
│ PROJECT OS  │ Workspace ▾   Search (Ctrl+K)    Session 00:42   Inbox  3  │
├─────────────┼────────────────────────────────────────────────────────────┤
│ OVERVIEW    │ Page title / breadcrumbs                contextual action │
│ Today       │ ┌─────────────────── Main workspace ──────────────────┐  │
│ Resume      │ │                                                      │  │
│ Session     │ │   Page content / table / timeline / form             │  │
│ Projects    │ │                                                      │  │
│ Roadmap     │ └──────────────────────────────────────────────────────┘  │
│ Tasks       │ Optional inspector: reason / next action / detail         │
│ Analytics   │ (drawer on compact windows)                               │
│ Recovery    │                                                           │
│ Reviews     │                                                           │
│ Inbox       │                                                           │
│ Settings    │                                                           │
├─────────────┴────────────────────────────────────────────────────────────┤
│ Local ready • Git last scan 09:04 • Cloud off • Data as of 09:05        │
└──────────────────────────────────────────────────────────────────────────┘
```

Status bar is not a promise that all sources are healthy: display local DB state, integration state independently, evaluation freshness, and a link to diagnostics. No account sign-in for local use. AI and Cloud off by default until opt-in.

## 4. Visual design system and WPF tokens

All values proposed and must be checked on actual Windows themes. Resource dictionaries: `Colors.Light.xaml`, `Colors.Dark.xaml`, `Typography.xaml`, `Spacing.xaml`, `Controls.xaml`, `Icons.xaml`; dynamic resources for theme switching; high contrast uses system brushes and visible outlines. No hardcoded hex in feature views.

| Semantic token | Light | Dark | Usage |
|---|---|---|---|
| WindowBackground | #F5F6FA | #111318 | Shell |
| Surface | #FFFFFF | #1B1E26 | Panels |
| SurfaceRaised | #EEF1F7 | #252A34 | Selected row, subpanel |
| TextPrimary | #182033 | #F0F3FA | Main text |
| TextSecondary | #526078 | #B0BCD0 | Supporting text |
| Border | #D6DCE7 | #414B5D | Decorative separator |
| ControlOutline | #7A8498 | #75839A | Input boundary / focus support |
| Accent | #4338CA | #A5B4FC | Selection, link, primary action |
| PrimaryButtonFill | #4338CA | #4338CA | White button label |
| FocusOutline | #4338CA | #A5B4FC | 2 DIP outline + offset |
| SuccessText | #166534 | #86EFAC | Done, On Track |
| WarningText | #92400E | #FCD34D | At Risk, stale |
| DangerText | #B91C1C | #FCA5A5 | Overdue, critical failure |
| InfoText | #075985 | #7DD3FC | Running, draft info |
| UnknownText | #526078 | #B0BCD0 | Missing data |
| ChartBaseline | #64748B | #A0AEC0 | Dashed stroke + label |
| ChartActual | #4338CA | #A5B4FC | Solid stroke + label |

Use foreground/background pairs, do not use a token as a foreground on an arbitrary tinted background. Target WCAG AA contrast (4.5:1 for normal text, 3:1 large text and essential non-text control boundaries); verify all actual states, focus, disabled and charts in test plan. Decorative separator not intended as sole boundary. Disabled actions provide adjacent explanation, not tooltip alone. No semantics encoded by color alone. Project accent color optional metadata, not health indicator.

Typography: Segoe UI / Segoe UI Variable if installed, fallback system font; Vietnamese diacritics must render. Page title 26/34, section title 18/26, card heading 15/22, body 14/20, compact metadata 12/18; avoid tiny text for meaningful status. Use tabular numerals where font supports; right-align numerical columns. Spacing 4, 8, 12, 16, 24, 32; radius 6 controls, 8 panels; avoid nested card borders. Icons 16–20, stroke style consistent; ship licensed local SVG/vector resources; not emoji as sole UI icon. Primary actions verbs (Bắt đầu, Duyệt, Lưu bản nháp), secondary neutral, destructive clearly identified. One dominant action per decision panel. Motion 100–180ms optional, respect reduced-motion/system animation preferences; no looping decorative animation or constant chart redraw.

## 5. Common interaction and state contracts

### 5.1 State matrix

| State | Presentation | Allowed action / behavior |
|---|---|---|
| Loading first query | Skeleton or progress text; preserve layout | Cancel if long operation |
| Refreshing | Existing snapshot remains + 'Đang cập nhật' | Safe navigation; reject stale mutations on commit |
| Empty first use | Explain why empty | Create/import or setup action |
| Empty filter | 'Không có kết quả phù hợp' | Clear filters, not create duplicates |
| Unknown | `—` + reason; no fake 0% | Add missing inputs or review |
| Not applicable | 'Không áp dụng' | Hide irrelevant action, retain explanation |
| Not eligible | Show exact reason and target | Clarify/unblock/review; no Start bypass |
| Stale | Last known value, as-of and stale flag | Refresh/compare; not claim latest |
| Partial | Coverage + missing inputs | Review, calculate only per BR |
| Pending approval | Distinct draft/candidate label | Compare, approve, reject |
| Conflict | Both versions and impacted fields | Resolve or defer; no silent overwrite |
| Offline | Core available, remote stale or disabled | Continue local; retry optional |
| Failure | Short localizable message + recovery | Retry/copy diagnostic ID, never secret dump |
| Read-only/safe mode | Persistent banner | Browse last safe data, restore/export if safe |

All lists preserve selection while refreshing where ID remains. Avoid focus jumps on timer ticks. Long task commands show pending status and prevent duplicate submission. A durable mutation shows success only after command commit; accepted command in progress does not imply Done. Validation errors inline, summary at top, first invalid control gets focus. Drafts may be saved incomplete where domain permits; don't conflate form validation with readiness. Undo only when supported by explicit revision/correction, not UI-only reversal. Destructive or irreversible actions require confirmation with target name and consequences; routine navigation does not.

### 5.2 Status language

| Dimension | Labels (Vietnamese / canonical) |
|---|---|
| Project lifecycle | Bản nháp Draft; Đang hoạt động Active; Tạm dừng Paused; Hoàn thành Completed; Lưu trữ Archived |
| Health | Đúng tiến độ On Track; Có rủi ro At Risk; Quá hạn Overdue; Bị chặn Blocked; Chưa đủ dữ liệu Unknown |
| Task | Backlog; Sẵn sàng Ready; Đang làm In Progress; Bị chặn Blocked; Chờ nghiệm thu In Review; Hoàn thành Done; Đã hủy Cancelled |
| Session | Running; Paused; Stopped; Interrupted |
| Checkpoint | Draft; Confirmed; Pending (freshness shown separately) |
| Daily Plan | Draft; Approved; Closed; old revisions read-only |
| Cloud | Disabled; Offline; Pending; Syncing; Synced; Conflict; Error |

Health and lifecycle always separate (e.g. Paused · Overdue). Health primary reason precedence comes from BR, secondary reasons remain visible. 'Needs Planning' is a data readiness issue, not a replacement for lifecycle. 'Pending Acceptance' is a derived condition, not an invented task status. Never infer Done from 100% progress, Git commit or AI report. Use stable canonical enums internally and localized resource keys in UI.

### 5.3 Reusable UI components

| Component | Inputs / behavior |
|---|---|
| ProjectHealthRow | lifecycle, health, reasons, actual/expected matched scope, active milestone, next action, last activity/review |
| ProgressPair | value nullable, coverage, current/baseline label, expected, signed gap pp, as-of; tooltip accessible via keyboard |
| PriorityBreakdown | factor value/weight/contribution, missing flags, coverage, rule version, override, reasons |
| NextActionCard | stable action ID/type (execute/clarify/unblock/review), target, duration, why, gate, start/open action |
| CapacityStrip | available, commitments, reserve, net, approved scheduled, unscheduled; values in minutes |
| DeadlineTriplet | original baseline, selected baseline if relevant, current due, forecast scenario/range + confidence |
| SourceBadge | source, revision, last checked; stale/conflict separate |
| DiffViewer | before/after typed fields, impacted IDs, reason, source, approval button only if validated |
| CheckpointEditor | done/remaining/decisions/blockers/next action/AC, refs, remaining minutes, draft state |
| EvidenceList | type, origin, source revision, result, freshness, validated link; evidence does not equal acceptance |
| RuleEditor | value constraints, help, draft/active version, preview effects, reset as revision |
| StateBanner | error/unknown/stale/offline/conflict, reason text, single recovery action |
| ConfirmDialog | target and consequence, optional reason, keyboard safe default; no automatic destructive Enter |
| TimelineList / TrendChart | read model, date range, textual summary/table fallback, dashed expected line and scope markers |

## 6. UI-01 Onboarding and project registration

Wizard steps (resumable, back retains inputs): Welcome → Workspace/location/timezone → Working calendar and buffer → Create/import first project → Review and confirm → Overview. Startup opt-in, no forced cloud/AI setup. Choose a directory explicitly; app must not scan full disks. First project can be standalone (manual title only) or linked. Use blank initial workday minutes until owner enters it; 0 is an explicit day off. Do not invent estimates or deadlines. Skip optional steps yields Needs Planning actions. Import file selection and preview are M4; before M4 manual setup available. When importing, show detected project IDs, matches, duplicates, missing fields, unrecognized text, ownership mode, and diff; user selects candidate rows and approves validated batch. No deletion by omitted row. Project created without repo is valid. On cancel no partial committed project unless owner selected save draft. Explain privacy before selecting source folders.

```text
Step 3/5 — Lịch làm việc
Timezone [Asia/Ho_Chi_Minh ▾]   Format [24h]
Thứ 2 [___ phút]   Thứ 3 [___ phút] ...
Buffer [15% ▾]    Commitment [Thêm khung giờ cố định]
[ ] Tự khởi động khi đăng nhập Windows
Cloud và AI: Tắt, có thể bật sau.
[Quay lại]                     [Lưu và tiếp tục] [Bỏ qua]
```

## 7. UI-02 Command Center / Morning Briefing

**Primary screen.** Answer within 30 seconds: what is overdue, which project needs attention, what is the next feasible action, what capacity is left. Show count Active, Paused/Draft/Completed/Archived via secondary detail, number of overdue projects/milestones with explicit unit, plan items done/total for approved plan (not task progress), active session and pending inbox. No duplicated alerts as independent counts without label. Header includes date, last evaluation and Refresh. On first open of day or catch-up, show briefing inline, not modal. If capacity unknown, main action set capacity. If approved plan exists, show next eligible item and stale reasons instead of replacing plan. If no eligible work, explain why. Use high-priority recovery action only if valid, not always highest project score.

```text
Thứ hai • 07/12/2026               Local data: 09:05     [Refresh]
┌ Active: 3 ───┐ ┌ Overdue: 1 ─┐ ┌ Plan: 1/4 ───┐ ┌ Inbox: 2 ──┐
│ 1 paused     │ │ milestones  │ │ items done   │ │ needs review│
└──────────────┘ └──────────────┘ └───────────────┘ └─────────────┘
NEXT ACTION                           TODAY — approved / 240m
E-commerce • Review T010 • 30m        09:00 Review T010    [Start]
Why: overdue + unclear context        09:30 Execute next eligible task
[Open resume] [Why first?]            Unscheduled: 60m  [Inspect]
PORTFOLIO                                 [Filter ▾] [All projects]
Project       Health / Lifecycle    Milestone        Act/Exp  Next action
E-commerce    Overdue / Active      Web Demo          25/100  Review T010
SHIKILIB      On Track / Active     M3                60/55   Validate data
Trading Bot   At Risk / Active      Demo Testing      40/50   Review tests
Unity         Unknown / Paused      Prototype          —/—     Review due
[Attention: scope changes / blockers / missing checkpoints]
```

All figures/IDs in wireframes are fictional, not actual repo state. Sorting: attention group by health then stable ranking; user can choose priority, due, recent activity, title. Keep lifecycle filter obvious; default active plus due review paused; total counts explicitly global. Priority details drawer explains hard-rule exclusions; clicking row opens project within two actions. Chart preview uses latest committed snapshot; no simulated curves. KPI click opens filtered list. Screen acceptance: top risk + reason and next action visible above fold at normal reference size; unknown and stale distinct; dashboard usable offline; Warm ≤2s target.

## 8. UI-03/04 Projects and Project Detail

### 8.1 Portfolio list

Columns: name/code, lifecycle, health, milestone, current actual/expected (same scope), deadline, priority/coverage, last meaningful activity, next review, next action. Optional columns: baseline gap, forecast, weekly allocation. Search title/code/tag, sort/filter lifecycle/health/due/needs planning. Saved view device-local unless settings sync policy permits. Multi-select may export or tag; do not bulk accept/archive without preview of consequences and explicit approval. New Project drawer: name required, description/goal, value 1–5 optional, tags, owner review date, allocation, source mode, repo link optional. Draft remains valid without schedule. Archive/restore/pause/resume and complete use distinct actions; pause asks reason and next review date, never erases deadline; completing requires goal/milestone validation.

### 8.2 Detail layout

Header: title, project code, lifecycle + health + reason count, last update, [Resume] [More]. Tabs: Overview, Roadmap, Tasks, Progress, Sessions, Git & Docs, History. Header keeps next action and deadline triplet compact. Overview shows goal, current milestone deliverable, progress pair, unresolved blockers, weekly allocation and actionable gaps. Roadmap/Tasks reuse UI-05/06; Progress reuse chart/summary; Sessions show tracked time vs corrections; Git & Docs show sources, local repo binding (per device), commit/branch/dirty status and docs links; History includes scope, acceptance, audit and checkpoint provenance. No credentials or raw secrets in detail. Paused project displays reason/date and [Review / Resume project] rather than coding start. Cross-project dependency navigation opens target and retains back route.

## 9. UI-05 Roadmap, timeline, scope and baseline revision

Simple milestone timeline: horizontal date lanes with start/current due and baseline marker, optional forecast marker (M5); zoom week/month/quarter, keyboard-selectable rows, list alternative. No advanced Gantt, resource dependencies on draggable bars, or automatic schedule mutation by drag. Unscheduled milestones appear in separate group. Display original B0, selected baseline, current revision; compare same scope before showing gap. Task membership and weight changes visible in diff. When adding scope, preview added/removed/split items, changed weights, estimate coverage, impact on current progress, unchanged original baseline. Rebaseline requires owner reason and explicit approval; original preserved. Forecast never edits deadline. Milestone detail lists deliverable, mandatory AC, required task/evidence, open blockers, owner acceptance. At 100% tasks but no acceptance display '100% task · Chờ nghiệm thu', offer review. Change date dialog warns about affected plans; creates revision and proposal only, never silently modifies approved Today.

```text
Roadmap / E-commerce         [Baseline B0 ▾] [Current C3] [Edit draft]
Milestone      Nov 16     Nov 30     Dec 07       Dec 21
Web Demo        [planned-----|B0]        |Current  ◇ Forecast
Backend MVP                    [planned-------------------]
Unscheduled: 1 milestone [Review]
Selected: Web Demo | B0 due 05/12 | current 15/12 | forecast 21/12
Scope: 600 → 1000 weight | Baseline actual 50% | Current actual 30%
[Compare revision] [Open task list] [Review milestone acceptance]
```

## 10. UI-06/07 Task list, task detail and clarity

Task list default grouped by milestone (backlog separate), expandable phase/task tree, no duplicate parent/child earned weight. Filter status, assignee not needed (single owner), readiness, blocked, estimate missing, source, overdue, dependency. Optional compact board by status; if provided it is alternate rendering of same source, drag/drop routes through same command gates; no status change by bypass. Prefer table for dense data. Columns code, title, status, readiness, estimate/remaining, due, dependencies, next action. Stable IDs not mutable display codes. Search across own project/workspace. Create/edit task form accepts incomplete draft. Parent/child progress from rules, not editable slider.

Task detail layout:
```text
T025 — Xây dựng hệ thống đặt hàng            Backlog | Needs clarification
Project > Milestone > Phase                  [Edit draft] [Clarify · 30m]
┌ Main ─────────────────────────────────┐ ┌ Readiness ─────────────────┐
│ Goal / scope / input / output         │ │ 2/7 · Chưa đủ điều kiện    │
│ Next action (specific verb + object)  │ │ [x] Goal                   │
│ Acceptance criteria + required flags  │ │ [ ] Scope                  │
│ Evidence links / test results          │ │ [ ] Input/output           │
│ Dependencies → project/task link       │ │ [ ] Dependency defined     │
│ Blockers, decisions, activity timeline │ │ [ ] AC                      │
│ Checkpoint / repo source               │ │ [x] Next action             │
│                                        │ │ [ ] Estimate                │
└────────────────────────────────────────┘ └─────────────────────────────┘
```

Checklist derived from actual valid fields, not freely ticking boxes to bypass gate. Dependency defined (known none or known dependencies) differs from dependency satisfied. Readiness score is informational; all required items and dependencies must pass for execution. Clarify or Unblock creates/reuses stable action linked to task and uses default 30m configurable timebox. AI proposal optional M5. Acceptance dialog shows checklist version, evidence validity, owner confirmation/reason, dependency status and impacted objects. Done requires application validation; if insufficient remains In Review with reason. Reopen displays impact on downstream tasks/milestone and confirmed progress before commit; no silent cascade completion. Cancel changes scope only through approved revision; cancelled is not Done.

| Task condition | Primary action | Secondary |
|---|---|---|
| Backlog with missing required info | Clarify | Edit draft |
| Ready + all gates | Start (if session/WIP/capacity policy allows) | Add to draft plan |
| In Progress | Resume | Save checkpoint / mark blocker |
| Blocked | Unblock / review | Open dependencies |
| In Review | Review acceptance | Add evidence / rework |
| Done | View acceptance | Reopen with reason |
| Cancelled | View history | Restore via approved policy if supported |
| Missing/stale source | Review source | Relink/refresh |

## 11. UI-08 Today — plan and execution queue

Today is a decision workspace, not a list of every task. Date selection, plan status and revision, daily capacity editor, time block list, unscheduled queue, pinned items, next action, actual minutes and plan item status. Show current date/timezone. Draft generated from committed snapshot; user can adjust duration, order, pin or move to another date with reason where needed. Approved plan read-only until explicit revise; completed/pinned items protected by rules. Replan proposal compares old vs new; no auto overwrite after Git/AI change. Execution revalidates dependency/readiness/WIP at Start; stale candidate opens review. Manual override can affect ranking but not hard gates.

```text
Today | Monday 07 Dec | Approved v2     [Revise plan] [Daily review]
Available 480m – commitments 60m – buffer 63m = net 357m
Scheduled 330m | Free 27m | Unscheduled 120m
09:00  Review checkpoint / E-commerce  30m [Done]
09:30  Execute eligible Txxx            90m [Start]   [Why?]
11:00  Break / commitment              60m [Fixed]
13:00  Trading Bot / Review results    45m [Pinned]
...   Unscheduled: item A — no capacity; item B — dependency not met
```

Timeblocks respect configured local work windows, commitments, buffer and min/max rules; a timebox is not completion estimate. Show unscheduled reasons (`NO_CAPACITY`, `WIP_LIMIT`, `LOW_COVERAGE`, etc. from mapped engine reason, do not invent numeric output). When missing capacity, allow editing only or draft without feasible schedule; zero capacity valid, no coding proposed. Plan item status distinct from task status; finishing a timeblock doesn't mark task Done. Carry-over points to same task/action ID. Plan revision and forecast may change when owner approves revised allocation; what-if previews remain isolated. Keyboard reorder via move up/down, not drag only.

## 12. UI-09 Resume Center and UI-10 Session

Resume list sorted by recent interrupted/pending context and priority; filters project/date. Card displays last confirmed checkpoint, latest pending report separately, work item state, current Git facts, changes since checkpoint, blocker, exact next action, remaining effort and AC, last activity and source freshness. Buttons: [Review differences] [Open repo] [Open IDE] [Open docs] [Start/Resume] (eligible only), [Create checkpoint]. If no context show known facts only and offer capture/clarify. Stale if BR criteria met (7 days default or changed revision/branch/source). Never replace confirmed checkpoint with newer pending report. Resume is a read context operation, not automatic branch checkout or coding execution.

```text
Resume / E-commerce       T010 / In Progress        Context: stale
Last confirmed checkpoint: 03/12, 18:10
Done: database configuration  | Remaining: verify migration
Decision: use versioned migrations | Blocker: test DB unclear
Next action: verify migration on empty database (45m estimate)
Evidence expected: integration test result + migration log
Git now: branch differs from checkpoint • last scan 09:04
[Compare] [Open IDE] [Open docs] [Review and resume]
Pending agent report (not confirmed) [Review in Inbox]
```

Session mini panel and full view show elapsed **active** time, task/project, state, current segment, planned duration, pause/stop, checkpoint. Timer uses session read model and UI display interpolation; heartbeat persisted by worker, not by UI timer; no busy redraw of full dashboard. Pause vs Stop explicit; pause reasons optional where policy permits. Switch task/project opens checkpoint modal: save confirmed if valid, save pending if incomplete/in a hurry, cancel switch. Then finish/pause old session through application and validate start new one, with failure recovery state; never show two running on device. Sleep/lock/restart/crash: interrupted state + last heartbeat, suggested stop time and explicit correction, no credit for downtime. Manual correction preview old/new minutes and reason, handle overlap conflict. No tracking keyboard or screen content. Close window hides to tray; running session persists if configured. Exit/shutdown follows architecture and session recovery policy.

### 12.1 Quick checkpoint form

Fields: Done, Remaining, Blockers, Decisions, Next action (concrete), expected result/AC, estimated remaining minutes, auto Git metadata/refs (read-only facts), source. Prefill confirmed facts and safe last draft; mark auto vs manual. Confirmed requires next action/context gate; incomplete save Pending; discard requires explicit confirmation if edited. Draft saves locally with state and revision. Display potential secrets warning before export/sync; do not present raw tokens. Target interaction ≤60s for simple update, measured later.

## 13. UI-11 Analytics and UI-12 Recovery Center

Analytics sections: Progress (actual/expected series, baseline/current toggles, scope revision markers, coverage gaps as gaps not zero), Time allocation (planned vs tracked per project, rolling 7 days vs chosen review week explicitly distinguished), Session trends, Health history, Forecast (M5), Data quality. Date range, project scope, unit labels and data-as-of, table/export alternative. Percent progress uses weighted leaf rules, not hours logged; actual time derived from confirmed segments/corrections, no inferred hours from commits. Show original vs current baseline separate; don't join incompatible denominators as same line. No interpolation when data unavailable. Focus Guard highlights threshold and observed sample, both minutes and percentage point difference. Chart interactions keyboard and text summary; respect 200% scaling.

Recovery screen: select at-risk/overdue milestone, show B0/selected/current/forecast, gap, blockers, estimate coverage, dependency graph list, allocation constraints, proposed action. What-if sandbox compares scenarios (reduce scope, allocate more time, change due, unblock/reorder) across projects with inputs, remaining work, proposed finish dates or Unknown, displaced hours, impacted milestones, confidence/assumptions. Base snapshot revision fixed; stale scenario must recalculate before apply. Owner approves specific diff, not generic AI advice. Baseline preserved. Forecast cases optimistic/expected/conservative labeled scenarios, not probability/guarantee. Forecast unknown shows missing reasons and actions.

```text
Recovery / Web Demo           Overdue · blocker exists
Original 05/12 | Current 15/12 | Forecast 21/12 (illustration)
Remaining effort: 25h     Approved allocation: 4h/day    Coverage: 100%
Scenario                Finish      E-commerce       Other impact
Current                 21/12       —                —
Move 10h from SHIKILIB  [computed]  +10h             -10h SHIKILIB
Reduce non-demo scope   [computed]  scope diff       acceptance review
[Select scenario] [Preview changes] [Approve revision] [Discard]
```

## 14. UI-13 Daily and Weekly Reviews

Daily Review includes approved plan revision, planned vs actual minutes, completed items vs task acceptance, unfinished items, blockers, pending checkpoints, corrections and next-day proposed plan. Show carry-over choices per original ID (carry, defer, drop from plan, clarify), no task duplication. Confirm review persists decisions; partial draft allowed; old days catch-up via selected date. Weekly Review: health/deadline, scope changes, allocation planned/actual, overdue, stale projects, goals next week, pause/resume and review dates, forecast confidence if available. Separate review ISO/configured week boundary from rolling Focus Guard window. Decisions produce preview before applying plan/rule changes; owner can save review without accepting all suggestions. Missing review prompts once according to policy, not modal on every launch.

## 15. UI-14 Inbox and UI-15 Notifications

Inbox is a unified decision queue for Pending Checkpoint, Agent Report, import/writeback candidate, stale proposal, Sync Conflict, session overlap, recovery suggestion requiring approval (release dependent). Row: type, project/task, received/source time, revision, severity, status, short reason. Filters unread/pending/resolved/quarantined, source, project, date. Right detail shows validated structured data, redacted raw preview (if safe), before/after, source refs, validation errors, impacted objects, actions. Duplicate same report ID/hash marks existing item, no duplicate; same ID different content -> conflict. Invalid reports quarantine and show reason, no execute. For stale report allow refresh/compare/reject; apply only valid approved changes. No bulk Done or blind approve all. Pending vs confirmed checkpoint diff remains visible.

Notification Center: title, severity, cause, target, created/last emitted, suppression reason, snoozed until, source, action. Distinguish read, dismissed, resolved and snoozed. Snooze presets 1h/tomorrow/custom proposed, within policy; dismiss notification does not resolve underlying blocker. Quiet hours, cooldown 24h and severity escalation follow rules; after sleep/restart group catch-up by project. In-app notification remains even if OS toast blocked. Tray count is unresolved actionable notification/inbox counts separately, no duplicate count. Links typed and validated. Default toast text hides private task details on lock screen unless opt-in; OS may restrict display.

## 16. UI-16 AI Assistant

Assistant can answer portfolio questions, clarify task, propose breakdown/AC/estimate, summarize checkpoint/review, explain reasons, compare recovery scenarios. Input context is explicit and bounded: select target, sources, date range, preview redacted payload summary, provider/model/budget info, then Send. No automatic API calls in core. Never include credentials, raw secrets, or files outside approved roots. AI-generated estimates visibly proposed; no fabricated facts. Response sections: facts with source refs/as-of, assumptions, missing inputs, suggestions, structured diff. Buttons copy draft, save proposal, compare, reject; actual mutation through owner approval and application command gate. Cancel stops waiting/requests if supported, warn cost may still be incurred. Timeout/quota/offline fallback manual. Chat history optional within retention; not source of truth. No terminal execution, autonomous agent orchestration, or AI-owned priority. Settings test connection user-triggered only, show redacted error and actual usage if available (not fake cost).

## 17. UI-17 Settings, integrations, security, backup and sync

| Section | Controls / key interaction |
|---|---|
| General | Language, theme (system/light/dark), density, startup opt-in, close-to-tray, hotkey collision fallback |
| Calendar | Timezone, working minutes/windows, fixed commitments, holidays, buffer percent OR minutes, allocation, validate overlap |
| Rules | Active version, draft weights 30/25/20/15/10, total=100, coverage 70%, WIP, timeboxes, thresholds, preview, activate new version |
| Notifications | Quiet hours, cooldown, review schedule, per-type toggles, test toast, show suppression |
| Git & Sources | Add/link/relink repo, local path per device, source ownership, mapping, last scan, refresh, read-only remote adapter, token via protected storage |
| Agent integration | Manifest/report paths, schema versions, import preview, quarantine, copy instructions; no execution of report content |
| AI | Provider/model, budget, timeout, consent, protected token, manual test, disable |
| Cloud | Enable optional sign-in, device list, status/pending/conflict/last sync, retry, disconnect (retain local), revoke separate |
| Backup / export | Last verified backup, location, retention, create, export redacted JSON/Markdown, restore preview and validation |
| Privacy | Data sent by each adapter, log retention, optional export fields, remove credentials; no keyboard surveillance |
| Diagnostics | App/schema version, health, redacted logs, command/evaluation status, copy safe diagnostic info |

All settings validation from BR registry, not independently copied into UI code. Invalid draft never activates. Reset creates new rule revision after confirmation. Per-device UI state/hotkey/repo path kept local; shared business settings sync according to data ownership. Git remote errors show status without disabling local project. Relink preview confirms repo identity before attaching; mismatch not silently accepted. Source writeback preview includes expected source revision, changed files and conflict; no auto commit/push/delete. Protected credential field masked, no existing secret in view model logs; allow replace/remove. Cloud onboarding previews dataset and owner account, first sync choices, pending local changes. Cloud conflict screen: base/local/remote fields + timestamps/revisions, choose local/remote/validated merge, preview effect, confirm; unresolved dependency or stale revision blocks apply. Offline session overlap resolution prevents double-counted aggregate time; show corrected duration and audit reason. Disconnect doesn't delete local data; account revoke separate explicit operation. Backup restore validates candidate on temp DB and displays schema version/date/size/checksum status; confirm pre-restore backup, restore failure retains previous DB and safe mode. Never restore over live database from UI file-copy.

## 18. UI-18 Search, UI-19 Recovery Mode, UI-20 System Tray

Search palette `Ctrl+K` proposed: local project/task/milestone IDs, title/tag, recent confirmed checkpoint and decisions within permitted workspace. Results grouped by type, keyboard arrows/Enter, Escape dismiss, debounce and paging. No arbitrary commands or shell. Recovery Mode full screen minimal controls: issue description, last known good backup, open read-only if safe, restore verified backup, export safe diagnostic, exit. If migration failure, no normal writes. Tray: Open Command Center, Today, Resume last project, Current Session, Pause/Resume session, Quick Checkpoint, Notification Center, Pause Alerts/Snooze, Refresh Projects, Settings, Exit. Actions enable by same app command gates; no silent start/accept from toast. Hotkey `Ctrl+Shift+P` configurable default; if conflict, inform and use tray fallback; no key monitoring. Single instance focus existing window. On startup minimized only if owner opted in; no admin required for normal usage. Exit with running session offers save checkpoint/stop or cancel, shutdown uses recovery-safe path. Notifications cannot run while app exited/machine off; catch-up next launch.

## 19. Keyboard, accessibility and localization

| Shortcut proposal | Scope |
|---|---|
| Ctrl+Shift+P | Global show/hide only if registered; configurable |
| Ctrl+K | In-app local search |
| Ctrl+1 / Ctrl+2 / Ctrl+3 | Overview / Today / Resume when released |
| Ctrl+S | Save current editable draft, never acceptance approval |
| F5 | Refresh current read model, preserve draft |
| Esc | Close drawer/dialog or cancel navigation; no discard without prompt |
| Tab / Shift+Tab | Logical focus order |
| Enter / Space | Activate focused safe control; destructive requires explicit confirmation |

Avoid overriding text-edit shortcuts. Labels and automation names for all interactive controls, associated validation message and required state, focus restored to invoker on modal close, keyboard reachability for tables/timeline/menus, focus visible in both themes. Screen-reader announcement for command completion or relevant errors; not every heartbeat. Text status/icon plus color. UI never exposes raw enum/error only; localization mapping with fallback to safe code and message. Vietnamese wrap, diacritics, long title truncation with accessible full text. Date local dd/MM/yyyy, time 24h; timezone visible on deadline, report and sync comparisons. Numbers locale-aware, decimal precision display only (rules use exact internal values). Test at 100/125/150/200% DPI, multiple monitors, high contrast, keyboard-only, long labels, no mouse. Use platform automation properties and virtualized WPF items where applicable, verify virtualization with grouping. Test actual layout; targets here not certification.

## 20. UI–Application integration contract

Presentation never queries EF directly or computes business scores. Immutable read DTOs from Application, commands typed, command result includes committed revision / structured error. Proposed screen-specific query names below are illustrative contracts for implementation, reconcile with architecture names rather than duplicate handlers. `as_of`, `input_revision`, `rule_version`, `coverage`, `confidence`, `reasons`, `source_refs`, `assumptions` from engine output displayed where relevant. ViewModel tracks navigation cancellation and generation ID; late response cannot replace newer screen or draft. UI thread dispatch only final read model; timer/worker processing off UI thread. Commands queue mutation; cancellation after commit cannot roll back already committed data. Use error code → localized user message; diagnostic ID separate. Do not bind tracked EF entity, share mutable entity across screens or pass untrusted file paths as executable strings.

| Screen | Read model/query | Command intent (names illustrative) |
|---|---|---|
| Overview/Projects | GetPortfolio, GetBriefing, GetPriorityRanking | CreateProject, ChangeLifecycle, RefreshRequested |
| Detail/Roadmap | GetProject, GetPlanRevisions, GetProgress | ProposeScopeRevision, ApproveRevision, AcceptMilestone |
| Tasks | GetTaskDetail, GetReadiness, GetDependencies | SaveTaskDraft, CreateClarification, StartTask, AcceptTask, ReopenTask |
| Today | GetTodayPlan, GetCapacity, GetCandidates | GeneratePlanDraft, PinItem, ApproveDailyPlan, ReviseDailyPlan |
| Resume/Session | GetResumeContext, GetCurrentSession | StartSession, PauseSession, StopSession, SaveCheckpoint, ConfirmCheckpoint |
| Analytics/Recovery | GetProgressHistory, GetAllocation, GetForecast | CreateRecoveryScenario, ApproveRecoveryRevision |
| Reviews | GetReviewSummary | SaveReviewDraft, ConfirmReview, ProposeCarryOver |
| Inbox | GetInbox, GetProposalDiff | ApproveProposal, RejectProposal, ResolveConflict |
| Notifications | GetNotifications | SnoozeAlert, DismissAlert, MarkRead |
| AI | GetContextPreview, GetAiRequest | RequestAiProposal, CancelAiRequest, SaveProposal |
| Settings | GetSettings, GetIntegrationHealth | SaveSettings, ActivateRuleVersion, RelinkRepo, EnableSync, RestoreBackup |

### 20.1 Mutation and stale-data flow
```mermaid
sequenceDiagram
  participant V as ViewModel
  participant A as Application
  participant D as Domain / DB
  V->>A: Command + expected revision + idempotency key
  A->>D: Validate gates and revision
  alt Valid
    D-->>A: Committed result
    A-->>V: Success + revision
    V->>A: Refresh read model
  else Stale or invalid
    D-->>A: Structured reasons
    A-->>V: Conflict / NotEligible
    V->>V: Preserve draft and show compare / recovery
  end
```

## 21. UI acceptance test catalogue (design, not run)

| ID | Scenario | Expected UX |
|---|---|---|
| UX-T01 | First launch offline | Local workspace works without account; optional setup skipped |
| UX-T02 | Project lacks estimate | Unknown progress/coverage per rule; actionable missing inputs |
| UX-T03 | Active + Overdue, Paused + Overdue | Separate lifecycle and health; no misleading healthy state |
| UX-T04 | Open top risk in dashboard | ≤2 interactions to project detail and reason |
| UX-T05 | No daily capacity configured | No fake 8h; configure/review action |
| UX-T06 | Explicit zero capacity | No execution auto-plan; unscheduled reason |
| UX-T07 | Task missing scope/AC | Clarify visible; coding start unavailable |
| UX-T08 | Dependency incomplete | Unblock/review, link target; priority cannot bypass |
| UX-T09 | 100% tasks without milestone acceptance | Pending Acceptance and review action |
| UX-T10 | Add scope 600→1000, earned 300 | B0 50%, current 30%, diff shown; no rewrite |
| UX-T11 | Git commit observed | Git activity changes, task remains unaccepted |
| UX-T12 | Approved plan and changed priority | Proposal indicator, approved plan unchanged |
| UX-T13 | Replan with pinned/completed item | Protected items remain; conflict if impossible |
| UX-T14 | Resume after 14 days | Context stale, confirmed vs pending report, review action |
| UX-T15 | Switch project without completed checkpoint | Save Pending permitted; old session handled safely |
| UX-T16 | Sleep/crash during session | Interrupted/pause, no downtime credited; correction review |
| UX-T17 | Agent duplicate / invalid / conflicting report | Dedup/quarantine/conflict respectively, no silent mutation |
| UX-T18 | Source moved | Relink action; project and history intact |
| UX-T19 | What-if scenario stale | Recalculate/compare before approval |
| UX-T20 | AI quota/offline | Manual fallback; core works |
| UX-T21 | Cloud conflicting deadline | Base/local/remote diff, owner choice, B0 preserved |
| UX-T22 | Restore invalid backup | Safe error, old DB retained |
| UX-T23 | Close to tray then Exit | Close keeps workers; Exit actually stops |
| UX-T24 | Hotkey collision | Non-blocking warning and tray fallback |
| UX-T25 | Quiet hours and missed alerts | In-app history and grouped catch-up, no flood |
| UX-T26 | Change filters then slow response returns | No stale result overwrite; selection preserved where possible |
| UX-T27 | Keyboard-only entire Today flow | Navigate, approve, start, pause, checkpoint without mouse |
| UX-T28 | DPI 100–200%, compact monitor | No inaccessible modal button or cut-off required text |
| UX-T29 | Dark/light/high contrast | Status independent of color; focus visible |
| UX-T30 | Screen reader / chart | Descriptive labels, table summary, no heartbeat spam |
| UX-T31 | Long Vietnamese title / invalid form | Wrap/full label, inline error, focus first invalid |
| UX-T32 | 20 projects / 10k tasks | Paging/virtualization, measured open targets not assumed |
| UX-T33 | Pending writeback + conflict | Preview and compare, not false success |
| UX-T34 | Credential input / diagnostics | No secret echo in logs, export, notifications |
| UX-T35 | Two devices overlapping sessions | Flag overlap, corrected aggregate avoids double count |
| UX-T36 | Owner changes rule weights invalid total | Save draft allowed if policy; activation blocked |
| UX-T37 | Archived project deep link | Valid history/read-only view or safe missing target |
| UX-T38 | No forecast data | Unknown with missing capacity/estimate; no invented date |
| UX-T39 | Catch-up daily review | Carry-over preserves original task ID |
| UX-T40 | Plan block finished, task not accepted | Plan completion and task status distinct |

## 22. Delivery and screen readiness gates

| Milestone | Required UX slice | Owner acceptance |
|---|---|---|
| M0 | Shell, tray, startup, settings, diagnostics, safe mode, backup | Launch/hide/exit/restart, theme, recover backup |
| M1 | Portfolio, dashboard, project/task/roadmap, readiness basics, progress, search | Create actual Project OS as project, set baseline, inspect progress; usable without Git |
| M2 | Session, checkpoint, resume, clarify/unblock, basic inbox | Dogfood daily, switch projects, resume after interruption |
| M3 | Briefing, priority, today, capacity, daily review, notifications, basic recovery/replan | Owner sees why next task, approved plan protected |
| M4 | Git/docs, manifest import, agent inbox, allocation analytics, weekly review, Focus Guard | Real repo report/commit review without duplicate updates |
| M5 | Forecast, what-if, Recovery Center, AI assistant | Approve or reject scenario and structured AI suggestion |
| M6 | Cloud setup, sync status/conflict, multi-device, full accessibility/performance/installer | PC–laptop sync offline/conflict, restore, release acceptance |

No requirement removed due to deferral. Only build controls for delivered capability; planned tabs may be hidden, never pretend feature is functional. At M1–M2 dogfood mandatory as intended PRD. Feature-level definition of done: connected query/command, states matrix, localized labels, keyboard/DPI, unit/integration/UI tests as appropriate, no secrets in output, traceability and reviewed screenshot.

## 23. Decisions and unresolved implementation details

- Proposed visual language, palette, layout breakpoints, shortcut defaults, notification privacy defaults and local search are design choices for owner review, not explicitly approved. Compact table/list first; optional board not a new domain feature and may be skipped if scope pressure.
- No external UI library mandated beyond architecture. Select chart and icon libraries in M0/M1 after license/compatibility/accessibility check; charts may be implemented with suitable WPF controls. No new backend solely for UI.
- Forecast and AI remain M5, cloud M6; UI placeholders not represented as live data. No fixed calendar deadlines for Project OS development here; Roadmap will set them using owner's capacity.
- Use actual domain rules from BUSINESS_RULES rather than hardcoding display examples; INTEGRATION_SPEC will define exact DTO/JSON wire contracts. Existing database design is unchanged.
- No actual WPF XAML implementation, user test, screen capture, Windows DPI test, contrast validation of every combination or performance benchmark has been performed in this design task. Wireframes are text-based and illustrative, not pixel-perfect Figma mockups.

## 24. Traceability matrix

| PRD IDs | Screen IDs | Workflows | Delivery |
|---|---|---|---|
| FR-001–006 | UI-01/02/03/04/17 | WF-01/02/03 | M1–M3 |
| FR-010–016 | UI-04/05/06/07 | WF-04/05/11/12 | M1–M2 |
| FR-020–025 | UI-02/04/05/11/12 | WF-06/12/19 | M1–M5 |
| FR-030–035 | UI-09/10/11/14/20 | WF-09/10/14/15 | M2–M4 |
| FR-040–045 | UI-02/08/13 | WF-06/07/08/17/18 | M3–M4 |
| FR-050–053 | UI-02/03/08/12/17 | WF-07/08/18/19 | M3–M5 |
| FR-060–065 | UI-01/04/07/14/17 | WF-02/13/14 | M4 |
| FR-070–073 | UI-02/15/17/20 | WF-15/16 | M0–M4 |
| FR-080–085 | UI-07/08/14/16/17 | WF-05/20 | M2–M5 |
| FR-090–094 | UI-14/17/19 | WF-21/22 | M0–M6 |

NFR-01/03/04/05/07/10: shell, lifecycle, diagnostics, backup, delivery gates (§3,17,18,21,22). NFR-02: virtualization and performance target (§3,7,20,21). NFR-06/08: privacy, protected credentials, safe path/command handling (§15–20). NFR-09: visual design and accessibility (§4,19). All WF-01–22 mapped through the UI catalogue. Rule families 040–165 map to readiness, progress, health, priority, capacity, forecast, session, context, guard, notifications, integration, AI and sync sections; BR owns thresholds and formulas.

## 25. Definition of Done — UI/UX design

- [x] All 56 FR and 22 WF covered at screen-family level.
- [x] Navigation, shell, design tokens, adaptive layout and localization specified.
- [x] Core screens and high-risk flows described with wireframes and interaction rules.
- [x] Unknown/stale/conflict/offline/pending/empty/loading/error states specified.
- [x] UI command gates preserve baseline, owner approval, dependency and acceptance rules.
- [x] Test catalogue and milestone delivery gates specified.
- [ ] Owner reviews visual decisions and screen priorities.
- [ ] WPF implementation, real visual review and usability/accessibility tests.

Next document: `INTEGRATION_SPEC.md` (manifest schemas, report protocol, Git ownership/writeback, AI context/proposal, sync protocol, retry, idempotency, examples and test vectors).
