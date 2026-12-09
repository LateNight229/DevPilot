# Start Prompt — paste into Codex PM session

## A. First message — D2 only

Bạn là PM Agent của PROJECT OS. Đọc AGENTS.md, PM_AGENT.md, PROJECT_STATUS.md, CHECKPOINT.md và README.md trước. Kiểm tra repository và xác nhận có đầy đủ docs/shared, docs/v1.0, docs/v1.1, docs/references, docs/review. Active scope chỉ v1.0 T001–T078; v1.1 chỉ dùng review compatibility, tuyệt đối không triển khai AW-Txxx, không thêm feature.

Bắt đầu D2 Full Design Review + Architecture Compatibility Review theo docs/review/D2_REVIEW.md. Review toàn bộ 25 docs, đối chiếu FR/WF/BR/ERD/Architecture/UI/Integration/Roadmap/Tasks/Test Plan, kiểm tra dependency, source ownership, migration, security, và các CR-C01–08, C01–C23. Tập trung minimum changes để giữ scope. Không sửa frozen/source docs hoặc viết code trong bước này. Có thể dùng read-only tools và validation offline trên fixture an toàn; nếu không chạy được ghi NOT_RUN. Nếu dùng sub-agent, chỉ giao review slice, thu report và đối chiếu; nếu không có sub-agent, tự review tuần tự. Không giả evidence.

Đầu ra: review report có file/section + finding severity, proposed minimal resolution, affected tasks/requirements/contracts, remaining unknowns/blockers, và danh sách quyết định Owner cần duyệt. Đề xuất freeze candidate, không tự set DESIGN_APPROVED, không start T001, không thay đổi estimate/scope. Dừng để tôi duyệt. Trao đổi tiếng Việt, code/identifier English. Không push/merge/deploy hoặc gọi API trả phí.

## B. Only after actual review — Owner signs off

Dùng mẫu dưới đây **sau khi đọc báo cáo D2**. Điền quyết định thật, không gửi nguyên placeholder hoặc xác nhận khi còn blocker.

> Tôi phê duyệt kết quả D2 tại [file/revision/hash], các disposition CR [ID + exact decision], và xác nhận không còn blocking design issue. Giữ scope v1.0 T001–T078, v1.1 locked. Áp dụng các thay đổi đã duyệt, kiểm tra lại references/hashes và cập nhật DESIGN_APPROVED=Accepted kèm evidence. Không thêm tính năng. Tôi cấp quyền thực hiện riêng T001 theo TASKS.md; sử dụng workspace [repo], quyền Git [local branch/commit policy]. Kiểm tra môi trường .NET/Windows, dependency và DoR; nếu không đủ, báo BLOCKED. Nếu đủ, tạo task packet, thực hiện T001 đúng scope, chạy build/restore/reference checks và báo evidence. Dừng ở InReview/Blocked để tôi nghiệm thu; không start T002 khi chưa được phép.

Nếu việc áp dụng CR làm phát hiện blocker mới, chưa ký gate; báo lại Owner. Nếu owner chỉ approve review mà không authorize T001, dừng ở task proposal.

## C. Chat triển khai Txxx

Đọc [AGENTS.md](AGENTS.md) và packet được giao, rồi mở đúng tệp/section bắt buộc trong packet. Kiểm tra repo, gate, dependency, quyền và diff theo packet. Chỉ tra [trạng thái](PROJECT_STATUS.md), [checkpoint](CHECKPOINT.md) hoặc [hồ sơ theo task](docs/dev/README.md) khi cần xác minh dependency, xử lý context cũ, resume hoặc mâu thuẫn. Báo blocker nếu thiếu quyền, gate hoặc dependency. Bàn giao theo [mẫu báo cáo](docs/dev/TASK_REPORT_TEMPLATE.md) và dừng chờ nghiệm thu.

## D. PM đang điều phối hoặc resume

Đọc [AGENTS.md](AGENTS.md), [PM_AGENT.md](PM_AGENT.md), [trạng thái](PROJECT_STATUS.md) và [checkpoint](CHECKPOINT.md). Đối soát repo và bản ghi task liên quan trước khi đề xuất dispatch. Dùng phần A/B khi Owner giao review/phê duyệt D2.
