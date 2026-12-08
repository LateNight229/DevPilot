# PROJECT OS — Development Roadmap

**Version:** 1.0 | **Status:** Draft for owner approval | **Planning date:** 07/12/2026 | **Owner:** Phạm Quốc Tiến

## 1. Mục tiêu và nguồn thiết kế

Roadmap chuyển thiết kế thành các mốc bàn giao, không thay thế PRD, Business Rules hoặc task specification. Đây là kế hoạch cho một developer có AI coding hỗ trợ, không phải tiến độ thực tế. Không tự thiết lập baseline calendar khi chưa biết giờ rảnh dành riêng cho Project OS. Tất cả M0–M6 thuộc full scope; M1/M2 là early usable releases, không phải lý do cắt P1/P2.

| Nguồn | Phạm vi áp dụng |
|---|---|
| PRODUCT_REQUIREMENTS.md | 56 FR, 10 NFR, 15 AT, KPI và exclusions |
| USER_WORKFLOW.md | 22 workflow, lifecycle và exception |
| BUSINESS_RULES.md | Hard rules, 64 BR test vectors, reason codes |
| ERD_DETAIL.md + ERD_REFERENCE_SQLITE.sql | 70-table reference, migration order, transaction |
| SYSTEM_ARCHITECTURE.md | .NET/WPF modular monolith, engine pipeline, single writer |
| UI_UX_DESIGN.md | 20 screen specs, 40 UX tests, staged UI |
| INTEGRATION_SPEC.md + PROJECT_OS_INTEGRATION_V1.zip | 9 schema, examples, 50 integration test cases, unresolved cloud contracts |

Quy tắc precedence: PRD giữ product scope; Business Rules giữ semantics; ERD giữ data constraints; Architecture giữ dependency/transaction; Integration Spec giữ wire contract (single manifest, UUID, status_proposal). Khi có mâu thuẫn không tự sửa: tạo decision record, owner duyệt, cập nhật tài liệu liên quan.

**Out of scope:** autonomous multi-agent orchestration, AI tự quyết ưu tiên, mobile, web dashboard, multi-user team, keystroke tracking, RAG/vector DB, advanced Gantt. Basic milestone timeline giữ lại. Không thêm backend riêng cho M0–M5; M6 chỉ cloud sync đã duyệt.

## 2. Planning assumptions và đơn vị đo

- 1 owner/dev, một luồng implementation chính; Codex/Claude có thể hỗ trợ code/test/review nhưng không được tính như nhiều nhân sự độc lập. Không trừ thời gian AI chạy nếu owner vẫn cần review.
- Giờ estimate = focused person-hours gồm đọc spec, code, test, review, sửa lỗi thông thường, tích hợp và docs cần thiết; không gồm các dự án khác, thời gian chờ bên ngoài, học công nghệ ngoài phạm vi, hoặc chi phí API/hosting.
- Low/base/high là ước lượng engineering chưa có velocity; không phải P10/P50/P90, SLA hay cam kết. M0 spike và M1 actual dùng để hiệu chỉnh M2–M6. 34–54h trước đây là prototype đơn giản, không còn dùng cho full scope.
- Capacity là số giờ net thực sự dành cho Project OS mỗi tuần, sau các công việc khác và daily buffer cá nhân. Planning contingency 20% của base dùng cho rework/unknowns cấp release, không phải daily buffer thứ hai. Không đưa contingency thành task Done để tăng tiến độ.
- Mốc bắt đầu `S` = ngày thực sự khởi động sau khi owner approve scope/capacity. Tất cả ngày/tuần minh họa tương đối; chưa có deadline gốc được chốt. Nếu có nghỉ lễ/chờ quyền cloud thì tính lại lịch, không tăng capacity tưởng tượng.
- Các work package có mã WP-Mx-yy; TASKS.md sẽ phân rã thành Txxx ổn định. Chúng không phải task đã hoàn thành và không được import như scope leaf cùng lúc với Txxx để tránh đếm hai lần.

## 3. Milestone portfolio và effort
| Milestone | Release | Low (h) | Base (h) | High (h) | Base lũy kế (h) | Gate |
|---|---|---:|---:|---:|---:|---|
| M0 — Foundation | 0.1-alpha | 12 | 18 | 28 | 18 | G-M0 |
| M1 — Portfolio Management | 0.2-alpha | 32 | 48 | 72 | 66 | G-M1 |
| M2 — Work Continuity | 0.3-dogfood | 20 | 32 | 48 | 98 | G-M2 |
| M3 — Personal PM | 0.4-beta | 28 | 44 | 68 | 142 | G-M3 |
| M4 — Developer Automation | 0.5-beta | 36 | 56 | 88 | 198 | G-M4 |
| M5 — Intelligent Project Assistant | 0.6-rc-local | 28 | 44 | 72 | 242 | G-M5 |
| M6 — Cloud Sync & Full Release | 1.0 | 44 | 68 | 108 | 310 | G-M6 |
| **Total** | **1.0** | **200** | **310** | **484** | **310** | Full release |

- Base 310h + 20% contingency 62h = **372h planning envelope**. High 484h là kịch bản scope hiện tại khó hơn, không cộng tiếp 62h vào high mặc định.
- M0–M1 = 66h base; M0–M2 = 98h base; M0–M3 = 142h base; M0–M4 = 198h base; M0–M5 = 242h base.
- M1 là first usable; M2 là bắt buộc dogfood; M3 daily execution; M4 developer automation; M5 local feature complete; M6 full scope.
- Không bắt buộc làm all 70 tables M0. Các schema bổ sung đúng thời điểm feature cần. Không dùng số bảng, commit hay số file để đo earned progress.

## 4. Roadmap dependency và critical chain

```mermaid
flowchart LR
  D[Design review and approval] --> M0[M0 Foundation]
  M0 --> M1[M1 Portfolio]
  M1 --> M2[M2 Continuity]
  M2 --> M3[M3 Personal PM]
  M3 --> M4[M4 Developer Automation]
  M3 --> M5[M5 Forecast and AI]
  M4 --> M5
  M4 --> M6[M6 Cloud and Full Release]
  M5 --> M6
  M6 --> R[1.0 release]
```

Đường bàn giao dự kiến là M0→M1→M2→M3→M4→M5→M6 vì chỉ một owner thực hiện. Forecast phụ thuộc dữ liệu M3, AI dùng context/evidence M2/M4; M4 và M5 có một phần phụ thuộc kỹ thuật khác nhau nhưng gate phát hành theo thứ tự. Không tuyên bố đây là CPM chính xác trước khi TASKS có dependency và estimate đủ chi tiết. Khi có task graph, tính forward/backward pass, earliest/latest times, float; sau đó resource-level theo lịch 1 owner; critical chain thực tế có thể đổi. Không xếp song song hai WP nếu cùng tiêu tốn một giờ làm của owner.

| Dependency kỹ thuật bắt buộc | Lý do |
|---|---|
| Foundation -> mọi mutation | SQLite, audit, transaction, backup trước dữ liệu thật |
| Work node/task + AC -> progress | Chỉ tính earned work đã nghiệm thu |
| Scope + schedule revision -> actual/expected gap | Cùng denominator, lịch sử bất biến |
| Manual readiness -> task start/acceptance | M1 có gate tối thiểu, M2 hoàn thiện UI |
| Session + checkpoint -> context & allocation | Không suy giờ làm từ Git |
| Calendar + readiness + priority -> planner | Hard eligibility và capacity trước scheduling |
| Manifest identity -> agent mapping -> writeback | Không sửa sai đối tượng, revision/hash check |
| Confirmed capacity + remaining effort -> forecast | Forecast Unknown khi thiếu dữ liệu |
| Forecast -> what-if -> owner approval | Không dùng proposal chưa duyệt tạo vòng lặp |
| Cloud command registry + auth/RLS -> push/pull -> conflict -> release | Không sync khi chưa kiểm tra quyền và invariant |

## 5. Chi tiết milestone, work packages và acceptance gates

Mỗi gate phải có evidence: build/commit SHA, version, test results, screenshot hoặc thao tác demo, migration/restore check nếu có thay đổi DB, known limitations, owner acceptance. Trạng thái gate: NotStarted / InProgress / Review / Failed / Accepted. Demo qua được nhưng invariant chưa đạt vẫn không Accepted. Mốc accepted phải được lưu như lịch sử; nếu regression, mở defect và đánh dấu release blocked, không xóa acceptance cũ.

### 5.1 M0 — Foundation

**Release:** 0.1-alpha | **Effort:** 12/18/28h low/base/high | **Prerequisite:** Design package approved; Windows dev/test setup.

**Outcome:** Host hoạt động offline, không cần Git/AI/cloud.

| WP | Deliverable | Base h | Acceptance evidence |
|---|---|---:|---|
| WP-M0-01 | Solution, dependency graph, CI, pinned SDK/packages | 4 | Build Windows x64; dependency architecture test; reproducible restore. |
| WP-M0-02 | WPF shell, tray, single instance, startup opt-in, hotkey | 5 | Close-to-tray vs Exit; second launch activates first; startup disabled by default. |
| WP-M0-03 | SQLite migration, single writer, settings, audit, diagnostics | 5 | Migrations and rollback, transaction receipts; no unresolved foreign keys. |
| WP-M0-04 | Backup/restore, safe mode, local onboarding & smoke | 4 | Restore on blank DB; invalid backup preserves current DB; offline first launch. |
| | **Total M0** | **18** | |

**Requirements:** FR-070 (core), FR-090 (backup core), FR-093 (settings core).

**Gate G-M0:** tất cả WP đã nghiệm thu, test liên quan đạt, không còn blocker bảo mật/toàn vẹn dữ liệu, demo outcome trên build thực. Reference tests: AT-15; UX-T01, T22–24, T34; INT-T45. Các test thuộc chức năng chưa có chỉ chạy ở milestone hoàn thiện chức năng; không ghi PASS cho phần chưa triển khai.

M0 timebox: nếu sau 18h vẫn chưa có host/tray + DB smoke, dừng mở rộng foundation, lập spike có lý do. Không thêm abstractions vô mục đích. Chọn WPF controls và package version tại M0, record ADR; kiểm tra Windows 11 x64 thật.

### 5.2 M1 — Portfolio Management

**Release:** 0.2-alpha | **Effort:** 32/48/72h low/base/high | **Prerequisite:** G-M0 Accepted.

**Outcome:** Bản đầu tiên quản lý được nhiều dự án thật, hoàn toàn thủ công.

| WP | Deliverable | Base h | Acceptance evidence |
|---|---|---:|---|
| WP-M1-01 | Project, goal, lifecycle, calendar/review/allocation metadata | 8 | CRUD, archive/restore, paused review; manual project creation and search. |
| WP-M1-02 | Milestone/phase/task, criteria, dependency, acceptance & manual readiness | 12 | Stable IDs; cross-project cycle detection; Done/accepted gate; minimal blocker/action and evidence. |
| WP-M1-03 | Baseline, scope revision, task leaf mapping & timeline | 10 | Immutable B0, revision diff; split/scope change keeps historical mapping. |
| WP-M1-04 | Actual/expected progress, basic health, snapshots and read projections | 9 | Weight and unknown handling; comparable denominators; overdue/pending acceptance. |
| WP-M1-05 | Dashboard, project/task/roadmap UI, search, portable import/export & demo | 9 | Three projects, baseline and next action; 2-click detail; tested export without secrets. |
| | **Total M1** | **48** | |

**Requirements:** FR-001–006 (006 partial), FR-010–016, FR-020–023, FR-090 (portable export/import).

**Gate G-M1:** tất cả WP đã nghiệm thu, test liên quan đạt, không còn blocker bảo mật/toàn vẹn dữ liệu, demo outcome trên build thực. Reference tests: AT-07 (manual), AT-12, AT-14; BR-T01–17, T53–54, T63; UX-T02–04, T07–10, T37. Các test thuộc chức năng chưa có chỉ chạy ở milestone hoàn thiện chức năng; không ghi PASS cho phần chưa triển khai.

M1 migration tạo minimal manual readiness, evidence và blocker cần thiết để nghiệm thu task; không chờ M2 mới bảo vệ invariant. Thiếu forecast/Git hiển thị NotImplemented/Unknown. G-M1 owner nhập Project OS + ít nhất 2 dự án đang có, không tự gán trạng thái E-commerce/SHIKILIB.

### 5.3 M2 — Work Continuity

**Release:** 0.3-dogfood | **Effort:** 20/32/48h low/base/high | **Prerequisite:** G-M1 Accepted.

**Outcome:** Bắt đầu dùng Project OS quản lý chính Project OS; Git metadata chưa có thì ghi rõ.

| WP | Deliverable | Base h | Acceptance evidence |
|---|---|---:|---|
| WP-M2-01 | Session lifecycle, segments, heartbeat, sleep/crash recovery | 9 | Start/pause/resume/stop, one primary session/device, no downtime inflation. |
| WP-M2-02 | Checkpoint revision, pending capture, resume context | 9 | Confirmed vs pending; next action; stale context warning; manual document links. |
| WP-M2-03 | Task Clarity, unblock action, readiness UI and basic inbox | 7 | Seven criteria, actionable clarification, dependency and owner approval. |
| WP-M2-04 | Switch project, session UX, tray actions, dogfood & integration tests | 7 | Switch safely, recover after restart, operate actual Project OS backlog and at least two other projects. |
| | **Total M2** | **32** | |

**Requirements:** FR-030–033 (032 manual/core), FR-080–081; FR-034/035 partial.

**Gate G-M2:** tất cả WP đã nghiệm thu, test liên quan đạt, không còn blocker bảo mật/toàn vẹn dữ liệu, demo outcome trên build thực. Reference tests: AT-02, AT-07, AT-09; BR-T15–18, T34–38, T61; UX-T14–16, T27, T40. Các test thuộc chức năng chưa có chỉ chạy ở milestone hoàn thiện chức năng; không ghi PASS cho phần chưa triển khai.

M2 dogfood gate: dùng app 3 ngày làm việc có thực (có thể xen kẽ M3 development sau technical gate nhưng chưa ký owner gate); tối thiểu 2 lần switch, 1 checkpoint pending, 1 restart/resume; đo thời gian resume và quản trị. Lịch quan sát có thể kéo dài thời gian calendar, không giả định cộng thêm giờ code. Từ đây checkpoint Project OS mỗi session; giữ backup export và TASKS.md mapping.

### 5.4 M3 — Personal PM

**Release:** 0.4-beta | **Effort:** 28/44/68h low/base/high | **Prerequisite:** G-M2 Accepted.

**Outcome:** App điều phối công việc mỗi ngày; bản beta cá nhân không cần agent.

| WP | Deliverable | Base h | Acceptance evidence |
|---|---|---:|---|
| WP-M3-01 | Calendar, commitments, net capacity, allocation and versioned rule settings | 9 | No double-count commitments, buffer, zero vs unknown, versioned settings. |
| WP-M3-02 | Priority Engine, hard eligibility, reasons, manual override | 9 | Coverage and ranking deterministic; no bypass; pin/manual rationale. |
| WP-M3-03 | Daily Planner, approval, replan, daily review and carry-over | 12 | Capacity bound, WIP, protected items, no duplicate carry-over. |
| WP-M3-04 | Briefing, notification engine, review due, basic recovery/replan | 9 | Gap/overdue/neglect/checkpoint alerts, quiet hours/cooldown, catch-up minimum; forecast unknown. |
| WP-M3-05 | Today/Reviews/Settings UX, audit, regression gate | 5 | Explain next action, approved plan immutable unless explicit revision; daily routine tested. |
| | **Total M3** | **44** | |

**Requirements:** FR-006 (allocation), FR-040–044, FR-050–052, FR-071, FR-025 (basic).

**Gate G-M3:** tất cả WP đã nghiệm thu, test liên quan đạt, không còn blocker bảo mật/toàn vẹn dữ liệu, demo outcome trên build thực. Reference tests: AT-01 (basic), AT-03–04, AT-08; BR-T19–29, T39, T42–43, T52, T55–56, T60, T62; UX-T05–06, T12–13, T25, T36, T39. Các test thuộc chức năng chưa có chỉ chạy ở milestone hoàn thiện chức năng; không ghi PASS cho phần chưa triển khai.

M3 basic recovery có review overdue, phương án thủ công và approve revision; chưa hiển thị forecast giả. FR-025 full tại M5. Focus Guard allocation nâng cao M4; M3 có inactivity/review and notification minimum. Settings rule weights versioned.

### 5.5 M4 — Developer Automation

**Release:** 0.5-beta | **Effort:** 36/56/88h low/base/high | **Prerequisite:** G-M3 Accepted.

**Outcome:** Giảm thao tác cập nhật thủ công; dùng thật trên ít nhất 2 repo được owner chọn.

| WP | Deliverable | Base h | Acceptance evidence |
|---|---|---:|---|
| WP-M4-01 | Git local reader, repo binding, task evidence, watcher/reconciliation | 11 | Read-only Git, paths, detached HEAD, stale/relink, bounded queue. |
| WP-M4-02 | Markdown import, manifest contract, stable identity and preview | 10 | No guessing missing fields, no implicit delete, source ownership per field. |
| WP-M4-03 | Task context export, Codex/Claude templates, report inbox and evidence | 12 | Schema+semantic validation, dedup/quarantine/conflict, user-approved fields. |
| WP-M4-04 | Source reconciliation, approved writeback, safe fallback | 9 | Hash/revision, crash recovery, no unsafe automatic overwrite; manual export supported. |
| WP-M4-05 | GitHub/GitLab read-only adapters and rate-limit handling | 7 | Mapping and pagination, auth failure, stale cache; no automatic push. |
| WP-M4-06 | Analytics, Focus Guard, weekly review, allocation and notification center | 7 | Reliable confirmed minutes, rolling window, review due, grouped alerts and starve warning. |
| | **Total M4** | **56** | |

**Requirements:** FR-032 (Git), FR-034–035, FR-045, FR-053, FR-060–065, FR-072–073.

**Gate G-M4:** tất cả WP đã nghiệm thu, test liên quan đạt, không còn blocker bảo mật/toàn vẹn dữ liệu, demo outcome trên build thực. Reference tests: AT-05–06, AT-08, AT-13, AT-11 (remote); BR-T18, T39–46, T57, T59, T64; INT-T01–28, T46, T49; UX-T11, T17–18, T33. Các test thuộc chức năng chưa có chỉ chạy ở milestone hoàn thiện chức năng; không ghi PASS cho phần chưa triển khai.

M4 test repo synthetic trước real repo. File contracts dùng pack v1. Một nguồn chính mỗi field. Source writeback fail-safe; không auto commit/push. G-M4 owner dùng report/preview trên 2 repo đã consent, ít nhất 1 duplicate replay và 1 conflict demo; không cần tài khoản cloud. Remote adapter mock tests + live read-only smoke với credentials riêng khi có.

### 5.6 M5 — Intelligent Project Assistant

**Release:** 0.6-rc-local | **Effort:** 28/44/72h low/base/high | **Prerequisite:** G-M4 Accepted.

**Outcome:** Hoàn thiện local feature scope; Forecast hoạt động độc lập với AI.

| WP | Deliverable | Base h | Acceptance evidence |
|---|---|---:|---|
| WP-M5-01 | Forecast inputs, calibration, shared-capacity simulation and confidence | 13 | Unknown blockers/estimates/capacity handled; forecast deterministic and no capacity double allocation. |
| WP-M5-02 | Recovery/what-if engine, scenario revision, compare & approve | 9 | Scope/time/deadline/reorder options; no silent B0 change, stale approval rejected. |
| WP-M5-03 | AI provider port, protected credentials, explicit consent, budget and fallback | 10 | At least one real opt-in provider smoke; fake provider for offline tests; no background paid calls. |
| WP-M5-04 | AI structured proposals, breakdown, AC, checkpoint/briefing/portfolio Q&A | 8 | Source refs, assumptions, validation and review; no automatic mutation. |
| WP-M5-05 | Forecast/recovery/AI UX and integrated regression | 4 | Forecast date distinct; compare scenarios; explain no-data and provider failure. |
| | **Total M5** | **44** | |

**Requirements:** FR-024–025, FR-082–085.

**Gate G-M5:** tất cả WP đã nghiệm thu, test liên quan đạt, không còn blocker bảo mật/toàn vẹn dữ liệu, demo outcome trên build thực. Reference tests: AT-01 (full), AT-11 (AI); BR-T30–33, T47, T55; INT-T29–32; UX-T19–20, T38. Các test thuộc chức năng chưa có chỉ chạy ở milestone hoàn thiện chức năng; không ghi PASS cho phần chưa triển khai.

M5 chọn tối thiểu một AI provider thật để nghiệm thu integration; provider interface và fake provider bắt buộc. Không cần mua API cho test domain, không gọi phí nếu chưa được phép. Provider thứ hai chỉ triển khai nếu đã chốt requirement riêng; không cam kết tích hợp mọi model. Không gọi bản 0.6 là full release; Cloud Sync vẫn nằm scope.

### 5.7 M6 — Cloud Sync & Full Release

**Release:** 1.0 | **Effort:** 44/68/108h low/base/high | **Prerequisite:** G-M5 Accepted.

**Outcome:** Bản đầy đủ toàn bộ scope, cloud tùy chọn khi sử dụng nhưng phải được nghiệm thu trước khi gọi là full release.

| WP | Deliverable | Base h | Acceptance evidence |
|---|---|---:|---|
| WP-M6-01 | Cloud typed command registry/control schemas, ownership, server validation | 12 | Schema completeness, API contract, transaction, RLS with two test users; no direct arbitrary writes. |
| WP-M6-02 | Local outbox/inbox, device identity, push/pull, cursor, snapshot/ack | 13 | Idempotency, replay, sequence gaps, offline edits and restart; consistent snapshot. |
| WP-M6-03 | Conflict UI, tombstone, overlap, account/device revoke and restore reconcile | 12 | Three-way resolution, no silent overwrite, no resurrect, no cross-account upload. |
| WP-M6-04 | Windows packaging, upgrade/rollback, performance, accessibility and security | 14 | Installer, startup/notification smoke, DPI keyboard, benchmarks and no secret leakage. |
| WP-M6-05 | Full test suite, two-device test, backup restore, owner UAT and release docs | 17 | 56 FR/10 NFR with evidence; release blockers closed; local mode still works offline. |
| | **Total M6** | **68** | |

**Requirements:** FR-091–092, FR-094; final FR-090/093 & all NFR.

**Gate G-M6:** tất cả WP đã nghiệm thu, test liên quan đạt, không còn blocker bảo mật/toàn vẹn dữ liệu, demo outcome trên build thực. Reference tests: AT-10–11, AT-15 + all AT regression; BR-T36, T48–51, T58; INT-T33–44, T47–48, T50; UX-T21, T27–35. Các test thuộc chức năng chưa có chỉ chạy ở milestone hoàn thiện chức năng; không ghi PASS cho phần chưa triển khai.

M6 cloud gate bắt buộc two-account cross-user deny, two-device conflict, offline restart, revoked device/account switch, restore old DB; cloud disabled mặc định. Nếu không có môi trường test/credentials hoặc benchmark fail, giữ release local 0.6 và ghi full release Blocked; không tuyên bố hoàn thành M6. Windows installer upgrade/rollback thử trên DB bản cũ và mới.

## 6. Capacity scenarios và release targets (chưa approve)

Công thức: `target_week = ceil(cumulative_base_effort * 1.20 / net_project_hours_per_week)`. Là tuần tính từ S, không phải tuần ISO. Ví dụ W1 kết thúc sau 7 ngày, W5 kết thúc sau 35 ngày; giả định capacity đều và không có dependency delay. Với lịch thực, phân bổ từng ngày làm việc thay vì chia đều. Đây là upper end of week bucket, không phải ngày chính xác. Dự phòng được chia lũy kế, không cộng 20% lần thứ hai.

| Gate | Base cumulative | With reserve | 10h/tuần | 15h/tuần | 20h/tuần | 30h/tuần |
|---|---:|---:|---:|---:|---:|---:|
| G-M0 | 18h | 21.6h | W3 | W2 | W2 | W1 |
| G-M1 | 66h | 79.2h | W8 | W6 | W4 | W3 |
| G-M2 | 98h | 117.6h | W12 | W8 | W6 | W4 |
| G-M3 | 142h | 170.4h | W18 | W12 | W9 | W6 |
| G-M4 | 198h | 237.6h | W24 | W16 | W12 | W8 |
| G-M5 | 242h | 290.4h | W30 | W20 | W15 | W10 |
| G-M6 | 310h | 372h | W38 | W25 | W19 | W13 |

Kịch bản tham chiếu **15h/tuần** (ví dụ 3h/ngày × 5 ngày thực làm riêng cho app) không phải lịch đã thống nhất. M1 W6, M2 W8, M3 W12, M4 W16, M5 W20, M6 W25. Nếu chỉ có 10h/tuần, full W38; 20h/tuần W19; 30h/tuần W13. Nếu lịch quan sát dogfood, chờ quyền remote/cloud hoặc ngày nghỉ nằm ngoài capacity đã tính, forecast có thể trễ hơn. Không khuyến khích tăng giờ chỉ để đạt một deadline tùy ý.

### 6.1 Range không cộng contingency

| Net h/tuần | Low 200h | Base 310h | High 484h | Base + reserve 372h |
|---|---:|---:|---:|---:|
| 10 | 20 tuần | 31 tuần | 49 tuần | 38 tuần |
| 15 | 14 tuần | 21 tuần | 33 tuần | 25 tuần |
| 20 | 10 tuần | 16 tuần | 25 tuần | 19 tuần |
| 30 | 7 tuần | 11 tuần | 17 tuần | 13 tuần |

### 6.2 Baseline approval form (lưu vào repo, không tự điền)

```yaml
roadmap_revision: draft-v1
baseline_status: proposed
start_date: null
owner_timezone: Asia/Ho_Chi_Minh
net_hours_per_week: null
weekly_work_intervals: []
planned_absences: []
contingency_percent: 20
approved_by: null
approved_at: null
milestone_dates: {}  # derive from calendar after approval
```

Owner chọn capacity, ngày khởi động, ngày nghỉ, review cadence, deadline constraints. Sau đó generate calendar target cho từng milestone; approve B0 bằng revision mới. Original dates không bị thay bởi forecast/current plan. Nếu chưa đủ input, hiển thị Needs Planning; không lấy ngày viết PRD làm ngày khởi công.

### 6.3 Weekly execution protocol

- Đầu tuần: kiểm tra remaining effort từng WP, thời gian thật có thể dùng, risk, work item đang làm; chọn 1–3 deliverable nhỏ có AC. Giữ một active coding task, tối đa 2 In Progress như rule mặc định; timebox làm rõ task trước khi start.
- Mỗi phiên: start task, tạo checkpoint khi stop/switch; ghi thời gian confirmed; test và commit evidence. Trước M2 lưu vào repo, sau M2 dùng app. Không cần update thêm một spreadsheet độc lập.
- Cuối tuần: xem accepted work vs planned, actual hours, missed targets, scope diff, next action. Không cộng điểm vì số commit, số giờ làm hoặc số dòng code. Tạo next weekly focus và review date cho các dự án khác.
- Nếu nghỉ một tuần, review lại baseline gap và forecast; không đánh dấu task hoàn thành để khớp chart. Không tự dời deadline.

## 7. Progress tracking for this roadmap

- Sau TASKS.md, chọn task lá có estimate phút làm weight cố định theo baseline; WP/milestone là parent roll-up, không tính thêm weight. Cần mapping khi split task hoặc đổi scope. Trước đó số giờ WP chỉ để dự trù, không có earned progress chính thức.
- Baseline earned = accepted leaf weight / original leaf weight; current earned = accepted current scope leaf weight / current scope weight. Expected chỉ tính khi lịch có đủ planned weights; dùng Business Rules (planned completion). Không mặc định tiến độ đều theo tuần.
- Milestone gate acceptance tách khỏi 100% leaf tasks; release không Done khi test/owner acceptance còn thiếu.
- Mỗi tuần ghi baseline vs current gap, remaining estimate, capacity, forecast range, coverage và top blockers. Forecast dựa lịch còn lại và actual throughput, không suy từ tốc độ sinh code AI.
- Re-estimate remaining khi có evidence; estimate gốc giữ nguyên. Nếu chưa có actual đủ, dùng low/base/high và confidence thấp. Reserve consumption được ghi theo risk/issue, không tăng earned progress.

Ví dụ synthetic: M0 base 18h, accepted leaf weight 10h, actual spent 14h, remaining 12h. Earned 55.6%, forecast effort tổng 26h; không phải 14/18=77.8%. Nếu chưa có approved weekly schedule thì Expected Unknown. Số này chỉ minh họa.

## 8. Change control và recovery

| Trigger đề xuất | Action |
|---|---|
| Gap ≤ -15pp theo Business Rules | Review nguyên nhân và recovery candidate, không tự đổi B0 |
| Forecast trễ current target hoặc không có capacity | Owner xem trade-off, giảm công việc song song hoặc dời current target có lý do |
| WP actual + remaining > 125% base | Re-estimate, kiểm tra scope/unknowns, mở risk item |
| Dùng >50% reserve trước G-M3 | Review remaining risk; không mặc định reserve đủ đến M6 |
| M0 vượt timebox 18h chưa demo | Freeze architecture extras, tạo smallest vertical slice |
| Task bị blocked quá 1 ngày làm việc dự án | Tạo unblock/clarification action; không tiếp tục coding mù |
| New feature ngoài PRD | Backlog change request, không vào current scope tự động |
| Security/data loss failure | Stop release, fix and re-test; không waive bằng deadline |

Các threshold effort/timebox ở đây là quản lý phát triển Project OS, không thay đổi rule mặc định trong ứng dụng. Owner có thể điều chỉnh bằng roadmap revision. Recovery options: giảm UI polish hoặc hoãn optimization không bắt buộc (không cắt FR/NFR đã chốt), tăng allocation nếu không ảnh hưởng cam kết khác, re-sequence WP không dependency, manual safe fallback khi integration không an toàn, dời target hiện tại. Mọi option phải hiển thị impact tới các dự án khác. Full scope chỉ thay đổi khi owner duyệt CR có mapping FR; nếu chưa đủ thì release một phần, không tuyên bố 1.0 đầy đủ.

## 9. Risk register

| ID | Risk | Likelihood / impact (qualitative) | Trigger | Mitigation / contingency | Gate |
|---|---|---|---|---|---|
| R01 | Foundation kéo dài | High/High | M0 >18h, chưa demo | Vertical slice, hoãn abstraction không cần thiết | M0 |
| R02 | Scope creep vì AI đề xuất thêm | High/High | New FR chưa approve | Freeze scope, CR review, backlog | All |
| R03 | Mất ngữ cảnh giữa các phiên Codex | High/High | Task không có checkpoint | AGENTS instructions, evidence, dogfood từ M2 | M2 |
| R04 | Estimate quá lạc quan | High/High | >125% WP estimate | Re-estimate, reserve, forecast weekly | All |
| R05 | Baseline/leaf mapping sai | Medium/High | Gap sai khi split/scope change | Reference vectors, immutable revisions, manual mapping review | M1 |
| R06 | SQLite lock/crash/migration data loss | Medium/Critical | Failed restore/integrity | Single writer, short transaction, backup/restore gate | M0–M6 |
| R07 | Notification spam / Windows lifecycle | Medium/Medium | Duplicate toast/sleep replay | Cooldown, grouped catch-up, Windows smoke | M3/M4 |
| R08 | Manifest/writeback race | High/High | Source hash changed | Reconcile, preserve both, manual export fallback | M4 |
| R09 | Malicious file/report or secrets leak | Medium/Critical | Path escape/command/secret fixture | Validate boundaries, no execution, protected store | M4/M5 |
| R10 | Git remote rate limits/auth | Medium/Medium | 401/429/partial data | Mock, retry, cached stale status, local fallback | M4 |
| R11 | Forecast misleading | Medium/High | Unknown converted to date | Shared capacity sim, explicit confidence/unknown | M5 |
| R12 | AI cost or invalid output | Medium/High | Budget/timeout/schema | Manual trigger, consent, validation, fake provider | M5 |
| R13 | Cloud cross-user leak/conflict/lost replay | High/Critical | Failed isolation or offline test | Typed API, RLS, revision/outbox; block cloud & full release | M6 |
| R14 | Background resource/performance | Medium/High | NFR benchmark misses | Measure from M0, profile real workload, no target silently relaxed | M6 |
| R15 | Project OS competes with other projects | High/High | Capacity diverted > plan | Weekly allocation + review dates; M2 dogfood; cap concurrent work | All |
| R16 | Missing Windows/remote/cloud credentials/test devices | Medium/High | Live smoke unavailable | Mock early, schedule real validation, report blocked; no false PASS | M0/M4–M6 |

Risk owner mặc định Product Owner; tech owner thực thi mitigation; Codex không tự chấp nhận rủi ro thay owner. Severity Critical về dữ liệu/bảo mật không được release waiver. Review risk mỗi tuần và tại gate.

## 10. Release strategy, CI/CD và migration

Local installer/developer builds theo milestone, tag chỉ khi gate accepted. Feature flags phân biệt NotImplemented / Disabled / Available / Degraded. Không để tab trống giả vờ đã hoạt động. Local core không cần auth. Cloud và AI opt-in. Build/test Windows x64, lock dependencies, check architecture boundaries, unit/integration tests. Mỗi PR/MR chỉ một task hoặc atomic change nhỏ; review diff trước merge, không để agent tự push/merge nếu chưa yêu cầu. Main giữ build chạy; branch `feat/Txxx-short-name`, `fix/Txxx-...`, `chore/Txxx-...` chỉ convention đề xuất. Release notes ghi migration, known issues, rollback và evidence.

| Milestone | Migration scope | Safety check |
|---|---|---|
| M0 | Workspace/device/settings/rules/audit/receipt/backup | Empty DB, upgrade, restore |
| M1 | Portfolio/criteria/acceptance + plan revision/leaf mapping + progress | Minimal evidence/readiness; no unresolved FK |
| M2 | Session/segments/adjustment/checkpoint/blocker/actions/evidence | Crash restore; defer plan_item FK until M3 |
| M3 | Calendar/allocations/plan/review/activity/notifications | Backfill session plan FK; approved plan preservation |
| M4 | Repository/bindings/Git/agent/proposal/writeback | Add evidence repo FK after repo; source conflict recovery |
| M5 | Recovery scenario/AI metadata/engine outputs | Existing core works without provider |
| M6 | Sync/overlap/outbox/inbox/version/cursor/conflict/tombstone + server schema | Explicit snapshot bootstrap; account isolate; migration rollback |

Before migration: consistent backup, checksum/integrity, tested restore; after: schema version, FK and invariant checks, smoke. Rollback via verified backup or tested forward migration; don't downgrade DB blindly. Preserve data created since backup with export/reconcile decision if needed. At M6 pause cloud during restore; check receipt/cursor and rebootstrap preview before re-enable.

## 11. Definition of Done — task, milestone and full release

**Task DoD:** AC satisfied and evidence present; code conforms to architecture and business rule; relevant test executed; no unreviewed secret/data migration issue; doc/checkpoint updated; reviewed changes; owner acceptance where required. Failed or not-run test clearly recorded. Agent report = proposal, never acceptance by itself.

**Milestone DoD:** all required WP/task deliverables accepted, prerequisite gates accepted, traceability evidence maintained, smoke/regression passed, known limitations documented, backup/migration/restore gate if applicable, owner sign-off. Tests only count Pass after actual execution on intended target. High-severity blockers prevent acceptance. Future feature absent may be marked not implemented, but no missing required feature of current gate.

**Full release DoD:** all FR and NFR met or explicitly revised in PRD before release, all required AT/BR/UX/INT tests passed or mapped to approved equivalent executed tests; no Critical/High release blocker, local offline usable; cloud with two test accounts/devices; Windows installer upgrade/recovery; release notes/manual, backup, privacy and diagnostics verified. Owner sign-off. A local-only build with M6 unavailable cannot be labeled full scope 1.0.

### 11.1 NFR gate assignments

| NFR | First check | Final gate | Evidence |
|---|---|---|---|
| NFR-01 | M0 | M6 | Windows 11 x64 startup opt-in, single instance |
| NFR-02 | M1 | M6 | 20 projects/10k tasks; warm <=2s, cold <=5s, machine/protocol recorded |
| NFR-03 | M0 | M6 | 10-min idle tray RAM <=150 MB and avg CPU <=1%; document measurement |
| NFR-04 | M0 | M6 | transaction/crash/upgrade/restore integrity; no loss committed |
| NFR-05 | M0 | M6 | Offline core and failing optional adapter |
| NFR-06 | M0 | M6 | secret scan, protected storage, consent, HTTPS, two-user isolation |
| NFR-07 | M0 | M6 | audit/structured logs, retention, diagnostic redaction |
| NFR-08 | M4 | M6 | file root/size/junction/path restrictions, no executable report or key logging |
| NFR-09 | M0 | M6 | keyboard, DPI 100–200%, localized labels/status text, contrast checks |
| NFR-10 | M0 | M6 | unit/integration/E2E release test, migration/rollback evidence |

PRD performance targets remain proposed until approved; no claim they have been achieved. If target cannot be met, fix or get explicit PRD revision, not silent waiver. Record actual hardware and test conditions.

## 12. Traceability — exact FR ownership

Final gate below means full functional acceptance for that requirement, not first partial implementation. Foundation/settings and backup have early usable portions; FR-032 starts M2 then Git enrichment M4; FR-025 basic M3 and full M5; FR-006 starts M1 then allocation M3; FR-093 M0 settings core and final integration settings M6. FR-070 tray complete M0, notification-specific tray items appear later. FR-090 full portable export/import M1, cloud-aware restore M6 hardening. All earlier docs retained.

| Requirement | Final feature gate |
|---|---|
| FR-001 | G-M1 |
| FR-002 | G-M1 |
| FR-003 | G-M1 |
| FR-004 | G-M1 |
| FR-005 | G-M1 |
| FR-006 | G-M3 |
| FR-010 | G-M1 |
| FR-011 | G-M1 |
| FR-012 | G-M1 |
| FR-013 | G-M1 |
| FR-014 | G-M1 |
| FR-015 | G-M1 |
| FR-016 | G-M1 |
| FR-020 | G-M1 |
| FR-021 | G-M1 |
| FR-022 | G-M1 |
| FR-023 | G-M1 |
| FR-024 | G-M5 |
| FR-025 | G-M5 |
| FR-030 | G-M2 |
| FR-031 | G-M2 |
| FR-032 | G-M4 |
| FR-033 | G-M2 |
| FR-034 | G-M4 |
| FR-035 | G-M4 |
| FR-040 | G-M3 |
| FR-041 | G-M3 |
| FR-042 | G-M3 |
| FR-043 | G-M3 |
| FR-044 | G-M3 |
| FR-045 | G-M4 |
| FR-050 | G-M3 |
| FR-051 | G-M3 |
| FR-052 | G-M3 |
| FR-053 | G-M4 |
| FR-060 | G-M4 |
| FR-061 | G-M4 |
| FR-062 | G-M4 |
| FR-063 | G-M4 |
| FR-064 | G-M4 |
| FR-065 | G-M4 |
| FR-070 | G-M0 |
| FR-071 | G-M3 |
| FR-072 | G-M4 |
| FR-073 | G-M4 |
| FR-080 | G-M2 |
| FR-081 | G-M2 |
| FR-082 | G-M5 |
| FR-083 | G-M5 |
| FR-084 | G-M5 |
| FR-085 | G-M5 |
| FR-090 | G-M1 |
| FR-091 | G-M6 |
| FR-092 | G-M6 |
| FR-093 | G-M6 |
| FR-094 | G-M6 |

### 12.1 Workflow and UI release matrix

| Milestone | WF primary slices (some span multiple gates) | UI primary slices |
|---|---|---|
| M0 | WF-01/15/21 | UI-01/17/19/20 shell |
| M1 | WF-02/03/04/05/11/12 | UI-02/03/04/05/06/07/18 basic |
| M2 | WF-05/09/10/11/15 | UI-07/09/10/14 basic, tray actions |
| M3 | WF-06/07/08/16/17/19 basic | UI-02/08/13/15/17, recovery basic |
| M4 | WF-02/10/13/14/16/18 | UI-04/07/09/11/13/14/15/17 integration |
| M5 | WF-19/20 | UI-11/12/16/17 forecast & AI |
| M6 | WF-21/22 + cross-workflow regression | UI-14/17/19 sync; all 20 UI regression |

### 12.2 Product acceptance scenarios

| AT | First usable proof | Full verification |
|---|---|---|
| AT-01 | M1 overdue; M3 basic recovery | M5 recovery approval, M6 regression |
| AT-02 | M2 checkpoint resume | M4 Git freshness + M6 regression |
| AT-03 | M3 capacity | M6 regression |
| AT-04 | M1 dependency; M3 auto-plan | M6 regression |
| AT-05 | M4 Git not Done | M6 regression |
| AT-06 | M4 dedup report | M6 regression |
| AT-07 | M1 minimal; M2 full clarity | M6 regression |
| AT-08 | M3 pause reminders | M4 Focus Guard + M6 regression |
| AT-09 | M2 crash session | M6 regression |
| AT-10 | M6 two devices | M6 full |
| AT-11 | M4 remote fallback, M5 AI fallback | M6 all adapters offline/failure |
| AT-12 | M1 revision | M6 regression |
| AT-13 | M4 relink | M6 regression |
| AT-14 | M1 acceptance | M6 regression |
| AT-15 | M0 safe restore | M6 cloud-aware restore |

All 64 BR, 40 UX and 50 INT test IDs remain in upstream catalogues. TEST_PLAN.md will expand environment, fixture, preconditions, actions, assertions and evidence for each, plus SQL reference and 9-schema tests. Existing schema/DDL smoke validations do not prove app tests. Do not duplicate test IDs with changed expected behavior; link them.

## 13. Owner adoption and success measurement

M1: onboard at least three real projects (Project OS plus two owner-selected; E-commerce, SHIKILIB, Trading Bot are candidates, no repository inspected for actual status). Import only verified plan facts; mark unknown fields. M2: run 3 actual workdays and measure recovery; M3: use Today, daily review and weekly allocation; M4: integrate selected repo(s) with consent, compare admin time before/after; M5: forecast vs actual after sufficient history; M6: use two-device handoff when desired. KPI review baseline first week, then after 4 weeks usage, not after arbitrary calendar time from writing docs.

| KPI | Measure | First meaningful evaluation |
|---|---|---|
| KPI-01 | Time from opening to correct portfolio status | M1/M3 |
| KPI-02 | Time to identify confirmed next action after >=7 day pause | M2, later actual observation |
| KPI-03 | Active tasks with valid next action and AC / active tasks | M2 |
| KPI-04 | Stopped sessions with checkpoint / ended sessions | M2 |
| KPI-05 | Valid overdue milestones warned while app running / all eligible overdue | M3 |
| KPI-06 | Daily admin minutes excluding deep planning | M3/M4 |
| KPI-07 | Active projects with next review / active projects | M1/M3 |

Use PRD targets, record denominator/time period, Unknown if no sample. A dogfood simulation after 14 days does not prove actual longitudinal KPI. If user finds admin overhead high, simplify capture and import, not remove correctness gates.

## 14. Task decomposition handoff

TASKS.md next step: stable global T001...; split WP into tasks typically 1–6h base (larger split or spike), each objective, scope/non-scope, input/output, dependencies (IDs), AC, test IDs, file/module owner, low/base/high estimate or uncertainty, next action, risk, branch suggestion, FR/WF/UI trace, completion evidence. Keep sum of base task estimates per WP reconciled or explicitly revise roadmap; do not force task estimates to match if discovered complexity. Include integration, test, documentation and review work; no double-count testing across task and gate. Task graph must be acyclic, dependency IDs valid, gates use actual acceptance. A task can have several FR links; every FR has at least one final verification task.

Agent workflow: read AGENTS.md + current task + relevant upstream sections, confirm AC and dependency, implement minimal slice, execute test, write checkpoint/agent report, review evidence, owner accept, then select next task via Project OS after M2. No agent assumes permission to run external paid actions or write another repo. Before M2, use plain Markdown checklist and git with one active task, no new app needed to track design.

## 15. Open decisions, limitations and roadmap approval

- No actual owner weekly capacity or project start date supplied; 15h/week illustrative only, no approved baseline. No access to actual repo status or Windows benchmark; all effort values are judgment-based draft.
- Estimates include feature testing/review, 20% reserve proposal, not real velocity. M0/M1 recalibrate; track design/implementation separately.
- Chosen 3-day dogfood observation, two-repo/live smoke, version labels, branch convention, effort thresholds and reserve are planning decisions for owner review. Cloud/provider accounts, live API cost, signing/installer options and test hardware require explicit setup later; no purchases or external deployments performed.
- M5 minimum one real opt-in AI provider with interface for others is proposed implementation breadth; PRD does not specify mandatory count. Any extra provider to be estimated via CR. Both GitHub and GitLab read-only adapters remain required.
- M6 cloud typed payload/control contracts incomplete per Integration Spec; WP-M6-01 specifically completes them before production sync. No assumption of existing Supabase backend.
- UI/UX and earlier docs have illustrative split manifests and earlier report examples; latest integration contract supersedes example formats. Preserve old docs until approved consistency update. No scope change made by this document.
- Roadmap WPs are not executable Txxx tasks and are not a CPM schedule; TASKS and TEST_PLAN still pending. No real app build/test performed in this step.

### Roadmap design DoD

Seven gates with deliverables, effort, dependencies, capacity scenarios, risk, traceability, phased DB/CI, recovery and owner adoption specified. All 56 FR and 10 NFR mapped; 15 AT mapped; every WF and UI number appears. Verify calculations and references, review owner choices, then draft TASKS.md, followed by TEST_PLAN.md. Only approve calendar baseline after inputs and task estimates confirmed.

