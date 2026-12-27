# PROJECT OS — Bàn giao hiện hành

## DevPilot · DP02 Accepted

Owner nghiệm thu DP02 PASS trên fixture v8 tại main 5ea7da1378602fbfa2c36c12d07dbaa93d147380. Workspace thật NOT_RUN. [Bằng chứng DP02](DEVPILOT_REBASELINE_REVIEW.md). Owner giao DP03 trên bản sao fixture. Hồ sơ PROJECT OS bên dưới giữ nguyên.

## DevPilot · DP03 Accepted

Owner nghiệm thu DP03 PASS trên fixture, duyệt chuyển leaf thiếu evidence sang Review. Workspace thật và cutover NOT_RUN. Owner giao DP04. Bằng chứng dưới đây ghi trạng thái trước quyết định.

Main 5ea7da1378602fbfa2c36c12d07dbaa93d147380, chưa commit. Codex Direct vì V2 chưa đăng ký root. Nguồn AGENTS.md, backlog DP03 và mục Chuyển đổi và rollback, T005 Recovery, T014 ScopePlan. Diff gồm Program.cs, WorkspaceDatabase.FixtureMigration.cs, FixtureMigrationTests.cs và checkpoint này. CLI --migrate-fixture tạo bản sao v9 có bảng dp03_* bên cạnh lịch sử v8. Không cutover. Chờ Owner nghiệm thu DP03.

Windows x64 SDK 10.0.404. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 47 Persistence + 9 Architecture + 4 Desktop, 0 skip. Test ngắt trước commit trả về v8, retry từ archive, chạy lại v9 cho mapping giống nhau. Đã sửa lỗi đọc EvidenceId trong JSON và kiểm tra hash trước khi mở DB. TEMP/DevPilot-DP03-nrocjjfp.u44/mapping.jsonl ghi 1 container, 2 leaf, 1 Done có evidence, 1 PendingEvidenceReview, B0 150. Hash archive giữ nguyên.

dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o <temp> và dotnet DevPilot.Web.dll --migrate-fixture exit 0. Smoke đầu lỗi 404 do thiếu wwwroot, publish exit 1 vì PID 12700 giữ DLL. Copy wwwroot vào thư mục build riêng, chạy dotnet DevPilot.Web.dll --smoke-fixture tại đó exit 0. HTTP 200 cho trang gốc, portfolio và 3 chi tiết trên loopback 62218. Web dùng fixture v8. Workspace thật và cutover NOT_RUN.

**2026-12-12 · T014 · Chờ Owner nghiệm thu**

- **Đã xong.** Owner nghiệm thu [T013](docs/dev/decisions/T013_ACCEPTED_2026-12-10.json). PR #12 đã merge, Windows x64 CI đạt.
- **Automation.** Owner bật Auto On khi yêu cầu tiếp tục T014 ngày 2026-12-12. Phạm vi hiện tại là đối soát và trình nghiệm thu T014 theo quyền dự án.
- **Git/CI.** Base triển khai `main@e0d6dd5`, commit triển khai `4c4b3c9`. GitHub xác nhận [PR #13](https://github.com/LateNight229/DevPilot/pull/13) đã merge vào `main@d149e85`. [Windows x64 CI](https://github.com/LateNight229/DevPilot/actions/runs/48507257313) đạt trên head cuối `2736aa2`. Diff `src` và `tests` từ commit triển khai đến head cuối rỗng. `git diff --check HEAD^1 HEAD` qua trước khi cập nhật checkpoint.
- **Nghiệm thu.** PM đề xuất InReview theo [báo cáo T014](docs/dev/reports/T014.md), gồm 58/58 test trước PR. Kiểm tra WPF và phép tính tiến độ đầy đủ thuộc lát sau theo báo cáo. Ledger vẫn T014 InProgress, T015 Backlog. G-M0 Accepted, G-M1 Pending.
- **Tiếp theo.** Owner quyết định Accept hoặc yêu cầu sửa T014. PM cập nhật ledger khi có quyết định. T015 chờ Owner giao.

[Checkpoint lịch sử D2 đến bàn giao T002](docs/dev/history/D2_TO_T002_CHECKPOINT.md) và [mục lục theo task](docs/dev/README.md).
