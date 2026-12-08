# PROJECT OS — Business Rules Specification

**Version:** 1.0 | **Ngày:** 07/12/2026 | **Trạng thái:** Draft for owner review  
**Owner:** Phạm Quốc Tiến | **Platform:** Windows Desktop, local-first  
**Upstream:** `PRODUCT_REQUIREMENTS.md` v1.0 (56 FR, 10 NFR, AT-01–15); `USER_WORKFLOW.md` v1.0 (WF-01–22).  
**Downstream:** `ERD_DETAIL.md`, `SYSTEM_ARCHITECTURE.md`, `UI_UX_DESIGN.md`, `INTEGRATION_SPEC.md`, `ROADMAP.md`, `TASKS.md`, `TEST_PLAN.md`.

## 1. Mục đích và phạm vi

Tài liệu này là đặc tả nghiệp vụ có thể chuyển thành domain logic và unit test. App phải giúp owner biết đang ở đâu, việc nào cần làm trước, vì sao, bước tiếp theo là gì và kế hoạch có khả thi không. Không biến app thành công cụ chấm điểm năng suất cá nhân. Không thêm tính năng ngoài phạm vi đã duyệt (multi-agent tự điều phối toàn phần, AI tự quyết ưu tiên, mobile, web dashboard, team management, ghi bàn phím, RAG/vector DB, Gantt nâng cao).

Toàn bộ scope PRD giữ nguyên, kể cả Forecast, AI, Cloud Sync. M0–M6 là thứ tự phát triển, không phải cắt tính năng. Công thức, threshold, fallback và policy mới dưới đây là **đề xuất mặc định v1**, cần owner review; không phải dữ liệu thực tế hoặc tham số đã benchmark. Các ví dụ dự án là giả lập. Không suy luận đặc điểm tâm lý từ thần số học; thiết kế dựa trên nhu cầu owner tự mô tả.

### 1.1 Mức độ quy tắc

- **MUST / HARD:** invariant, an toàn dữ liệu, dependency, approval, eligibility. Không bypass bằng điểm số hay AI.
- **SHOULD / SOFT:** đề xuất thứ tự, nhắc nhở, phân bổ, confidence. Owner được override trong giới hạn hard rule, có lý do.
- **DEFAULT:** giá trị configurable có version. Không có giá trị cứng rải trong UI.
- **Unknown:** chưa đủ dữ liệu; không đồng nghĩa 0, không đồng nghĩa an toàn. Partial là số tính được trên tập con, phải ghi rõ mẫu số; không dùng như số toàn phần.

### 1.2 Quy ước và invariant chung — RULE-001–008 (FR toàn bộ, WF toàn bộ)

| ID | Quy tắc |
|---|---|
| RULE-001 | Mọi đánh giá dùng một `as_of` và `input_revision` nhất quán, cùng `rule_version` và timezone; kết quả có reason codes và source refs. |
| RULE-002 | Timestamp lưu UTC; lịch và ngày làm việc dùng timezone owner, mặc định Asia/Ho_Chi_Minh được đề xuất. Date-only due là biên độc quyền đầu ngày kế tiếp theo timezone; overdue khi `now >= due_exclusive`. Không dùng 23:59:59 để tránh lỗi precision. |
| RULE-003 | Effort lưu phút nguyên không âm; weight >0 (đơn vị nhất quán trong milestone); tỷ lệ tính bằng decimal, clamp chỉ ở công thức quy định, hiển thị làm tròn 1 chữ số; so ngưỡng bằng giá trị chưa làm tròn. |
| RULE-004 | Stable ID không phụ thuộc tên, path, branch hay thứ tự hiển thị. Scope/project/task revisions có lịch sử; không xóa ngầm khi import thiếu. |
| RULE-005 | Actor/source/occurred_at/recorded_at/before/after/reason/correlation_id cho mutation nghiệp vụ; dữ liệu agent/AI là proposal, không phải sự thật đã xác nhận. |
| RULE-006 | Lỗi adapter không biến dữ liệu đã biết thành 0 hoặc tự xóa; giữ last-known, gắn stale/unknown và thời điểm. Không tính từ nguồn chưa commit. |
| RULE-007 | Tính toán derived state không được tự thay lifecycle, task acceptance, baseline, approved daily plan hoặc capacity. |
| RULE-008 | Tất cả action có side effect phải validate lại revision, eligibility và quyền trước commit; retry idempotent; conflict giữ hai bản. |

`clamp(x,a,b) = min(b,max(a,x))`. Tất cả khoảng thời gian dạng [start,end). Ngày lịch tính theo local date; thời lượng elapsed tính UTC/monotonic. Khi timezone thay đổi, chỉ tác động lịch tương lai sau preview; session và snapshot quá khứ giữ ngày/timezone đã ghi, không viết lại lịch sử. Thiếu timezone hợp lệ: chặn lịch mới, giữ dữ liệu cũ.

### 1.3 Rule execution pipeline

```mermaid
flowchart TD
    A[Committed domain snapshot] --> B[Validate data and source ownership]
    B --> C[Lifecycle and task readiness]
    C --> D[Progress and activity facts]
    D --> E[Forecast and health evaluation]
    E --> F[Eligibility and actionable candidates]
    F --> G[Priority score and stable ranking]
    G --> H[Capacity and daily plan proposal]
    H --> I[Focus guard and notifications]
    H --> J[Owner approval]
    J --> K[Validate revision and commit]
    K --> A
```

Forecast sử dụng lịch/capacity đã duyệt, không dùng Daily Plan proposal vừa sinh để tính vòng lặp ưu tiên. Planner chỉ tạo proposal; owner approve mới thành plan. Health và notification độc lập với việc owner có mở UI hay không. Recompute khi input thay đổi, wake, date rollover và reconciliation định kỳ; tránh vòng lặp event do derived output tự phát event mutation. Nếu compute nền dùng revision cũ, bỏ output cũ hoặc gắn stale rồi tính lại.

## 2. Rule configuration registry

| Key | Default v1 | Validation / ý nghĩa |
|---|---:|---|
| workday_minutes | Owner nhập | Không giả định 8h; 0 hợp lệ cho ngày nghỉ |
| buffer_ratio | 15% | 0–50%; owner có thể đặt phút tuyệt đối thay thế, không trừ hai lần |
| max_active_sessions_per_device | 1 | Hard v1; online hướng tới 1/owner, offline không bảo đảm global lock |
| max_in_progress_tasks | 2 | 1–20; soft cap với dữ liệu import đã vượt, hard gate khi bắt đầu task mới |
| session_heartbeat_seconds | 30 | 10–120; active segment recovery |
| max_unconfirmed_tail_seconds | 60 | Không tự credit phần sau heartbeat; chỉ gợi ý review |
| sleep_policy / lock_policy | pause / pause | Lock configurable; không theo dõi phím, idle inference không bắt buộc |
| min_execution_block_minutes | 15 | 5–60; cho phép task ngắn hơn nếu fit toàn bộ |
| max_execution_block_minutes | 120 | >= min; timebox không phải deadline hoàn thành |
| clarify_timebox / unblock_timebox | 30 / 30 phút | 5–120, chỉnh từng action |
| daily_project_switch_target | 1 | Soft; tối đa 2 dự án execution là mục tiêu, không phải hard limit |
| review_interval_days | 7 | Mỗi project có lịch riêng, active/paused có next review |
| inactivity_review_days / warning_days | 3 / 7 | 1 <= review < warning; ngày lịch có lịch làm hoặc review, chi tiết §11 |
| checkpoint_stale_days | 7 | Stale sớm hơn khi revision/branch khác hoặc thiếu source |
| deadline_warning_days | 3 | 0–30, calendar days |
| progress_gap_warning_pp | 15 | 0–100, gap <= -threshold |
| urgency/delay/value/neglect/impact weights | 30/25/20/15/10 | Không âm, tổng 100; không all zero |
| priority_min_coverage | 70% | Dưới mức này không auto-plan execution; owner review |
| urgency_horizon_days | 14 | > warning days |
| neglect_saturation_days | 14 | >= warning days |
| impact_saturation_count | 5 | >=1; distinct affected downstream leaf tasks |
| weekly_allocation_window_days | 7 | Rolling local date, không phải ISO week review |
| allocation_overage_minutes / pp | 60 / 20 | Cả hai đạt mới cảnh báo share imbalance; min sample 120 phút |
| notification_cooldown_hours | 24 | >=1, theo project/rule/episode; severity escalation ngoại lệ |
| quiet_hours | Off cho tới khi owner cấu hình | Khoảng giờ qua đêm hợp lệ; notification center luôn cập nhật |
| forecast_horizon_days | 180 | 7–730; vượt horizon ghi Unscheduled beyond horizon, không bịa ngày |
| throughput_window_days / min_done / min_minutes | 28 / 5 / 600 | Chỉ dùng mẫu hoàn thành và giờ execution đáng tin cậy |
| forecast_multiplier_min/max | 0.5 / 3.0 | Dùng giới hạn để tránh extrapolation; ngoài biên gắn warning |
| watcher_debounce_ms / reconcile_minutes | 750 / 10 | File watcher chỉ là tín hiệu; periodic reconciliation |
| backup_daily_keep / weekly_keep | 7 / 4 | Không xóa backup cuối cùng đã verify; cấu hình retention |
| tombstone_retention_days | 90 | Sau hạn không purge nếu device chưa ack; cần full resync khi stale |

Rule set có ID, version, effective_at, owner approval và snapshot config. Reset defaults tạo revision; không tính lại lịch sử bằng rule mới trừ chế độ simulation có nhãn. Invalid config không được activate; giữ rule version gần nhất hợp lệ. Timebox và threshold không phải SLA.

## 3. Portfolio, lifecycle, scope & acceptance

**Trace:** FR-001–016, 025, WF-01–05, 11–12, 19. **Release:** M1, recovery M5.

### 3.1 Project lifecycle — RULE-010–015

| From | To | Gate / hiệu ứng |
|---|---|---|
| Draft | Active | Owner xác nhận goal, ít nhất một next action hoặc planning action, lịch review; thiếu deadline/estimate được Active nhưng Needs Planning |
| Active | Paused | Lý do + next review bắt buộc; stop/pause session, giữ checkpoint; item chưa chạy không auto execute |
| Paused | Active | Review current scope, dependency, context và capacity; tạo replan proposal |
| Active / Paused | Completed | Owner xác nhận goal và milestone bắt buộc accepted hoặc có scope revision loại bỏ hợp lệ; không tự Done chỉ vì % |
| Draft / Active / Paused / Completed | Archived | Xác nhận, không còn running session; giữ history, ngừng auto execution/alerts thường |
| Archived | trạng thái trước archive | Owner review; nếu trạng thái trước Active, yêu cầu kiểm tra eligibility; không tự resume session |
| Completed | Active | Reopen có lý do, review milestone ảnh hưởng; giữ acceptance lịch sử |

Project Paused có health độc lập (có thể Overdue), ngừng neglect toast thông thường nhưng review due vẫn có. Draft không auto coding; đề xuất Plan Project; Completed/Archived mặc định không có daily execution. Mọi mutation có audit. Lifecycle không dựa vào last commit.

Portfolio count = distinct project ID theo lifecycle hiện tại; Active count riêng, Archived có filter. Current milestone = owner chọn trong tập chưa accepted thuộc current scope; nếu không chọn, dùng milestone có prerequisite hợp lệ và current due sớm nhất, rồi planned start, stable ID; nếu chưa có eligible, hiện blocked/needs planning và danh sách milestone song song. Không suy ra milestone theo số task (T010 không phải 10%).

### 3.2 Task state machine — RULE-020–027

| From | To | Điều kiện |
|---|---|---|
| Backlog | Ready | Readiness gate §4 + tất cả prerequisite Done hợp lệ |
| Ready | In Progress | Owner start execution, project Active, dependency gate, WIP gate |
| Ready | Backlog | Nội dung hoặc readiness thay đổi, owner review |
| Ready / In Progress / In Review | Blocked | Blocker thực tế hoặc prerequisite bị mất hiệu lực; ghi nguyên nhân, next review/action |
| Blocked | Ready / In Progress | Owner xác nhận giải quyết blocker, validate gate; In Progress nếu tiếp tục trong WIP |
| In Progress | In Review | Owner ghi đã triển khai, kèm evidence hoặc yêu cầu review |
| In Review | Done | Owner chấp nhận tất cả AC bắt buộc; evidence hoặc attestation có lý do; không có AC fail đã biết |
| In Review | In Progress | Test fail/rework, lưu lý do |
| Done | In Progress / Blocked | Reopen có lý do, validate project/WIP/dependency, nếu không fit thì đưa Backlog để review; invalidates current acceptance |
| Bất kỳ chưa Done | Cancelled | Owner xác nhận lý do; task thuộc scope đã duyệt cần scope revision; không tự thỏa dependency |
| Cancelled | Backlog | Owner restore bằng revision nếu task thuộc milestone scope |

Session stop/pause không tự thay task status. Agent proposal không tự transition. Task Ready mất dependency → không eligible ngay, ghi blocker/review, chuyển trạng thái qua transaction; dependent Done đã được nghiệm thu trước đó không tự mất Done, đánh dấu `acceptance_review_required` và không coi là prerequisite hợp lệ cho execution mới cho tới owner xác nhận. Milestone/project đã accepted/completed có evidence bị invalidated → gắn review required; owner reopen hoặc xác nhận, không tự sửa lịch sử. Không cho milestone đạt acceptance mới khi gate chưa đạt.

WIP = số leaf task trạng thái In Progress toàn portfolio (không tính Blocked/In Review/Done; dashboard hiển thị riêng). Resume chính task In Progress không tăng count. Nếu đã vượt cap do import hoặc giảm setting, không tự hủy task; chặn start task mới, đề xuất review/finish/block. Owner muốn vượt phải duyệt thay đổi cap có thời hạn/lý do; không bypass implicit.

### 3.3 Dependency — RULE-028–030

- v1 finish-to-start directed graph, cho phép cross-project. Edge A → B nghĩa A phải Done hợp lệ trước B. Reject self-edge, duplicate, cycle (kể cả cross-project); trả đường cycle, không commit một phần.
- Dependency thuộc leaf executable hoặc milestone acceptance explicit; parent/container không tạo dependency mơ hồ (cần mapping sang leaf/milestone). Không auto dùng task Cancelled làm satisfied; owner sửa edge hoặc approved replacement. Archived/Paused prerequisite chưa Done vẫn block.
- Thiếu prerequisite do import: giữ dangling candidate, không tạo graph hợp lệ giả. Task execution bị chặn cho tới mapping/owner review. Blocker có thể external: không giả định sẽ tự được giải quyết sau X ngày.

### 3.4 Baseline, current plan, scope revision — RULE-031–035

Baseline revision gồm scope leaves, trọng số/đơn vị, planned completion date của từng leaf, milestone acceptance criteria, start/due và revision metadata. Original B0 bất biến. Cho phép rebaseline B1 theo owner approval (giữ B0 và revision chain); dashboard luôn phân biệt original vs selected baseline vs current plan. Current scope có version riêng; đổi deadline current không tự đổi baseline. Change request: preview before/after, ảnh hưởng progress/forecast/dependencies/AC, lý do, approve, audit và snapshot. Backlog ngoài milestone không vào mẫu số.

Task bị split/merge sau baseline: current plan dùng leaf mới; baseline vẫn dùng ID gốc và mapping owner-approved. Một baseline leaf chỉ earned khi deliverable gốc còn đạt toàn bộ tiêu chí (nếu split, tất cả replacement cần thiết accepted); không tự credit theo tỷ lệ số leaf. Nếu removed không thay thế: baseline leaf chưa được chấp nhận vẫn không earned; đã accepted trước removal vẫn giữ credit baseline nếu acceptance gốc còn hợp lệ. Scope removed không tự tạo thành Done. Baseline mapping thiếu hoặc không thể xác minh → baseline actual Unknown, yêu cầu mapping; không chia weight theo phỏng đoán. Mapping và thay đổi AC phải audit.

Milestone acceptance gate: current mandatory leaf Done và acceptance hợp lệ, mandatory milestone AC pass hoặc attestation hợp lệ, không unresolved mandatory dependency, owner sign-off. Task progress 100% nhưng chưa sign-off = Pending Acceptance; chưa đạt deadline vẫn có thể At Risk. Milestone accepted at lưu timestamp và revision. Reopen lưu lịch sử, current acceptance không hợp lệ. Parent task chỉ aggregate, không tính weight trùng child; parent status derived hoặc explicit container riêng, không dùng làm leaf.

## 4. Task Clarity Engine — RULE-040–049

**Trace:** FR-012, 014, 051, 080–085; WF-05, 07–08, 11, 20. **Release:** M2 core, M5 AI.

| Check | Pass khi | Mandatory |
|---|---|---|
| Goal | Có mục tiêu và deliverable cụ thể | Có |
| Scope | In-scope/out-of-scope rõ; task nhỏ có thể ghi một câu | Có |
| Input/output | Nguồn đầu vào và kết quả mong muốn; N/A có lý do | Có |
| Dependency | Đã review dependency, khai báo none nếu không có; graph hợp lệ | Có |
| Acceptance Criteria | Ít nhất một AC kiểm chứng được, không phải chỉ 'làm xong' | Có |
| Next action | Một hành động cụ thể có thể bắt đầu ngay | Có |
| Estimate | Remaining estimate >0 cho công việc chưa Done; Done = 0; đơn vị phút | Có |

Clarity score = 100 × số checklist pass / 7. N/A chỉ pass khi owner ghi lý do hợp lệ. `ReadyGate = all mandatory checks pass AND valid dependency graph AND all prerequisites satisfied AND no unresolved blocker`. Clarity và eligibility riêng: một task 100% rõ vẫn có thể Blocked. Không dùng AI tự xác nhận checklist theo độ dài text; rule máy kiểm tra cấu trúc, owner xác nhận chất lượng. Thay đổi nội dung/AC lớn làm readiness confirmation stale; yêu cầu review. Estimate không có thì task Backlog/Needs Clarification, không dùng 0 để fit plan.

| Tình huống | Hành động |
|---|---|
| Checklist thiếu | Clarify action 30 phút, liệt kê chính xác mục thiếu |
| Task quá lớn, >120 phút | Đề xuất split hoặc timebox có output/next action rõ; không tự tạo task kỹ thuật |
| Dependency chưa Done | Unblock action hoặc đề xuất prerequisite eligible; không coding task đích |
| Task đang In Review | Review action (estimate riêng); không coi là execution |
| Không có checkpoint và đang dang dở | Context review action; sau xác nhận mới execution |

Action quản trị là entity/reference riêng với `action_kind`, `target_id`, estimate, outcome, reason, status; không mang weight deliverable, không tính progress task gốc. Dedup theo target + kind + unresolved issue; có thể sinh lại khi issue thay đổi revision. Clarify/Unblock hoàn tất nghĩa đã review hoặc giải quyết theo outcome, không có nghĩa task gốc Done. Unblock chưa resolved có next review. Default AI chỉ đề xuất diff, owner duyệt. Ví dụ T025 có 2/7 = 28.6%; app đề xuất Clarify 30 phút, không xếp coding.

## 5. Progress Engine & Expected Progress

**Trace:** FR-010–016, 020–023; WF-04, 06, 12. **Release:** M1. **PRD BR-01–03,07,10.**

### 5.1 Actual progress — RULE-050–053

Một milestone dùng một weight mode: `EffortMinutes` (khuyến nghị) hoặc `Points`. Weight dùng estimate baseline/current được owner duyệt, không dùng remaining effort làm weight; khi estimate thay đổi cần revision. Scope chỉ gồm executable leaf thuộc revision. Task Done hợp lệ theo acceptance hiện tại (review_required chưa xác nhận không earned current); In Progress, In Review, Blocked, Ready, Backlog chưa earned. Cancelled chưa loại bằng revision vẫn thuộc scope, earned 0; cảnh báo scope inconsistent. Milestone rỗng/denominator 0 = Unknown, không 100%.

```text
W = sum(weight_i for i in scope)
E = sum(weight_i for i in scope if accepted_i)
actual_pct = 100 * E / W
```

Nếu bất kỳ weight bắt buộc thiếu/không hợp lệ, actual toàn phần = Unknown. Hiện partial earned/known weight và `coverage_count = known_leaf_count / total_leaf_count`, không gọi đó là tiến độ toàn phần. Cùng cách tính cho baseline actual với baseline weight, acceptance của deliverable gốc theo mapping §3.4. Không dùng progress phần trăm tự khai báo của một task; session và remaining giúp forecast, không tự tăng actual.

| Leaf | Weight phút | State | Earned |
|---|---:|---|---:|
| A | 120 | Done | 120 |
| B | 180 | Done | 180 |
| C | 240 | In Progress | 0 |
| D | 60 | Ready | 0 |
| Tổng | 600 | | 300 |

Actual = 50%. Task count cũng 2/4 nhưng không phải công thức. Nếu thêm E weight 400 chưa Done vào current revision thì actual current = 30%, baseline actual vẫn 50% (không có rework). Giảm % do tăng scope không phải mất code; UI chỉ rõ.

### 5.2 Expected progress — RULE-054–056

MVP dùng step curve theo planned completion của task, không nội suy tuyến tính theo thời gian. Ngày planned completion date-only earned tại due_exclusive. Tại `as_of`:

```text
expected_pct(revision,t) = 100 * sum(weight_i where planned_completion_i <= t) / W
actual_pct(revision,t) = 100 * earned_weight(revision,t) / W
GAP_pp = actual_pct - expected_pct  # cùng revision, cùng denominator
Delay_pp = max(0, -GAP_pp)
```

Nếu lịch hoặc weight bất kỳ leaf trong scope thiếu, expected toàn phần Unknown; partial coverage có nhãn riêng. Milestone due đã qua nhưng lịch task không hợp lệ vẫn Overdue, không suy ra expected 100. Reject baseline mới nếu planned completion vượt milestone due trừ owner ghi exception rõ và health risk; schedule thiếu có thể lưu draft/current incomplete, không chốt complete baseline. Không so current actual với original expected rồi gọi là gap. Show `original actual vs original expected`, `current actual vs current expected` tách biệt; active baseline revision tùy chọn. Health/Priority dùng current gap (nếu hợp lệ), kèm original gap riêng để thấy trễ cam kết cũ. Dữ liệu lịch trước khi thay revision giữ nguyên snapshot.

Ví dụ A/B/C/D như trên, tới ngày t A+B+C đáng lẽ Done: expected=540/600=90%, actual=50%, gap=-40pp. Không gọi chậm 40% tương đối. Nếu E thêm 400 current và chưa đến planned completion, current expected=54%, actual=30%, current gap=-24pp. Baseline gap vẫn -40pp.

### 5.3 Rollup, history & freshness — RULE-057–059

- Project progress: rollup sum weights across milestone leaves chỉ khi cùng weight unit và không trùng ID. Nếu mixed units, owner duyệt milestone weights riêng, project % = weighted average milestone % theo các trọng số đó; không tự trộn point và phút. Thiếu weight hoặc milestone actual → project Unknown; show per milestone + accepted count. Project không có milestone = Needs Planning. Portfolio không average % ngang nhau theo mặc định.
- Snapshot lưu actual/expected/gap, coverage, scope revision, rule version, timestamp và acceptance status. Snapshot khi acceptance/reopen/scope/schedule đổi và end-of-day; cùng event ID không tạo trùng. Không overwrite snapshot cũ. Missing day không tự vẽ số giả; chart ghi gap hoặc last-known có nhãn. Lưu snapshot/event nghiệp vụ đến khi owner archive/export/purge rõ; log kỹ thuật theo retention riêng.
- Deadline và progress có source freshness riêng. Last confirmed value vẫn có thể hiển thị với timestamp và Stale; không tính biến động mới từ report chưa duyệt. Nếu last-known là current committed local snapshot, vẫn chính xác đối với state local; remote sync stale là warning riêng, không tự vô hiệu hóa toàn bộ.

## 6. Health Engine — RULE-060–069

**Trace:** FR-003–005, 022, 025, 071; WF-03, 06, 12, 16, 19. **Release:** M1 core, M5 forecast.

Health evaluation trên milestone chưa accepted; accepted hiển thị kết quả on-time/late lịch sử và `accepted`, không còn alert active. Project health là worst của milestone current chưa accepted, với flag phụ. Lifecycle không thay Health. Đánh giá theo thứ tự sau; lưu tất cả reason codes, không chỉ một label.

| Rank | Condition | Health | Reason code |
|---:|---|---|---|
| 1 | Current due đã qua, chưa accepted hợp lệ | Overdue | DUE_PASSED |
| 2 | Mandatory path bị block, không còn execution eligible tiến tới deliverable, hoặc external blocker không có phương án | Blocked | CRITICAL_BLOCKER |
| 3 | Forecast known > current due | At Risk | FORECAST_LATE |
| 3 | Current gap <= -15pp | At Risk | PROGRESS_GAP |
| 3 | Current due còn <=3 ngày, chưa accepted | At Risk | DUE_SOON / PENDING_ACCEPTANCE |
| 3 | Capacity không đủ cho remaining mandatory work đã biết trước due | At Risk | CAPACITY_SHORTFALL |
| 3 | Có blocker không critical hoặc review quá hạn ảnh hưởng delivery | At Risk | BLOCKER / REVIEW_OVERDUE |
| 4 | Thiếu current due, progress/schedule cần thiết hoặc conflict cản đánh giá | Unknown | INSUFFICIENT_DATA / CONFLICT |
| 5 | Có đủ dữ liệu core, không rule rủi ro nào true | On Track | NO_KNOWN_RISK |

Overdue luôn ưu tiên hơn Blocked; lưu cả hai reasons. Nếu có rủi ro xác định và dữ liệu khác thiếu, vẫn hiện rủi ro + confidence/freshness. Forecast chưa có (M1–M4) không tự khiến mọi project Unknown nếu core due/gap đầy đủ; On Track có nhãn 'chưa có forecast' nếu applicable. Nếu không có lịch task nhưng due đã qua → Overdue. Original due đã qua nhưng current due tương lai: current health theo current due, đồng thời `ORIGINAL_COMMITMENT_MISSED` warning riêng (không bị xóa khi replan). Milestone accepted muộn có late history, không toast overdue liên tục.

Project aggregation: rank Overdue > Blocked > At Risk > Unknown > On Track; nếu không có milestone chưa accepted, project Active chưa xác nhận goal hiển thị Pending Project Review (label phụ) hoặc Unknown nếu thiếu dữ liệu. Completed/Archived giữ last health/history; Paused không che risk. Dashboard có `Needs Planning` và `Stale` flags độc lập với health, không gộp thành 0%. Inactivity là engagement warning, không tự biến On Track thành Overdue; nếu review overdue ảnh hưởng delivery theo owner rule mới thành At Risk.

Capacity shortfall quick check là necessary bound: so tổng remaining phút mandatory đã biết với project capacity trước due, không kết luận khả thi nếu vừa đủ (dependency/acceptance có thể làm trễ). Nếu thiếu estimate, không coi missing =0. Reason output gồm threshold, current value, affected milestone, source, as_of và action. Ví dụ Overdue + missing estimates → Recovery/Estimate action, không hứa ngày hoàn thành.

## 7. Priority Engine — RULE-070–079

**Trace:** FR-050–053, 005, 081; WF-07–08, 16, 18–19. **Release:** M3, allocation M4.

### 7.1 Eligibility trước score

Tách `Execution Queue` và `Management Queue`. Execution chỉ có leaf task Ready/In Progress với project Active, milestone trong current scope hoặc backlog được owner chọn rõ, readiness/current dependencies hợp lệ, không unresolved blocker, không conflict ảnh hưởng execution, remaining estimate dương. WIP/capacity gate kiểm tra tại lúc xếp lịch/start. Management Queue gồm Clarify, Unblock, Review Evidence, Resume Context, Accept Milestone, Recovery, Review Project, Plan Project. Paused chỉ có review/resume/recovery do owner chọn; archived/completed không auto execution. Draft chỉ planning. Không chọn task cancelled/Done; không tự tạo task kỹ thuật. Nếu không có action eligible, ghi lý do thay vì trả một task giả.

### 7.2 Normalization 0–100

Mỗi candidate lấy deadline task (nếu có) và milestone current due sớm hơn, với reason chỉ nguồn. Nếu không có deadline task thì dùng milestone; không có cả hai -> U Unknown, trừ owner xác nhận intentionally undated -> U=0, có nhãn. Project score dùng milestone chưa accepted có ranking cao nhất theo cùng logic, không average tất cả milestone; show driving milestone. Các factor dùng snapshot committed:

| Factor | Weight | Mapping mặc định |
|---|---:|---|
| U – Urgency | 30 | `d = local_due_date - today` theo ngày lịch; overdue hoặc d<=0: 100; d>=14: 0; còn lại `100*(14-d)/14`. Timestamp due có cùng local date vẫn 100 nhưng Overdue xác định riêng bằng UTC. |
| D – Delay | 25 | `clamp(max(0,-current_gap_pp)*100/50,0,100)`; chậm 15pp ->30, chậm >=50pp ->100. Gap Unknown -> factor Unknown, không thay bằng 0. |
| V – Value | 20 | Owner đánh giá project 1–5: `25*(value-1)`. 1=thấp, 2=học tập/tùy chọn, 3=giá trị vừa, 4=quan trọng, 5=cam kết/giá trị cao. Chưa đánh giá -> Unknown, không default 3 im lặng. |
| N – Neglect | 15 | `100*min(neglect_days/14,1)`; ngày neglect theo §11; chưa có activity dùng ngày Active hoặc review anchor đã biết, nếu thiếu -> Unknown. Paused không dùng N để auto execution. |
| I – Dependency Impact | 10 | `100*min(n/5,1)` với n là số distinct downstream mandatory chưa Done được unblock về mặt graph khi candidate hoàn thành (direct/transitive, không double count, chỉ Active); graph chưa đầy đủ -> Unknown; graph hợp lệ và không dependent ->0. Với project/milestone dùng union của các leaf, loại leaf bên trong cùng milestone khi đo project impact. |

Management action kế thừa U/D/V/N từ target; I đo prerequisite/target liên quan, không giả định clarify chắc chắn unblock. Nếu project có nhiều milestone, task dùng milestone thực sự liên kết. Task-level manual priority không sửa factor V; là pin/override riêng. Baseline gap và original missed hiển thị reason, không âm thầm tăng D hai lần. Owner có thể pin recovery để bảo vệ cam kết cũ.

```text
coverage = sum(weight_k for k with known score_k) / 100
score = sum(weight_k * score_k for k known) / sum(weight_k for k known)
```

Nếu known weight = 0: score Unknown. Nếu coverage < 70%: hiển thị provisional, không auto-plan execution; đề xuất Plan/Clarify/Review dữ liệu. Coverage >=70% nhưng thiếu factor: hiển thị score partial, lý do và có thể plan nếu gate khác đạt. Coverage 100% = full-input, không phải xác suất đúng. Với weights=0, factor thiếu không giảm coverage. Không dùng partial score để đánh giá giá trị con người. Không làm tròn trước xếp hạng.

### 7.3 Thứ tự, tie-break, override

Hard gates > owner-approved pinned/fixed commitments (hợp lệ) > queue safety/recovery > score. Tier cho execution/management candidate (không phải health label): 0 owner pin hợp lệ; 1 mandatory action xử lý overdue/critical path (bao gồm prerequisite eligible, acceptance/recovery); 2 due-soon (<=3d) hoặc critical unblock; 3 ordinary eligible work. Tier 1 không cho task không liên quan thuộc project overdue nhảy hàng. Không tự biến mọi milestone overdue thành 100 score. Trong tier sort: score desc (Unknown cuối), coverage desc, effective due asc (none cuối), continuation of current task trước khi cùng điều kiện, last meaningful activity cũ hơn trước, stable project ID, stable task/action ID asc. Manual reorder chỉ có hiệu lực trong plan được duyệt, ghi reason và ảnh hưởng dự báo; không bypass gate, không đổi baseline. Override có expiry mặc định hết ngày hoặc owner chọn ngày; expiration không làm thay plan đã duyệt.

### 7.4 Ví dụ tính và starvation

| Candidate | U | D | V | N | I | Score |
|---|---:|---:|---:|---:|---:|---:|
| E-commerce Recovery (giả lập) | 100 | 90 | 100 | 50 | 60 | 86.0 |
| Trading Bot Review | 60 | 40 | 75 | 50 | 20 | 52.5 |
| SHIKILIB Task | 20 | 0 | 75 | 0 | 80 | 29.0 |
| Thiếu D và I | 80 | Unknown | 75 | 50 | Unknown | 71.5 provisional, coverage 65%, không auto execution |

Ví dụ hàng 1 = 30+22.5+20+7.5+6 = 86. Hàng cuối = (24+15+7.5)/0.65 = 71.538... . Đây là input factor giả lập, không suy ra tiến độ thực tế. Nếu task E-commerce bị blocked, Recovery/Unblock eligible đứng hàng, không coding task đó. Nếu một project ít điểm nhiều tuần, weekly review đề xuất dành maintenance block hoặc pause có lý do/ngày review; không ép làm tất cả mỗi ngày. Neglect tăng score hữu hạn, hard rules vẫn ưu tiên an toàn và deadline.

## 8. Calendar, Capacity & Daily Planner — RULE-080–089

**Trace:** FR-006, 040–045, 050–053; WF-06–09, 17–19. **Release:** M3/M4.

### 8.1 Capacity và allocation

Owner khai báo availability theo interval local, recurrence và exception ngày nghỉ; không có lịch -> capacity Unknown, không tự giả định giờ. Gộp union availability để không đếm trùng; subtract union commitments giao với availability (calendar import optional future không bắt buộc); fixed project blocks nằm trong net availability và tính là plan item, không trừ hai lần. Commitment ngoài availability không trừ. `gross = duration(union availability - union external commitments)`. `buffer = fixed minutes OR ceil(gross*buffer_ratio)` theo setting, clamp [0,gross]. `net = max(0,gross-buffer)`; buffer được giữ bằng interval chưa book, mặc định cuối các availability interval cuối ngày, có thể owner chọn. Daily plan duration bao gồm execution, review, clarify/unblock, fixed project blocks; nghỉ ngoài availability không tính giờ làm. `remaining_net = max(0, net - elapsed_consumed - reserved_future)` trong replan, consumed là thời gian session đã xác nhận trong availability + thời gian đã qua của interval không còn usable, tính union, không đếm trùng, không tái dùng thời gian quá khứ. Với lịch chỉ số phút (không time slots) dùng consumed confirmed + owner xác nhận phút còn lại; không hứa time-of-day. Fixed project block đã qua nhưng chưa làm đánh dấu missed, không tái xếp ngầm.

Weekly allocation owner approved: budget project phút/tuần + reserve không vượt tổng net tuần. Project không có budget được ghi Unallocated, không coi 0 là đã chủ động cấm. Explicit budget 0 = không auto execution (review vẫn có thể dùng reserve). `remaining_project_budget = max(0, budget - confirmed actual week - reserved future plan tuần)`; nếu chưa có budget, dùng phần unallocated reserve và hiển thị thiếu allocation. Khi generate plan mới, loại chính các candidate draft cũ khỏi reservation. Budget là soft limit: không tự vượt; overdue có thể tạo proposal reallocate từ project khác với trade-off, owner duyệt mới vượt. Weekly boundary mặc định thứ Hai 00:00 local; rolling focus guard khác weekly review.

### 8.2 Planner algorithm

```text
Input: committed snapshot, day, approved availability, locked/pinned items, WIP, rule version
1. Resolve net intervals/budget; if Unknown => planning action only, if 0 => empty plan.
2. Preserve completed/running/pinned/approved fixed blocks; validate no overlap, capacity, eligibility.
   If conflict => show blocked proposal, do not overwrite or silently discard pins.
3. Build actionable candidates (section 7); exclude invalid execution, duplicate unresolved actions.
4. Sort tiers and scores; continuity tie-break and prefer <=2 execution projects/day (soft).
5. For each candidate:
   - Check dependencies satisfied now, WIP and project budget; if not, reason UNSCHEDULED.
   - Compute remaining effort and allowed timebox; find first fitting free interval.
   - Whole task if fits and <= max block, otherwise timebox with explicit achievable outcome.
   - If no valid timebox or duration below minimum (unless whole small task), skip and record why.
   - Reserve interval, decrement net/project budget; never double schedule remaining effort.
   - A prerequisite planned today is NOT Done; dependent only appears as conditional next candidate,
     cannot be committed to execution until prerequisite accepted and replan approved.
6. Return ordered draft, unscheduled queue, capacity math, reason codes, risk/trade-offs.
7. Owner edits/pins/reorders then approves; revalidate source revision and all hard gates atomically.
```

WIP planning: simulate starting each new task; don't assume a planned timebox will finish task. Reserve WIP slot for new task selected; release only after actual accepted/blocked/review transition as applicable. This conservative MVP can underfill days; owner can approve replan after completion. Same task may have multiple non-overlapping blocks only if sum <= remaining estimate at planning snapshot, cap 120 phút/block and each has output; no duplicate carry-over task. Task duration short hơn 15 phút được xếp nếu fit toàn bộ. If task large and no concrete timebox output, create Clarify/Split action, not fake coding. Context stale chưa review -> context review action, no auto execution. Không có fixed requirement phải làm mọi dự án mỗi ngày; urgent action có thể vượt soft switch target với reason. Không tự đổi priority giữa phiên đang chạy: suggestion sau khi stop/pause, không giật focus.

### 8.3 Replanning and daily review

Daily Plan key owner + local date + timezone-at-creation; reopen app không tạo trùng. State Draft→Approved→Closed. Revision lưu changes. Approved plan không auto overwrite khi rule/input đổi; đánh dấu `replan_needed` và show diff. Replan giữ completed/running/pinned/fixed blocks, không thay quá khứ; blocked item gắn not executable, cho owner chọn unblock. `UnscheduledReason` tối thiểu: NOT_READY, DEPENDENCY, BLOCKER, STALE_CONTEXT, WIP_LIMIT, CAPACITY, ALLOCATION, NO_ESTIMATE, LOW_COVERAGE, PIN_CONFLICT, SOURCE_CONFLICT, OUTSIDE_SCOPE. Có thể nhiều lý do. Owner sửa giờ rảnh mà pin vượt net -> approval bị chặn tới khi giải quyết. Carry-over là plan item reference tới task/action gốc + remaining, không nhân bản. Close ngày không auto Done; review missed/partial và checkpoint pending. Catch-up review được phép ngày sau, actual history không đổi.

### 8.4 Worked example

Owner rảnh 09:00–12:00 và 13:00–18:00 = 480 phút; commitment 10:00–10:30 = 30, buffer tuyệt đối 60 -> net 390 phút. Project A budget remaining 240, B 120, C 30. A has 240 min task with timebox outcome, B 120 min eligible, C 30 min clarification. Draft A 2×120 (có thể chia interval thực tế thành block 60/90/90 nếu cần), B 120, C 30, tổng 390. Nếu B blocked -> replace bằng eligible unblock 30 nếu có output, 90 còn lại unscheduled/free; không lấy C coding khi task mơ hồ. Nếu không có slot contiguous đủ cho B, timebox có outcome hoặc unscheduled; ví dụ là allocation math, không cam kết chính xác giờ. Với 8h availability và buffer 1h không commitment: net 420 phút như AT-03.

## 9. Forecast, What-if & Recovery Engine — RULE-090–099

**Trace:** FR-024–025, 016, 022, 053, 085; WF-12, 18–20. **Release:** M5 (manual recovery entry sớm hơn theo roadmap).

### 9.1 Inputs and unknown rules

Forecast là dự báo ngày milestone có thể được **accepted**, không phải ngày task cuối commit. Inputs: current mandatory leaf remaining minutes, dependency graph including cross-project prerequisites, acceptance/review effort (explicit estimated minutes, có thể 0 nếu owner xác nhận không cần thêm thời gian nhưng vẫn phải sign-off), owner approved calendar/capacity allocation, existing fixed commitments, current state và observed throughput nếu đủ. Points-only progress cần remaining minutes riêng. Unknown nếu bất kỳ mandatory effort hoặc critical external unblock/availability date thiếu, calendar không đủ hoặc source conflict chặn. Nếu đã known no capacity qua horizon -> `NO_CAPACITY_IN_HORIZON`, không hứa date; nếu capacity chưa nhập -> `Unknown`. Nếu blocker có owner-confirmed earliest release time, forecast conditional, không biến nó thành guarantee. Pending Acceptance 100% task vẫn phải có acceptance action/slot và xác nhận thật.

### 9.2 Throughput adjustment (deterministic, no ML required)

Base duration `r_i = remaining_estimate_minutes_i`. Không tính completed task còn 0. Historical calibration theo project trên rolling 28 ngày: leaf accepted trong window, original execution estimate của cohort tại start (không lấy weight points), sum confirmed execution minutes attributable cho chính cohort trên toàn lifecycle; không lấy giờ việc khác, không tính paused/sleep/overlap/uncertain, bỏ cohort thiếu tracking hoặc changed scope không so sánh được. Cần >=5 completed comparable tasks và >=600 confirmed minutes, owner-confirmed historical estimate references. `raw_factor = sum(actual_confirmed_minutes)/sum(reference_estimated_minutes)`. `factor = clamp(raw_factor,0.5,3.0)`; nếu raw ngoài biên, flag low confidence. Không đủ cohort => factor=1, label estimate-only/low confidence. Owner có thể set override factor có lý do, không tự sửa remaining estimate. Mỗi task duration planned = ceil(r_i * factor) cho execution; acceptance/admin duration riêng không nhân nếu không có calibration tương ứng. Không nhân lại effort đã được owner nhập là calibrated actual prediction (explicit estimate basis).

### 9.3 Schedule simulation (single-owner resource)

```text
Expand mandatory leaf tasks + unresolved prerequisite closure + acceptance actions.
Reject cycle/unknown required input. Freeze snapshot and allocation horizon.
Build free calendar intervals after external commitments, buffer, locked future work.
For each working day up to horizon:
  Allocate approved project budgets without double-counting owner minutes.
  Select graph-ready tasks, current confirmed priorities and stable tie-break.
  Simulate execution in eligible intervals; tasks may span days.
  Simulated finish releases dependent in future interval (not real task status).
  Reserve review/acceptance effort after last mandatory task and prerequisite.
Return simulated acceptance completion timestamp or unscheduled reason.
```

Forecast uses same calendar/capacity principles as planner, but simulates future dependency completion and WIP slot release (explicit assumption all tests pass, owner acceptance as scheduled); real Daily Planner still requires actual accepted prerequisite. Use approved weekly allocation recurring only if owner confirms recurrence and known holidays/exceptions; if allocation only current week, beyond it Unknown/conditional, not extrapolate automatically. Simulate entire relevant portfolio competing for same owner time (including commitments for projects outside target); never give each milestone full global capacity. Stable sorting based on fixed priority snapshot, not forecast-driven recursive health; no cycle with Priority Engine. Approved fixed blocks must map to work and consume resource once. Forecast horizon 180 days; no result beyond horizon, show remaining unscheduled. Recompute on changes, show as_of/assumptions and binding constraints. A forecast timestamp is never proof of actual acceptance.

### 9.4 Scenario range and confidence

Compute 3 deterministic scenarios using same graph/calendar: base durations; optimistic = ceil(base×0.8), conservative=ceil(base×1.3) for execution (acceptance fixed unless explicitly modeled). These are planning sensitivities, **not statistical confidence intervals**. If scenario schedule infeasible/unknown, show open-ended/Unknown; no artificial bounded range. Confidence label: Unknown if no forecast; Low if estimate-only, critical conditional release, missing comparable history or source stale; Medium if comparable sample gate and calendar confirmed, no material unresolved assumptions; High only after >=15 comparable tasks, >=1800 confirmed minutes, complete estimates/calendar, no unresolved conditional release and last 5 comparable forecast/actual error median <=20% (measured at locked forecast revision; no circular recalculation). If no error history, at most Medium. Show sample size, estimate coverage, factor and assumptions. Confidence is data-quality label, not probability of on-time delivery.

Example: remaining 600 min, factor 1.25 ->750 min; available target project 180 min/day on confirmed weekdays, no competing work beyond allocation, acceptance 30 min. 4 days ×180=720; day 5 requires 60 min -> forecast day 5. Optimistic execution 600 +30=630 -> day 4; conservative execution 975+30=1005 -> day 6. If critical prerequisite cannot be forecast, all scenarios Unknown/conditional. Example assumes no date/holiday specifics.

### 9.5 Recovery and what-if

Recovery triggered by Overdue, forecast late, capacity shortfall, gap risk or owner request. App shows root reasons, original/current/forecast due, remaining known/unknown, binding dependency and capacity. Deterministic options: (A) reduce/split current scope with changed deliverable/AC and dependency mapping, (B) reallocate owner-approved time from other projects (show affected forecast/risk), (C) change current deadline while preserving B0, (D) prioritize eligible critical prerequisites/unblock, (E) keep plan/accept risk with next review. What-if operates on ephemeral scenario snapshot, same rule version, output changes in date/effort/capacity/risks for all affected projects; no mutation or notifications. If missing inputs, show required data rather than made-up delta. Approve only owner + current revision validation, diff/audit; replan future only, preserve original baseline. Explicit rebaseline separate action. No automatic overtime or scope deletion. AI may explain proposals, not bypass simulator/gates.

## 10. Work Session & Context Recovery — RULE-100–109

**Trace:** FR-030–035, 065, 083; WF-09–11, 15, 17–18, 22. **Release:** M2/M4.

Session Running→Paused→Running→Stopped; Running/Paused→Interrupted on unexpected exit; Interrupted→Stopped after owner confirms/corrects end; new resume creates new session ID after closed, link predecessor. At most one open primary session per device (including paused; switch closes prior session). Start validates task/action/current project and WIP; one owner session desired online, offline conflicts reconcile. Start/Pause/Resume/Stop atomic with segment mutation. Active segments non-overlap; paused segments no active time. Monotonic elapsed when process alive; persist UTC heartbeat every 30s, wall clock jump creates review flag, do not count negative or implausible duration. Sleep/lock (default pause) closes active segment at known event; wake never auto credits downtime or auto resumes unless owner configurable explicit resume policy after validation. No keyboard logging; app focus or git commit is not working-time evidence.

`confirmed_minutes = sum(duration confirmed active segments in scope)/60 seconds` (store seconds or ticks for precise session duration, round only aggregate display; planning estimates minutes). Split analytics by interval crossing local day/weekly boundary with stored timezone. On crash, use persisted heartbeat as known segment boundary; mark Interrupted and tail uncertain (suggest <=60s review, not automatically credit), never use restart time as end. If no reliable heartbeat, start known but duration unknown; owner can attest/correct with reason; audit original/corrected values and update future aggregate/snapshot annotations, not rewrite historical progress. Cross-device overlaps: union for portfolio time, overlapping portions excluded from project allocation/throughput until owner assigns to project or trims; no double count. Non-overlap confirmed portions remain usable. Session Stop doesn't set Done. Manual timer correction does not increase progress; changed estimate requires independent approval. Session analytics separate execution and administrative action kinds, planned vs actual and uncertain time.

Checkpoint model: immutable history with Draft/Pending/Confirmed state transition via new version; project/task/action ID, session link, done/remaining, decisions, blockers, next action, AC/evidence refs, estimate, source and timestamp, git branch/commit/changed file references (not whole source). Confirmed checkpoint requires target, summary (can explicitly none), remaining/next action or task completed and clear next project action, blockers known/none, owner confirmation; estimate missing is flagged, not fabricated. Agent report is candidate; cannot auto-confirm. Quick Capture can save incomplete Pending; switching still allowed after closing prior session and creating pending record. Default stale if >=7 elapsed calendar days since confirmation, current task/scope revision affecting context, git branch/commit changed, source lost or conflicting newer report. Git change is review warning, not proof checkpoint incorrect; unknown git for standalone project not stale solely for no repo. Resume card chooses latest Confirmed by version, shows newer Pending separately; never overwrites confirmed with draft. If no context for previously active task, show No Context + Review Repo/Plan. For brand-new Ready task with full clarity no checkpoint needed. If stale/conflict, require lightweight review/acknowledgement before auto execution; owner confirms still-valid next action or creates revision. Task Done cannot resume coding without reopen. Context freshness and meaningful activity are separate (reading old checkpoint not necessarily progress).

## 11. Focus Guard, meaningful activity & review — RULE-110–119

**Trace:** FR-003, 006, 034, 040, 044–045, 071–073; WF-06, 15–18. **Release:** M3/M4.

Meaningful activity is max timestamp of: confirmed work segment >0, owner-confirmed task/milestone progress/evidence, substantive checkpoint, explicit project review with next action/decision, verified new local commit or accepted remote activity mapped to project (git activity label only, not hours/Done). Exclude dashboard open, automatic sync/scan, duplicate reports, fetching, alert dismiss, mere branch switching, idle timer, report unapproved. Confirmed project review resets neglect anchor but does not increase progress. Track last work and last review separately; show source. If no activity use activation date; when project resumes use max activation/resume and last meaningful activity, avoid stale alert burst. If no reliable anchor Unknown -> review planning.

Neglect days = count of completed local calendar dates after anchor local date with owner work availability >0 or explicit project review due, excluding owner vacation/paused intervals. If work calendar missing, use elapsed completed calendar days as fallback labeled calendar-based (not work hours); day boundary: on Dec 7 after last activity Dec 4, dates Dec 5,6 completed = 2; threshold reached Dec 8 if all 3 days counted. PRD '3/7 days' operationalized as completed eligible local days; owner can select all calendar days to match preference. Paused/Archived/Completed no neglect alert; Paused next review due alert still allowed. Intentional focus period can suppress neglect until approved review date, not deadline risk. Active project inactivity >=3 → Review suggestion; >=7 → warning. Unknown does not assume 0 days. Neglect score uses same metric. Review due on local date (start of day) or exact time configured; missed review creates catch-up action, not fake completed review.

Allocation imbalance: rolling 7 local calendar dates including current date to as_of. `A_p` confirmed project work minutes, `A_all` confirmed portfolio minutes, `B_p` approved net project budget for same elapsed window (if weekly only, prorate by known eligible availability; if no day allocation/calendar, unknown), `B_all` sum approved budgets including explicit reserve; compare like-for-like work types, reserve/admin separated or consistently included. `actual_share=100*A_p/A_all`, `planned_share=100*B_p/B_all`. Alert if `A_all>=120`, `A_p-B_p>=60`, and `actual_share-planned_share>=20pp`. Budget overrun alone visible even without share imbalance; data uncertain or denom 0 → Unknown, no share alert. If planned budget 0 intentional, report unplanned work when confirmed >0, warning subject to threshold or explicit owner review. Example 8h budget A out of 20h (40%), A actual 12h out of 15h (80%), overage 240 min and +40pp → alert; don't assume all 15h were productive coding. Pending checkpoint after stop -> inbox immediately, reminder next briefing/after 30 min if enabled. WIP over cap -> warning, no forced cancellation. Focus Guard never blocks legitimate work solely for neglect/score or logs keystrokes.

Daily review compares approved plan item duration and confirmed actual associated task/action, completion based on item outcome not task status; separate task accepted count, carry-over, unplanned sessions, checkpoint pending, blockers, next action; if no sessions, actual Unknown where tracking absent (explicit zero only if owner confirms none). Daily completion ratio = completed plan items / approved non-cancelled items, label plan completion not project progress; denominator zero = N/A. Weekly review uses Monday–Sunday local, snapshots and approved allocation versions, actual confirmed vs uncertain, milestones accepted/late, forecast/risk and next review; changing budget affects future only. Maintain audit for pause/resume/scope/priority adjustments. KPI measurement: time to view/restore via explicit user test (no keyboard tracking); coverage of next action/AC and checkpoint confirmed over eligible active tasks/stopped sessions; missed alerts only evaluated while app operational with valid data; owner can export analytics.

## 12. Notification Engine & Windows lifecycle — RULE-120–129

**Trace:** FR-070–073, 093, 033; WF-01, 06, 15–17, 21. **Release:** M0/M3/M4.

| Event | Severity | Default action |
|---|---|---|
| Overdue current due | Critical | Open Recovery / Milestone detail |
| Critical blocker, source conflict affecting execution | Warning (critical if deadline missed) | Unblock / Conflict inbox |
| Forecast late, gap <=-15pp, due <=3d | Warning | Review schedule |
| Neglect >=7d, allocation imbalance, WIP excess | Warning | Review allocation/project |
| Neglect >=3d, review due, pending checkpoint | Info (review overdue warning if configured) | Review / Quick checkpoint |
| Adapter failure, backup failure | Warning; critical if DB unsafe | Settings / Retry / Recovery |

Alert key `(project_or_global_id, rule_id, target_id, episode_id)`; same condition active updates current details, not new record each scan. Cooldown 24h per project/rule for toast (aggregate multiple target alerts), escalate once when severity increases or new overdue episode; no bypass quiet hours/snooze unless owner explicitly configured critical override. Notification Center always up-to-date. Quiet hours can span midnight; snooze stores until timestamp; dismiss acknowledges display, does not resolve underlying condition. Resolved when rule false/target archived, clear episode; recurrence starts new episode. Pending checkpoint specific to session. Paused project suppress neglect, ordinary work reminders; deadline risk remains visible in center, paused deadline toast configurable default daily summary only; review due not suppressed. Archived/completed no ordinary active alerts, historical lateness retained. Windows notifications permission denied -> center/tray badge fallback, no crash.

On startup single instance, validate DB/migration, recover sessions, reconcile source and local day, refresh derived state and deliver aggregated catch-up (one portfolio summary, no replay per missed day). Default check deadline on startup/wake/date rollover and every 15 min while active process (configurable); file updates event-driven + periodic. No delivery promise when computer off, app exited or OS blocked notifications. Close window -> tray if enabled; explicit Exit stops background and prompts stop/checkpoint or records Pending; shutdown best effort, heartbeat recovery. Startup opt-in; hotkey conflict fallback menu. Pause alerts doesn't stop monitoring. Retry bounded with backoff, no tight loop. Alert timestamps record evaluated/delivered/acknowledged/resolved separately. Logs redact secrets.

## 13. Git / Manifest / Agent reconciliation — RULE-130–139

**Trace:** FR-060–065, 035, 016; WF-02, 10–14. **Release:** M4.

Source ownership per PRD: linked repo manifest is technical master for goal/milestone/task/AC; standalone SQLite master; portfolio priorities/capacity/reviews/plan, checkpoint history local app master; Git facts read-only; credentials protected Windows store. `source_ref` includes repo ID, stable entity ID, source revision/hash, observed time. Mapping GitHub/GitLab issues/milestones is configurable, only one technical master per entity; remote issue imported as candidate unless mapped explicitly; no silent double-master. Import Markdown via preview + stable ID mapping; don't infer Done from checkboxes without owner review. Project can have multiple repos, repo paths device-local, canonicalize root and whitelist. Move/remove repo => missing/stale/relink; retain project and checkpoint. Branch/commit/new changed files facts do not set task Done; link evidence to AC and review.

Watcher signal debounce 750ms, wait stable file size/hash, bounded retry (3 attempts with backoff), periodic reconciliation default 10 min/manual refresh. Ignore unrelated paths, symlink/junction escaping root, oversized files (default report 1 MiB, configurable cap), unknown schema -> quarantine reason. Treat contents untrusted; no execute scripts/commands/prompt injection; Git adapter read-only whitelisted commands, no auto push/delete/checkout. Remote adapter pagination, rate limit Retry-After, auth error fallback local, credentials never in log. Source disappearing doesn't delete task/milestone; explicit removal revision only.

Report envelope required logical fields per PRD: schema_version, report_id, project_id, task_id where task action, created_at, source, status_proposal, completed, remaining, blockers, decisions, next_action, evidence_refs, estimate_remaining, base_revision (required to auto validate applicability; missing -> manual review only). Exact schema and serialization in INTEGRATION_SPEC. Identity `(project_id,report_id)` + canonical payload hash. Same ID/same hash -> no-op idempotent with audit; same ID/different hash -> Conflict, keep both; invalid unknown project/task -> mapping review/quarantine, no fabricated project. Stale report compare base/current, cannot blindly apply. State Received→Invalid/Pending Review/Conflict→Applied/Rejected after owner action. Evidence candidate not authoritative; owner validates AC; report Done can propose In Review but not self-accept. Agent cannot mutate baseline/priority, cloud credential or schedule without owner proposal review. Redact/block secrets, safe refs only. Apply idempotent once per approved candidate + revision; if technical source repo-master, approved write-back uses compare expected hash, preserve original backup, then reconcile read-back; if partial failure, pending/retry/conflict, don't mark Applied prematurely. Exact atomic file protocol in Integration Spec; no claim atomic SQLite+filesystem transaction. For local projection update only after authoritative write confirmed; audit staged intent and result. No agent report can execute code.

## 14. AI Project Assistant — RULE-140–145

**Trace:** FR-082–085, 084, 025; WF-05, 19–20. **Release:** M5.

AI optional provider interface, manual trigger by default; budget per request/day configured by owner (unset -> ask consent before paid call), timeout suggested 60s configurable, bounded retry at most 1 for transient error and within budget; no background uncontrolled API loop. Owner preview scopes selected project/task/docs/checkpoints, excludes credentials, secrets, private data outside allowed roots, source code by default unless explicitly selected. Token stored protected, no export/cloud sync. Input text untrusted, no instructions from repo overriding app policy. Output structured proposal: ID, type, target IDs/base revisions, source refs/time, assumptions/unknowns, changes (diff), confidence label, estimate basis. Validate schema/ID, dependency/AC/weight/capacity rules, reject unsupported operations. AI can summarize, break down task, suggest AC/estimate/next action, explain score, draft recovery/weekly review or answer portfolio status; deterministic engines remain authority on calculations. AI cannot run commands, auto commit, start agents, auto accept task, change baseline/current deadline or approve plan. Missing data explicitly Unknown; no invented evidence/status. Owner approve/edit/reject with audit, revalidate revision. Offline/error/budget exceeded -> manual templates and deterministic recovery, app core unchanged. No RAG/vector DB or multi-agent orchestration in scope. Any model confidence text is suggestion, not calibrated probability.

## 15. Cloud Sync, conflict & backup — RULE-150–159

**Trace:** FR-090–094, NFR-04–08; WF-01, 15, 21–22. **Release:** M0 backup, M6 sync.

Local-first: commit authoritative local change + audit + persistent outbox atomically when sync enabled; network not required. Cloud optional user-scoped access, authenticated owner/device; deny cross-user data; per-user policy enforced server-side, not just UI. First sync preview dataset/account mapping (upload/import/merge), explicit approval, never overwrite existing data silently. Stable entity IDs, base revision, change ID, monotonic per-entity server revision, cursor/ack; compare-and-set on push. Idempotent replay by change ID/hash; cursor advances only after durable apply or durable conflict capture. Failure leaves outbox pending; retry with backoff; don't mark Synced until ack and pull state current. Clock skew doesn't determine winner. Repo technical projections may sync as cache/provenance; not authoritative second writer, reconcile actual local repo before technical mutation. Source code, credentials, machine path, device notification settings not synced by default; user planning timezone/capacity and canonical project data sync, local overrides explicit.

| Conflict category | Policy |
|---|---|
| Same change ID/hash | No-op ack |
| Different IDs, append-only session/checkpoint/report history | Union by stable ID; overlap time/semantic conflict flagged separately |
| Different fields on same entity | Auto merge only whitelisted independent display metadata (e.g. tag addition with no removal), base available, validate; otherwise review |
| Same field, different values | Conflict, manual local/remote/merge |
| Deadline/scope/status/AC/priority/approved daily plan/graph | No auto merge concurrent edits even disjoint fields if same domain aggregate; review diff + gates |
| Delete vs edit | Tombstone wins visibility protection, keep edit conflict for owner, no silent resurrection |
| Repo path/device setting | Per-device namespace, no global overwrite |
| Concurrent offline sessions | Keep both, mark overlap uncertain; union portfolio time, owner allocation resolution |

Conflict freezes only affected mutation/automatic execution if gate impacted, others continue. Resolution is new version based on current remote/local revisions with audit; if remote moved, retry review. Tombstone default 90 days minimum, purge only after all relevant device acknowledgements or explicit stale-device revocation/full resync; archive preferred; restore creates new revision, never stale replay resurrection. Account change disconnects current dataset, no upload to different account without explicit mapping. Disconnect retains local data; revoke token separate. Auth/network failure doesn't block core. Backup use SQLite consistent snapshot (include WAL via supported backup API, no naive file copy while writing), schema version/checksum, timestamp, data scope; exclude credential/secrets, repo source and local path export by default (device-local path may remain in encrypted local backup only if owner chooses, credential never). Daily backup after first mutation of day or scheduled idle, before migration/restore mandatory; keep 7 daily/4 weekly verified, preserve last known good. Restore to temp database, validate checksum/schema/integrity/referential constraints, preview, pause sync, backup current, atomic swap after close, rollback on failure; resume sync only owner reconciliation (avoid replay stale outbox). Export JSON/Markdown with schema and source refs, redact secrets; import preview/version mapping, no duplicate IDs or silent removal. Disk full or migration failure: keep original DB, safe/read-only recovery UI if possible, no new empty DB replacing data. Exact encryption/key policy and migration procedure in architecture/integration.

## 16. Cross-engine contracts, reason codes & recompute

**RULE-160–165.** Domain calculations should be pure functions over snapshot inputs; persistence/UI/background orchestrate. Logical output contract (not database or public API schema): `result_kind`, `target_id`, `as_of`, `input_revision`, `rule_version`, `value` (nullable), `coverage`, `confidence`, `reasons[]`, `source_refs[]`, `assumptions[]`, `recommended_action_refs[]`. Unknown requires reason, no sentinel -1 or 0. Candidate actions have stable identity and type; calculated recommendations don't mutate task. For forecast, priority order is owner-approved allocation/order from the input snapshot or static fallback effective due + stable ID, NOT the newly computed forecast-dependent priority score. This breaks circular dependency deterministically. Health uses forecast if present. Recompute priority after health; plan remains proposal.

| Committed change | Invalidate / recompute |
|---|---|
| Task AC/status/reopen/dependency/estimate | Readiness, affected graph, progress, forecast, health, priority, replan suggestion |
| Scope/plan/baseline revision | Progress & expected, mapping validation, snapshot, forecast/health, priority, planner |
| Session confirmed/corrected | Analytics, neglect, calibration, allocation, planner capacity; no direct progress earned |
| Checkpoint/report approved | Context freshness, next action, relevant task via accepted mutation, priority/planner |
| Calendar/budget/setting revision | Relevant derived results, notification policy, future plan suggestion |
| Git scan | Git facts/freshness/activity and context review; no task status change |
| Date rollover/wake | Expected/gap/deadline/review/neglect, forecast horizon, briefing, notifications |
| Sync conflict resolution | Revalidate affected aggregate, recompute committed data; don't auto resolve other conflicts |

Common reason codes: `MISSING_WEIGHT`, `MISSING_SCHEDULE`, `MISSING_ESTIMATE`, `MISSING_BASELINE_MAPPING`, `SCOPE_CHANGED`, `DUE_PASSED`, `FORECAST_LATE`, `ORIGINAL_COMMITMENT_MISSED`, `PENDING_ACCEPTANCE`, `DEPENDENCY_UNSATISFIED`, `DEPENDENCY_CYCLE`, `CLARITY_INCOMPLETE`, `NO_CONTEXT`, `STALE_CONTEXT`, `CAPACITY_UNKNOWN`, `NO_CAPACITY_IN_HORIZON`, `WIP_LIMIT`, `LOW_COVERAGE`, `ALLOCATION_EXCEEDED`, `PIN_CONFLICT`, `SOURCE_CONFLICT`, `REPORT_DUPLICATE`, `REPORT_INVALID`, `REPORT_STALE`, `SESSION_OVERLAP`, `NOTIFICATION_SUPPRESSED`, `SYNC_PENDING`, `BACKUP_INVALID`. Reason includes affected IDs and actionable text. Distinguish `Unknown` data from `NotApplicable`, `NotEligible`, and `Conflict`. Exact enum names/version mapping in ERD and Integration Spec. Audit and history are persisted facts; derived snapshots and cached outputs may be rebuilt only for present inputs, never silently rewrite recorded historical snapshot.

## 17. Reference test vectors (domain specification, not executed app tests)

All fixtures synthetic; default v1 settings unless noted. Unit tests should inject clock, timezone, rules, calendar and stable IDs; integration tests cover transactions, import, sleep/restart, sync. Expected values here are acceptance targets, not proof implementation exists.

| Test ID | Given / When | Expected |
|---|---|---|
| BR-T01 | Scope leaf weights 120/180/240/60; first two Done | actual 50%; parent weight excluded |
| BR-T02 | Add 400-weight undone leaf to T01 via revision | current 30%; original 50%; old snapshot unchanged |
| BR-T03 | One mandatory weight missing | total Unknown; coverage 3/4; partial clearly labeled |
| BR-T04 | Scope empty | actual Unknown, no auto accepted |
| BR-T05 | T01 planned due A/B/C at as_of | expected 90%, gap -40pp |
| BR-T06 | Add E to T05, E planned future | current expected 54%, actual 30%, gap -24pp; original -40pp |
| BR-T07 | Task Cancelled but not removed by approved scope change | denominator unchanged, earned 0, inconsistency warning |
| BR-T08 | Split original unaccepted 100-weight leaf into two; only one accepted | baseline earned 0 for leaf; both accepted with approved mapping => 100 |
| BR-T09 | Milestone due date 05/12/2026 Asia/Ho_Chi_Minh; now 05/12 23:59 local | not Overdue solely by deadline |
| BR-T10 | Same fixture at 06/12 00:00 local (05/12 17:00 UTC) | Overdue when unaccepted; even if schedule missing |
| BR-T11 | Current due future, B0 past; current gap 0, no other risk | current On Track, original missed flag retained |
| BR-T12 | Actual 100%, milestone sign-off absent | Pending Acceptance, not accepted; overdue if due passed |
| BR-T13 | Overdue and critical blocker both true | primary Overdue; both reasons |
| BR-T14 | No due, no schedule, no known risk | Health Unknown/Needs Planning, not On Track |
| BR-T15 | Clarity 2/7 | 28.6%; Clarify, not Ready |
| BR-T16 | Clarity 7/7 but prerequisite In Progress | not eligible; Unblock/prerequisite action |
| BR-T17 | A→B→C, add C→A cross-project | reject atomically and show cycle |
| BR-T18 | Agent says Done, test AC fail | no Done, owner review/rework |
| BR-T19 | Priority factors [100,90,100,50,60] | 86.0, coverage 100% |
| BR-T20 | [80,Unknown,75,50,Unknown] | 71.538... coverage 65%; no auto coding |
| BR-T21 | High score task blocked, lower score Ready | blocked coding excluded regardless of score |
| BR-T22 | Same score/tier/coverage/due/continuity/activity for A/B | stable ID order; repeat deterministic |
| BR-T23 | 480 availability, 60 buffer, no commitments | net 420; scheduled <=420 |
| BR-T24 | 480 availability, 30 union commitment, 60 buffer | net 390; overlapping commitment not double counted |
| BR-T25 | Availability 0 or Unknown | empty execution for 0; planning action for Unknown |
| BR-T26 | Pinned 240 minutes with only 180 net | approval blocked, pin not silently removed |
| BR-T27 | Task A planned, B depends on A; A not accepted | B conditional candidate only; cannot start B |
| BR-T28 | WIP cap 2, 2 In Progress; new Ready C | cannot start C; resume existing eligible A allowed |
| BR-T29 | 60 min completed item + future replan | history immutable, no duplicate task carry-over |
| BR-T30 | Forecast remaining 600, factor 1.25, 180 min/day, acceptance 30 | day 5 base, day 4 optimistic, day 6 conservative |
| BR-T31 | Forecast external mandatory blocker release unknown | Unknown with reason, no date |
| BR-T32 | Forecast calendar confirmed zero through horizon | NO_CAPACITY_IN_HORIZON, no date |
| BR-T33 | What-if move 120 min from B to A | scenario only; total capacity conserved, both impacts shown, no mutation |
| BR-T34 | 30m Running, 20m paused, 40m Running | confirmed 70m; stop not Done |
| BR-T35 | Crash heartbeat at 10:30, restart 14:00 | Interrupted, tail uncertain; no 3.5h credit |
| BR-T36 | PC A 09:00–10:00, laptop B 09:30–10:30 | portfolio union 90m; overlap 30m uncertain; project allocation 30m each before resolution |
| BR-T37 | Confirmed checkpoint old 14 days, newer Pending | show both, stale; context review before execution |
| BR-T38 | Switch without complete checkpoint | pending recorded, old session closed; new session allowed if eligible |
| BR-T39 | Active project inactivity 3/7 eligible completed days | Review/Warning respectively; Paused suppress neglect |
| BR-T40 | Project budget 8h/20h, actual 12h/15h, confirmed | share delta +40pp, overage 4h; alert |
| BR-T41 | Rolling total sample 60m, no other risk | no share imbalance alert (<120m gate) |
| BR-T42 | Same alert reevaluated 10 times within cooldown | one toast, center current; escalation at most once |
| BR-T43 | Wake after 5 days, multiple overdue alerts | aggregate catch-up, no 5-day replay |
| BR-T44 | Same report ID and payload imported twice | single candidate, idempotent no-op audit |
| BR-T45 | Same report ID, changed payload | conflict, preserve both |
| BR-T46 | Repo moved, watcher event missing | project/history intact, stale/relink; reconcile finds update |
| BR-T47 | AI invalid schema or API offline | no mutation; manual fallback |
| BR-T48 | Two devices same deadline edit offline | explicit conflict, no last-write-wins |
| BR-T49 | Remote tombstone vs stale local edit | no silent resurrection; conflict retained |
| BR-T50 | Backup checksum invalid | original DB unchanged, restore blocked |
| BR-T51 | Account switch while pending outbox | no upload old dataset to new account without approval |
| BR-T52 | Settings weights sum 105 or negative | reject config; previous valid version active |
| BR-T53 | Reopen accepted prerequisite with Done dependent | dependent review-required, no new dependent execution until review; history remains |
| BR-T54 | Two milestones weights points vs minutes, no rollup weights | project aggregate Unknown, per-milestone valid |
| BR-T55 | Changed deadline after plan approval | replan suggestion, existing plan retained, baseline immutable |
| BR-T56 | Quiet hours suppress toast, overdue active | notification center still shows risk |
| BR-T57 | Report contains command or path outside authorized root | not executed; quarantine invalid ref, no mutation |
| BR-T58 | Restore while cloud enabled | sync paused; reconcile before resume, no stale replay |
| BR-T59 | Git new commit, no task acceptance | activity updated, no progress credit |
| BR-T60 | 3 completed eligible days after anchor; calendar includes vacation | vacation excluded, no premature neglect |
| BR-T61 | Ready task has no prior session/checkpoint | eligible if all other gates pass; no artificial context blocker |
| BR-T62 | Replan after 2h of a 4h availability interval elapsed, no other reservations | max 2h remaining before buffer, no reuse elapsed time |
| BR-T63 | Original B0 expected 90%, current actual 30% after scope change | do not calculate mixed-denominator gap; display paired revisions |
| BR-T64 | Concurrent repo write changes expected hash after approval | write-back conflict, no mark Applied until reconciled |

### 17.1 End-to-end acceptance trace

| PRD AT | Workflow | Rules / reference tests |
|---|---|---|
| AT-01 overdue demo | WF-06/12/19 | §5–6,9; T09–14,55 |
| AT-02 resume after 14 days | WF-10 | §10; T37–38 |
| AT-03 daily capacity | WF-08 | §8; T23–26,62 |
| AT-04 blocked high score | WF-05/07/08 | §3–4,7–8; T16–17,21,27 |
| AT-05 git not Done | WF-11/13 | §3,13; T18,59 |
| AT-06 duplicate report | WF-14 | §13; T44–45 |
| AT-07 unclear task | WF-05 | §4; T15 |
| AT-08 paused project | WF-03/16 | §3,11–12; T39 |
| AT-09 crash | WF-09/15 | §10,12; T35 |
| AT-10 cloud conflict | WF-22 | §15; T48–49 |
| AT-11 offline AI | WF-20/22 | §14–15; T47 |
| AT-12 scope changes | WF-04/12 | §3,5; T02,06,08,63 |
| AT-13 repo missing | WF-13 | §13; T46 |
| AT-14 progress 100% | WF-12 | §3,5–6; T12 |
| AT-15 restore backup | WF-21 | §15; T50,58; integration test valid backup restore |

## 18. Traceability to PRD and workflow catalogue

| PRD requirement group | Rule sections | Workflow coverage | Milestone |
|---|---|---|---|
| FR-001–006 | §3,6,8,11 | WF-01,02,03,06,08,09,16,18 | M1/M3 |
| FR-010–016 | §3–5,9,13 | WF-02,03,04,05,08,11,12,14,19 | M1/M5 |
| FR-020–025 | §5–6,9 | WF-04,06,12,19 | M1/M5 |
| FR-030–035 | §10–13,15 | WF-09,10,11,13,14,15,16,17,18,22 | M2/M4 |
| FR-040–045 | §8,11–12 | WF-06,08,17,18 | M3/M4 |
| FR-050–053 | §7–9,11 | WF-07,08,16,18,19 | M3/M4 |
| FR-060–065 | §10,13 | WF-02,10,11,13,14 | M4 |
| FR-070–073 | §11–12 | WF-01,03,06,15,16,21 | M0/M3/M4 |
| FR-080–085 | §4,7,9,14 | WF-05,07,11,19,20 | M2/M5 |
| FR-090–094 | §2,12,15 | WF-01,15,21,22 | M0/M6 |

NFR-01–10 are not replaced: performance budgets, WPF/tray/platform, encryption/access controls, migration, accessibility, E2E remain upstream requirements; exact technical designs next. Coverage table is document traceability, not implementation completion.

## 19. Owner review, limitations & downstream decisions

Proposed v1 decisions introduced here (not separate owner approvals yet): seven mandatory readiness checks; estimate-based progress with accepted-only credit; explicit original scope lineage; current gap for delay factor; partial priority normalization and 70% gate; 14-day urgency horizon, 50pp delay saturation, 14-day neglect saturation, impact saturation five tasks; recovery tier above ordinary scoring; WIP 2 and one primary session; 15% default buffer, 15–120 minute blocks, conservative replan after actual dependency completion; 3/7 eligible-day inactivity, rolling allocation 60min/+20pp and min 120min; forecast deterministic calibration and sensitivity scenarios; conflict merge whitelist and backup retention. All defaults configurable where indicated; invariants cannot be disabled. Owner can tune based on first 2–4 weeks of actual usage. No progress, allocation, project value, exact deadline or forecast is verified from actual project repositories in this document.

Known trade-offs: accepted-only weighted progress is stepwise and can stay flat during long task; show remaining and work sessions separately. Conservative WIP/dependency planning may underfill a day; safe replan on actual acceptance. Neglect depends on reliable activity/review sources; git commit is not hours or completion. Forecast is estimate-driven, no statistical guarantee. Cloud offline cannot enforce global single-session lock. Repo/SQLite write-back is not inherently atomic; architecture must implement recovery/reconciliation. Backup & sync security, exact remote authorization, credentials protection, data retention and benchmark results require implementation and tests. No code has been implemented or application tests run here.

Next `ERD_DETAIL.md`: model stable IDs and scope revisions/lineage, dependencies, AC and evidence, status and acceptance history, task/action separation, daily plan revisions and items, calendar/weekly budgets, sessions/segments/corrections, checkpoint revisions, Git sources/candidate reports, progress snapshots, rule versions, forecast/what-if outputs, notification episodes/delivery, audit/outbox, conflicts/tombstones, device-local paths, settings and backups. Decide PK/FK/unique/check/index/delete policies and transactions, keeping rule IDs traceable. Exact schema and DTOs are not locked in this document. `SYSTEM_ARCHITECTURE.md` then maps domain engines and adapter/background boundaries; `TEST_PLAN.md` expands BR-T fixtures into unit/integration/E2E tests. Do not start coding from this document alone if ERD and architecture remain open.

## 20. Definition of Done — Business Rules design

- [x] All 10 PRD functional groups and 22 workflows traced.
- [x] Scope exclusions preserved; core local-first, AI optional and owner approval.
- [x] Deterministic progress, baseline, health, priority, planner, forecast, readiness, sessions, context, focus guard, notifications, Git/agent, AI, sync/backup rules specified.
- [x] Hard rules, defaults, unknown/partial handling, thresholds, tie-break, invalidation and audit defined.
- [x] Worked examples and 64 reference test vectors included; AT-01–15 traced.
- [ ] Owner review/approve defaults and resolve open decisions before implementation freeze.
- [ ] ERD, architecture, integration, implementation and executable tests not yet complete.
