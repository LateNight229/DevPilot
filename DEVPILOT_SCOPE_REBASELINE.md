# DevPilot — Owner Scope Rebaseline

## 1. Mục tiêu mới

Thu hẹp DevPilot thành Personal Project Manager phục vụ Owner quản lý nhiều dự án: quản lý roadmap, task, tiến độ, công việc đang thực hiện, lịch sử và nhắc nhở. DevPilot quản lý công việc, không thực hiện hoặc điều phối công việc.

Loại khỏi scope: Agent Workspace, dispatch, role chain, AI PM, prompt studio, quản lý session thực thi, token budget, daily planner phức tạp, forecast, cloud sync và multi-device. Không tích hợp LLM để vận hành.

## 2. Giao diện và kiến trúc

Ưu tiên Local Web, chạy offline trên localhost, SQLite, HTML/CSS/JS và backend nhẹ; lựa chọn stack sau khi audit code hiện tại. Tham khảo bố cục QSA: sidebar điều hướng trái, nội dung chi tiết giữa, danh sách dự án bên phải luôn có thể chuyển nhanh. Giao diện compact, ưu tiên nghiệp vụ. Kanban bốn cột To Do / In Progress / Review / Done; Blocked là cờ cảnh báo. Có file BAT khởi động thuận tiện.

## 3. Nghiệp vụ cốt lõi

- **Projects:** tên, mục tiêu, scope, priority, trạng thái Active/Paused/Completed/Archived, đường dẫn repo, deadline, last activity, blocker, current/next task.
- **Roadmap:** Project → Phase (tùy chọn) → Milestone → Task. Import JSON hoặc Markdown có cấu trúc, preview và Owner xác nhận. Tree view và Kanban dùng chung dữ liệu.
- **Progress:** hiển thị Done/Total và % ở cấp project, phase, milestone. Chỉ task Done đã được Owner nghiệm thu mới tính hoàn thành; Cancelled loại khỏi mẫu số; chưa có task hiển thị N/A. Không dùng effort weighting hay phần trăm chủ quan cho task đang làm. Thay đổi scope phải ghi nhận mẫu số cũ/mới và lý do.
- **Current Work:** task nào đang được giao/thực hiện, dự án, executor (Codex/OpenCode/khác), thời điểm bắt đầu nếu có bằng chứng, cập nhật cuối, checkpoint và blocker. Hỗ trợ nhiều task song song. Phân biệt trạng thái được báo cáo với hoạt động quan sát được; thiếu bằng chứng thì Unknown/Stale, không khẳng định AI đang chạy realtime.
- **Activity:** tự ghi nhận thay đổi trạng thái, scope, tiến độ, blocker, nghiệm thu; hỗ trợ ghi chú Owner và lọc theo project/task/thời gian.
- **Reminders:** deadline sắp đến/quá hạn, dự án lâu chưa cập nhật, task stale/blocked, task chờ review, ngày xem xét dự án paused. Inbox, chống nhắc trùng, cấu hình ngưỡng. Nếu server/máy tắt thì kiểm tra bù khi khởi động; không cam kết thông báo khi máy tắt.
- **Settings & Reliability:** cấu hình nguồn dữ liệu, import/export, backup/restore SQLite, kiểm tra lỗi nguồn.

## 4. Data Collector — tối ưu token

Passive observation, read-only đối với repository và log nguồn. Không thêm LLM call, không yêu cầu AI gửi báo cáo trùng lặp, heartbeat hay tool call riêng cho DevPilot.

Ưu tiên đọc roadmap/task JSON, PROGRESS.md, checkpoint và báo cáo nghiệm thu hiện có. Nghiên cứu tái sử dụng Codex Miner/PIS để đọc session log và nhận diện task/executor/activity; chỉ sử dụng khi mapping có bằng chứng. Không suy đoán task ID hoặc kết quả từ log mơ hồ. Nếu thiếu dữ liệu, cho phép Owner cập nhật thủ công hoặc bổ sung task ID tối thiểu vào checkpoint hiện hữu.

Collector chuẩn hóa dữ liệu về SQLite, hỗ trợ nhận JSON update nếu nguồn đã có. Kiểm tra schema, project/task ID, duplicate, dữ liệu cũ, xung đột; lưu provenance và lỗi import. Không tự thêm/xóa task, thay đổi roadmap hay ghi Done từ báo cáo AI chưa nghiệm thu. Có thể nhận bằng chứng Owner đã nghiệm thu từ nguồn đáng tin cậy theo quy tắc được duyệt. Mọi thay đổi scope phải preview và Owner xác nhận. Không ghi ngược vào repository.

## 5. Yêu cầu Codex trước khi triển khai

Owner cho biết tiến độ hiện tại đến T014; chưa xác minh task nào đã hoàn thành hoặc chất lượng implementation. Không coi T014 là bằng chứng toàn bộ T001–T014 PASS.

1. Audit repo, roadmap, ERD, source, tests, DB/migration và trạng thái thực tế T001–T014. Phân loại KEEP / ADAPT / REMOVE / DEFER, kèm bằng chứng.
2. Đánh giá tái sử dụng backend, business rules, SQLite và dữ liệu hiện hữu; so sánh chuyển UI sang Local Web với giữ nền tảng cũ. Ưu tiên phương án ít effort và ít rủi ro nhất, không rewrite vô điều kiện.
3. Lưu baseline cũ, đề xuất migration/backup/rollback không mất dữ liệu. Không xóa code hoặc DB trước khi Owner duyệt.
4. Soạn lại PRD, workflow, business rules, ERD tối giản, roadmap và task detail có dependency, acceptance criteria, test plan, estimate. Ưu tiên Foundation/Migration → Projects/Roadmap/Import → Progress/Kanban → Collector/Current Work/Activity → Reminders/Release. Tách phần nghiên cứu log adapter khỏi core MVP nếu chưa khả thi.
5. Trình Owner báo cáo audit, scope mới, phương án kiến trúc và backlog để duyệt trước khi triển khai hoặc thay đổi phá vỡ tương thích.

**Definition of Done:** Owner mở local page, import roadmap đã duyệt, thấy đúng Done/Total/% và Kanban, biết task đang được thực hiện theo bằng chứng hiện có, xem Activity và nhận nhắc nhở; dữ liệu tồn tại sau restart, không trùng update, không mất dữ liệu và không phát sinh LLM call riêng. Giảm scope, không giảm chất lượng kiểm thử.
