# PROJECT OS — Bàn giao hiện hành

## DevPilot · DP04 Accepted

Owner nghiệm thu DP04 PASS, giữ workspace cũ và cutover NOT_RUN, giao DP05. Bằng chứng dưới đây ghi trạng thái trước quyết định.

Owner giao DP04 sau DP03 Accepted. Main 5ea7da1378602fbfa2c36c12d07dbaa93d147380, thay đổi chưa commit gồm checkpoint, DevPilot.Web Program và wwwroot index/portfolio, Application Projects, Persistence WorkspaceDatabase, PersistenceServices, SqliteWorkspaceWriter, ProjectStore và Profile, test FixtureMigrationTests và WebProjectTests. Codex Direct vì V2 chưa đăng ký root. Nguồn AGENTS.md, DEVPILOT_REBASELINE_REVIEW.md mục Project và DP04, T005/T009, QSA Dashboard UI. Ledger cũ và T014 giữ nguyên.

Local Web dùng SQLite riêng tại %LOCALAPPDATA%/DevPilot/DP04/workspace.db, khởi tạo trống. V9 dùng mapping DP03 và bảng dp04_project. ProjectService lưu goal, scope, priority, repo, deadline, Next Task, lifecycle với revision, receipt và audit. Xóa theo workflow Archived, khôi phục trạng thái trước đó. Next Task chỉ chọn leaf To Do cùng dự án, hiển thị dependency. Chưa có task thì N/A. Workspace cũ và cutover NOT_RUN. Chờ Owner nghiệm thu DP04.

Windows x64 SDK 10.0.404. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 49 Persistence + 9 Architecture + 4 Desktop, 0 skip. Kiểm tra v9, chặn WPF v8 mở v9, Review thiếu evidence, revision cũ, Next Task sai, Completed thiếu leaf hoặc xác nhận, Completed hợp lệ và Reopen. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o <temp> exit 0, 0 warning, 0 error. Copy wwwroot vào build riêng vì host cũ giữ DLL. node dp04.cjs <build> <v9-copy> tại TEMP/dp01ux-browser exit 0, Edge headless, host --test-web cổng loopback riêng. CRUD, lifecycle, CSRF, Next Task, dependency, restart và 48 tổ hợp 8 màn hình × 2 theme × 3 độ rộng 390/1280/2560. Build TEMP/DP04-build-3799de77-6e2f-4acb-ad9d-f5f0f765c4f9. Hai lần E2E đầu lỗi assertion thiếu dòng To Do và thiếu bước trở về Projects, đã sửa script. Host cũ 51841 không dùng cho nghiệm thu này.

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
