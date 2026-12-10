# T010 — Portfolio CRUD và project detail cơ bản

- Đề xuất **InReview**. Owner tiếp tục giao T010 ngày 2026-12-10 theo [packet](../assignments/T010.md) và [quyết định phạm vi](../decisions/T010_SCOPE_2026-12-10.json). Dependency T009 và G-M0 đã Accepted.
- Nhánh `codex/T010-portfolio-crud-rework`, base `main` tại `65a68d5ddbbb275cfafd7b4b60381e05714c8559`. Diff chỉ gồm T010. Giữ nguyên bản bàn giao lượt trước và các cập nhật PM trong working tree.

## Thay đổi

- Desktop mở Portfolio từ workspace đã sẵn sàng. Danh sách hiển thị tên, mã và lifecycle, có tìm theo tên/mã/tag và lọc lifecycle. Chi tiết theo UUID có form dự án, form mục tiêu và xác nhận các chuyển lifecycle bằng guard T009. Với dữ kiện milestone, session và capacity chưa có trong app, Owner phải xác nhận điều kiện cụ thể trong hộp thoại trước khi gửi lệnh.
- Application thêm truy vấn danh sách, read model chỉ rõ phần thiếu và gợi ý làm rõ. Deep link nội bộ có dạng `/projects/{uuid}`, mở từ ô liên kết của Portfolio và giới hạn ở workspace đang mở.
- Persistence thêm truy vấn chỉ đọc theo workspace và migration schema 3 → 4. Trường `project.planned_hours_per_week` đi qua command, revision, receipt và audit hiện có. Dữ liệu cũ và ô trống là Unknown, số 0 được lưu rõ. Migration đi qua cơ chế backup và version guard hiện có.
- Test thêm fixture nâng cấp và cold restart, cập nhật mốc schema của các test hồi quy, và thêm smoke UI Automation chạy cửa sổ WPF thật với thư mục workspace và app data tổng hợp.

## Nghiệm thu

| AC | Bằng chứng |
| --- | --- |
| Tạo, sửa, lưu trữ và khôi phục 3 dự án | Smoke tạo ALPHA, BETA, GAMMA standalone, sửa tên và value từng dự án, lưu trữ và khôi phục đúng Active, Paused, Draft. Kiểm tra BETA giữ ngày review khi Paused. |
| Filter lifecycle | Smoke kiểm danh sách đúng từng filter Active, Paused, Draft, Archived và Tất cả, tìm theo tag. Kiểm tra lifecycle và Health · Unknown ở hai nhãn riêng. |
| Needs Planning | Smoke kiểm GAMMA thiếu mục tiêu. UI hiện Needs Planning, nêu mục tiêu thiếu và hiển thị hành động tiếp theo Unknown kèm gợi ý làm rõ mục tiêu. |
| Deep link archived an toàn | Smoke mở lại ba UUID khi đang Archived, kiểm cảnh báo Chỉ đọc, trường tên bị khóa và nút ghi dự án ẩn. UUID tổng hợp không tồn tại hiện thông báo và xóa chi tiết cũ. |
| Giờ dự kiến qua restart | Smoke từ chối số âm, khởi động lại tiến trình rồi mở lại ba UUID với các giá trị 7, 0 và Unknown. Test migration xác minh giá trị 3.5, 0 và xóa giá trị về NULL sau khi mở lại provider. Dự án schema 3 nhận Unknown, backup vẫn ở schema 3 và integrity check trả ok. |

## Lệnh và kết quả

Windows x64 build 26300, SDK pin 10.0.404. `dotnet` trong bảng là `%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe`.

| Lệnh | Exit | Kết quả |
| --- | --- | --- |
| `dotnet --version` | 0 | 10.0.404. |
| `dotnet restore ProjectOS.sln --locked-mode -p:Platform=x64` | 0 | PASS. |
| `dotnet build ProjectOS.sln -c Release -p:Platform=x64 --no-restore -warnaserror` | 0 | PASS, 0 warning, 0 error. |
| `dotnet test tests/ProjectOS.Persistence.Tests/ProjectOS.Persistence.Tests.csproj -c Release -p:Platform=x64 --no-build --filter FullyQualifiedName~ProjectStoreTests` | 0 | PASS, 5/5 test được chọn. |
| `dotnet test ProjectOS.sln -c Release -p:Platform=x64 --no-build` | 0 | PASS, 39/39 test phát hiện. Persistence 26, Architecture 9, Desktop 4. |
| `& ./tests/ProjectOS.Desktop.Tests/T010-WindowsSmoke.ps1` | 0 | PASS cả 3 nhóm assertion trong script. Điều khiển qua UI Automation IDs, đọc lại bằng deep link và kiểm trạng thái qua restart. |
| `git diff --cached --check` | 0 | PASS trên diff T010 đã stage. |

- UX-T03 chạy phần lifecycle và nhãn Health Unknown. Phần Overdue và filter health là NOT_RUN vì cần read projection health ở task sau.
- UX-T37 chạy phần mở Archived chỉ đọc và UUID thiếu. History tab đầy đủ ngoài lát T010. Audit và goal đã lưu vẫn được giữ khi archive/restore, theo các test T009 chạy lại trong tập focused.
- WF-02 chỉ chạy tạo standalone. Repo import, actual hours và planner M3 ngoài phạm vi. Deadline, milestone và estimate chưa có nguồn để hiển thị. Read model ghi phần thiếu và dùng gợi ý làm rõ thay cho dữ kiện suy đoán.
- Nguồn đối chiếu: TASKS §5, ROADMAP §5.2, FR-001–006, BUSINESS_RULES §3.1, WF-02/03, UI-03/04, Architecture §11, TEST_PLAN UX-T03/37 và trace FR-001/002/005.
- Chưa xác nhận phút Owner thực tế hoặc ước lượng còn lại. PM đối chiếu CI đúng head, Owner quyết định nghiệm thu.

## Bàn giao PM

- Draft PR [#9](https://github.com/LateNight229/DevPilot/pull/9) vào main. Metadata GitHub đã xác minh head trùng 7a756489fb8d2fddf0d40da4e0b4f4f048656673. Git tree cc0684f6066017be6887e53ff386b4cfb6ea7c69.
- Commit và push exit 0, kiểm tra diff commit exit 0. URL và SHA chính xác được bổ sung vào bản báo cáo working tree sau khi mở PR. Bản trên PR chứa toàn bộ bằng chứng và mô tả PR ghi SHA đã kiểm tra.
