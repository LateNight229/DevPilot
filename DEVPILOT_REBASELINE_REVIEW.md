# DevPilot · Hồ sơ Owner review

Quyết định áp dụng ngay theo [Owner](DEVPILOT_SCOPE_REBASELINE.md) — dừng roadmap cũ, giữ nguyên source và dữ liệu. Owner đã duyệt hướng .NET + SQLite, ưu tiên Local Web ba vùng, nghiệp vụ cốt lõi, nguyên tắc migration và kế hoạch sơ bộ 14 task / 122h. Chỉ DP01 được triển khai. Dừng để Owner xem trực tiếp trước DP02. T014 chờ nghiệm thu riêng. Schema chi tiết và lựa chọn kỹ thuật bên dưới là dự thảo.

## Baseline và audit

Mốc lưu bằng tham chiếu Git **main b79e50ec7f1bfff5278d40ac3feed2d70056631b** tại D:/Github/DevPilot. Phần code T014 nằm trong merge d149e85, commit 4c4b3c9. Giữ [roadmap T001–078](docs/v1.0/TASKS.md) 310h + 62h dự phòng, [ERD](docs/v1.0/ERD_DETAIL.md), [ledger](docs/dev/TASK_LEDGER.json), [checkpoint](CHECKPOINT.md) và quyết định tại SHA này. Đầu phiên chỉ có file Owner chưa track, diff tracked rỗng. Hồ sơ này là bản đề xuất riêng. T015–078 tạm dừng, AW ngoài phạm vi. G-M0 Accepted, G-M1 Pending.

T001–013 đều Done theo ledger và có file quyết định Owner tương ứng trong docs/dev/decisions. T014 InProgress, PM đề xuất InReview. Bảng dưới đối chiếu [báo cáo từng task](docs/dev/reports) với thành phần hiện có. KEEP giữ chức năng, ADAPT thay hợp đồng hoặc giao diện, REMOVE bỏ khỏi sản phẩm mới, DEFER hoãn. Không xóa hiện vật.

| Task | Dấu vết và xử lý |
|---|---|
| T001 | KEEP ProjectOS.sln, Domain/Application/Contracts/Persistence/Infrastructure. ADAPT composition Desktop thành host web. |
| T002 | KEEP LayerDependencyTests và CI Windows x64. ADAPT kiểm tra host mới và browser. |
| T003 | REMOVE MainWindow, tray và ActivationWorker khỏi luồng mới. ADAPT SingleInstance thành khóa writer theo workspace. |
| T004 | REMOVE WindowsStartup, WindowsHotkey và ThemeResources khỏi bản web. |
| T005 | KEEP SqliteWorkspaceWriter, WorkspaceDatabase, workspace và command_receipt. Kiểm thử lại WAL, version guard và retry. |
| T006 | ADAPT WorkspaceSettingsStore, LocalDiagnostics và audit_event cho nguồn, ngưỡng, lỗi và lịch sử. DEFER cấu hình thiết bị. |
| T007 | KEEP WorkspaceDatabase.Recovery BackupAsync/RestoreAsync và safe mode. ADAPT manifest cho schema mới và diễn tập phục hồi. |
| T008 | ADAPT LocalWorkspace và ShellViewModel chọn thư mục, identity, last-workspace.txt sang launcher. Giữ hồ sơ G-M0. |
| T009 | ADAPT ProjectLifecycle, ProjectStore và project/goal. Giữ UUID, ánh xạ Draft qua preview, thêm thông tin thiếu theo kiểm kê. |
| T010 | KEEP ProjectStore ListAsync/ReadAsync và kiểm tra nghiệp vụ phù hợp. ADAPT PortfolioWindow, ProjectEditor thành HTML. Đối chiếu cả T010-rework. |
| T011 | ADAPT WorkItemStore, WorkItemSchema. Cũ Phase thuộc Milestone, task có parent và milestone tùy chọn. Mới Phase nằm trên Milestone, mỗi leaf phải có milestone. |
| T012 | KEEP kiểm tra chu trình và dependency đã nghiệm thu. ADAPT WorkItemReadinessStore, bỏ yêu cầu estimate khi bắt đầu. DEFER màn quản lý graph. |
| T013 | ADAPT WorkItemAcceptanceStore, acceptance và acceptance_invalidation. Giữ reopen và lịch sử. Done cũ yêu cầu remaining_minutes=0, cần thay ràng buộc. DEFER nghiệm thu milestone riêng. |
| T014 | ADAPT ScopePlanStore, ScopePlanReader, BaselineMappingStore và revision bất biến. REMOVE weighting, forecast và planned hours khỏi tính toán. Giữ B0 và mapping lịch sử. |

**Bằng chứng hiện tại.** [T014](docs/dev/reports/T014.md) ghi 58/58 test trước PR, 45 Persistence, 9 Architecture, 4 Desktop, exit 0. WPF AT-12/UX-T10/WF-04 và engine tiến độ đầy đủ NOT_RUN theo báo cáo. T015 preview và T016 rollup thuộc roadmap dừng. Chưa xác minh CI đúng head. Windows x64, SDK 10.0.404 cài riêng tại %LOCALAPPDATA%/DevPilot/sdk10, kiểm tra SHA512 theo release metadata Microsoft. dotnet --version trả 10.0.404. Trên baseline, dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 45 Persistence + 9 Architecture + 4 Desktop, 0 skip. Đã gỡ blocker SDK, chưa nghiệm thu.

**DB.** ERD tham chiếu v1.0 có 70 dòng CREATE TABLE. Migration thực tế gồm 8 lớp từ InitialWorkspace đến ScopePlanSchema. Kiểm tra Python 3.10.11 sqlite3 3.40.1 trong RAM, exit 0. Mô phỏng workspace và command_receipt, chạy các migration.Sql chuỗi thô theo Id, bỏ SQL nội suy trigger ProtectApproved và EF history. Kết quả user_version 8, 28 bảng, integrity_check ok, foreign_key_check rỗng. Chỉ xác minh SQL tĩnh trên DB rỗng. Chưa kiểm tra trigger, EF, dữ liệu thật hay restore. Test-Path dưới LOCALAPPDATA/ProjectOS/workspace.db trả False. WPF chọn thư mục riêng nên cần Owner chỉ định workspace để kiểm kê bản sao khi được giao. Chưa biết số bản ghi, phiên bản thực và chất lượng mapping.

## PRD và lựa chọn kiến trúc

Một Owner quản lý nhiều dự án offline. Mở BAT, chọn workspace, vào trang localhost. Sidebar trái Projects, Roadmap, Current Work, Activity, Inbox, Settings. Giữa hiển thị nội dung compact, phải luôn có danh sách dự án chuyển nhanh, bộ lọc priority và trạng thái. Chuyển project cập nhật đồng thời tree, board, số đếm và lịch sử. Có trạng thái trống, lỗi nguồn, thời điểm đọc cuối và thao tác cập nhật tay.

| Phương án | Effort và rủi ro |
|---|---|
| WPF | Tiết kiệm phần shell và CRUD đã có, không cần HTTP. Vẫn phải thêm tree, board, import, inbox và collector. Cần duy trì binding, dispatcher và lifecycle Windows. |
| Local Web đề xuất | ASP.NET Core .NET 10, HTML/CSS/JS tĩnh, SQLite/EF Core, cùng use case và writer. Thêm host, bảo vệ HTTP và chuyển CRUD. Thuận lợi cho layout, filter và test browser. Chưa có benchmark chứng minh tiết kiệm. |

DP01 kiểm chứng bằng lát đọc portfolio và chuyển project. Nếu vượt ngân sách host + UI hoặc không tái dùng được store, trình Owner chọn WPF trước khi tiếp tục. Không đổi ngôn ngữ backend. BAT mở browser sau health check, báo lỗi port, chỉ bind loopback. Giới hạn Host/Origin, session cục bộ, CSRF cho mutation, không CORS, không CDN, escape nội dung nguồn. Không expose đường dẫn tùy ý. Khóa workspace ngăn chạy đồng thời WPF và web.

Ngoài phạm vi gồm Agent Workspace, dispatch, role chain, AI PM, prompt studio, session thực thi, token budget, daily planner phức tạp, forecast, cloud sync, multi-device và LLM. Không điều phối executor.

## Workflow và business rules

1. **Project.** Tạo tên, mục tiêu, scope, priority, repo, deadline, trạng thái Active/Paused/Completed/Archived. Paused có ngày xem lại. Archived chỉ đọc. Completed cần Owner xác nhận và toàn bộ leaf hợp lệ đã Done, Total > 0. Reopen chuyển Active cùng transaction. Last activity lấy từ thay đổi có ý nghĩa hoặc ghi chú, bỏ qua polling. Current lấy các task đang làm, next do Owner chọn trong To Do, hiển thị dependency chưa thỏa.
2. **Import.** JSON v1 hoặc Markdown có một fenced JSON cùng schema. Root gồm schemaVersion, projectId, baseRevision, phases, milestones, tasks. Mỗi mục có id, title, order. Milestone có phaseId nullable, task có milestoneId, code, deadline tùy chọn. UUID ổn định, code duy nhất trong project. Tạo mới qua preview cấp UUID một lần. Kiểm tra schema, ownership, trùng, orphan, cycle và revision. Hiển thị diff thêm/chuyển/hủy, tác động nghiệm thu và mẫu số từng cấp. Owner xác nhận hash + revision + lý do. Snapshot thiếu task chỉ đề xuất hủy, không tự xóa. Preview cũ phải tính lại. Export cùng schema, không cấp quyền Done qua import.
3. **Kanban.** Tree và bốn cột dùng cùng task. To Do → In Progress → Review → Done. Cho phép trả Review về In Progress, Owner reopen Done về Review và vô hiệu nghiệm thu trước. Blocked là cờ kèm lý do, giữ cột, không cho Done khi còn blocker. Hủy cần lý do, giữ lịch sử. Khôi phục về To Do. Mọi thay đổi scope kể cả chuyển nhóm, hủy, phục hồi cần preview và Owner duyệt.
4. **Tiến độ.** Đếm UUID leaf duy nhất trong revision hiện hành, loại Cancelled. Numerator chỉ gồm Done có nghiệm thu Owner còn hiệu lực cho nội dung hiện tại. Denominator gồm cả blocked và Review. Tổng trực tiếp theo tập leaf của project, phase hoặc milestone, không cộng % con. Hiển thị Done/Total và % làm tròn một chữ số, chỉ hiện 100% khi bằng nhau. 0/0 → N/A. Thiếu mapping hoặc Done thiếu chứng cứ thì cảnh báo, không tính vào tử số. Đổi nội dung nghiệm thu phải preview và invalidate. Chuyển nhóm giữ nghiệm thu nếu nội dung nguyên vẹn. Ghi revision, lý do, trước/sau cả tử và mẫu theo từng nhóm. Ví dụ 2/5 = 40%, hủy một task chưa xong thành 2/4 = 50%, reopen thành 1/4 = 25%.
5. **Current Work.** Nhiều task song song. Hiển thị project, task, executor Codex/OpenCode/khác, started_at nếu có bằng chứng, cập nhật cuối, checkpoint và blocker. Tách trạng thái Owner/nguồn báo cáo khỏi sự kiện quan sát và thời điểm đọc. Thiếu chứng cứ → Unknown, quá ngưỡng → Stale. Không suy ra realtime từ file mtime. Owner nhập tay khi thiếu.
6. **Collector.** Đọc file được cấu hình theo project, ưu tiên roadmap/task JSON, PROGRESS.md, checkpoint, báo cáo nghiệm thu và JSON update sẵn có. Chỉ đọc, không ghi repo, không heartbeat, không yêu cầu báo cáo hay tool call riêng. Parser xác định theo phiên bản, giới hạn kích thước, kiểm tra path và snapshot ổn định. Mapping UUID hoặc code duy nhất trong project đã liên kết. Mơ hồ → hàng chờ, Owner có thể thêm ID vào checkpoint hiện hữu. Lưu nguồn, locator, hash, thời gian sự kiện/đọc, parser, kết quả và lỗi. Không lưu log thô hoặc secret.
7. **Đồng bộ.** Khóa duy nhất source + event ID, fallback hash nội dung chuẩn hóa gồm project/task và timestamp nguồn. Trùng bỏ qua, cùng ID khác payload hoặc sự kiện cũ/xung đột đưa vào review. Thiếu timestamp chỉ ghi quan sát. Collector tự cập nhật In Progress, Review, cờ Blocked và Activity khi nguồn được cấu hình tin cậy, schema hợp lệ, mapping duy nhất, sự kiện mới hơn và không xung đột. Không yêu cầu Owner nhập lại. Chỉ Done, nghiệm thu và thay đổi scope bắt buộc Owner xác nhận. Blocked giữ cột. Chỉ gỡ cờ khi nguồn có sự kiện gỡ rõ ràng. Không tự ghi đè Done, Cancelled, reopen hay hạ Review về In Progress. Kiểm tra revision trong transaction, cách ly xung đột. Ghi nguồn, trước/sau và receipt cùng mutation. Báo cáo và quan sát vẫn hiển thị riêng. Bằng chứng Owner từ nguồn tin cậy chỉ đề xuất xác nhận thủ công trong MVP. Không tự suy luận Done từ AI. Codex Miner/PIS chưa có mapping được xác minh trong audit này, nghiên cứu riêng.
8. **Activity.** Ghi atomically cùng mutation và receipt, gồm actor, giờ UTC, project/task, loại, trước/sau, lý do và provenance. Lọc project/task/khoảng thời gian, thêm ghi chú Owner. Retry và scan không đổi không sinh activity.
   **History (DP10).** Contribution Heatmap 52 tuần có nhãn tháng, thứ, thang màu và danh sách task khi chọn ngày. Area/Line Chart theo ngày với cửa sổ 7/14/30 ngày và Activity Timeline theo dự án. Đếm từng task có nghiệm thu Owner còn hiệu lực theo ngày địa phương của workspace. Loại commit, tool call và nghiệm thu đã vô hiệu. Kiểm tra số đếm với Done, đổi dự án, reopen và ranh giới ngày.
9. **Inbox.** Mặc định deadline 3 ngày, project im lặng 3 ngày, stale 2h, blocked và Review ngay, paused theo ngày xem lại. Cấu hình trong Settings. Tính theo timezone workspace, deadline hết ngày địa phương. Một mục mở cho mỗi đối tượng + rule + kỳ, cập nhật khi chuyển quá hạn, đóng khi hết điều kiện. Đã đọc lưu qua restart. Quét khi mở, sau mutation và mỗi 15 phút khi host chạy. Kiểm tra bù điều kiện còn hiệu lực khi bật lại. Paused chỉ nhắc xem lại, Archived/Completed dừng nhắc. Không thông báo khi máy tắt.

## ERD logic đích

PK id UUID trừ khóa ghép ghi rõ. FK cùng project, thời gian UTC, revision tăng đơn điệu. Đây là mô hình logic, ưu tiên mở rộng bảng hiện có trên bản sao.

| Entity | Trường và quan hệ |
|---|---|
| Workspace | id, revision, schema_version, timezone, thresholds |
| Project | workspace_id, name, goal, scope, priority, state, repo_path, deadline, review_on, next_task_id |
| Phase / Milestone | Phase(project_id,title,order), Milestone(project_id,phase_id?,title,order) |
| Task | project_id, milestone_id, code, title, order, state, cancelled_at?, blocked_reason?, deadline, content_revision |
| Dependency | task_id + prerequisite_id, DAG |
| Acceptance | task_id, content_revision, owner_id, accepted_at, evidence_ref, invalidated_at? URL hay locator nội bộ, tối đa một bản hiệu lực |
| ScopeRevision | project_id, parent_id, snapshot, diff, before_counts, after_counts, reason, approved_by, approved_at |
| Source / Observation | Source(project_id,path,format,enabled,last_error), Observation(source_id,event_key,task_id?,hash,locator,parser_version,event_at?,read_at,result,error,reported_state,executor,started_at?,checkpoint,blocker) |
| Activity / Receipt | Activity(project_id,task_id?,actor,kind,at,before,after,reason,observation_id?), Receipt(command_id,request_hash,result) |
| Reminder | project_id,task_id?,rule,episode,due_at,read_at?,closed_at?, unique theo đối tượng và kỳ |

Project 1–N Phase/Milestone, Phase 0–N Milestone, Milestone 1–N Task. Task 1–N Acceptance/Observation/Activity. Progress, last activity và Current Work là projection. Dùng transaction ngắn, optimistic revision, receipt idempotent, đọc file ngoài transaction.

## Chuyển đổi và rollback

1. Sau duyệt, Owner chọn workspace, đóng writer, kiểm tra identity, schema, migration history, WAL và dung lượng. Backup SQLite nhất quán bằng API hiện có, kèm identity, manifest và hash. Restore thử vào thư mục riêng, kiểm tra integrity, FK, số dòng và UUID từng bảng. Dừng nếu sai.
2. Chỉ migrate bản sao sang phiên bản mới. Giữ archive đầy đủ DB cũ, audit, evidence, settings, criterion, action, B0 và mapping. Lập bảng đối chiếu UUID và lý do cho từng bản ghi. Cũ Backlog/Ready → To Do, InReview → Review, InProgress giữ nguyên. Blocked cần Owner xác nhận cột, Cancelled giữ lịch sử. Done chỉ chuyển khi xác minh Owner và acceptance còn hiệu lực. Thiếu chứng cứ → Review sau duyệt. Draft cần chọn trạng thái.
3. Phase cũ nằm dưới milestone. Preview tách milestone theo phase, giữ nhóm task trực tiếp ở milestone gốc, ghi mapping cũ–mới. Container giữ làm metadata, chỉ leaf vào mẫu số. Task thiếu milestone, dependency qua container, xung đột code và nghiệm thu không rõ phải giải quyết trước cutover. Đối chiếu tổng leaf, cancelled và nghiệm thu từng project. Ledger phát triển tách khỏi workspace, chỉ import nếu Owner chọn, T014 không tính Done.
4. Owner duyệt diff và thử restart. Chuyển launcher sang bản mới sau xác nhận. Khi lỗi, dừng writer, giữ nguyên bản mới và export delta, mở bản cũ bằng WPF. Sau khi có mutation mới phải đối soát delta trước khi tiếp tục ghi trên bản cũ. Không downgrade tại chỗ. Kiểm thử restore sai identity, backup hỏng, mất điện giữa migration và retry.

## Backlog đề xuất

Mỗi dòng là một assignment tương lai, giờ tập trung gồm test. Dependency là điều kiện bắt đầu. Mỗi nhóm cần Owner duyệt kết quả trước khi qua nhóm tiếp. Ước lượng sơ bộ, chưa chốt deadline.

| ID | Phụ thuộc | Giờ | Deliverable và nghiệm thu |
|---|---|---:|---|
| DP01 | Duyệt thiết kế | 6 | Host BAT, portfolio qua ProjectService trên SQLite mẫu tạm, chuyển project offline, test second instance, origin và port lỗi. Owner duyệt UI và kết quả trước DP02 |
| DP02 | 01 | 8 | Inventory, backup/restore, fixture v8 có WAL, kiểm tra hash, FK, sai identity |
| DP03 | 02 | 12 | Migration bản sao, mapping report, test container, phase đảo, Done thiếu evidence, rollback và retry |
| DP04 | 03 | 8 | CRUD project và layout ba vùng, test lifecycle, chọn next, restart |
| DP05 | 04 | 8 | Tree và editor, kiểm tra UUID, placement, cycle và revision đồng thời |
| DP06 | 05 | 10 | Import/export JSON và Markdown, preview hash, test roundtrip, duplicate, stale preview, cancel |
| DP07 | 06 | 8 | Acceptance, reopen, scope history, test transaction rollback và invalidation |
| DP08 | 07 | 6 | Rollup ba cấp, test 0/0, 2/5 → 2/4 → 1/4, chuyển nhóm, rounding |
| DP09 | 08 | 8 | Kanban và tree đồng bộ, test kéo thả, blocked, Review, reload |
| DP10 | 09 | 8 | Activity và receipt, History Heatmap, Area/Line Chart 7/14/30 ngày, Activity Timeline, test filter, note, retry, fail giữa transaction và đối chiếu nghiệm thu |
| DP11 | 10 | 12 | Settings nguồn, parser và provenance, test tự cập nhật In Progress/Review/Blocked và Activity đúng một lần, chặn Done/scope, file lỗi, duplicate, stale, conflict, repo hash trước/sau |
| DP12 | 11 | 8 | Current Work và nhập tay, test nhiều executor, Unknown/Stale sau 2h, thiếu started_at, trạng thái tự cập nhật không cần nhập lại |
| DP13 | 12 | 10 | Inbox và scheduler, fake clock kiểm tra 2h stale, 3 ngày inactivity/deadline, Blocked/Review ngay, cấu hình, timezone, paused, restart, dedup |
| DP14 | 13 | 10 | Release Windows x64, test browser offline, backup/restore, crash, restart và Owner walkthrough |

Tổng MVP 122h dự kiến. Nghiên cứu riêng DP-R1 6h nếu Owner giao, đã khảo sát sớm read-only. Kiểm tra quyền đọc, format và fixture Codex Miner/PIS, yêu cầu mapping xác định project/task/executor và timestamp, đo false match trên log mơ hồ. Nếu thiếu bằng chứng, giữ nhập tay. Không phụ thuộc DP14.

Gate release chạy dotnet test ProjectOS.sln -c Release -p:Platform=x64 với SDK đúng, suite persistence, architecture, regression Desktop còn áp dụng và browser E2E. Đối chiếu từng UUID với oracle đếm độc lập. Owner mở BAT, import đã duyệt, kiểm tra board, Current Work, Activity, Inbox, restart và replay. Xác minh repo nguồn không đổi, không mất bản ghi, không trùng event, không có LLM dependency hoặc outbound request trong phiên offline. Required fail chặn nghiệm thu.

## Khảo sát nguồn sớm · chỉ đọc mã

- D:/Github/AgentWorkflowMiner-v0.1/AgentWorkflowMiner/miner.py dòng 264–309 đọc session_meta, cwd, parent, timestamp, call ID và thời điểm thực thi. Có thể tham khảo parser và liên kết sự kiện. Cần đối chiếu root chuẩn hóa với repo đã cấu hình, không dùng tên thư mục làm ID. Chưa thấy bằng chứng mapping task ổn định trong đoạn này. Không chạy miner vì có xuất report.
- D:/Github/session-observer/shared/generic-event-parser.js dòng 14–16 có fallback time và cwd. Chỉ xem là ứng viên tham khảo, chưa xác minh đây là PIS. Chưa định danh chính xác repo Codex Miner/PIS. Không đọc session thật. Timestamp chỉ chứng minh hoạt động quan sát được nếu có mapping và loại sự kiện hợp lệ. Chưa có fixture chứng minh task ID, executor hoặc last activity đáng tin cậy. MVP dùng nguồn cấu trúc và nhập tay khi thiếu.

## Điểm dừng

Owner review DP01 trước khi giao DP02. T014 giữ nguyên ledger. Chưa có cutover. DP02 cần workspace do Owner chỉ định.

## DP01 · Bàn giao InReview

Mở http://127.0.0.1:51841/ hoặc chạy Start-DevPilot.bat khi host đã dừng. Chọn từng dự án ở bên phải để kiểm tra nội dung giữa. Ở màn hình nhỏ danh sách nằm trên chi tiết. Sidebar chỉ có mục Dự án trong lát này. Ba dự án mẫu được tạo mới trong thư mục tạm DevPilot-DP01-* mỗi lần khởi động. Các bản tạm được giữ lại. Không kết nối workspace thật.

Windows x64, main tại SHA baseline trên. Diff tracked rỗng. File mới chưa commit gồm hồ sơ này, Start-DevPilot.bat và src/DevPilot.Web (host, lockfile, HTML/CSS/JS). File scope Owner giữ nguyên. DP01 là host độc lập ngoài solution, dùng AddWorkspacePersistence, WorkspaceSettingsService và ProjectService.SaveAsync/ListAsync/ReadAsync. Không sửa backend. Lần chạy đầu exit 1 do thiếu NextReviewDate khi kích hoạt Draft, đã bổ sung ngày xem xét cho fixture. DP04 cần xử lý điều kiện này khi áp dụng workflow mới.

- BAT chạy dotnet run --project src\DevPilot.Web -c Release -p:Platform=x64 --no-launch-profile -- --open. Host đang chạy, GET trả 200, listener chỉ 127.0.0.1:51841. Browser mở sau StartAsync. Phiên dotnet run thứ hai với --no-build exit 1, socket 10048 đúng kỳ vọng. Mỗi phiên tạo DB riêng trước khi bind. Chưa kiểm tra khóa workspace thật.
- curl.exe kiểm tra HTTP exit 0, Origin hoặc Host khác trả 403, UUID không tồn tại 404, POST 405. Chrome headless qua Playwright Core tạm, node exit 0. Kiểm tra ba lựa chọn, mã, tên, mục tiêu khớp API, một lựa chọn active, không lỗi JS, không request ngoài localhost, không tràn ngang tại 1280/800/390px. Chưa có đánh giá trực quan của Owner.
- T014 chạy lại dotnet test tests/ProjectOS.Persistence.Tests -c Release -p:Platform=x64 --no-build với filter FullyQualifiedName theo năm method trong ScopePlanTests.cs, exit 0, 5/5, 0 skip. Filter ban đầu theo tên file không tìm thấy test vì class partial ProjectStoreTests. WPF smoke và kiểm tra engine đầy đủ NOT_RUN theo giới hạn nêu trên. Chờ nghiệm thu riêng.
- Codex Direct phụ trách tài liệu, host, UI và kiểm tra vì V2 launcher status báo root chưa được Owner đăng ký. Không dispatch. Chưa thực hiện DP02, collector, migration hay các tính năng sau DP01.

## DP01-UX · InReview

Owner giao prototype DEMO và bổ sung DP10. Codex Direct vì V2 chưa đăng ký root. Main b79e50e, diff tracked rỗng, thay đổi chưa commit trong wwwroot và hồ sơ này. Nguồn AGENTS.md, bàn giao DP01, QSA SKILL.md. PROGRESS.md vắng mặt.

Tái sử dụng tokens.css, dashboard.css, theme-switcher.js và markup dashboard-template.html. Portfolio đọc API SQLite tạm, task và cấu hình dùng fixture. Nguồn cố định, ngưỡng nhắc và lịch backup mô phỏng trong phiên. Không thao tác workspace thật.

Windows x64, node --check src/DevPilot.Web/wwwroot/portfolio.js exit 0. Node check.cjs trong thư mục tạm dp01ux-browser, Playwright Core + Edge headless, exit 0 sau sửa CSP và favicon. 192 tổ hợp 8 màn hình × 3 dự án × 2 theme × 4 chiều rộng 320/390/1024/1440. Đối chiếu KPI, board, tree, heatmap, timeline, thanh tiến độ, không tràn trang hoặc lỗi console. Kiểm tra lọc, toggle rail, thu gọn, chọn ngày, 7/14/30 ngày, focus và ngưỡng stale. Chưa kiểm tra thiết bị thật. Lệnh mở browser bị policy chặn, host đã chạy và truy cập được qua Edge headless.

Next action Owner xem http://127.0.0.1:51841/ và nghiệm thu UI. DP02 chờ giao, T014 giữ nguyên.

## DP01-UX · Owner Review R1 · InReview

Owner duyệt QSA và bố cục. Codex Direct sửa portfolio.js và portfolio.css trên main b79e50e, file mới chưa commit. Nguồn yêu cầu R1, ảnh Owner, QSA dashboard-template.html và fixture DP01. Overview dùng đường cong 7 ngày, Next Action là To Do đầu tiên. Roadmap mở Phase đầu tiên chưa hoàn tất. Kanban có màu cột. Current Work và Reminders mặc định Selected Project, có All Projects. Ba thao tác Projects disabled. Sửa markup nhãn thứ bị lỗi và kích thước ô Heatmap tại DevPilot.

Windows x64, Edge headless, node shots.cjs và node r1.cjs trong %TEMP%/dp01ux-browser exit 0. 192 tổ hợp navigation, project, theme và viewport như DP01-UX. Kiểm tra ảnh 8 màn hình hai theme, lưới 878 × 131 px không cuộn dọc. System.Drawing đọc tâm 364 ô mỗi ảnh, 358 ô trống, 4 ô một task, 2 ô hai task, khớp 8 nghiệm thu. Chưa kiểm tra thiết bị thật. Chờ Owner nghiệm thu cuối tại http://127.0.0.1:51841/. DP02 chưa mở.

## DP01-UX R2 · InReview

Owner duyệt theme, component, Heatmap, Kanban và Roadmap R1, yêu cầu tối ưu bố cục. Codex Direct vì V2 chưa đăng ký root. Main b79e50e, thay đổi chưa commit trong wwwroot/portfolio.js, portfolio.css và hồ sơ này. Nguồn ảnh Owner R2, QSA SKILL.md và fixture DP01. Overview dùng grid và donut SVG, History có chi tiết ngày và 3 thống kê thay KPI chung. Projects, Current Work và Reminders dùng nhóm compact. Kanban cuộn từng cột, tối đa 540 px hoặc 60vh.

Windows x64, node --check portfolio.js, node r2shots.cjs và node r2.cjs tại %TEMP%/dp01ux-browser exit 0. Edge headless kiểm tra 288 tổ hợp 8 màn hình × 3 dự án × 2 theme × 6 độ rộng 320/390/1024/1280/1440/1920. Ảnh thực tế 1280/1440/1920 Light/Dark, System.Drawing kiểm tra 364 tâm ô mỗi ảnh, 358 trống, 4 mức một, 2 mức hai. Đã sửa lỗi cắt nhãn và tràn lưới ở 1280. Dữ liệu thử tạm trong browser, cuộn tới cuối cột Done 50 và 100 task. Chưa kiểm tra thiết bị thật. Chờ Owner nghiệm thu cuối tại http://127.0.0.1:51841/. DP02 chưa triển khai.

### R2 · Tối ưu 2K

Owner yêu cầu 2K, giả định 2560 × 1440. Codex Direct trên main b79e50e, V2 chưa đăng ký root. Chỉ sửa portfolio.css và bàn giao. Từ 2000 CSS px, workspace tối đa 1664 px, Overview 1360 px, tăng chữ và biểu đồ, heatmap tự co theo vùng chứa. Edge headless Windows x64, node r2shots2k.cjs và node r22k.cjs trong %TEMP%/dp01ux-browser exit 0. 240 tổ hợp 8 màn hình × 3 dự án × 2 theme × 5 chiều rộng 2560/2048/1920/1280/390. Ảnh 2560 × 1440 và 2048 × 1152, lưới không tràn sau sửa kích thước ô. Chờ Owner nghiệm thu, chưa mở DP02.

### DP01-UX · Accepted

Owner Phạm Quốc Tiến nghiệm thu giao diện DevPilot R2 gồm tối ưu 2K qua chat. Owner tự commit và push. Bàn giao trên main tại b79e50e, các tệp DP01 chưa commit. Phạm vi nghiệm thu là UI DEMO. T014 giữ nguyên, DP02 chờ Owner giao.

## DP02 · InReview

Owner duyệt DP01-UX và cho phép dùng fixture nếu không tìm thấy workspace thật. Main 2ad3b9c04fb83f24d95a71465382ba13464380ff, diff chưa commit gồm Program.cs, WorkspaceDatabase.Inventory.cs và WorkspaceRecoveryTests.cs. Codex Direct vì V2 chưa đăng ký root. Nguồn AGENTS.md, backlog DP02, mục migration bước 1, API T005 và test T007. T014 giữ nguyên.

Repo và AppData không tìm thấy workspace thật hay last-workspace.txt. Ba DB mẫu trong TEMP thuộc DP01. Không thấy WPF, DevPilot.Web PID 12700 giữ DLL nên build mặc định exit 1, build riêng bằng dotnet build src/DevPilot.Web -c Release -p:Platform=x64 -o <temp> exit 0. Windows x64 SDK 10.0.404. dotnet DevPilot.Web.dll --verify-fixture exit 0. TEMP/DevPilot-DP02-n2ytguw5.5bk chứa backup, restore và inventory.json. Đối chiếu 30 bảng theo schema, số dòng và UUID dạng text theo cột. Inspect kiểm tra 8 migration, integrity, FK và identity. Get-FileHash khớp manifest SHA256 73EE2BE154141762C3B8D8B0E7A0CE7E3070FB478FC24565B34083183A5BE00F.

dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true exit 0, 46 Persistence + 9 Architecture + 4 Desktop, 0 skip. WAL có revision 9, sai identity, hash hỏng và FK lỗi. node r22k.cjs trong TEMP/dp01ux-browser exit 0 trên host đang chạy, 240 tổ hợp 8 màn hình × 3 dự án × 2 theme × 5 độ rộng. Kiểm kê qua CLI riêng. NOT_RUN workspace thật do thiếu đường dẫn. Chờ Owner nghiệm thu DP02 trên fixture.
