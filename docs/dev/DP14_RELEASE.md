# DevPilot DP14 · Release report

**InReview · Owner chưa nghiệm thu.** Baseline main `bff50e473307e7a7edea59799e0c7b5d4643dee7` trùng origin/main, sạch trước DP14. Owner đã nghiệm thu DP13 PASS trong MVP. Phạm vi [backlog DP14 và release gate](../../DEVPILOT_REBASELINE_REVIEW.md), [hướng dẫn](DEVPILOT_GUIDE.md), [Real Project UAT](DP14_REAL_PROJECT_UAT.md). Codex Direct do Agent Bridge V2 chưa đăng ký root. Thay đổi chưa commit gồm launcher, tài liệu, schema sự kiện, bộ kiểm tra release và checkpoint. Không đổi logic sản phẩm, ledger hoặc T014.

## Kết quả và điều kiện phát hành

PASS là kiểm tra đạt trên fixture đã nêu. PARTIAL là có phần đã chạy nhưng còn giới hạn cụ thể. NOT_RUN là chưa có bằng chứng thực thi. Kết quả fixture không thay thế quyết định Owner.

**Quyết định Owner** · DevPilot là công cụ cá nhân. Owner chấp nhận rủi ro còn lại trong MVP, không mở DP14-R1. Lỗi phát sinh xử lý theo nhu cầu thực tế. Chờ Owner xác nhận sử dụng được qua Real Project UAT trước khi chốt PASS với giới hạn đã biết. Giữ nguyên workspace cũ.

**Backup Settings chưa hoạt động thật.** Lựa chọn lịch chỉ mô phỏng trong phiên, không tạo bản sao, không lập lịch và không khôi phục. Diễn tập backup/restore trên fixture là kiểm tra riêng.

| Mốc | Kết quả | Bằng chứng và giới hạn |
|---|---|---|
| DP01 | PARTIAL | BAT smoke, 8 màn hình, đổi project, loopback, khóa writer, header và CSRF đạt. BAT --serve đã mở Web v9 tại 127.0.0.1:51842, Edge HTTP 200, 0 dự án và form Add Project. Chưa thử mở trình duyệt mặc định, xung đột cổng hoặc WPF đồng thời. Web dùng thư mục cố định, không có picker workspace. |
| DP02 | PASS fixture | API v8 tạo backup/restore riêng, WAL, identity, checksum, FK. Không kiểm kê DB thật. |
| DP03 | PASS fixture | Bản sao v9 giữ các bảng cũ. Regression kiểm tra đảo phase, tách milestone, container, evidence, rollback và retry. Mapping thật chưa có. |
| DP04 | PASS fixture | Tạo, sửa, kích hoạt, chọn Next Task, chuyển project, pause, resume, archive, restore, chặn ghi khi Archived và Completed rỗng. |
| DP05 | PASS fixture | Phase, milestone trực thuộc project, task, placement, dependency, duplicate code, cycle, concurrent revision, restart. |
| DP06 | PASS fixture | JSON/Markdown, preview, cancel, roundtrip, stale revision và guard xác nhận. Import tại Roadmap. Nút Projects bị vô hiệu hóa. |
| DP07 | PASS fixture | Accept, Reopen, Cancel/Restore, preview, vô hiệu nghiệm thu khi nội dung đổi, scope history. Evidence Web là tham chiếu do Owner nhập, chưa xác thực nội dung file. |
| DP08 | PASS fixture | Đếm độc lập 11 node, 6 leaf, 7 rollup của 2 project. Tiến độ cuối 1/6 = 16,7%. N/A khi rỗng. |
| DP09 | PASS fixture | Board, chuyển cột, blocker, dependency, restart và bảo vệ nghiệm thu. |
| DP10 | PASS fixture | 27 activity ID, ghi chú, lọc theo task/ngày, heatmap, 7/14/30 ngày, escape HTML, ranh giới UTC+7. |
| DP11 | PARTIAL | JSON, JSONL, Markdown, roadmap, mapping, hash, conflict, replay, nguồn lỗi, giới hạn file và bảo vệ trạng thái. Các giới hạn bên dưới ảnh hưởng độ đầy đủ. |
| DP12 | PASS fixture | Hai executor, Unknown, Stale, thiếu startedAt, checkpoint Owner, refresh, nguồn lỗi và phục hồi. Không chứng minh AI đang chạy trực tiếp. |
| DP13 | PASS fixture | Boundary test 2h/72h/3 ngày lịch, deadline theo timezone, Paused, Blocked, Review, đóng nhắc, cấu hình, đọc, dedup và restart. |
| DP14 | InReview | Bộ kiểm tra tự động, launcher, schema, hướng dẫn, báo cáo và checklist đã có. Chờ Owner UAT. |

## Môi trường và lệnh

Windows x64, SDK 10.0.404, Node 24.16.0, Playwright Core 1.66.1, Edge headless, Python SQLite 3.40.1, SQLite đi kèm ứng dụng 3.53.3. Đầu vào là fixture riêng trong TEMP. Không đọc, migrate hoặc ghi workspace cũ.

- `Start-DevPilot.bat --smoke-fixture` exit 0. Build Release với lockfile, copy 8 static asset, HTTP 200 cho trang gốc và portfolio, DB tạm v9.
- `dotnet test ProjectOS.sln -c Release -p:Platform=x64 -p:RestoreLockedMode=true` exit 0. 56 Persistence, 9 Architecture, 4 Desktop, tổng 69/69, 0 fail, 0 skip. Bao gồm recovery WAL, checksum, identity, disk-full, restore bị dừng trước/sau swap, migration rollback và retry. Desktop suite không bao gồm walkthrough WPF.
- `dotnet DevPilot.Web.dll --migrate-fixture` exit 0. Inventory gốc, backup và restore v8 trùng 30 bảng, 31 dòng. SHA256 `077C9428CEEF08EFA545E296F5A5BD35E0E6A265A3C55B70AF636D8C5F9CCE34` khớp manifest. Bản v9 giữ nguyên tất cả dòng cũ. Mapping 7 dòng trên fixture 3 project, không có task. FixtureMigrationTests bổ sung case có task và evidence.
- `Test-Json` xác nhận mẫu và export roadmap, object/mảng Collector hợp lệ. Hai mẫu sai state hoặc trường bị từ chối. Schema là kiểm tra đầu vào, không đảm bảo quyền ghi hoặc mapping.
- `pwsh -NoProfile -File tests/DevPilot.Release/run.ps1` exit 0. Các script tạo fixture mới và giữ DB trong TEMP/DP14-53f49459bed64fcd96d04cbb2707a5d7. Log của lượt này được chuyển hướng vào TEMP/dp14-release.log. Bộ chính dùng 48 tổ hợp 8 màn hình × 2 theme × 3 viewport. Bổ sung 160 tổ hợp 8 màn hình × 2 dự án × 2 theme × 5 viewport. Đã thử thao tác trên 390 px và desktop. Không có lỗi JS hoặc overflow trong các ca này.
- Security fixture kiểm tra sai Host, Origin, cookie, CSRF, cross-site, session quay vòng, CSP, CORS, path traversal, đường tuyệt đối, ADS và writer thứ hai. 176 request do trang Edge phát sinh đều cùng origin, 0 request ngoài origin. Không phát hiện gọi LLM hoặc CDN trong luồng này. Không kiểm tra lưu lượng nền của hệ điều hành, browser hoặc NuGet khi build.
- Crash test giữ reader để WAL còn tồn tại, ghi một note, kết thúc đột ngột host thử nghiệm, mở lại và replay cùng command ID. Một note, audit không tăng khi replay. Lần đầu không còn WAL do đóng connection, đã sửa harness và chạy lại. Không mô phỏng mất điện vật lý.

## Scheduler · PASS thời gian thực

`python TEMP/dp14-scheduler.py TEMP/DP14-1798427507826` exit 0. Fixture riêng sao chép DB thử DP13. Tắt Collector, đặt inactivity 1 ngày và updated_at để điều kiện phát sinh khoảng 25 giây sau khi mở. Kiểm tra chưa có nhắc lúc host sẵn sàng. Không mở browser, không gọi HTTP, không đổi đồng hồ hoặc rút ngắn timer. Đọc SQLite mỗi 2 giây, lần đầu thấy đúng một nhắc Inactivity đang mở sau **901,265 giây** theo đồng hồ monotonic. ID 21a8ed39-dd75-470b-ac37-effef92c5794, due_at 1798427547395. Kết quả xác nhận một chu kỳ 15 phút. Bản script trong repo tạo bản sao riêng và đóng kỳ cũ thay vì xóa dữ liệu fixture.

## Backup, restore và performance

Web v9 được kiểm tra riêng bằng SQLite Backup API qua Python, không dùng quy trình manifest v8 để restore v9. So sánh schema, số dòng và digest từng bảng của DB nguồn, backup và bản restore. Kết quả 44 bảng, 300 dòng, 119 observation, 43 audit, 52 receipt và 5 nhắc đang mở trước crash. Không có trùng ID audit, acceptance hiệu lực hay nhắc đang mở. Hash backup trong lượt kiểm tra `9bbe3ffbea5d4ea60bbb24a7e8be9d226817f8f1b1bd7d65e268ccfa72b8a506`.

Python SQLite 3.40.1 trả 12 lỗi CHECK ở audit_event vì `json_valid(NULL)` trả 0. Có 12 dòng chứa NULL ở before_json hoặc after_json và 0 JSON không rỗng sai định dạng. Kiểm lại trên SQLite 3.53.3 đi kèm Web, nguồn, backup và restore đều integrity ok, FK rỗng. Dùng engine đi kèm để xác minh. Không thay đổi bản ghi để vượt kiểm tra.

Performance trên fixture, một file JSONL, 100 sự kiện Done bị bảo vệ. Từ lúc append đến observation đủ mất 28,909 giây gồm chờ chu kỳ 30 giây. CPU toàn host tăng 1,015625 giây. Working set từ 90.034.176 lên 104.574.976 byte. Sau 31,460 giây không đổi, CPU tăng 0,265625 giây, working set 106.323.968 byte. Hash nguồn không đổi, không thêm observation. Đây là số đo lượt cuối, không phải SLA hoặc benchmark dự án lớn.

## Giới hạn và phạm vi còn lại

- **Collector** · Tái hiện file giữ nguyên size và mtime bị bỏ qua kể cả Quét ngay. Đổi mtime mới nhận bản mới. JSONL chỉ đọc phần nối thêm khi prefix khớp. Giới hạn 1 MiB/1.000 event mỗi lượt, file lỗi hoặc thiếu làm giảm độ mới. Settings hiển thị 10 dòng trong 100 observation mới nhất API. Không có màn hình xử lý hàng chờ đầy đủ. Đối chiếu locator và hash khi xử lý thủ công.
- **Nội dung** · Chỉ nhận dữ liệu có cấu trúc. PROGRESS.md, checkpoint và báo cáo tự do thiếu mapping không được suy diễn. Codex Miner/PIS chưa có fixture định danh đủ project/task/executor/time. Đã có nguồn JSON/JSONL và Markdown fenced, không có adapter session. Owner có thể nhập checkpoint tay.
- **Current Work** · Gần đây là tuổi sự kiện. StartedAt tùy chọn. Refresh 15 giây khi mở, tạm dừng khi nhập hoặc lưu. Manual lưu vào Activity. Không lấy mtime thay eventAt. Chỉ task In Progress hiện trong Current Work.
- **Reminder** · Quét khi khởi động, sau mutation và mỗi 15 phút. Giao diện Reminders làm mới mỗi 15 giây khi mở. Không có thông báo khi tắt máy. Timezone lấy từ workspace, Settings chỉ chỉnh ngưỡng. Backup trong Settings chỉ mô phỏng.
- **Dữ liệu cũ** · Project OS v8 có audit, evidence, criterion, action, B0 và mapping. Web v9 giữ lịch sử trên bản sao, đọc roadmap leaf và acceptance hợp lệ. Không có thao tác UI đầy đủ cho criterion, action hoặc B0. Tiến độ MVP dùng số leaf. Task thiếu milestone, dependency qua container, Blocked chưa có cột xác định hoặc Done thiếu evidence cần Owner đối soát. Chưa biết các bản ghi thật, không quy kết dữ liệu thiếu ở nguồn.
- **NOT_RUN** · Real Project UAT, workspace thật, đối chiếu delta, cutover, WPF walkthrough, thiết bị thật, benchmark tải lớn và ngắt mạng vật lý. UAT chặn gate Owner. Các bước migration thật và cutover cần quyết định riêng. Telegram, email, LLM, Agent Workspace và T014 ngoài phạm vi.

## Cổng xác nhận

- PASS tự động trên fixture chỉ áp dụng cho các ca đã chạy. Owner đã chấp nhận các giới hạn DP01 và DP11 trong MVP.
- NOT_RUN walkthrough dự án thật là blocker nghiệm thu. Owner chịu trách nhiệm xác nhận đầu vào, đối chiếu và quyết định. Không có bằng chứng đủ để xác nhận production hoặc cutover.
- Không chuyển sang task mới. Ghi nhận lỗi theo tác động thực tế. Owner xác nhận khả năng sử dụng trước khi chốt PASS.

## Chạy lại

Từ root repo, dùng PowerShell 7, SDK đúng, Python 3, Node, Edge và Playwright Core đã có trong môi trường. Cấu hình NODE_PATH trỏ tới thư mục node_modules chứa playwright-core nếu cần. Chạy `pwsh -NoProfile -File tests/DevPilot.Release/run.ps1 -Scheduler` để thêm kiểm tra 15 phút. Script tạo bản sao thử riêng, không nhận đường dẫn DB thật. Các script con chỉ chạy trên fixture do runner tạo. Khi cần kiểm tra backup v9, dùng [backup.py](../../tests/DevPilot.Release/backup.py) với thư mục build có test-workspace và thư mục đích mới có runtime DLL. Chỉ kiểm tra bản sao, không thay workspace hoạt động.
