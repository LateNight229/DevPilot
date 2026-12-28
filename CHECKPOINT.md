# PROJECT OS — Bàn giao hiện hành

## DevPilot · DP14 InReview

Owner nghiệm thu DP13 PASS trong MVP, đã commit push. Main sạch tại bff50e473307e7a7edea59799e0c7b5d4643dee7 trùng origin/main trước DP14. Codex Direct do Agent Bridge V2 chưa đăng ký root. Nguồn backlog DP14 và gate release trong DEVPILOT_REBASELINE_REVIEW.md. Diff chưa commit gồm Start-DevPilot.bat, docs/dev/collector.v1.schema.json, DEVPILOT_GUIDE.md, DP14_RELEASE.md, DP14_REAL_PROJECT_UAT.md, tests/DevPilot.Release và checkpoint. Không sửa ledger, T014, logic sản phẩm hoặc workspace cũ.

[Báo cáo](docs/dev/DP14_RELEASE.md) · [Hướng dẫn](docs/dev/DEVPILOT_GUIDE.md) · [Real Project UAT](docs/dev/DP14_REAL_PROJECT_UAT.md). Owner chọn DevPilot làm công cụ cá nhân, chấp nhận residual risks MVP, không DP14-R1. Lỗi phát sinh xử lý theo nhu cầu thực tế. BAT --serve đã mở 127.0.0.1:51842, Edge HTTP 200, Web v9 có 0 project. Đã kiểm tra form Add Project. Chờ Owner chọn dự án, walkthrough thực tế và xác nhận sử dụng được trước khi chốt PASS và commit sạch. DP01 và DP11 PARTIAL. Collector có thể bỏ qua thay đổi giữ nguyên size và mtime. Backup Settings chưa hoạt động thật, chỉ mô phỏng lịch và không tạo bản sao. Workspace thật, cutover và Owner UAT NOT_RUN.

Windows x64, SDK 10.0.404. Start-DevPilot.bat --smoke-fixture exit 0. pwsh -NoProfile -File tests/DevPilot.Release/run.ps1 exit 0, TEMP/dp14-release.log. Full regression 69/69, 0 skip. Edge 48 + 160 tổ hợp, 176 request cùng origin, 0 ngoài origin trong kiểm tra offline. Bản sao v8 giữ 30 bảng/31 dòng sau migration v9. Backup/restore Web v9 trùng 44 bảng/300 dòng. SQLite 3.53.3 đi kèm ứng dụng kiểm tra integrity và FK đạt, Python SQLite 3.40.1 báo CHECK với NULL JSON. Crash, replay, security, persistence, đo 100 sự kiện và schema đã kiểm tra. Scheduler PASS, python TEMP/dp14-scheduler.py TEMP/DP14-1798427507826 exit 0. Sau 901,265 giây không có HTTP, SQLite ghi đúng một nhắc Inactivity.

## DevPilot · DP13 InReview

Owner nghiệm thu DP12 PASS. Main sạch tại 8e41f6b60709fc961e676a1b19b808993662d8df trùng origin/main trước DP13. Codex Direct vì V2 chưa đăng ký root. Theo DEVPILOT_REBASELINE_REVIEW.md mục 6–7, DP13. Diff chưa commit gồm Program.cs, SourceCollector.cs, portfolio.js, Reminders.cs ở Application và Persistence, PersistenceServices.cs, ProjectStore.cs, ProjectStore.Collector.cs, WorkspaceDatabase.cs, WebCollectorTests.cs, ReminderTests.cs và checkpoint. Chờ Owner review.

SQLite lưu cấu hình và từng kỳ nhắc, unique theo project/task/rule đang mở. Đóng khi hết điều kiện, giữ ID và đã đọc khi chuyển quá hạn. Deadline project/task theo ngày địa phương, mặc định 3 ngày. Inactivity 72 giờ theo updated_at, Stale 2 giờ theo quan sát DP12 hợp lệ. Blocked và Review ngay. Paused chỉ nhắc ngày xem lại, Completed và Archived dừng nhắc. Quét khi mở, sau mutation Web/Collector và mỗi 15 phút. Reminders tải lại mỗi 15 giây khi mở. Không sửa trạng thái task, không LLM, Telegram, email hoặc cutover. Giữ CSS, ledger, T014.

Windows x64 SDK 10.0.404. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o TEMP/DP13-1798427142267 -p:RestoreLockedMode=true exit 0. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 56 Persistence + 9 Architecture + 4 Desktop, 0 fail/skip. Kiểm tra biên 2h, 72h, 3 ngày lịch, nửa đêm Asia/Ho_Chi_Minh, cấu hình, Paused và nguồn thiếu. node --check portfolio.js và git diff --check exit 0.

Edge headless node TEMP/dp01ux-browser/dp13.cjs TEMP/DP13-1798427343994 exit 0 trên fixture --test-web sạch, 48 tổ hợp giao diện, DP06–12, Blocked, đóng khi Unblocked, Review, đã đọc, cấu hình, restart và dedup. Đã sửa script kiểm tra sai màn hình và tạo fixture mới tránh sao chép DB thử cũ. Chưa đo chu kỳ 15 phút bằng thời gian thực.

## DevPilot · DP12 InReview

Owner nghiệm thu DP11 PASS phạm vi MVP. Main sạch tại 8ca33dbe1f95ef5ab93bd2e7f01f51cb2ae5aab0 trùng origin/main trước DP12. Codex Direct vì V2 chưa đăng ký root. Theo DEVPILOT_REBASELINE_REVIEW.md mục 6–7 và DP12. Diff chưa commit gồm Program.cs, portfolio.js, Collector.cs, Projects.cs, ProjectStore.Collector.cs, WebCollectorTests.cs và checkpoint. Chờ Owner review.

Current Work giữ bố cục thẻ và bộ lọc dự án. Task In Progress hiển thị riêng trạng thái task, blocker, quan sát nguồn và khai báo Owner. API work lấy sự kiện mới nhất theo UUID, độc lập giới hạn 100 dòng Settings. Missing mapping, xung đột, thiếu executor hoặc timestamp, nguồn lỗi hoặc tắt cho Unknown. Từ 2 giờ tính theo eventAt là Stale. Gần đây chỉ biểu thị tuổi sự kiện. Bắt đầu thiếu bằng chứng hiển thị Unknown. Owner lưu executor và checkpoint qua Activity có tiền tố Current Work. Làm mới mỗi 15 giây khi mở Current Work, tạm dừng khi focus form hoặc đang lưu. Giới hạn Collector DP11 bên dưới vẫn áp dụng. Không dùng LLM. Workspace cũ và cutover NOT_RUN theo phạm vi.

Windows x64 SDK riêng 10.0.404. dotnet mặc định thiếu SDK, chuyển sang LOCALAPPDATA/DevPilot/sdk10. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o TEMP/DP12-1798426420637 -p:RestoreLockedMode=true exit 0, 0 warning/error. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 55 Persistence + 9 Architecture + 4 Desktop, 0 fail/skip. node --check portfolio.js và git diff --check exit 0.

Edge headless node TEMP/dp01ux-browser/dp12.cjs TEMP/DP12-1798426722975 exit 0 với wwwroot sao chép vào fixture --test-web. 48 tổ hợp, DP06–11, hai executor, nhập tay, tự cập nhật, thiếu startedAt, conflict, ngưỡng 2h qua clock trình duyệt, lỗi nguồn và phục hồi, restart, Review và progress 1/6. Đã sửa lỗi mất lựa chọn dự án khi refresh, selector và kỳ vọng fixture theo dữ liệu thực.

## DevPilot · DP11 InReview

Owner nghiệm thu DP10 PASS. Main sạch tại ef709ba12793ade9cff1068b0b6731a04dda4cd0 trước DP11. Phạm vi DEVPILOT_REBASELINE_REVIEW.md mục 6–7, DP11 và DEVPILOT_SCOPE_REBASELINE.md mục 4. Codex Direct vì V2 chưa đăng ký root. Diff chưa commit gồm Program.cs, SourceCollector.cs, portfolio.js, Projects.cs, Collector.cs, ProjectStore.cs, ProjectStore.Collector.cs, WorkspaceDatabase.cs, WorkspaceDatabase.Collector.cs, WebCollectorTests.cs và checkpoint. Giữ CSS, ledger, T014. DP12, workspace cũ, cutover NOT_RUN. Chờ Owner nghiệm thu DP11.

Settings cấu hình đường dẫn tương đối dưới repo tuyệt đối của project. Tự quét lúc khởi động và mỗi 30 giây với nguồn bật của project Active, có Quét ngay. File local JSON, JSONL hoặc Markdown có một khối JSON, tối đa 1 MiB và 1000 sự kiện mỗi lượt. Không đọc log phiên hoặc suy đoán ID từ văn bản tự do. Parser v1 nhận schemaVersion=1, projectId UUID, taskId UUID hoặc code, state, eventAt ISO có timezone, tùy chọn eventId, executor, startedAt. JSON có thể là mảng. Roadmap tasks chỉ quan sát. Không có LLM, ghi repo hoặc tự nghiệm thu. Nguồn chưa tin cậy hay thiếu timestamp chỉ quan sát. Mapping sai, stale, conflict và trạng thái bị bảo vệ có kết quả riêng. Chỉ cập nhật In Progress, Review, Blocked và Unblocked theo guard. SQLite lưu nguồn, hash, locator, parser, timestamp, kết quả và receipt, không lưu log thô. JSONL xác minh prefix trước khi parse phần nối thêm. Bỏ qua file cùng size và mtime, nên thay đổi giữ nguyên cả hai dấu này có thể bị bỏ qua. Settings hiển thị 10 quan sát gần nhất trong 100 bản ghi API, dữ liệu gốc giữ trong SQLite. Không có fixture Codex Miner/PIS xác thực mapping, không tích hợp.

Windows x64 SDK 10.0.404. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o TEMP/DP11-build -p:RestoreLockedMode=true exit 0, 0 warning/error. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 55 Persistence + 9 Architecture + 4 Desktop, 0 fail/skip. Test đầu dùng timestamp trước audit gốc nên Stale, đổi clock fixture nguồn để kiểm tra sự kiện mới. node --check portfolio.js và git diff --check exit 0.

Edge headless node TEMP/dp01ux-browser/dp11.cjs TEMP/DP11-0cc4ee15-810e-418a-b150-7b3a8ec2f728 exit 0. 48 tổ hợp, DP06–10, nguồn JSONL, hash trước/sau, replay, receipt, restart, sai project, stale, conflict, file lỗi và phục hồi, 4 Activity collector, progress 1/5. Đã sửa selector script và dùng task độc lập sau khi dependency chưa thỏa chặn Review. dp11-formats.cjs cùng fixture exit 0, JSON, Markdown, roadmap, nguồn không tin cậy, file thiếu và quá lớn.

node TEMP/dp01ux-browser/dp11-metrics.cjs trên fixture trên exit 0. Get-Process tiến trình Web, không gồm Edge, một nguồn. 100 sự kiện Done bị bảo vệ trong 28.914 giây gồm chờ timer, CPU 0.953125 giây, WorkingSet64 từ 82796544 lên 102387712 byte. Chu kỳ không đổi 31.353 giây, CPU 0.46875 giây, WorkingSet64 104464384 byte, PrivateMemorySize64 39632896 byte. Không tăng số observation, SHA256 nguồn trước/sau 2f16bda2f3d3ec9a3400ec6259c099caf96b6b3620ea62e5df2cd8a23e890deb. Số đo toàn tiến trình, không tách riêng parser.

## DevPilot · DP10 Accepted

Owner nghiệm thu DP10 PASS. Chốt checkpoint trước DP11.

Owner nghiệm thu DP09 PASS, giao DP10 theo DEVPILOT_REBASELINE_REVIEW.md mục 8, History và DP10. Main sạch tại e3dc671e392a86d311261939394313468d6fb949 sau bd1f615. Codex Direct vì V2 chưa đăng ký root. Diff chưa commit gồm Program.cs, portfolio.js, Projects.cs, ProjectStore.cs, WorkspaceSettingsStore.cs, WebAcceptanceTests.cs và checkpoint. Giữ CSS, ledger và T014. DP11, workspace cũ và cutover ngoài phạm vi, NOT_RUN.

Heatmap 52 tuần, biểu đồ 7/14/30 ngày và tổng chỉ đếm leaf có nghiệm thu hiệu lực theo timezone workspace. Timeline đọc audit_event theo project, lọc task và ngày, giữ Reopen. Ghi chú Owner dùng transaction và receipt hiện có, retry cùng command ID. Settings reader kiểm tra schema theo loại workspace để đọc timezone Web.

Windows x64 SDK 10.0.404. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o TEMP/DP10-build -p:RestoreLockedMode=true exit 0, 0 warning/error. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 54 Persistence + 9 Architecture + 4 Desktop, 0 fail/skip. Test retry, scope, rollback khi trigger chặn receipt. Lần đầu assertion sai kiểu ngoại lệ, đã kiểm tra DbUpdateException bọc SqliteException và chạy lại. node --check portfolio.js, git diff --check exit 0.

Edge headless node TEMP/dp01ux-browser/dp10.cjs TEMP/DP10-<uuid> exit 0 trên --test-web. 48 tổ hợp 8 màn hình × 2 theme × 3 chiều rộng. 364 ô, 7/14/30 điểm, 1 nghiệm thu hiệu lực sau Reopen khớp SQLite và progress 1/4. Timeline 27 ID riêng biệt gồm 1 ghi chú, khớp sau restart. Kiểm tra lọc task, khoảng ngày, đổi dự án, escape HTML và ranh giới 16:59:59 → 17:00:00 UTC tại Asia/Ho_Chi_Minh. Đã sửa lỗi schema Settings Web, selector và điều kiện chờ ghi chú trong script, chạy lại fixture sạch. Chờ Owner nghiệm thu DP10.

## DevPilot · DP09 Accepted

Owner nghiệm thu DP09 PASS tại bd1f615. Chốt checkpoint trước DP10.

Owner nghiệm thu DP08 PASS, giao DP09 theo DEVPILOT_REBASELINE_REVIEW.md mục 3–4 và DP09. Main sạch tại 162bdbd4ab9b1cbdf52c1af05c26890e99116d3f sau 8cedcce. Codex Direct vì V2 chưa đăng ký root. Diff chưa commit gồm portfolio.js, roadmap.js, ProjectStore.Acceptance.cs, ProjectStore.Import.cs, ProjectStore.Profile.cs, WorkspaceDatabase.Acceptance.cs, WorkspaceDatabase.cs, WebAcceptanceTests.cs và checkpoint. Giữ bố cục, CSS, ledger và T014. Workspace cũ và cutover NOT_RUN theo yêu cầu.

Kanban và Roadmap dùng chung quyết định có lý do và xác nhận Owner. Kéo Done mở form nghiệm thu, cần chứng cứ. Blocked giữ cột, chặn Start, Submit, Accept. Return về In Progress, Reopen về Review và vô hiệu nghiệm thu. Web SQLite nâng dp07_task trong transaction khi thiếu cột blocker, giữ task và content_revision. Start xóa Next Task trùng. Dashboard tải lại snapshot và rollup DP08 sau ghi.

Windows x64 SDK 10.0.404. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o TEMP/DP09-build -p:RestoreLockedMode=true exit 0, 0 warning/error. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 53 Persistence + 9 Architecture + 4 Desktop, 0 fail/skip. node --check portfolio.js và roadmap.js, git diff --check exit 0.

Edge headless node TEMP/dp01ux-browser/dp09.cjs TEMP/DP09-<uuid> exit 0 trên --test-web, 48 tổ hợp 8 màn hình × 2 theme × 3 chiều rộng. Kéo thả ở 1280 px, hủy form Done, chặn nhảy cột, Block/Unblock, Return, Submit, Accept, Start, Reopen. Đối chiếu SQLite, API, Kanban, Roadmap, KPI, feed và scope. Restart giữ In Progress và blocker. Progress 2/4 → 1/4 sau Reopen. Fixture tái tạo schema dp07_task cũ có dữ liệu Review trước restart. Đã sửa script kéo trên viewport hẹp và lỗi đọc current trước khởi tạo khi Block, chạy lại fixture sạch. Chờ Owner nghiệm thu DP09.

## DevPilot · DP08 Accepted

Owner nghiệm thu DP08 PASS. Chốt checkpoint trước DP09.

Owner nghiệm thu DP07-R1 PASS, giao DP08 theo DEVPILOT_REBASELINE_REVIEW.md mục 4 và DP08. Main sạch tại bf379f21f2ecfd103ea6312c6c72ecbde38be201 sau 1aeb644. Codex Direct vì V2 chưa đăng ký root. Diff DP08 chưa commit gồm Projects.cs, ProjectStore.Profile.cs, Program.cs, portfolio.js, roadmap.js, WebAcceptanceTests.cs và checkpoint. Snapshot SQLite dùng Counts chung với preview và lịch sử scope. Dashboard tra UUID, hiển thị N/A khi rỗng, làm tròn tối đa một chữ số, giới hạn 99.9% khi chưa đủ. Giữ UI/UX, ledger và T014. Workspace cũ và cutover NOT_RUN theo yêu cầu.

Windows x64 SDK 10.0.404. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o TEMP/DP08-build -p:RestoreLockedMode=true exit 0, 0 warning/error. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 52 Persistence + 9 Architecture + 4 Desktop, 0 fail/skip. SQLite kiểm tra 0/0, chuyển nhóm, đổi nội dung, 2/5 → 2/4 → 1/4 → 1/5 và lịch sử ba cấp.

Edge headless node TEMP/dp01ux-browser/dp08.cjs TEMP/DP08-<uuid> exit 0, fixture --test-web riêng, 48 tổ hợp, DP05–07, đối chiếu SQLite, scope, feed, KPI và nhóm Roadmap. Accept, Cancel, Reopen, Restore, restart cho 2/4 → 2/3 → 1/3 → 1/4 → 1/4. Kiểm tra N/A, 33.3%, 99.9%, 100%. Lần đầu script lỗi escape, thiếu wwwroot và bước xác nhận preview, đã sửa và chạy lại fixture mới. git diff --check exit 0. Chờ Owner nghiệm thu DP08.

## DevPilot · DP07-R1 Accepted

Owner nghiệm thu DP07-R1 PASS. Chốt checkpoint trước DP08. Ledger, T014 và workspace cũ giữ nguyên.

### DP07-R1 · InReview

Owner yêu cầu hoàn thiện UI nghiệm thu và bảo vệ scope, giữ DP07 InReview. Main 0e860ee4a0778c5bd0ef2a50612b5d8fb07b1ef6, tiếp tục trên diff DP07 chưa commit, index rỗng. Codex Direct do V2 chưa đăng ký root. Nguồn AGENTS.md, DEVPILOT_REBASELINE_REVIEW.md mục 2–4 và DP07, QSA Dashboard UI. Ledger, T014 giữ nguyên, workspace cũ và cutover NOT_RUN. Chưa mở DP08.

R1 thay đổi Web Program.cs, roadmap.js, portfolio.js, portfolio.css, Application Projects và RoadmapDocument, Persistence ProjectStore, Roadmap, Import, Acceptance, test RoadmapEditorTests, RoadmapImportTests, WebAcceptanceTests và WebProjectTests. UI Roadmap có Accept, Reopen, Cancel, Restore, lý do, xác nhận Owner, chứng cứ khi Accept, lịch sử và mục Đã hủy. Editor và import dùng chung preview/validation, SHA-256 và proof do host cấp, xác nhận, lý do, revision kiểm tra lại trong transaction. Preview cần tạo lại sau restart. Chuyển nhóm giữ nghiệm thu, sửa nội dung cảnh báo và đưa về Review. Lịch sử đọc quyết định, invalidation và nghiệm thu nguồn. Điều kiện Review dùng fixture, luồng Kanban thuộc DP09.

Windows x64 SDK 10.0.404. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o TEMP/DP07-build -p:RestoreLockedMode=true exit 0, 0 warning/error. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 52 Persistence + 9 Architecture + 4 Desktop, 0 fail/skip. Edge node TEMP/dp01ux-browser/dp07r1.cjs TEMP/DP07R1-2 exit 0, host --test-web riêng. Seed Review bằng SQLite trên fixture, thao tác Owner qua UI ở 390/1280, xác nhận bắt buộc, lịch sử, preview editor, hủy preview, chuyển nhóm, sửa nội dung, restart, DP05–06 và 48 tổ hợp 8 màn hình × 2 theme × 3 độ rộng. 7/7 ca API bị từ chối HTTP 409 gồm thiếu preview, thiếu xác nhận editor, sửa payload, import thiếu proof, Accept thiếu xác nhận/chứng cứ, Cancel thiếu preview. git diff --check exit 0. Chờ Owner nghiệm thu DP07.

### Bằng chứng DP07 trước R1

Owner nghiệm thu DP06 PASS về chức năng, giao DP07. Main 0e860ee4a0778c5bd0ef2a50612b5d8fb07b1ef6 là checkpoint DP06, index và working tree sạch ngay sau commit. Không thực hiện push. Lúc kiểm tra cuối origin/main cùng SHA. DP07 chưa commit, index rỗng. Codex Direct vì V2 chưa đăng ký root. Nguồn AGENTS.md, DEVPILOT_REBASELINE_REVIEW.md mục 3–4, Acceptance, ScopeRevision, DP07. Ledger và T014 giữ nguyên. Workspace cũ và cutover NOT_RUN.

Application Projects, RoadmapDocument, Persistence ProjectStore, Acceptance, Import, Profile, Roadmap, WorkspaceDatabase, FixtureMigration và Acceptance, Web Program.cs, roadmap.js, WebAcceptanceTests và WebProjectTests. Web v9 thêm dp07_task, dp07_acceptance, dp07_scope khi PrepareWebCopy. Owner xác nhận Accept từ Review có evidence, không blocker hoặc dependency chưa thỏa. Reopen về Review, vô hiệu nghiệm thu trong Web, giữ bản ghi nguồn. Sửa title, code hoặc dependency qua preview tăng content revision và invalidate, chuyển nhóm giữ nghiệm thu. Cancel/Restore cần preview hash. Scope lưu parent, snapshot, diff, lý do, Owner và số đếm trước/sau cùng transaction audit/receipt. UI giữ layout, bổ sung cảnh báo trong preview import. API decision, preview, scope. Điều khiển Kanban thuộc DP09. Editor DP05 vẫn dùng Save trực tiếp, lý do tự ghi theo thao tác.

Windows x64 SDK 10.0.404. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o TEMP/DP07-build -p:RestoreLockedMode=true exit 0, 0 warning/error sau đổi tên SQL trùng AcceptanceSchema. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 52 Persistence + 9 Architecture + 4 Desktop, 0 fail/skip, cảnh báo xUnit2031 sẵn có RoadmapEditorTests.cs:57. Test rollback lỗi ghi scope, receipt, replay, stale, dependency, invalidation, legacy reopen, cancel/restore. Edge node TEMP/dp01ux-browser/dp07.cjs TEMP/DP07-clean exit 0, --test-web riêng, DP05–06 và 48 tổ hợp UI, seed Review bằng SQLite trên fixture, API Accept, preview, Reopen, scope, restart. Hai lần đầu lỗi seed trùng và copy fixture cũ, đã sửa script và dùng thư mục mới. git diff --check exit 0. Chờ Owner nghiệm thu DP07.

## DevPilot · DP06 Accepted

Owner nghiệm thu DP06 PASS về chức năng và giao DP07. Main eb7c9238f377dc07743aa376bae8742abaf163e7 đã chứa DP05–06. Kiểm tra index không có staged diff, schema cùng blob 320c43a3ac2ab7cd1b4bac796e92d7c85652fcbd, git add riêng schema làm mới index không đổi nội dung. Python jsonschema 4.26.0 tại TEMP/DP06-validator, Draft202012Validator.check_schema và validate với FormatChecker đạt meta-schema, mẫu và 4 ca từ chối status, UUID, ngày sai, version. Không push. Bằng chứng trước nghiệm thu bên dưới.

Owner nghiệm thu DP05 PASS, giao DP06, tạm dừng rồi yêu cầu tiếp tục. Main 7ebf6745d587418e47175fd796ef489d83839bfc, DP03 và DP04 đã commit. Index có DP05 và một phần DP06, gồm Program.cs và ProjectStore.Roadmap.cs. Giữ nguyên index, kiểm tra working tree gồm cả file mới. Codex Direct do V2 chưa đăng ký root. Nguồn AGENTS.md, DEVPILOT_REBASELINE_REVIEW.md mục Import và DP06. Ledger, T014 giữ nguyên. Workspace cũ và cutover NOT_RUN.

DP06 gồm Application RoadmapDocument, Projects, Persistence ProjectStore.Import, ProjectStore, ProjectStore.Roadmap, Web Program.cs, portfolio.js, roadmap.js, RoadmapImportTests và docs/dev/roadmap.v1.schema.json, roadmap.v1.sample.json. JSON v1 và Markdown, UUID cấp khi preview, SHA-256 trên JSON chuẩn hóa, revision và lý do xác nhận, diff và đếm leaf, đề xuất hủy giữ dữ liệu, transaction chung với audit/receipt.

Windows x64 SDK 10.0.404 tại LOCALAPPDATA/DevPilot/sdk10. dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o TEMP/DP06-resume -p:RestoreLockedMode=true exit 0, 0 warning, 0 error. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 51 Persistence + 9 Architecture + 4 Desktop, 0 fail/skip. Kiểm tra lỗi SQLite giữa import, rollback, replay, stale revision, hash, duplicate, orphan, cycle, round-trip.

Node kiểm tra các ràng buộc trong schema với mẫu và từ chối trường status dư, exit 0. Edge headless node TEMP/dp01ux-browser/dp06.cjs TEMP/DP06-resume, host --test-web riêng. Lần đầu thiếu wwwroot, sau khi copy static files exit 0. Kiểm tra DP05, 48 tổ hợp 8 màn hình × 2 theme × 3 độ rộng 390/1280/2560, tải JSON/Markdown, preview, hủy, nhập mẫu với projectId và baseRevision từ export, task thiếu được giữ, round-trip, stale qua hai tab và restart. git diff HEAD --check exit 0. Kết thúc kiểm tra DP06.

## DevPilot · DP05 Accepted

Owner nghiệm thu DP04 và giao DP05. Main 5ea7da1378602fbfa2c36c12d07dbaa93d147380, diff chưa commit gồm phần DP03/DP04 đã nghiệm thu và DP05. Codex Direct vì V2 chưa đăng ký root. Nguồn AGENTS.md, DEVPILOT_REBASELINE_REVIEW.md DP05, QSA Dashboard UI, T009 ProjectStore, T012 kiểm tra chu trình. DP05 sửa Start-DevPilot.bat, Program.cs, wwwroot index/portfolio/roadmap, Application Projects, Persistence ProjectStore, Profile, Roadmap, WorkspaceDatabase, FixtureMigration, Roadmap schema, WorkItemReadinessStore và RoadmapEditorTests. Ledger cũ và T014 giữ nguyên.

Thêm/sửa Phase, Milestone, Task, thứ tự, placement, deadline, dependency giữa leaf cùng dự án. Milestone có thể trực tiếp thuộc dự án. Chỉ sửa task To Do. SQLite v9 dùng dp05_node và dp05_dependency, giữ lịch sử DP03. FK Next Task chuyển sang dp05_node trong transaction. Kiểm tra UUID, code, parent, cycle, revision và audit/receipt. Không mở DP06. Workspace cũ và cutover NOT_RUN.

Windows x64 SDK 10.0.404. dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 50 Persistence + 9 Architecture + 4 Desktop, 0 skip. node dp05.cjs <build> tại TEMP/dp01ux-browser exit 0 trên build riêng TEMP/DP05-build-4cee4b39-b7c0-4101-827d-05fd390db836. Edge kiểm tra tree, chuyển task, dependency, chu trình, trùng code, Next Task, restart, hai tab cùng revision và 48 tổ hợp 8 màn hình × 2 theme × 3 độ rộng 390/1280/2560. git diff --check exit 0.

Start-DevPilot.bat --serve build riêng 0 warning, 0 error. Host PID 10180 tại http://127.0.0.1:51842/ trả 200 cho trang gốc, roadmap.js và api/projects. Dữ liệu tại %LOCALAPPDATA%/DevPilot/DP04/workspace.db. Lệnh Start-DevPilot.bat mở browser khi khởi động lại. Bằng chứng trước nghiệm thu DP05.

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
