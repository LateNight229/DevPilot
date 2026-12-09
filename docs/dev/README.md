# Tra cứu hồ sơ phát triển

Bắt đầu bằng mã Txxx trong packet. [TASKS.md](../v1.0/TASKS.md) giữ phạm vi thiết kế. Trước cutover M4 được Owner duyệt, PM dùng bản ghi tương ứng trong [ledger](TASK_LEDGER.json) để đối chiếu trạng thái, `assignment_ref`, `owner_acceptance_ref` và `evidence_refs`. Chat triển khai mở đúng nguồn ghi trong packet hoặc tra theo nhu cầu.

| Task | Packet | Báo cáo | Quyết định Owner |
|---|---|---|---|
| T001 | [Assignment](T001_ASSIGNMENT.md) | [Báo cáo](reports/T001.md) | [Nghiệm thu](decisions/T001_ACCEPTED_2026-12-09.json) |
| T002 | [Assignment](T002_ASSIGNMENT.md) | [Báo cáo](reports/T002.md) | [Nghiệm thu](decisions/T002_ACCEPTED_2026-12-09.json) |
| T003 | [Assignment](T003_ASSIGNMENT.md) | [Báo cáo](reports/T003.md) | [Nghiệm thu](decisions/T003_ACCEPTED_2026-12-09.json) |

Báo cáo giữ trạng thái tại thời điểm bàn giao. Dùng quyết định Owner và ledger để xác nhận trạng thái sau bàn giao. [Checkpoint gốc từ D2 đến bàn giao T002](history/D2_TO_T002_CHECKPOINT.md) lưu tiến trình các lần handoff cũ. [CHANGELOG](../../CHANGELOG.md) giữ lịch sử thay đổi và nghiệm thu. [Checkpoint hiện hành](../../CHECKPOINT.md) dùng để resume.
