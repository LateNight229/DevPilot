# DevPilot · Hướng dẫn sử dụng Windows x64

[Launcher](../../Start-DevPilot.bat) · [Roadmap JSON Schema](roadmap.v1.schema.json) · [Mẫu roadmap](roadmap.v1.sample.json) · [Collector JSON Schema](collector.v1.schema.json) · [Báo cáo release](DP14_RELEASE.md) · [Real Project UAT](DP14_REAL_PROJECT_UAT.md)

## Mở và dừng

1. Dùng Windows x64, .NET SDK 10.0.404 và Edge. Launcher ưu tiên SDK tại `%LOCALAPPDATA%\DevPilot\sdk10`. Chuẩn bị các package trong lockfile trước khi ngắt mạng. Thiếu cache có thể khiến bước build cần NuGet.
2. Chạy `Start-DevPilot.bat --smoke-fixture` để thử với DB tạm. Kết quả mong đợi là `Smoke OK` và exit 0. Chạy [Start-DevPilot.bat](../../Start-DevPilot.bat) để build Release, mở trình duyệt mặc định sau khi host khởi động. Dùng `--serve` nếu muốn tự mở [DevPilot](http://127.0.0.1:51842/).
3. Chỉ mở một phiên. Nếu lỗi, kiểm tra SDK, cache, cổng 51842 và cửa sổ host đang chạy. Dừng bằng Ctrl+C trong cửa sổ host và chờ tiến trình thoát. Đóng tab vẫn để host quét nguồn và nhắc việc.
4. Web dùng `%LOCALAPPDATA%\DevPilot\DP04\workspace.db`. Lần đầu tạo workspace trống. Bản build ở `DP14-build`. Không đặt DB Project OS cũ vào thư mục Web. Chưa có cutover hoặc lựa chọn workspace trong UI.

## Dự án và roadmap

- Trong **Projects**, chọn **Add Project**, nhập mã, tên, mục tiêu, scope, priority, ngày hạn và thư mục repo tuyệt đối nếu dùng Collector. Kích hoạt Draft bằng xác nhận Owner và ngày xem lại. Chuyển dự án bằng danh sách bên phải. Dùng **Edit Project** để chọn Next Task trong To Do.
- Trong **Roadmap**, thêm Phase, Milestone, Task hoặc nhập JSON/Markdown. Nút Import ở Projects bị vô hiệu hóa. Dùng nút nhập tại Roadmap. Xuất JSON hiện tại để lấy `projectId`, `baseRevision` và các UUID. Thay giá trị mẫu bằng dữ liệu của dự án đang chọn. UUID đã có phải được giữ nguyên. ID null chỉ dành cho node mới không cần tham chiếu trong cùng file. Gán UUID rõ ràng cho milestone và task được tham chiếu.
- Tối đa 2.000 node tổng cộng và 1.048.576 ký tự. Markdown chứa đúng một khối fenced JSON. Mã task duy nhất trong project, không phân biệt hoa thường. Kiểm tra parent, dependency, chu trình và các đề xuất hủy trong preview. Node vắng mặt vẫn được giữ. Nhập lý do, xác nhận và lưu. Nếu revision đổi hoặc host restart, xuất và preview lại.
- Schema kiểm tra cấu trúc. Host kiểm tra thêm số node tổng, UUID, mã, đồ thị và quyền ghi. Dùng PowerShell 7 với `Test-Json -Path docs/dev/roadmap.v1.sample.json -SchemaFile docs/dev/roadmap.v1.schema.json`.

## Thực hiện và nghiệm thu

- **Task Board** có To Do, In Progress, Review, Done. Kéo thẻ hoặc dùng nút chuyển, nhập lý do và xác nhận. Blocked là cờ trên thẻ. Dependency chưa nghiệm thu chặn Start và Submit. Owner nghiệm thu từ Review với tham chiếu chứng cứ, khi không có blocker và dependency đã thỏa.
- **Roadmap** có hủy và khôi phục task qua preview. Đổi title, code hoặc dependency có thể vô hiệu nghiệm thu. Kiểm tra diff trước khi lưu. Reopen đưa task đã nghiệm thu về Review, giữ lịch sử. Tiến độ tính số leaf đã nghiệm thu còn hiệu lực trên tổng leaf chưa hủy. Tổng bằng 0 hiển thị N/A.
- **History** hiển thị activity, lọc task và ngày, ghi chú Owner, heatmap 52 tuần và thống kê 7/14/30 ngày. **Projects** cho phép tạm dừng, lưu trữ, khôi phục và hoàn tất. Completed cần ít nhất một leaf và toàn bộ leaf hợp lệ đã nghiệm thu.

## Collector và Current Work

Trong **Settings**, chọn file tương đối bên trong repo. Bật thu thập, lưu nguồn và chọn **Quét ngay**. Ban đầu nên để nguồn ở chế độ quan sát. Chỉ bật **Cho phép cập nhật trạng thái** sau khi xác minh mapping và quyền kiểm soát file. Nguồn bật của dự án Active được quét khi mở và mỗi 30 giây.

Ví dụ một dòng JSONL. Thay UUID, mã và thời gian bằng dữ liệu thực có chứng cứ.

```json
{"schemaVersion":1,"projectId":"a0000000-0000-4000-8000-000000000001","code":"DES-01","eventId":"work-01","state":"In Progress","eventAt":"2026-12-28T09:00:00+07:00","executor":"Codex"}
```

- JSON nhận object hoặc mảng. JSONL dùng một object mỗi dòng. Markdown dùng một khối JSON. Roadmap JSON chỉ để quan sát. Giới hạn 1 MiB và 1.000 sự kiện mỗi lượt. Schema Collector mô tả sự kiện có mapping, không bao gồm file roadmap. Khi có cả taskId và code, hai trường phải khớp cùng một task.
- Nguồn mới mặc định cho phép cập nhật trạng thái. Bỏ chọn và lưu nguồn để chỉ quan sát. JSONL chỉ nhận Done từ Review khi đã có Owner nghiệm thu, eventId, eventAt hợp lệ, ownerConfirmed bằng true, evidenceRef, mapping duy nhất, đủ dependency và không có blocker. Cancelled và To Do chỉ quan sát. Không tự gỡ blocker của Owner. Kiểm tra Mapping, Conflict, Stale, Protected hoặc lỗi nguồn trước khi xử lý thủ công.
- **Current Work** liệt kê task In Progress, tách trạng thái task, sự kiện quan sát và khai báo Owner. Gần đây chỉ thể hiện tuổi sự kiện. Unknown khi thiếu bằng chứng, Stale khi đủ ngưỡng. Không lấy giờ đọc file làm giờ bắt đầu. Owner có thể lưu executor và checkpoint vào Activity. Dùng Selected Project hoặc All Projects.

## Nhắc việc và phục hồi

**Reminders** có deadline project/task, inactivity, stale, blocked, review và ngày xem lại dự án Paused. Điều chỉnh ngưỡng trong Settings. Đánh dấu đã đọc để giữ trạng thái qua restart. Hết điều kiện thì nhắc đóng. Không có thông báo khi máy tắt. Khi mở lại, host tính các điều kiện còn hiệu lực.

Mục Backup trong Settings chỉ mô phỏng. Xuất roadmap không chứa toàn bộ lịch sử, receipt hay cấu hình. Để diễn tập phục hồi Web v9, dừng writer, chọn bản sao riêng, kiểm tra identity và dùng [quy trình release](DP14_RELEASE.md). Không ghi đè DB đang dùng. Nếu restore sai hash, UUID, integrity hoặc FK, dừng và giữ nguyên bản gốc.
