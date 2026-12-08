# PROJECT OS — User Workflow Specification

**Version:** 1.0 | **Ngày:** 07/12/2026 | **Status:** Draft for owner review  
**Owner:** Phạm Quốc Tiến | **Dependency:** PRODUCT_REQUIREMENTS.md v1.0  
**Platform:** Windows Desktop, local-first

## 1. Mục đích và phạm vi

Tài liệu mô tả hành vi end-to-end của Project OS: người dùng bắt đầu ở đâu, hệ thống xử lý gì, quyết định nào cần owner duyệt, kết quả được lưu ở đâu về mặt nghiệp vụ, và cách phục hồi khi có lỗi. Đây là đặc tả workflow, không phải thiết kế database, API hoặc wireframe cuối cùng. Mọi FR trong PRD đều được giữ lại, kể cả AI, forecast và cloud sync; phân kỳ không có nghĩa là loại bỏ.

Ngoài phạm vi: multi-agent tự điều phối toàn phần, AI tự quyết ưu tiên, mobile/web dashboard, team management, keylogging, RAG/vector database, Gantt nâng cao.

### 1.1 Quy ước
- **Owner:** người quyết định mục tiêu, ưu tiên, nghiệm thu, revision và thay đổi dữ liệu quan trọng.
- **App:** quản lý workflow, kiểm tra điều kiện, lưu dữ liệu, tổng hợp và đề xuất.
- **Agent:** Codex/Claude hoặc công cụ khác gửi báo cáo; không có quyền tự nghiệm thu hay sửa baseline.
- **Adapter:** Git, file watcher, remote Git, AI provider, cloud sync; lỗi adapter không chặn core.
- **Candidate:** thay đổi đề xuất chưa được duyệt; không được tính vào tiến độ đã xác nhận.
- **Unknown:** thiếu dữ liệu; khác với 0, false hoặc Done.
- **Evidence:** liên kết tới commit, test, MR/PR, tài liệu hoặc xác nhận owner; không mặc nhiên chứng minh mọi AC đạt.
- Các giá trị thời gian, ngưỡng, score và WIP lấy từ PRD, configurable; mapping và công thức chi tiết thuộc BUSINESS_RULES.md.

### 1.2 Nguyên tắc UX xuyên suốt
1. Mỗi màn hình phải giúp trả lời: đang ở đâu, vấn đề gì, bước tiếp theo là gì.
2. Không yêu cầu nhập lại dữ liệu đã có trong Git/report; owner chỉ bổ sung phần thiếu.
3. Không ép người dùng làm mọi dự án mỗi ngày; ưu tiên theo capacity và mục tiêu.
4. Không che giấu thiếu dữ liệu, xung đột, trễ deadline hoặc checkpoint cũ.
5. Tách rõ đề xuất và dữ liệu đã xác nhận; thao tác rủi ro cần preview/approval.
6. Offline-first; lưu draft, phục hồi và hiển thị trạng thái lỗi có hành động tiếp theo.
7. Không tự chạy lệnh trong report, không đọc ngoài thư mục được cấp quyền, không gửi secret cho AI/cloud.

## 2. Bản đồ trải nghiệm tổng thể

```mermaid
flowchart TD
    A[Windows startup hoặc mở app] --> B{Đã onboarding?}
    B -->|Chưa| C[Onboarding và import project]
    B -->|Rồi| D[Recovery và reconciliation]
    C --> E[Command Center]
    D --> E
    E --> F[Daily Briefing]
    F --> G[Draft Daily Plan]
    G --> H[Owner approve hoặc chỉnh]
    H --> I[Start hoặc Resume Task]
    I --> J[Work Session]
    J --> K{Tiếp theo?}
    K -->|Đổi project| L[Checkpoint hoặc pending]
    L --> I
    K -->|Review task| M[Evidence và acceptance]
    M --> N[Progress và health cập nhật]
    N --> G
    K -->|Kết thúc ngày| O[Daily Review]
    O --> P[Ngày mai]
    E --> Q[Weekly Review hoặc Recovery Plan]
    Q --> G
    E --> R[Project Detail / Planning / Settings]
```

### 2.1 Navigation và entry points
| Entry | Đích | Hành động chính |
|---|---|---|
| System tray Open / hotkey | Command Center | Nắm toàn portfolio |
| Tray Today | Today | Plan và task tiếp theo |
| Tray Quick Checkpoint | Checkpoint editor | Lưu nhanh ngữ cảnh |
| Notification click | Project/Task/Recovery tương ứng | Giải quyết nguyên nhân |
| Portfolio card | Project Detail | Milestone, task, progress, evidence |
| Resume action | Resume card | Khôi phục ngữ cảnh trước khi làm |
| Inbox | Report/Conflict/Checkpoint review | Xác nhận dữ liệu chờ xử lý |
| Review | Daily / Weekly Review | Reconcile và điều chỉnh |
| Settings | Local, integration, privacy, backup | Cấu hình và bảo trì |

### 2.2 Các trạng thái độc lập
| Đối tượng | Trạng thái | Ý nghĩa |
|---|---|---|
| Project lifecycle | Draft, Active, Paused, Completed, Archived | Quyết định có tham gia execution hay không |
| Health | On Track, At Risk, Overdue, Blocked, Unknown | Đánh giá rủi ro, không thay lifecycle |
| Task | Backlog, Ready, In Progress, Blocked, In Review, Done, Cancelled | Trạng thái thực thi |
| Session | Running, Paused, Stopped, Interrupted | Theo dõi thời gian thực |
| Checkpoint | Draft, Confirmed, Pending | Mức độ xác nhận ngữ cảnh |
| Daily plan | Draft, Approved, Closed | Vòng đời kế hoạch; revision lưu riêng |
| Import/report | Received, Invalid, Pending Review, Applied, Rejected, Conflict | Kết quả tiếp nhận |
| Cloud sync | Disabled, Offline, Pending, Syncing, Synced, Conflict, Error | Trạng thái kết nối, không thay task |

Các tên trạng thái phụ là đề xuất workflow, sẽ chuẩn hóa trong ERD/Business Rules. Pending Acceptance là nhãn milestone chưa nghiệm thu dù task đạt 100%, không tự đồng nhất với Done.

## 3. Workflow catalogue

| ID | Workflow | Release |
|---|---|---|
| WF-01 | First launch & onboarding | M0–M1 |
| WF-02 | Project registration & plan import | M1, M4 |
| WF-03 | Project lifecycle & portfolio review | M1 |
| WF-04 | Roadmap, baseline & scope revision | M1 |
| WF-05 | Task creation, clarity & dependency | M1–M2 |
| WF-06 | Morning briefing & health dashboard | M1–M3 |
| WF-07 | Priority evaluation & override | M3–M4 |
| WF-08 | Daily planning & replanning | M3–M4 |
| WF-09 | Start / Pause / Resume / Stop session | M2, M4 |
| WF-10 | Checkpoint & project switching | M2, M4 |
| WF-11 | Task execution, blocker & acceptance | M1–M2 |
| WF-12 | Milestone acceptance & progress | M1 |
| WF-13 | Git monitoring & remote adapter | M4 |
| WF-14 | Agent report ingestion & reconciliation | M4 |
| WF-15 | Background lifecycle & crash recovery | M0–M2 |
| WF-16 | Focus Guard & notification center | M3–M4 |
| WF-17 | Daily review & carry-over | M3 |
| WF-18 | Weekly review & allocation | M4 |
| WF-19 | Forecast, what-if & recovery | M5 |
| WF-20 | AI Project Assistant | M5 |
| WF-21 | Backup, restore & settings | M0 |
| WF-22 | Cloud sync & conflict resolution | M6 |

## 4. Workflow chi tiết

### WF-01 — First Launch & Onboarding
**FR:** 001, 005, 006, 090, 093, 070. **Actor:** Owner, App. **Trigger:** lần mở đầu tiên hoặc thiết lập chưa hoàn thành.

**Preconditions:** app chạy được trên Windows, local data store có thể mở hoặc tạo mới.

**Main flow:**
1. App kiểm tra single instance, DB schema, cấu hình và khả năng đọc/ghi; tạo DB nếu chưa tồn tại.
2. Hiện Welcome: giải thích dữ liệu local, phạm vi đọc repo, startup/tray, AI/cloud tùy chọn.
3. Owner chọn timezone, workday, giờ rảnh, buffer, quiet hours, theme; có thể dùng mặc định và sửa sau.
4. Owner chọn tạo project thủ công, chọn repo hoặc import plan (import tự động nâng cao ở M4).
5. App mở WF-02; có thể thêm nhiều project liên tiếp hoặc bỏ qua.
6. Owner xem danh sách dự án, xác nhận review date, trạng thái và capacity.
7. App lưu onboarding progress và mở Command Center. Nếu chưa có project, hiện CTA Add Project, không hiển thị số liệu giả.

**Alternatives:** DB lỗi → màn hình recovery/read-only nếu khả dụng, không ghi đè; bỏ qua repo/AI/cloud → core vẫn dùng; thoát giữa onboarding → lưu draft và tiếp tục lần sau; startup permission bị từ chối → mở thủ công.
**Postconditions:** settings được lưu; trạng thái onboarding rõ; không tạo project trùng do retry.
**Acceptance:** mở app offline, tạo project không repo; restart giữ cấu hình; không tự bật startup hoặc cloud khi chưa chọn.

### WF-02 — Project Registration & Plan Import
**FR:** 001, 004, 005, 010–012, 016, 060–064. **Trigger:** Add Project / Import / Relink.

**Main flow:**
1. Owner nhập tên, goal, mô tả, tag, value, status, review date; chọn standalone hoặc repo-linked.
2. Nếu linked, owner chọn thư mục; app xác định Git root, kiểm tra repo đã được gắn và cho phép nhiều repo trong một project.
3. App chỉ đọc file được chọn hoặc manifest được cấu hình; nhận diện PLAN/TASKS/ARCHITECTURE và liên kết tài liệu.
4. Parse thành candidate: goal, milestone, phase, task, dependency, estimate, date, AC, next action. Markdown mơ hồ hoặc ID thiếu được đánh dấu cần review.
5. Preview diff: New / Changed / Unchanged / Missing / Conflict; owner mapping ID ổn định, chọn bản ghi cần import.
6. App validate quan hệ, cycle, date và source ownership; owner xác nhận baseline theo WF-04.
7. Commit dữ liệu theo transaction và audit; mở Project Detail. Các trường thiếu tạo Needs Planning; task chưa ready nằm Backlog.

**Alternatives:** repo đã tồn tại → mở project/link hiện có hoặc xác nhận cấu hình chia sẻ có chủ đích; repo không phải Git → standalone hoặc chọn lại; malformed file → quarantine/preview lỗi; import lặp → idempotent; file thiếu task cũ → không tự xóa; mất repo → giữ project, đánh dấu stale và relink; lỗi giữa commit → rollback.
**Postconditions:** project và mapping được lưu, source rõ, không có hai nguồn master độc lập.
**Acceptance:** import hai lần không nhân đôi task; owner thấy diff trước thay đổi; không tự mark Done từ checkbox Markdown chưa được xác minh.

### WF-03 — Project Lifecycle & Portfolio Review
**FR:** 001–006, 015, 051, 071. **Trigger:** Projects / Command Center / đổi trạng thái.

**Main flow:**
1. App hiển thị tổng số theo lifecycle; filter/search/sort theo priority, health, deadline, last activity, review due.
2. Owner mở Project Detail: goal, milestone hiện tại, timeline, actual/expected, blocker, next action, session, repo/docs, freshness.
3. Owner chọn lifecycle action; app hiển thị tác động tới plan, session và cảnh báo.
4. Draft → Active: yêu cầu goal, review date và kế hoạch tối thiểu hoặc đưa vào Needs Planning; thiếu dữ liệu không được tự xếp task execution.
5. Active → Paused: checkpoint phiên đang chạy hoặc pending, lưu lý do và ngày review; loại execution khỏi plan đề xuất, không xóa deadline.
6. Paused → Active: review baseline, task, context, capacity; replan phần còn lại.
7. Active/Paused → Completed: owner xác nhận goal/deliverable và các milestone bắt buộc; nếu chưa đạt, hiển thị phần thiếu.
8. Archive: xác nhận tác động, giữ lịch sử, loại khỏi hàng đợi; restore về lifecycle phù hợp trước đó hoặc Draft nếu cần review.

**Alternatives:** session đang Running → WF-09/10 trước khi pause/archive; plan có item pinned → yêu cầu xử lý rõ, không silent remove; project overdue nhưng paused → vẫn hiển thị overdue, chỉ review reminder theo rule, không neglect spam.
**Postconditions:** lifecycle audit, review date và daily plan revision nếu cần; health vẫn độc lập.
**Acceptance:** archive/restore giữ dữ liệu; paused không tự sinh coding task; filter không biến Unknown thành 0%.

### WF-04 — Roadmap, Baseline & Scope Revision
**FR:** 010–016, 020–023, 025. **Trigger:** Planning, import hoặc chỉnh milestone.

**Main flow:**
1. Owner tạo goal → milestone → phase tùy chọn → task/subtask hoặc backlog chưa lập lịch.
2. Với milestone, xác định deliverable, AC, start, baseline due, current due, task weight/estimate và lịch dự kiến.
3. App kiểm tra dependency, thiếu weight, lịch không hợp lệ, duplicate parent/child và capacity sơ bộ.
4. Owner xem preview phạm vi, lịch, expected progress coverage và chốt baseline revision đầu tiên.
5. Trong quá trình làm, mọi thay đổi scope/estimate/due có diff và lý do; forecast được hiển thị riêng.
6. Owner approve revision; app lưu before/after, cập nhật current plan và tính lại snapshot mới; không sửa snapshot lịch sử.
7. Nếu linked repo là master, thay đổi kỹ thuật chỉ hoàn tất khi approved write-back hoặc source reconciliation thành công; nếu thất bại giữ trạng thái pending/conflict.

**Alternatives:** thiếu estimate/schedule → actual/expected Unknown hoặc partial coverage; backlog không có lịch → không tự gán deadline; đổi baseline có chủ đích → tạo revision mới giữ cam kết ban đầu; cycle → chặn và chỉ đường dependency.
**Acceptance:** thay đổi scope không viết lại lịch sử; baseline/current/forecast luôn phân biệt; owner nhìn thấy tác động trước khi duyệt.

### WF-05 — Task Creation, Clarity & Dependency
**FR:** 012–014, 080–082. **Trigger:** Add Task / Needs Clarification / import.

**Main flow:**
1. Tạo task ID ổn định, title, milestone, mô tả, input/output, AC, next action, estimate/remaining, dependency, tài liệu.
2. App đánh giá checklist Definition of Ready: goal, scope, input/output, dependency, AC, next action, estimate. Hiện từng mục đạt/thiếu và score.
3. Nếu thiếu mục bắt buộc → Backlog/Needs Clarification; đề xuất action Clarify có timebox, liên kết task gốc.
4. Owner làm rõ thủ công hoặc gọi AI theo WF-20; xem diff trước apply; nếu chia subtask, chỉ task lá được tính progress.
5. App validate dependency finish-to-start và cycle, kể cả cross-project.
6. Khi readiness gate đạt, task có thể Ready; nếu dependency chưa xong, task chưa eligible để execution.
7. App cập nhật danh sách việc có thể làm và trigger replan suggestion.

**Alternatives:** task quá lớn → đề xuất split, không tự nhân đôi effort; dependency blocked → tạo Unblock action nếu khả thi; AI lỗi → manual; estimate chưa rõ → clarify, không giả định 0h.
**Acceptance:** task thiếu AC không được Ready; task score cao nhưng dependency chưa Done không được auto schedule coding; clarification không tự đánh Done task gốc.

### WF-06 — Morning Briefing & Health Dashboard
**FR:** 003–005, 020–023, 040, 071, 083. **Trigger:** lần mở app đầu tiên trong ngày theo timezone hoặc manual refresh.

**Main flow:**
1. App recover session bị gián đoạn, reconcile dữ liệu local, đọc cache Git/report/cloud và refresh adapter không chặn UI.
2. Tạo summary: số project theo lifecycle, milestone overdue/at risk, review due, stale/unknown, task dangling, checkpoint pending, capacity hôm nay.
3. Với mỗi active project, hiển thị milestone hiện tại, actual/expected/gap, baseline/current/forecast due nếu có, last meaningful activity, next action và lý do health.
4. Xếp nhóm cần xử lý: deadline/recovery, blocker/clarify, execution, review. Priority Engine chỉ chấm trên dữ liệu có nguồn.
5. Owner chọn xem detail, xử lý inbox, sửa capacity hoặc mở Today; app đề xuất daily plan.
6. Nếu plan đã approved hôm nay, hiển thị plan hiện có và diff khi có thay đổi; không tạo plan mới ghi đè.

**Alternatives:** offline → cache có timestamp; chưa đủ lịch/estimate → Unknown + action bổ sung; chưa có project → Add Project; notification bị tắt → health vẫn hiện; AI summary lỗi → deterministic briefing.
**Acceptance:** sau restart trong cùng ngày không sinh plan trùng; overdue không bị che bởi score; dashboard trả lời được trạng thái portfolio trong mục tiêu 30 giây.

### WF-07 — Priority Evaluation & Override
**FR:** 050–053, 005, 081. **Trigger:** briefing, thay đổi deadline/status/dependency/capacity, manual refresh.

**Main flow:**
1. App lọc lifecycle và task eligibility trước scoring: archived/completed/cancelled không execution; paused chỉ review; blocked → unblock; mơ hồ → clarify; dependency chưa Done → chờ/gỡ dependency.
2. Thu thập urgency, delay, project value, neglect, dependency impact; ghi freshness và missing factors.
3. Tính score theo bộ trọng số có version (mặc định PRD 30/25/20/15/10); mapping và tie-break do BUSINESS_RULES quy định.
4. Hiển thị ranking, thành phần điểm, lý do, confidence, và trade-off nếu ưu tiên một dự án thay dự án khác.
5. Owner có thể pin hoặc override kèm lý do; app kiểm tra hard rules và capacity, không dùng override để bỏ qua dependency hay readiness.
6. Lưu override và phạm vi hiệu lực; gửi candidate ranking sang WF-08.

**Alternatives:** thiếu input → Needs Planning/partial confidence, không giả định zero; tie → thứ tự ổn định theo rule version; project khẩn nhưng không có task ready → ưu tiên clarify/unblock/recovery, không tạo coding task giả.
**Acceptance:** giải thích được score; override được audit; cùng dữ liệu và rule version cho cùng kết quả.

### WF-08 — Daily Planning & Replanning
**FR:** 040–044, 050–053, 006, 014. **Trigger:** morning briefing hoặc thay đổi trong ngày.

**Main flow:**
1. Owner xác nhận ngày, giờ rảnh, commitments/time block cố định, buffer; app tính net capacity không âm.
2. Lấy task ready, continuation từ checkpoint, review/clarify/unblock/recovery hợp lệ, carry-over chưa hoàn thành.
3. Áp dụng ranking, dependency, WIP, estimate còn lại và phân bổ tuần. Ưu tiên continuity khi phù hợp, không buộc mỗi project có task hằng ngày.
4. Sinh Draft Plan với thứ tự, project/task/action, duration, lý do và unscheduled queue có nguyên nhân.
5. Owner reorder/pin/điều chỉnh duration hoặc loại item; app hiển thị capacity còn lại và hậu quả đối với deadline.
6. Approve: lưu revision và kích hoạt Today. Start item gọi WF-09.
7. Khi task phát sinh, blocker hoặc thời gian bị giảm, app đề xuất diff; giữ completed/pinned, không tự làm mất lịch đã thực hiện. Owner approve revision hoặc giữ plan.

```mermaid
flowchart TD
    A[Capacity và commitments] --> C[Eligibility gate]
    B[Ranking và carry-over] --> C
    C --> D[Dependency / WIP / remaining effort]
    D --> E[Draft plan và unscheduled queue]
    E --> F{Owner duyệt?}
    F -->|Chỉnh| E
    F -->|Duyệt| G[Approved plan]
    G --> H{Có thay đổi?}
    H -->|Có| I[Preview revision, giữ pinned/completed]
    I --> F
    H -->|Không| J[Execution]
```

**Alternatives:** capacity = 0 → không coding plan, optional review nếu owner có thời gian; task quá lớn → chọn timeboxed session với output rõ hoặc split được duyệt; pinned vượt capacity → hiện conflict, yêu cầu owner giải quyết; task blocked trong ngày → đánh dấu item không khả thi, đề xuất thay bằng unblock; không đủ thời gian → unscheduled, không tự đổi deadline.
**Acceptance:** plan không vượt net capacity; carry-over không tạo task mới; completed item giữ nguyên qua replan.

### WF-09 — Work Session Lifecycle
**FR:** 030, 033, 034, 006. **Trigger:** Start Today item hoặc Start Task từ Project Detail.

**Main flow:**
1. App kiểm tra project Active, task eligible hoặc action quản trị hợp lệ; hiển thị checkpoint, estimate, AC và next action.
2. Nếu đang có session chính Running, chuyển WF-10; không chạy hai timer chính đồng thời.
3. Start: lưu session ID, task/action, device, start time, snapshot context; chuyển task Ready → In Progress khi owner bắt đầu execution; mở IDE/repo nếu owner chọn.
4. Running: lưu timer và recovery heartbeat; Git activity chỉ là dữ liệu bổ sung, không dùng để suy ra toàn bộ giờ làm.
5. Pause: đóng segment active, ghi lý do; timer dừng. Resume: kiểm tra trạng thái và conflict rồi mở segment mới.
6. Stop: đóng segment active; thu thập metadata, mở checkpoint editor (WF-10); task vẫn In Progress nếu chưa nghiệm thu.
7. Owner có thể sửa thời lượng thủ công kèm lý do; audit correction, cập nhật analytics.

```mermaid
stateDiagram-v2
    [*] --> Running: Start
    Running --> Paused: Pause / sleep policy
    Paused --> Running: Resume
    Running --> Stopped: Stop / Switch
    Paused --> Stopped: Stop
    Running --> Interrupted: Crash / unexpected exit
    Paused --> Interrupted: Unexpected exit
    Interrupted --> Stopped: Confirm time
    Stopped --> [*]
```

**Alternatives:** sleep/lock → mặc định đề xuất pause khi phát hiện sleep, lock policy configurable; crash → WF-15; invalid task → giải thích và mở đúng action; session start offline → local save; cross-device session conflict → WF-22, không cộng trùng giờ.
**Acceptance:** pause không tính active time; restart không tính downtime; stop không tự Done task; session analytics tách confirmed/uncertain time.

### WF-10 — Checkpoint, Switch & Context Recovery
**FR:** 030–035, 063, 065, 083. **Trigger:** Stop/Pause dài, Switch Project, Quick Checkpoint, Resume Project.

**Main flow — lưu context:**
1. App prefill project/task, branch, commit, changed file refs, session time và report đã có.
2. Owner bổ sung done, remaining, blocker, quyết định kỹ thuật, next action, AC/evidence, estimate remaining. Cho phép lưu ngắn nếu chưa đủ thông tin.
3. Save Confirmed hoặc Save Draft/Pending; audit nguồn và timestamp. Pending xuất hiện trong inbox, không giả làm confirmed.
4. Nếu switch, đóng phiên cũ trước khi mở phiên mới; nếu bỏ qua checkpoint, owner xác nhận pending, app nhắc sau.

**Main flow — khôi phục:**
5. Owner chọn Resume Project; app lấy checkpoint confirmed mới nhất, draft mới hơn nếu có, task status và Git hiện tại.
6. Hiện chênh lệch kể từ checkpoint: branch/commit/file refs, report mới, thay đổi task, blocker, freshness. Không ghi đè checkpoint cũ.
7. Nếu context stale/conflict hoặc task không eligible, đề xuất review/clarify/unblock thay vì Start Coding.
8. Owner chọn mở IDE/docs, xem diff, cập nhật next action hoặc Start Session theo WF-09.

**Alternatives:** không checkpoint → hiện No Context, tạo action Review repo/plan; repo mất → giữ checkpoint và relink; report mâu thuẫn → review candidate; có nhiều task in progress → owner chọn một task chính; checkpoint chứa secret → cảnh báo/redact trước lưu hoặc export.
**Acceptance:** quay lại sau 14 ngày có trạng thái, blocker, bước tiếp theo và freshness; thao tác switch không mất draft; task đã Done không tự mở lại session execution.

### WF-11 — Task Execution, Blocker & Acceptance
**FR:** 012–014, 031, 065, 080–081. **Trigger:** task started hoặc owner/agent báo thay đổi.

**Main flow:**
1. Task In Progress hiển thị AC, dependencies, next action, session và evidence.
2. Nếu phát sinh blocker, owner ghi nguyên nhân, dependency hoặc hành động gỡ, thời gian review; task chuyển Blocked; session dừng/pause nếu không còn làm được.
3. App đề xuất Unblock action hoặc task khác; khi blocker resolved, owner xác nhận điều kiện và đưa task về Ready/In Progress phù hợp.
4. Khi hoàn thành triển khai, owner/agent cung cấp evidence theo từng AC; task chuyển In Review khi được xác nhận.
5. Owner review: pass → Done; fail → In Progress kèm lý do/rework; thiếu evidence → giữ In Review hoặc yêu cầu bổ sung.
6. App ghi audit, cập nhật remaining, progress snapshot, dependency eligibility và đề xuất replan.
7. Reopen Done cần lý do, lưu lịch sử và tính lại progress từ thời điểm reopen; Cancelled cần lý do và xử lý scope revision.

**Alternatives:** commit mới không đủ AC → chỉ Git activity; report Done → candidate review; task Done có dependent đang chạy rồi bị reopen → cảnh báo impact, không âm thầm xóa công việc đã làm; cancelled không được coi là hoàn thành dependency nếu chưa có mapping/thay thế được duyệt.
**Acceptance:** Done có evidence hoặc owner confirmation; fail AC không tự Done; dependency cycle bị chặn.

### WF-12 — Milestone Acceptance & Progress Tracking
**FR:** 011, 015–016, 020–023. **Trigger:** task status/weight/scope/schedule thay đổi hoặc manual review.

**Main flow:**
1. App tính actual theo task lá Done và weight thống nhất; expected theo lịch baseline có dữ liệu; hiện gap, coverage, timestamp.
2. Tạo snapshot khi có thay đổi có ý nghĩa; giữ nguyên lịch sử trước revision.
3. Cập nhật health theo rule, ưu tiên overdue nếu deadline đã qua và chưa accepted; ghi các nguyên nhân phụ như blocker/unknown.
4. Khi tất cả task bắt buộc hoàn thành, milestone hiển thị Pending Acceptance; owner mở checklist deliverable/AC.
5. Owner kiểm tra demo/test/evidence, approve milestone hoặc yêu cầu rework. Chỉ sau approve mới Accepted.
6. App mở milestone tiếp theo nếu dependency thỏa; goal/project completion vẫn cần owner xác nhận.

**Alternatives:** thiếu weight/schedule → Unknown/partial; scope đổi → WF-04; milestone đã Accepted cần reopen → review tác động, audit, không sửa lịch sử; date-only hết hạn cuối ngày theo timezone.
**Acceptance:** 100% task không đồng nghĩa Accepted; snapshot cũ không thay đổi; milestone overdue xuất hiện ngay cả khi chưa có forecast.

### WF-13 — Git Monitoring & Remote Adapter
**FR:** 060–062, 064–065, 034. **Trigger:** link repo, file event, periodic reconciliation, manual refresh.

**Main flow:**
1. App xác định repo root được owner cấp quyền, đọc branch/HEAD/dirty status/changed file refs qua Git adapter read-only.
2. File watcher debounce event; queue refresh theo repo; periodic reconciliation bù event bị lỡ hoặc sleep.
3. Lưu Git facts, timestamp, source; mapping task theo ID/branch/commit/MR nếu rõ; không tự Done.
4. Nếu manifest thay đổi, tạo import preview WF-02 hoặc agent report WF-14 tùy loại file.
5. Remote GitHub/GitLab optional: owner cấu hình quyền tối thiểu, mapping issues/milestones; adapter xử lý pagination, rate limit, retry; preview thay đổi.
6. UI hiện last sync, dirty state, evidence links, lỗi/relink/retry.

**Alternatives:** repo missing, Git unavailable, detached HEAD, permission denied → stale và hướng dẫn; rate limit/offline → cache + retry có backoff; file path vượt phạm vi/size → reject; import dữ liệu mâu thuẫn → candidate conflict.
**Acceptance:** read-only không push/delete; watcher bỏ lỡ được reconcile; remote fail không làm dashboard crash; không thu thập nội dung secret.

### WF-14 — Agent Report & Reconciliation
**FR:** 035, 062–065, 016. **Trigger:** report mới từ Codex/Claude hoặc manual import.

**Main flow:**
1. Agent đọc hướng dẫn AGENTS.md/CLAUDE.md trong repo và ghi report theo contract .projectos đã version hóa. Báo cáo chứa report_id, project/task ID, source/time, status proposal, completed/remaining/blocker, decisions, next action, evidence, remaining estimate.
2. Watcher nhận file, đợi ghi ổn định, kiểm tra đường dẫn, size, schema, source mapping và report_id.
3. Deduplicate theo stable ID; cùng ID khác nội dung → conflict, không ghi đè. Invalid → quarantine và lý do.
4. Tạo candidate, so với task/checkpoint revision hiện tại; report cũ hoặc mâu thuẫn không tự apply.
5. Inbox hiển thị diff và evidence; owner approve/reject/edit candidate. Có thể batch review report hợp lệ nhưng không bỏ acceptance gate.
6. Apply thay đổi được phép qua transaction; checkpoint history giữ provenance; task completion theo WF-11; kỹ thuật repo-master cần approved source reconciliation.
7. Audit kết quả, cập nhật dashboard, progress và replan suggestion. Retry an toàn khi lỗi.

```mermaid
flowchart TD
    A[Agent report file] --> B[Validate schema và scope]
    B -->|Invalid| C[Quarantine]
    B -->|Valid| D{Duplicate hoặc conflict?}
    D -->|Duplicate| E[No-op audit]
    D -->|Conflict| F[Conflict review]
    D -->|Mới| G[Candidate inbox]
    F --> G
    G --> H{Owner quyết định}
    H -->|Reject| I[Rejected audit]
    H -->|Approve| J[Apply allowed changes]
    J --> K[Task acceptance / Progress / Checkpoint]
```

**Alternatives:** report unknown project/task → mapping review; file partial → retry bounded; stale report → compare revision; agent đề xuất sửa priority/baseline → không tự apply, chuyển planning review; report chứa lệnh → coi là text không thực thi.
**Acceptance:** duplicate không tạo checkpoint/task mới; invalid không ảnh hưởng dữ liệu; agent không có quyền nghiệm thu tự động. Trusted policy tương lai nếu có phải đặc tả riêng, mặc định owner review.

### WF-15 — Windows Background Lifecycle & Crash Recovery
**FR:** 070–073, 033, 090, 093. **Trigger:** startup, close window, hotkey, sleep/wake, explicit Exit, crash.

**Main flow:**
1. Startup opt-in: Windows mở app dưới quyền user; single instance chuyển yêu cầu mở tới instance đang chạy.
2. App mở DB, chạy migration có backup nếu cần, load settings; khởi động background jobs và notification scheduler.
3. Close window khi close-to-tray bật → ẩn window, giữ monitoring; tray Open/Today/Quick Checkpoint/Pause Alerts/Exit.
4. Hotkey tùy chỉnh mở nhanh; conflict → thông báo và fallback tray. Pause Alerts chỉ dừng delivery, không dừng theo dõi health.
5. Sleep/wake: checkpoint timer theo policy, không tính thời gian sleep mặc định; reconcile repo, date rollover và cảnh báo khi wake.
6. Explicit Exit: nếu session active, đề nghị stop/checkpoint hoặc cancel exit; lưu transaction và pending work, dừng jobs, giải phóng tài nguyên. Không ngầm tiếp tục monitoring sau Exit.
7. Restart sau crash: nhận diện session chưa đóng, đặt Interrupted, hiển thị thời điểm cuối đáng tin cậy và khoảng chưa xác định; owner xác nhận giờ kết thúc hoặc correction, tạo pending checkpoint.
8. App tổng hợp cảnh báo missed trong khoảng ngừng chạy, không phát từng alert cũ hàng loạt.

**Alternatives:** migration fail → giữ DB cũ/backup, recovery screen; DB unavailable → không tạo DB mới thay dữ liệu cũ; shutdown bất ngờ → best-effort flush, dựa vào transaction/heartbeat đã lưu; Windows notification permission denied → in-app center; job lỗi → retry bounded, ghi log đã redact.
**Acceptance:** close-to-tray vẫn monitoring; Exit thực sự dừng; restart giữ dữ liệu commit; downtime không tính active time; không cam kết alert trong lúc app/PC tắt.

### WF-16 — Focus Guard & Notification Center
**FR:** 071–073, 053, 006, 034. **Trigger:** periodic evaluation, session/plan/status update, wake/restart.

**Main flow:**
1. App đánh giá deadline, gap, inactivity, review due, pending checkpoint, WIP và tỷ lệ allocation rolling 7 ngày từ session đáng tin cậy.
2. So với rule cấu hình: mặc định inactivity 3 ngày review/7 ngày warning, gap ≥15 điểm %, deadline ≤3 ngày, cooldown 24h/rule/project (PRD).
3. Loại các điều kiện không áp dụng: paused không neglect; archived/completed không execution alert; thiếu dữ liệu thời gian thì không suy diễn allocation.
4. Tạo notification có project/entity, rule, severity, lý do, nguồn, timestamp, hành động cụ thể.
5. Deduplicate và áp dụng quiet hours/snooze/cooldown. Notification Center luôn giữ trạng thái cảnh báo còn hiệu lực dù toast chưa gửi.
6. Owner click → mở project/recovery/checkpoint liên quan; snooze → hẹn đánh giá lại; dismiss → xác nhận đã xem, không tự giải quyết nguyên nhân.
7. Khi nguyên nhân không còn, app mark resolved; recurrence chỉ thông báo theo policy mới. Wake/restart → summary các cảnh báo còn hiệu lực.

**Alternatives:** owner chủ động tập trung project A nhiều ngày → ghi allocation override có thời hạn, vẫn báo tác động deadline B; không có session tracking → Unknown; quiet hours → giữ in-app, gửi sau nếu còn hiệu lực; notification action trỏ entity archived → mở history phù hợp.
**Acceptance:** không spam paused project; alert giải thích được; owner không bị chặn coding bởi toast; focus guard không ghi bàn phím/đọc ứng dụng ngoài scope.

### WF-17 — Daily Review & Carry-over
**FR:** 044, 031, 034, 040, 043, 083. **Trigger:** owner chọn End Day, thời điểm review cấu hình, hoặc lần mở tiếp theo nếu ngày trước chưa review.

**Main flow:**
1. App tổng hợp approved plan và revisions, session time, tasks accepted, actions hoàn thành, unplanned work, blocker, progress changes.
2. Hiện Planned vs Actual theo project; tách task Done và time block đã sử dụng (không đồng nhất).
3. Owner xác nhận task chưa xong: carry-over, reschedule, return backlog hoặc mark blocked; giữ task ID và remaining estimate.
4. Review pending checkpoints; nếu chưa thể hoàn tất, giữ pending và next review.
5. Owner ghi ngắn nguyên nhân lệch kế hoạch, quyết định, bài học và ưu tiên dự kiến ngày mai.
6. Close Daily Plan, lưu review snapshot; tạo candidate cho ngày mai, chưa tự approve.

**Alternatives:** không có approved plan → review unplanned sessions, không bịa planned hours; quên review → catch-up, không ép mở nhiều popup; session qua nửa đêm → phân bổ thời gian theo local date, không nhân đôi session; review ngày cũ → revision/audit, không sửa snapshot âm thầm.
**Acceptance:** carry-over liên kết task gốc; daily review không tự chuyển task Done; owner có thể hoàn thành quick review trong vài phút.

### WF-18 — Weekly Review & Allocation
**FR:** 045, 006, 034, 053, 072, 083. **Trigger:** ngày review tuần cấu hình hoặc manual.

**Main flow:**
1. App tổng hợp tuần theo timezone: capacity, session confirmed/uncertain, planned vs actual allocation, accepted tasks/milestones, progress trend, deadline, forecast, blocker, review due.
2. Hiện project neglected hoặc lệch ngân sách thời gian; tách deliberate pause/override với bỏ quên ngoài kế hoạch.
3. Owner review từng project active/paused đến hạn: tiếp tục, pause, resume, archive, replan hoặc cần clarification.
4. Owner phân bổ ngân sách giờ tuần mới, xác định milestone target và review date; app kiểm tra tổng capacity và trade-off.
5. Nếu mục tiêu không khả thi, mở recovery WF-19 hoặc revise scope WF-04; không tự dời deadline.
6. Owner approve weekly focus và quyết định; app lưu weekly review snapshot và cập nhật input cho Daily Planner.

**Alternatives:** dữ liệu session thiếu → coverage/Unknown; dự án không có baseline → Needs Planning; tuần nghỉ → giảm capacity, không mặc định neglect; missed review → catch-up khi mở app.
**Acceptance:** tuần sau biết dự án nào phải tập trung và vì sao; quyết định pause/replan có lịch sử; actual allocation không được tính từ số commit.

### WF-19 — Forecast, What-if & Deadline Recovery
**FR:** 024–025, 016, 022, 053, 085. **Trigger:** overdue/at risk, manual forecast, thay đổi estimate/capacity/dependency.

**Main flow:**
1. App lấy remaining effort, dependency, calendar/capacity, observed throughput nếu đủ; phân biệt dữ liệu xác nhận và giả định.
2. Tính forecast theo rule version; hiển thị forecast date/range, confidence, coverage, timestamp, critical constraints. Nếu thiếu dữ liệu trọng yếu → Unknown và hành động bổ sung.
3. So baseline deadline, current deadline và forecast; chỉ rõ nguyên nhân gap/overdue.
4. Owner mở Recovery Plan: lựa chọn giảm scope có điều kiện nghiệm thu mới, tăng capacity thực tế, gỡ blocker, đổi thứ tự, dời current due hoặc giữ cam kết và chấp nhận rủi ro.
5. What-if chạy trên bản nháp cô lập: compare phương án, tổng giờ, deadline dự kiến, tác động dự án khác. Không ghi vào plan đang dùng.
6. Owner chọn phương án và lý do; approve revision theo WF-04/WF-08. Baseline gốc giữ nguyên, forecast chỉ là dự báo.
7. App cập nhật current plan, snapshot mới, daily/weekly allocation; cảnh báo còn hiệu lực nếu rủi ro chưa được giải quyết.

**Alternatives:** không đủ capacity → không hứa deadline; dependency cross-project chưa rõ → forecast Unknown/conditional; owner không chọn → giữ plan cũ và nhắc review; AI không có → deterministic/manual recovery.
**Acceptance:** overdue không biến mất chỉ vì dismiss; what-if không mutate dữ liệu thật; forecast không tự sửa deadline; scope giảm có approval và revision.

### WF-20 — AI Project Assistant
**FR:** 082–085, 080–081, 035. **Trigger:** owner yêu cầu clarify, breakdown, summarize, recovery, priority explanation hoặc hỏi tình hình portfolio.

**Main flow:**
1. Owner chọn action và scope (project/task/session/documents); app hiển thị nguồn dự kiến gửi và cho phép loại bỏ nội dung.
2. Kiểm tra provider config, budget, quyền truy cập, secret redaction và consent; chỉ gửi context tối thiểu cần thiết.
3. Provider trả structured proposal/answer có source refs, assumptions, confidence hoặc unknown, schema version nếu có thay đổi đề xuất.
4. App validate schema, entity IDs, scope, dependency và dữ liệu hiện hành; không coi nội dung repo/report là lệnh thực thi.
5. Read-only answer/summary hiển thị nguồn và freshness. Nếu proposal sửa task/estimate/AC/plan, hiện diff và impact để owner duyệt.
6. Apply thay đổi qua workflow domain tương ứng (WF-04/05/08/10/19), không bypass hard rules.
7. Lưu audit, provider usage/latency/budget ở mức metadata an toàn; không lưu token hay raw secret trong log.

**Alternatives:** offline/timeout/rate limit/budget exceeded → manual fallback, không chặn core; output sai schema hoặc hallucinated task → reject/flag; context đã thay đổi lúc response về → stale candidate, review lại; owner deny consent → không gửi request.
**Acceptance:** AI không tự chạy code/agent, không tự Done hoặc dời deadline; owner có thể dùng toàn bộ core không cần API key; mọi suggestion có review và nguồn.

### WF-21 — Backup, Restore, Export & Settings
**FR:** 090, 093, 084, 070. **Trigger:** schedule backup, manual backup/export/restore, settings change.

**Main flow:**
1. Settings cho phép chỉnh timezone, workday/capacity, weights, alerts, quiet hours, backup retention, startup, theme, privacy, integrations.
2. App validate và lưu settings; thay đổi rule có version và chỉ tác động tính toán tương lai; không viết lại historical snapshots.
3. Backup tự động theo lịch khi app hoạt động hoặc manual: tạo snapshot DB nhất quán, ghi metadata/schema version/checksum, kiểm tra file, áp dụng retention sau khi backup thành công.
4. Export JSON/Markdown theo scope owner chọn; preview, loại credentials, secret và dữ liệu không được phép; không gọi export là backup đầy đủ nếu không chứa history.
5. Restore: chọn file, kiểm tra format/checksum/version, preview phạm vi, tạo backup DB hiện tại, dừng write jobs/sessions theo policy và xác nhận.
6. Restore vào vùng staging, validate/migrate nếu được hỗ trợ, atomically chuyển sang DB mới sau khi kiểm tra; nếu lỗi giữ DB cũ. Restart/reconcile repo paths và sync state.
7. Owner xác nhận kết quả; credential phải cấu hình lại nếu không có sẵn trong protected store. Cloud sync cần review sau restore để tránh phát tán dữ liệu cũ.

**Alternatives:** disk full/permission error → báo lỗi và giữ backup cũ; newer incompatible schema → reject, không overwrite; backup trong lúc app tắt → catch-up theo policy; reset settings cần confirm, không xóa project; mất key provider → core vẫn chạy.
**Acceptance:** restore DB trống khôi phục project/task/history; corrupt backup không phá dữ liệu hiện tại; export/log không chứa token.

### WF-22 — Cloud Sync & Conflict Resolution
**FR:** 091–094, 090, 033–034. **Trigger:** owner enable cloud, reconnect, manual sync, remote change.

**Main flow — setup:**
1. Owner bật cloud optional, đăng nhập, xem scope dữ liệu và privacy; local repo paths theo device, source code/credentials không sync mặc định.
2. App xác định account/device, local dataset, remote dataset, phiên bản; preview first sync để tránh ghi đè portfolio đang có.
3. Owner chọn merge/import/upload theo dữ liệu hiện có; app validate quyền per-user và mapping stable IDs.

**Main flow — vận hành:**
4. Mỗi thay đổi local tạo version và pending change/outbox bền vững; local commit không chờ network.
5. Khi có mạng, push/pull idempotent, kiểm tra base revision và remote revision, reconcile theo entity/field policy.
6. Không xung đột → apply, cập nhật cursor/ack và last sync; xung đột → lưu hai phiên bản và base nếu có, mở Conflict Inbox.
7. Owner chọn local, remote hoặc merge có preview; validate dependency, AC/status, baseline, task references; ghi resolution revision và audit.
8. Tombstone dùng để đồng bộ xóa có chủ đích theo retention; archive ưu tiên hơn hard delete; stale device không tự hồi sinh entity đã xóa.
9. Disconnect → dừng sync, giữ local data; revoke credential là thao tác riêng. Khi đổi account, không tự upload dữ liệu account cũ.

```mermaid
flowchart TD
    A[Local transaction] --> B[Persistent pending change]
    B --> C{Online và authenticated?}
    C -->|Không| D[Offline / Pending]
    D --> C
    C -->|Có| E[Push / Pull theo version]
    E --> F{Conflict?}
    F -->|Không| G[Apply và acknowledge]
    F -->|Có| H[Conflict inbox]
    H --> I[Owner chọn local / remote / merge]
    I --> J[Validate và tạo resolution revision]
    J --> B
    G --> K[Synced]
```

**Alternatives:** auth expired → local vẫn dùng, yêu cầu đăng nhập lại; network fail giữa sync → retry idempotent; hai thiết bị mở session đồng thời offline → cảnh báo khi reconcile, owner xác nhận thời gian không trùng, không tuyên bố lock toàn cầu khi offline; restore backup → pause sync đến khi review; conflict deadline/status không last-write-wins; repo path thiếu trên thiết bị mới → relink local, không đổi path máy khác.
**Acceptance:** offline edits không mất sau reconnect; conflict rõ và có history; sync không rò dữ liệu giữa user; disconnect không xóa local data.

## 5. Kịch bản thực tế xuyên module

### SC-01 — Quay lại E-commerce đã bỏ dở
Dữ liệu minh họa, không phải dữ liệu Git thực tế. Ngày 07/12/2026, giả định milestone Web Demo có baseline due 05/12, task T010 đang In Progress và checkpoint đã 14 ngày.
1. Morning Briefing hiện Overdue, không tự gán actual % nếu chưa có weight hợp lệ.
2. Priority Engine đưa recovery/review lên trước; nếu T010 thiếu context, xếp Clarify/Resume thay vì coding mù.
3. Owner mở Resume: checkpoint cũ, Git hiện tại, diff, next action và blocker.
4. Owner xác nhận remaining effort, AC và capacity; tạo Recovery Plan; so scope demo tối thiểu và deadline hiện tại.
5. Approve plan mới nếu cần, giữ baseline; Start Session T010 khi eligible.
6. Stop → checkpoint → review evidence; chỉ Done khi đạt AC; cập nhật progress và forecast nếu đủ dữ liệu.

### SC-02 — Đang hứng thú SHIKILIB, muốn tiếp tục cả tuần
1. Focus Guard phát hiện allocation cao hơn weekly budget từ session có dữ liệu đáng tin.
2. App hiện trade-off với Web Demo/Trading Bot, không cưỡng chế đóng IDE.
3. Owner có thể tiếp tục bằng override có lý do và thời hạn hoặc switch project.
4. Nếu switch, lưu checkpoint SHIKILIB trước; mở Resume của project tiếp theo.
5. Weekly Review so sánh quyết định với kết quả, điều chỉnh allocation.

### SC-03 — Task mơ hồ nhưng có deadline gần
1. Task 'Xây hệ thống đặt hàng' thiếu input/output, AC và estimate → Needs Clarification.
2. Daily Planner xếp action Clarify 30 phút (ví dụ configurable), không xếp coding toàn task.
3. AI optional đề xuất split, owner duyệt; app kiểm tra dependency và không đếm trùng parent/child.
4. Task lá đạt readiness mới được schedule; task gốc chưa Done chỉ vì hoàn thành clarification.

### SC-04 — Agent báo Done nhưng test chưa đạt
1. File report đến → validate → dedup → candidate inbox.
2. Evidence có commit nhưng thiếu test bắt buộc; owner giữ In Review hoặc yêu cầu rework.
3. Progress không tăng do report proposal; sau acceptance mới cập nhật.
4. Import lại report cũ không tạo bản ghi mới hoặc ghi đè checkpoint mới.

### SC-05 — App crash rồi làm tiếp trên laptop
1. PC crash trong session; khi restart, session Interrupted, owner xác nhận thời gian cuối.
2. Laptop offline cập nhật cùng task; reconnect phát hiện revision conflict.
3. Owner compare hai phiên bản, resolve, kiểm tra thời gian session chồng lấn và chọn checkpoint đúng.
4. Portfolio hợp nhất; local repo path từng thiết bị giữ riêng.

## 6. Quy tắc liên workflow và xử lý đồng thời

| Sự kiện | Luồng nhận | Điều kiện bảo toàn |
|---|---|---|
| Task accepted/reopened | WF-12, WF-07/08 | Chỉ dữ liệu committed; snapshot lịch sử giữ nguyên |
| Scope/deadline revision | WF-12, WF-19, WF-08 | Baseline gốc bất biến; plan thay đổi qua approval |
| Session stopped/interrupted | WF-10, WF-17/18 | Không tính downtime; checkpoint pending nếu thiếu |
| Repo/report change | WF-02/14 | Preview, stable ID, dedup, không auto Done |
| Blocker/dependency change | WF-05/07/08 | Hard rules trước score; item đã thực hiện giữ lịch sử |
| Date rollover/wake | WF-06/15/16/17 | Timezone thống nhất; không nhân đôi plan, alert hoặc giờ |
| Cloud conflict | WF-22 | Không ghi đè silent; candidate thay đổi chờ review |
| AI proposal | WF-04/05/08/10/19 | Schema, source, owner approval; không bypass domain gate |

Đề xuất xử lý nghiệp vụ: thay đổi dữ liệu và audit liên quan phải nhất quán; background jobs sử dụng revision để phát hiện stale writes, retry idempotent; UI phản ánh trạng thái pending/error thay vì báo thành công trước khi commit. Nếu hai workflow cùng sửa entity, so revision và yêu cầu review khi không thể merge an toàn. Cơ chế transaction/outbox/locking cụ thể thuộc architecture và integration spec.

## 7. Ma trận truy vết PRD

| FR group | Workflow coverage |
|---|---|
| FR-001–006 | WF-01,02,03,06,08,09,16,18 |
| FR-010–016 | WF-02,03,04,05,08,11,12,14,19 |
| FR-020–025 | WF-04,06,12,19 |
| FR-030–035 | WF-09,10,11,13,14,15,16,17,18,22 |
| FR-040–045 | WF-06,08,17,18 |
| FR-050–053 | WF-07,08,16,18,19 |
| FR-060–065 | WF-02,10,11,13,14 |
| FR-070–073 | WF-01,03,06,15,16,21 |
| FR-080–085 | WF-05,07,11,19,20 |
| FR-090–094 | WF-01,15,21,22 |

### Acceptance scenario mapping
| PRD AT | Workflow | Test intent |
|---|---|---|
| AT-01 | 06,12,19 | Overdue + recovery, baseline unchanged |
| AT-02 | 10 | Context recovery after 14 days |
| AT-03 | 08 | Capacity 8h minus buffer 1h = max 7h |
| AT-04 | 05,07,08 | Dependency gate before ranking |
| AT-05 | 11,13,14 | Commit does not imply Done |
| AT-06 | 14 | Idempotent duplicate report |
| AT-07 | 05,20 | Clarify missing AC/next action |
| AT-08 | 03,16 | Paused review, no neglect spam |
| AT-09 | 09,15 | Crash recovery without downtime inflation |
| AT-10 | 22 | Offline deadline conflict review |
| AT-11 | 13,20,22 | Optional adapter failure, core works |
| AT-12 | 04,12 | Scope revision preserves snapshots |
| AT-13 | 02,13 | Missing repo relink, project preserved |
| AT-14 | 12 | 100% tasks, pending milestone acceptance |
| AT-15 | 21 | Safe restore, no credentials |

## 8. Quyết định thiết kế và vấn đề cần chốt tiếp

Các quyết định dưới đây được đề xuất để workflow nhất quán, chưa phải thông số đã được owner duyệt riêng:
- Onboarding resumable; cho phép skip repo/cloud/AI, nhưng task thiếu dữ liệu không được auto execution.
- Một session chính mỗi thiết bị; mục tiêu một session chính cho owner khi online; offline cross-device conflict cần reconcile. Sleep mặc định pause; lock policy configurable.
- Checkpoint có confirmed/draft/pending; switch được phép khi owner chấp nhận pending, tránh app cản trở công việc.
- Daily plan có approval và revision; chỉ draft được tự sinh, approved plan không silent overwrite. Override có phạm vi hiệu lực; không bypass dependency/readiness.
- Inbox dùng chung cho report, conflict, pending checkpoint; batch approve có gate. Agent mặc định không có quyền tự nghiệm thu.
- App close-to-tray khác Exit; pause alerts không tắt monitoring; catch-up chỉ alert còn hiệu lực.
- Source ownership theo PRD: repo master cho task/milestone kỹ thuật ở project linked, SQLite master cho portfolio priority/capacity/planning; source write-back phải được duyệt và có reconciliation.
- M0–M6 là release mapping, chưa phải estimate hay lịch cam kết. WF-19 bắt đầu bằng recovery thủ công nếu được triển khai sớm, forecast/what-if đầy đủ M5.

**Chưa khóa ở tài liệu này:** readiness mandatory fields chi tiết, công thức weighted/expected/health/priority/forecast, tie-break, calendar/capacity scheduling, WIP enforcement, meaningful activity definition, thresholds cho focus guard, idle/sleep heartbeat, notification escalation, snapshot retention, conflict merge policy, DB schema, exact API/report JSON schema, wireframe và thời lượng triển khai. Các phần này phải được chốt trong BUSINESS_RULES, ERD, ARCHITECTURE, INTEGRATION và TEST_PLAN.

## 9. Definition of Done — Workflow Design

- [x] Có catalogue ID ổn định và release mapping cho 22 workflow.
- [x] Bao phủ các nhóm FR và 15 acceptance scenario của PRD.
- [x] Luồng chính, trigger, tác nhân/đầu vào, nhánh lỗi và kết quả nghiệm thu được mô tả.
- [x] Có workflow cho background, session, context recovery, planner, Git/agent, AI, forecast, backup/cloud.
- [x] Giữ scope exclusions, local-first, approval, baseline, evidence và privacy.
- [x] Có 5 Mermaid diagram để minh họa các luồng chính, 5 kịch bản xuyên module.
- [ ] Owner review và chốt các quyết định đề xuất.
- [ ] Business Rules đặc tả thuật toán và điều kiện chuyển trạng thái chi tiết.

**Next document:** `BUSINESS_RULES.md` — định nghĩa công thức, decision tables, state transitions, edge cases, test vectors và rule versioning, sử dụng PRD v1.0 + USER_WORKFLOW v1.0 làm nguồn.
