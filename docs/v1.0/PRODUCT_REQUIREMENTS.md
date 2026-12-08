# PROJECT OS — Product Requirements Document

**Version:** 1.0 | **Ngày:** 07/12/2026 | **Trạng thái:** Draft for owner review  
**Owner:** Phạm Quốc Tiến | **Platform:** Windows Desktop | **Strategy:** Local-first

## 1. Tầm nhìn và mục tiêu
Project OS là hệ điều hành quản lý thực thi dự án cá nhân, không phải công cụ thay thế Git, IDE hay AI coding agent. Sản phẩm cung cấp một nguồn nhìn tổng thể về mục tiêu, milestone, tiến độ thực tế/kế hoạch, deadline, công việc dang dở, ưu tiên và bước tiếp theo. Người dùng có thể quay lại dự án sau nhiều ngày mà không phải đọc lại toàn bộ lịch sử chat.

Các vấn đề cần giải quyết: tập trung lệch vào một dự án; mất ngữ cảnh; phát hiện deadline quá muộn; ưu tiên theo cảm hứng; né tránh task mơ hồ; kế hoạch không phản ánh thực tế. Thiết kế dựa trên hành vi người dùng tự mô tả, không giả định chẩn đoán tâm lý.

### 1.1 Chỉ số thành công đề xuất
| ID | Chỉ số | Mục tiêu thử nghiệm |
|---|---|---|
| KPI-01 | Thời gian nắm tình hình toàn portfolio | ≤30 giây |
| KPI-02 | Thời gian khôi phục ngữ cảnh dự án đã nghỉ ≥7 ngày | ≤3 phút |
| KPI-03 | Task active có next action và acceptance criteria | ≥90% |
| KPI-04 | Phiên làm việc kết thúc có checkpoint | ≥90% |
| KPI-05 | Milestone trễ được cảnh báo | 100% milestone có lịch hợp lệ khi app hoạt động |
| KPI-06 | Thời gian thao tác quản trị thường ngày | ≤10 phút, không gồm lập kế hoạch sâu |
| KPI-07 | Dự án active có lần review kế tiếp | 100% |

Đo baseline tuần đầu và đánh giá lại sau 4 tuần. Đây là mục tiêu thiết kế, chưa phải kết quả đo thực tế.

## 2. Phạm vi và nguyên tắc
Đầy đủ phạm vi đã thống nhất: Portfolio, Roadmap/Milestone, Progress & Forecast, Context Recovery, Daily Planner, Priority Engine, Git Integration, Focus Guard, AI Project Assistant, Task Clarity, Dashboard, Weekly Review, Cloud Sync và giao thức agent. Phân kỳ không đồng nghĩa loại bỏ.

Ngoài phạm vi hiện tại: multi-agent tự điều phối toàn phần, AI tự quyết mọi ưu tiên, mobile, web dashboard, quản lý team, ghi bàn phím, RAG/vector database, Gantt nâng cao. Timeline milestone cơ bản vẫn thuộc phạm vi.

Nguyên tắc: local-first; người dùng quyết định; không đánh đồng commit với hoàn thành; không tự đổi deadline baseline; dữ liệu thiếu phải hiển thị Unknown; mọi ưu tiên có giải thích; cảnh báo không spam; cập nhật một lần, tái sử dụng nhiều nơi; không thu thập bí mật hay nội dung ngoài thư mục được cấp quyền.

## 3. Người dùng và use case
Một owner cá nhân quản lý dự án phần mềm; có thể làm việc tự thân, với Codex/Claude hoặc qua Git. Agent là tác nhân cập nhật báo cáo, không phải người dùng quản trị. Ví dụ dự án E-commerce, SHIKILIB, Trading Bot; tiến độ thực tế chưa được xác minh. Use case: đăng ký repo, nhập plan, lập baseline, review buổi sáng, bắt đầu/dừng/đổi phiên, tiếp nhận report, xử lý blocker, review cuối ngày/tuần, recovery khi trễ, đồng bộ đa máy.

## 4. Functional requirements
Quy ước P0 = bản dùng được ban đầu; P1 = tích hợp và tự động hóa; P2 = nâng cao nhưng vẫn bắt buộc đối với full scope. Mỗi dòng có ID ổn định và tiêu chí nghiệm thu (AC).

### 4.1 Portfolio Management
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-001 | P0 | Tạo/sửa/archive/restore project; tên, mô tả, mục tiêu, giá trị, owner, repo, tag, lịch review | Tạo project không repo được; archive không mất lịch sử; khôi phục được |
| FR-002 | P0 | Trạng thái Draft, Active, Paused, Completed, Archived | Paused loại khỏi hàng đợi tự động; vẫn xem deadline và ngày review; completed cần xác nhận mục tiêu |
| FR-003 | P0 | Dashboard tổng số dự án theo trạng thái, health, deadline, milestone, task, lần hoạt động/review | Có filter, sort, search; số liệu khớp dữ liệu; Unknown không hiện 0% |
| FR-004 | P0 | Project detail: mục tiêu, timeline, tiến độ, blocker, session, repo, tài liệu, next action | Từ dashboard truy cập chi tiết trong tối đa 2 thao tác |
| FR-005 | P0 | Phát hiện thiếu mục tiêu, deadline, milestone, estimate hoặc next action | Hiện Needs Planning và chỉ rõ trường thiếu, đề xuất hành động làm rõ |
| FR-006 | P0 | Phân bổ giờ theo tuần và ngày review riêng cho dự án; giới hạn WIP configurable | Dự án pause có lý do, ngày review; app cảnh báo nếu vượt capacity |

### 4.2 Roadmap, Milestone, Task
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-010 | P0 | Cấu trúc Project → Goal → Milestone → Phase (optional) → Task → Subtask | Mọi task gắn milestone hoặc backlog chưa lập lịch; không đếm trùng parent/child |
| FR-011 | P0 | Milestone có deliverable, tiêu chí nghiệm thu, start, baseline due, current due, forecast due | Lưu baseline bất biến theo revision; deadline mới có lý do và lịch sử |
| FR-012 | P0 | Task có ID, mô tả, estimate, remaining effort, priority, status, input/output, AC, next action, liên kết tài liệu | Có thể lưu draft chưa đầy đủ; task Ready phải vượt readiness gate |
| FR-013 | P0 | Task status: Backlog, Ready, In Progress, Blocked, In Review, Done, Cancelled | Done cần evidence hoặc xác nhận owner; reopen lưu lịch sử; cancelled không tính done |
| FR-014 | P0 | Dependency trong/cross-project; loại finish-to-start ban đầu | Chặn cycle; task chưa đủ dependency không được auto-plan; chỉ rõ blocker |
| FR-015 | P0 | Timeline milestone cơ bản, backlog, filter và milestone acceptance | Milestone chỉ Done khi tiêu chí bắt buộc đạt và owner xác nhận; không tự Done khi task đạt 100% |
| FR-016 | P0 | Thay đổi scope, estimate, deadline theo revision | Có diff, lý do, thời điểm, người/tác nhân thay đổi; giữ baseline cũ |

### 4.3 Progress, Health & Forecast
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-020 | P0 | Tiến độ weighted theo effort hoặc point thống nhất trong milestone | Chỉ tính task lá Done; nếu thiếu weight quan trọng hiển thị Unknown/partial coverage |
| FR-021 | P0 | Expected progress theo lịch task và baseline | Hiển thị actual, expected, gap theo điểm %; không giả định có lịch khi chưa nhập |
| FR-022 | P0 | Project health: On Track, At Risk, Overdue, Blocked, Unknown; lifecycle riêng | Hiện lý do, dữ liệu nguồn và timestamp; overdue chưa hoàn thành có ưu tiên cảnh báo |
| FR-023 | P0 | Progress snapshot, biểu đồ actual vs baseline, lịch sử thay đổi scope | Xem lại trạng thái theo ngày; không sửa ngược lịch sử khi đổi plan |
| FR-024 | P2 | Forecast theo remaining effort, dependency, lịch làm việc và tốc độ quan sát | Không forecast nếu thiếu capacity hoặc estimate; hiển thị giả định và độ tin cậy; phân biệt baseline/current/forecast |
| FR-025 | P1 | Recovery Plan khi deadline risk/overdue | Đề xuất giảm scope, tăng capacity, dời mốc hoặc gỡ blocker; owner duyệt; không tự đổi baseline |

### 4.4 Work Session & Context Recovery
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-030 | P0 | Start/Pause/Resume/Stop session theo project/task; một session chính tại một thời điểm | Lưu thời gian active, loại pause; switch yêu cầu checkpoint hoặc đánh dấu pending |
| FR-031 | P0 | Checkpoint: done, remaining, blocker, decisions, next action, AC, branch/commit/file refs, estimate | Lưu draft và lịch sử; không bắt nhập lại thông tin tự thu thập; không lưu secrets |
| FR-032 | P0 | Resume card từ checkpoint mới nhất, trạng thái task và Git hiện tại | Phân biệt dữ liệu checkpoint với Git mới; cảnh báo stale/conflict; có nút mở IDE/repo/docs |
| FR-033 | P0 | Khôi phục phiên khi app crash/restart | Session bị gián đoạn được gắn Interrupted; người dùng xác nhận giờ kết thúc; không tính toàn bộ downtime |
| FR-034 | P1 | Session analytics theo dự án/ngày/tuần; manual correction | Phân biệt thời gian session, Git activity, idle; correction có lịch sử; không suy đoán giờ làm chỉ từ commit |
| FR-035 | P1 | Agent checkpoint import, quick capture, pending checkpoint inbox | Report hợp lệ tạo candidate; duplicate không tạo bản ghi mới; owner có thể sửa/xác nhận |

### 4.5 Daily Planner & Reviews
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-040 | P0 | Daily Briefing khi mở máy/lần đầu mở app trong ngày | Hiện deadline, risk, dự án quên, task dang dở, capacity và đề xuất kế hoạch |
| FR-041 | P0 | Khai báo giờ rảnh, buffer, lịch làm việc, nghỉ, time block cố định | Không xếp quá capacity; việc không vừa nằm unscheduled kèm lý do |
| FR-042 | P0 | Sinh plan từ priority, readiness, dependency, estimate và continuity | Mỗi item có project/task, duration, lý do; task blocked chỉ xếp hành động gỡ blocker |
| FR-043 | P0 | Owner chỉnh, pin, reorder, approve, replan | Không ghi đè item pinned/completed; thay đổi plan có lịch sử; không tự sinh task giả |
| FR-044 | P0 | Daily Review: planned vs actual, hoàn thành, chuyển tiếp, blocker, checkpoint | Carry-over giữ liên kết task gốc, không nhân bản; đề xuất ngày mai |
| FR-045 | P1 | Weekly Review: tiến độ, allocation, overdue, forecast, scope và mục tiêu tuần sau | So sánh plan/actual theo tuần; lưu quyết định pause/resume/replan |

### 4.6 Priority Engine
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-050 | P0 | Chấm điểm dự án/task dựa trên urgency, gap, value, neglect, dependency impact | Hiển thị từng thành phần, trọng số, tổng và lý do; trọng số có version |
| FR-051 | P0 | Hard rules và eligibility trước scoring | Paused/archived/cancelled loại khỏi execution; task blocked chuyển sang unblock; task mơ hồ chuyển clarify |
| FR-052 | P0 | Manual override, pin, due date override có lý do | Owner có thể ưu tiên khác; ghi nhận lý do; không tự đổi baseline |
| FR-053 | P1 | Đề xuất allocation, cảnh báo thiếu capacity và starvation | Không cam kết lịch bất khả thi; hiển thị trade-off nếu ưu tiên A thay B |

### 4.7 Git & Developer Integration
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-060 | P1 | Link nhiều local repo/project; discover Git root; branch, commit, dirty status, changed file refs | Repo mất/di chuyển không mất task; trạng thái stale rõ; read-only mặc định |
| FR-061 | P1 | File watcher + debounce + periodic reconciliation + manual refresh | Bắt thay đổi file/repo và khôi phục event bị lỡ; lỗi sync không làm crash app |
| FR-062 | P1 | Import PLAN/TASKS/ARCHITECTURE và manifest JSON theo mapping | Preview diff, validate, stable ID; nội dung Markdown mơ hồ phải review; không tự ghi đè |
| FR-063 | P1 | Chuẩn .projectos và agent report; AGENTS.md/CLAUDE.md hướng dẫn cập nhật | Schema version, report ID, project/task ID, source/time, evidence; duplicate idempotent; lỗi quarantine |
| FR-064 | P1 | GitHub/GitLab issue/milestone adapter | Có cấu hình mapping source, xác thực, pagination/rate limit, offline fallback; không push/delete tự động |
| FR-065 | P1 | Link task với branch/commit/MR/PR/test evidence | Commit chỉ là activity/evidence candidate; không tự đổi Done khi chưa đủ AC |

### 4.8 Focus Guard & Windows Background
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-070 | P0 | Tray, close-to-tray, open/exit, auto-start tùy chọn, hotkey tùy chỉnh | Đóng window không dừng monitoring khi bật tray; Exit thực sự dừng; hotkey conflict có fallback |
| FR-071 | P0 | Cảnh báo deadline, inactivity, gap, missing checkpoint, review due | Có giải thích, open relevant screen, snooze/dismiss, cooldown, quiet hours |
| FR-072 | P1 | Cảnh báo lệch allocation theo rolling 7 ngày, thiếu review và WIP | Chỉ dùng session đáng tin cậy; không cảnh báo neglect cho paused trừ review due |
| FR-073 | P1 | Notification center, log và catch-up sau sleep/restart | Không phát hàng loạt cảnh báo cũ; tổng hợp theo project; log có trạng thái |

### 4.9 Task Clarity & AI Assistant
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-080 | P0 | Definition of Ready checklist và clarity score | Goal, scope, input/output, dependency, AC, next action, estimate; thiếu mục bắt buộc không Ready |
| FR-081 | P0 | Clarification task/unblock task có timebox | Không sửa nội dung task gốc khi chưa duyệt; link tới task cần làm rõ |
| FR-082 | P2 | AI đề xuất phân rã task, AC, estimate, next action và giải thích priority | Output có schema, source refs, giả định; review diff trước apply; không phát minh trạng thái |
| FR-083 | P2 | AI tóm tắt checkpoint, daily/weekly briefing và recovery plan | Chỉ đọc nguồn được cấp; dữ kiện không chắc được gắn nhãn; không tự thay đổi deadline/status |
| FR-084 | P2 | Provider interface, cấu hình API, timeout, budget, manual trigger, fallback | App core hoạt động khi AI lỗi/offline; không gửi secrets; lưu token ở Windows protected storage |
| FR-085 | P2 | PM assistant trả lời tình hình portfolio và what-if | Câu trả lời dẫn tới task/milestone/source và thời điểm; không tự chạy code hay điều phối agent toàn phần |

### 4.10 Cloud Sync, Backup, Settings
| ID | Priority | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-090 | P0 | Local SQLite, backup/restore, export/import JSON hoặc Markdown | Backup nhất quán; thử restore thành công; export không kèm credential; lỗi không phá DB cũ |
| FR-091 | P2 | Optional Supabase sync giữa PC/laptop, authentication, per-user access | Offline tạo dữ liệu; reconnect sync idempotent; dữ liệu user khác không truy cập được |
| FR-092 | P2 | Conflict resolution, version, tombstone, local repo path per-device | Không silent overwrite plan/status; cho chọn local/remote/merge; delete đồng bộ có khả năng khôi phục theo retention |
| FR-093 | P0 | Settings: timezone, workday, priorities, alerts, backup, startup, theme | Cấu hình lưu qua restart; reset có xác nhận; giờ lưu UTC, hiển thị timezone |
| FR-094 | P2 | Sync status, last sync, pending changes, error/retry, disconnect | Disconnect không xóa local data; credential revoke riêng; không đồng bộ source code mặc định |

## 5. Business rules cấp sản phẩm (chi tiết ở BUSINESS_RULES.md)
- BR-01: actual = tổng weight task lá Done / tổng weight task lá thuộc scope hiện tại. Baseline và current scope tính riêng; cancelled xử lý qua scope revision; weight thiếu không giả định bằng 0.
- BR-02: expected = tổng planned earned weight theo lịch baseline / tổng baseline weight. MVP có thể dùng planned completion theo due date (step curve); nếu dùng nội suy phải ghi nhãn. Không so sánh hai mẫu số khác nhau mà không giải thích scope change.
- BR-03: gap = actual − expected (điểm phần trăm); overdue khi due đã qua và milestone chưa accepted. Deadline date-only dùng cuối ngày theo timezone cấu hình.
- BR-04: ưu tiên mặc định 30% urgency +25% delay +20% value +15% neglect +10% dependency impact; input 0–100. Chưa chốt mapping từng factor; thiếu input phải báo confidence/Needs Planning. Score không vượt hard rules.
- BR-05: daily capacity = giờ rảnh − commitments − buffer; chỉ schedule task ready hoặc action clarify/unblock; không ép mọi project làm mỗi ngày. Default đề xuất WIP 1 session chính, 2 task in progress; owner điều chỉnh.
- BR-06: inactivity 3 ngày nhắc review, 7 ngày warning; gap ≥15 điểm %; deadline ≤3 ngày; allocation vượt budget theo 7 ngày; tất cả là default chỉnh được. Cooldown mặc định 24h theo rule/project, quiet hours tùy chọn.
- BR-07: một milestone có thể đủ 100% task nhưng chưa Accepted. Evidence thiếu, stale hoặc xung đột phải hiển thị rõ.
- BR-08: task readiness = số checklist đạt / tổng checklist; readiness gate yêu cầu các mục bắt buộc, không chỉ dựa %.
- BR-09: forecast dùng remaining effort, lịch, dependency, observed throughput khi đủ dữ liệu. Nếu không có lịch/capacity thì Unknown. Không tự thay deadline.
- BR-10: baseline bất biến theo version; owner duyệt revision; audit ghi actor, source, timestamp, before/after. Không tự xóa dữ liệu khi import thiếu bản ghi.

## 6. Data ownership và integration contract
| Dữ liệu | Nguồn chính đề xuất | Chính sách |
|---|---|---|
| Goal, milestone, task, AC kỹ thuật | Manifest repo khi liên kết; SQLite nếu project standalone | Chỉnh qua preview/approved write-back; không dual-master |
| Priority, capacity, daily plan, review | Project OS SQLite | Không ghi ngược vào repo mặc định |
| Git facts | Git local/remote adapter | Read-only |
| Checkpoint | Project OS history; agent report là input | Import idempotent, review và lưu provenance |
| Credentials | Windows protected credential store | Không vào manifest, export, log hoặc cloud sync |

Manifest: `.projectos/project.json`, `milestones.json`, `tasks.json`, `checkpoints/` hoặc `reports/`. Mỗi file có schema_version; report có report_id, project_id, task_id, created_at, source, status_proposal, completed, remaining, blockers, decisions, next_action, evidence_refs, estimate_remaining. Agent không tự sửa baseline hoặc priority. File watcher nhận báo cáo, schema validator kiểm tra, importer tạo candidate, owner duyệt (hoặc policy tin cậy hạn chế sau này), audit lưu kết quả. Hỗ trợ Markdown import qua preview; không duy trì hai nguồn task độc lập.

## 7. Màn hình và trải nghiệm
| Screen | Yêu cầu |
|---|---|
| Onboarding | Chọn thư mục/repo, import plan hoặc tạo project, timezone/capacity, review lịch |
| Command Center | KPI, portfolio health, actual/expected, next actions, deadline, freshness, quick actions |
| Today | Plan đề xuất/approved, time blocks, capacity, carry-over, start session, progress ngày |
| Projects | Search/filter, status, priority, allocation, add/archive |
| Project Detail | Overview, roadmap, tasks, progress, sessions, Git, documents, history |
| Task Detail | AC, clarity, dependency, evidence, estimate, next action, activity |
| Resume | Checkpoint + Git hiện tại, blocker, tiếp tục/mở IDE |
| Planning/Recovery | Baseline vs current, forecast, what-if, approve revision |
| Review | Daily/weekly planned vs actual, decisions và next review |
| Notification Center | Cảnh báo, snooze, dismiss, source, action |
| Settings/Integrations | Startup/tray, hotkey, backup, Git/AI/cloud, rule weights, privacy |

UI ưu tiên hiển thị Next Action, không chỉ %; hỗ trợ keyboard navigation, light/dark, DPI scaling, Vietnamese trước, nhãn kỹ thuật nhất quán. Tray menu: Open, Today, Quick Checkpoint, Pause alerts, Exit.

## 8. User workflows
1. Onboard → scan repo do owner chọn → import preview → tạo milestone/task → xác nhận baseline/capacity → dashboard.
2. Morning → briefing → xem risk/priority → approve daily plan → start task.
3. Work → capture session → Git/report updates → review evidence → pause/switch → checkpoint → resume project khác.
4. End day → reconcile plan/actual → carry-over → xác nhận checkpoint → daily review.
5. Weekly → review milestones, allocation, blockers → adjust priorities/scope có lịch sử → approve weekly focus.
6. Overdue → notification → xem baseline/gap → recovery options → approve hoặc giữ plan → cập nhật forecast.
7. Sync offline → queue change → reconnect → compare versions → resolve conflict → audit.

## 9. Non-functional requirements
| ID | Requirement / mục tiêu kiểm thử đề xuất |
|---|---|
| NFR-01 | Windows 11 x64; Windows 10 không cam kết hỗ trợ ban đầu. Startup opt-in; single-instance. |
| NFR-02 | Dashboard mở ≤2 giây khi warm, ≤5 giây cold trên máy tham chiếu; 20 project, 10.000 task. |
| NFR-03 | Idle tray target RAM ≤150 MB, CPU trung bình ≤1% trong 10 phút không sync/AI; đo và hiệu chỉnh, không phải bảo đảm sẵn. |
| NFR-04 | DB transaction, migrations versioned, backup trước migration, recovery sau crash; không mất dữ liệu đã commit. |
| NFR-05 | Offline toàn bộ core; AI/remote/cloud là optional integrations; lỗi một adapter không chặn dashboard. |
| NFR-06 | Least privilege, no secrets in logs, HTTPS remote, credential protection, per-user cloud access; user consent trước gửi source context tới AI. |
| NFR-07 | Structured logs, health/sync status, audit; log rotation và retention configurable. |
| NFR-08 | Không đọc toàn ổ đĩa, không theo dõi bàn phím, không tự chạy lệnh từ báo cáo agent; giới hạn file size/path traversal; treat repo text as untrusted. |
| NFR-09 | Keyboard accessibility, DPI 100–200%, status không chỉ dựa màu, hỗ trợ tiếng Việt. |
| NFR-10 | Unit test domain rules; integration test DB/import/Git; E2E lifecycle/tray/restart/backup; release có migration/rollback procedure. |

## 10. Roadmap cấp sản phẩm
| Milestone | Scope | Exit gate |
|---|---|---|
| M0 Foundation | WPF/MVVM, SQLite, tray, settings, logging | App startup/exit/restart, DB migration, backup smoke test |
| M1 Portfolio | FR-001–016, dashboard, basic progress FR-020–023 | Import hoặc tạo 3 project, roadmap/task, baseline/gap chính xác |
| M2 Continuity | FR-030–033, FR-080–081 | Resume sau restart, switch checkpoint, clarity gate; bắt đầu dùng app quản lý chính app |
| M3 Personal PM | FR-040–044, FR-050–052, FR-070–071 | Daily plan trong capacity, notification, review/carry-over |
| M4 Developer Automation | FR-034–035, FR-045, FR-053, FR-060–065, FR-072–073 | Git read-only, reports idempotent, weekly review, focus guard |
| M5 Forecast & AI | FR-024–025, FR-082–085 | Forecast có confidence, recovery approval, AI fallback/privacy |
| M6 Cloud & Full Release | FR-091–094, toàn bộ hardening | Offline/conflict/restore, kiểm thử toàn bộ FR/NFR, release checklist |

P0 backup/settings FR-090/093 ở M0. P1/P2 không bị loại khỏi scope. Thời lượng 34–54h từng đề xuất chỉ là prototype/M0–M4 sơ bộ, không cam kết cho full scope; cần estimate lại khi có task breakdown.

## 11. Acceptance scenarios
| ID | Scenario | Expected |
|---|---|---|
| AT-01 | Web demo deadline đã qua, task chưa hoàn tất | Overdue, baseline giữ nguyên, recovery action |
| AT-02 | Quay lại project sau 14 ngày | Resume card có checkpoint, blocker, next action, freshness |
| AT-03 | 8h capacity, buffer 1h, tasks tổng 10h | Plan ≤7h, phần dư unscheduled |
| AT-04 | Task score cao nhưng dependency chưa Done | Không auto schedule execution; đề xuất unblock |
| AT-05 | Git commit mới nhưng AC chưa đạt | Activity cập nhật, task không tự Done |
| AT-06 | Import cùng report hai lần | Một candidate duy nhất, audit có kết quả dedup |
| AT-07 | Task thiếu AC/next action | Needs Clarification, có clarify action |
| AT-08 | Project paused 14 ngày | Không neglect spam, review due nếu tới lịch |
| AT-09 | App crash giữa session | Interrupted, xác nhận thời gian, checkpoint pending |
| AT-10 | Hai thiết bị sửa cùng deadline offline | Conflict rõ ràng, không silent overwrite |
| AT-11 | AI/remote API mất kết nối | Core vẫn sử dụng, lỗi có retry/manual fallback |
| AT-12 | Scope tăng sau baseline | Lưu revision; không viết lại snapshot cũ |
| AT-13 | Repo bị xóa hoặc di chuyển | Project còn nguyên, Git stale, relink action |
| AT-14 | Milestone 100% task nhưng chưa accepted | Hiện Pending Acceptance, không tự Done |
| AT-15 | Restore backup trên DB trống | Project/task/history phục hồi, credentials không xuất hiện |

## 12. Rủi ro và quyết định cần xác nhận
- Scope creep: dùng M1/M2 sớm, freeze scope release, không để app trở thành dự án bị bỏ quên.
- Dữ liệu stale: freshness, review reminders, owner xác nhận, import reconciliation.
- Chi phí cập nhật: checkpoint tối giản, reuse Git/agent metadata; không bắt nhập trùng.
- Điểm ưu tiên thiên lệch: giải thích, manual override, hiệu chỉnh qua weekly review.
- Estimate không đáng tin: Unknown/confidence và forecast range, giữ baseline.
- Cloud conflict/security: versioning, explicit conflict resolution, credentials protected, data minimization.
- Thiếu dữ liệu thực tế từ repo: PRD không xác nhận task T010, % hoặc deadline chính xác của bất kỳ project nào ngoài mô tả owner; onboarding cần nhập/kiểm chứng.

Quyết định đề xuất chưa được owner xác nhận riêng: tên Project OS; Windows 11 x64; WPF/C# + SQLite, Supabase optional; giới hạn WIP, notification defaults, trọng số, KPI và performance budget; source ownership repo-first cho project linked; Vietnamese-first UI. Các giá trị configurable hoặc sẽ chốt ở tài liệu tiếp theo. Chưa đặc tả công thức normalization, schema DB, API contract chi tiết, wireframe hoàn chỉnh hay estimate task; các phần đó thuộc bước 02–10.

## 13. Definition of Done của PRD
Toàn bộ chức năng đã thống nhất có ID, priority, acceptance; scope exclusions rõ; workflow, data ownership, NFR, release gates, risks được ghi nhận. Owner review trước khi khóa version. Tài liệu tiếp theo: USER_WORKFLOW.md, sau đó BUSINESS_RULES.md, ERD_DETAIL.md, SYSTEM_ARCHITECTURE.md, UI_UX_DESIGN.md, INTEGRATION_SPEC.md, ROADMAP.md, TASKS.md, TEST_PLAN.md.
