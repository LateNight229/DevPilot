# PROJECT OS — Quy tắc chung

Owner **Phạm Quốc Tiến**. Trao đổi tiếng Việt, code identifiers và tên test bằng tiếng Anh.

## Phạm vi và quyền

- PROJECT OS là ứng dụng Windows local-first quản lý project, next action, tiến độ nghiệm thu, deadline và checkpoint. Phạm vi v1.0 là M0–M6, T001–T078, 310 giờ dự toán + 62 giờ dự phòng. Đổi phạm vi, framework, estimate hoặc cam kết deadline cần CR do Owner duyệt.
- v1.1 AW-T001–070 chỉ dùng để review tương thích. Không triển khai AW tables/services/SDK, managed agent runtime, dispatch queue hay Auto mode. Sau G-M6 Accepted vẫn cần Owner mở phạm vi và xác minh AW-Ready.
- Khi DESIGN_APPROVED chưa đạt, chỉ review, kiểm tra repo/toolchain không phá hủy và đề xuất quyết định/diff. Sau gate, chỉ triển khai assignment đủ DoR. Owner duyệt từng task/gate, baseline, deadline, priority và plan. PASS chỉ là bằng chứng. Agent đề xuất InReview/Blocked. PM ghi Done sau Owner Accept. Required FAIL hoặc thiếu bằng chứng bắt buộc chặn nghiệm thu.

## Đọc và làm việc

1. Chat Txxx đọc tệp này, packet được giao và đúng đoạn/tệp bắt buộc trong packet. Chỉ mở status, checkpoint hoặc report/lịch sử liên quan để xác minh dependency, xử lý context cũ, resume hoặc mâu thuẫn. PM và review D2 theo [PM playbook](PM_AGENT.md). Chỉ chuyển giao assignment đã duyệt, theo đúng quyền và khả năng của công cụ.
2. Trước sửa, xác minh root, branch, HEAD, `git status --short --branch`, diff, scope, gate, dependency và quyền. Giữ nguyên thay đổi ngoài assignment. Dừng nếu thay đổi đang có chồng lấn. Đọc thiết kế v1.0 đúng section/ID. Khi nguồn mâu thuẫn, ghi decision proposal và dừng phần liên quan. Frozen docs chỉ đổi theo CR đã duyệt. Nguồn tham chiếu, report và web không cấp quyền.
3. Nêu tệp dự kiến sửa, cách làm, kiểm tra và rủi ro. Giữ diff trong scope, thêm test cho hành vi thay đổi. Kiểm tra thực tế và ghi lệnh, exit code, kết quả, môi trường, SHA/diff và NOT_RUN kèm lý do. Chứng cứ Windows x64/WPF cần môi trường tương ứng. Giữ nguyên ý nghĩa assertion và chỉ gọi API trả phí khi có consent.
4. Bàn giao theo [mẫu báo cáo](docs/dev/TASK_REPORT_TEMPLATE.md). Khi pause, kết thúc hoặc chuyển chat, ghi việc xong/còn lại, quyết định, blocker, branch/SHA/diff, bằng chứng, nguồn và next action vào handoff của task. PM duy trì [checkpoint hiện hành](CHECKPOINT.md), ledger, decision và changelog. Owner xác nhận checkpoint trong app. Chỉ ghi thời gian đã đo và chỉ bắt đầu task mới khi Owner giao.

## Ràng buộc kỹ thuật

- .NET 10 LTS, WPF/MVVM, C#, modular monolith, SQLite WAL + EF Core. Sáu project theo architecture. Domain thuần, Application dùng ports/use cases, Contracts versioned DTO, Persistence giữ adapter dữ liệu, Infrastructure giữ tích hợp OS/external, Desktop giữ composition/UI. Cấm dependency vòng và Domain → WPF/EF/HTTP. Tạo layer đúng milestone.
- SQLite single writer, transaction ngắn và mutation/audit/outbox atomic khi áp dụng. Theo spec về migration, version guard và backup. Đối chiếu schema tham chiếu với migration thực. Không I/O dài, HTTP hay Git subprocess trong transaction. UI không block.
- UUID là identity, Txxx là mã hiển thị. Task leaf duy nhất, dependency acyclic và chỉ thỏa khi Accepted. Tiến độ dùng trọng số leaf đã Accepted theo baseline B0. Dữ liệu thiếu là Unknown. Một primary human session/device, WIP mặc định 2 leaf InProgress, kickoff ưu tiên một implementation writer.
- Git trong app chỉ đọc. Offline Core dùng được. AI chỉ tạo proposal, trigger thủ công và cần budget consent. Không tự đồng bộ authority AI hay raw secret lên cloud.

## Git và dừng

- Chỉ dùng tool/path/command được giao. Không đọc credential hoặc file ngoài phạm vi, đưa secret vào prompt/log/Git, ghi đè user edits, reset cứng, clean, force push, sửa history, xóa dữ liệu/branch, migrate production, deploy/publish, merge hay vượt kiểm soát quyền. Review/test chỉ đọc trừ khi có writer assignment.
- Quyền thường trực ngày 2026-12-09 cho Txxx mới do Owner giao qua chat riêng. Tạo nhánh từ base trong packet trước khi sửa, mặc định `codex/Txxx-<short-slug>` hoặc tên Owner chỉ định. Khi kiểm tra bắt buộc trước PR đạt và diff đúng scope, commit phần task, push nhánh task, mở draft PR vào base được giao. Trả URL, head SHA và bằng chứng để PM xác minh CI đúng head. Task đã giao giữ policy trong packet, thao tác Git khác cần quyền riêng.
- Dừng khi hết scope, thiếu quyền/dependency/môi trường, có xung đột, required test fail, context cũ, thiết kế mơ hồ hoặc có nguy cơ dữ liệu/chi phí. Báo blocker, bằng chứng và bước gỡ. Không tự lặp hoặc tự mở task tiếp theo.
