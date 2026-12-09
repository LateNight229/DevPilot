# PROJECT OS

Ứng dụng Windows local-first cho một developer quản lý nhiều project. Phạm vi v1.0 gồm portfolio, continuity, personal PM, Git/context/report, đề xuất AI và đồng bộ Core tùy chọn. Agent Workspace v1.1 là thiết kế tương lai.

## Bắt đầu

- Chat triển khai Txxx đọc [quy tắc chung](AGENTS.md), packet được giao và đúng nguồn bắt buộc trong packet. Chỉ tra [trạng thái](PROJECT_STATUS.md), [checkpoint](CHECKPOINT.md) hoặc [hồ sơ theo task](docs/dev/README.md) khi cần xác minh dependency, xử lý context cũ, resume hoặc mâu thuẫn.
- Chat PM dùng [PM playbook](PM_AGENT.md) và [prompt theo vai trò](START_PROMPT.md). Xem [trạng thái hiện hành](PROJECT_STATUS.md) để xác định gate và hành động tiếp theo.
- Kiểm tra build và test theo [hướng dẫn Windows x64](docs/dev/DEVELOPMENT.md).

## Tài liệu

| Nguồn | Nội dung |
|---|---|
| [Thiết kế v1.0](docs/v1.0/) | Yêu cầu, nghiệp vụ, ERD, kiến trúc, tích hợp, UX, workflow, roadmap, task và test. |
| [Shared](docs/shared/) và [v1.1](docs/v1.1/) | Định hướng và thiết kế tương lai để đối chiếu tương thích. |
| [References](docs/references/) | SQL/schema/JSON và gói tham chiếu theo phiên bản. Đường dẫn logic trong bản gốc tra theo tên tệp tại thư mục phiên bản. Giữ layout gốc khi chạy validator hoặc chỉ rõ đầu vào. |
| [Design review](docs/review/) | Findings, hash, validation và quyết định freeze. |
| [Hồ sơ phát triển](docs/dev/README.md) | Ledger, packet, báo cáo, quyết định và lịch sử bàn giao. |
