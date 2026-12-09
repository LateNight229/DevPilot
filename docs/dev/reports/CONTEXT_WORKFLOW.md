# Bàn giao cập nhật quy trình trước T004

**2026-12-09 · Chờ PM đối soát và Owner nghiệm thu.** T001–T003 Done theo ledger, M0 có 3/8 task được Owner nghiệm thu, G-M0 Pending. T004 Backlog. Đợt tài liệu theo [assignment](../CONTEXT_WORKFLOW_ASSIGNMENT.md), trên PowerShell 7.6.9 trên Windows và Git 2.54.0.windows.1, tại `main@ee6a9975a5abd0a909a2648e131abf769393cef3`.

## Thay đổi

- Chat Txxx mặc định đọc [AGENTS.md](../../../AGENTS.md) và packet, sau đó mở đúng tệp hoặc section bắt buộc trong packet. [PM_AGENT.md](../../../PM_AGENT.md), [START_PROMPT.md](../../../START_PROMPT.md), [README.md](../../../README.md) và [mẫu packet](../TASK_PACKET_TEMPLATE.md) thống nhất điểm bắt đầu, lúc tra thêm hồ sơ và cách bàn giao. PM đối soát gate, dependency, quyền và trạng thái trước khi giao.
- [Status](../../../PROJECT_STATUS.md) phản ánh trạng thái theo ledger. [Checkpoint](../../../CHECKPOINT.md) chứa bàn giao hiện hành. Bản cũ được sao nguyên văn sang [lịch sử D2 đến bàn giao T002](../history/D2_TO_T002_CHECKPOINT.md). Đường dẫn gốc `CHECKPOINT.md` vẫn trỏ đến bàn giao hiện hành. File assignment, báo cáo, hồ sơ PM và quyết định hiện có vẫn ở vị trí cũ.
- [Mục lục docs/dev](../README.md) nối mã T001–T003 với packet, báo cáo và quyết định Owner. Ledger vẫn giữ tham chiếu bằng chứng chi tiết.

## Số dòng trước và sau

So sánh tệp ở HEAD với working tree, tính cả dòng trống. Packet đã giao cho từng task có nội dung riêng. Mẫu packet được đo cho quy trình soạn packet.

| Tệp | Trước | Sau |
|---|---:|---:|
| AGENTS.md | 41 | 29 |
| PROJECT_STATUS.md | 37 | 12 |
| CHECKPOINT.md | 73 | 9 |
| PM_AGENT.md | 38 | 38 |
| START_PROMPT.md | 21 | 25 |
| README.md | 31 | 19 |
| docs/dev/TASK_PACKET_TEMPLATE.md | 19 | 19 |

## Tra từ T004 về T003

Trong [TASKS.md](../../v1.0/TASKS.md), mục **T004 — Startup opt-in, hotkey và theme cơ sở** ghi dependency T003. PM tra bản ghi T003 trong [ledger](../TASK_LEDGER.json), đối chiếu [quyết định nghiệm thu T003](../decisions/T003_ACCEPTED_2026-12-09.json) và ghi đúng refs vào packet khi được giao soạn. Nếu cần xác minh ranh giới lifecycle/hotkey, xem mục **Kiểm tra** trong [báo cáo T003](T003.md). Báo cáo ghi UX-T24 thuộc T004 và có trạng thái NOT_RUN tại thời điểm bàn giao T003.

## Bằng chứng

- `git status --short --branch`, `git rev-parse HEAD` và `git diff --cached --exit-code` xác nhận nhánh/base trong assignment và index không có thay đổi.
- Kiểm tra bằng PowerShell xác nhận trạng thái gate/task theo ledger, checkpoint lưu trữ khớp bản ở HEAD sau khi chuẩn hóa newline và SHA-256 của ledger, changelog, quyết định T003 và packet đợt này khớp trước/sau.
- Kiểm tra đích bằng `Test-Path -LiteralPath` đạt 71/71 liên kết Markdown tương đối trong 10 tệp tài liệu của đợt này và 12/12 tham chiếu ledger của gate thiết kế và T001–T004. Kiểm tra này xác minh đường dẫn nội bộ. GitHub CI được dẫn theo hồ sơ T003.
- `git diff --check` thoát 0, không có lỗi whitespace. Git cảnh báo chuẩn hóa LF sang CRLF khi cập nhật working tree.
- Build/test sản phẩm **NOT_RUN**, đợt này chỉ thay Markdown. Bằng chứng T003 được dẫn theo hồ sơ PM và Owner hiện có, chưa chạy lại trong đợt này.

PM kiểm tra độc lập 71 liên kết nội bộ trong 9 tệp, 93 SHA-256 của snapshot thiết kế, trạng thái T003 Done và T004 Backlog. Ba tệp dùng chung giảm từ 151 xuống 50 dòng. PM trình Owner nghiệm thu đợt tài liệu. T004 chưa được giao.
