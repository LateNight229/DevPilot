# DP14 · Real Project UAT

**Walkthrough đã mở · Real Project UAT chờ Owner chọn dự án**. Owner chọn dự án và phê duyệt dữ liệu thử. Checklist dành cho Web v9 riêng, không chuyển workspace cũ. Thực hiện trên dự án UAT riêng với bản sao dữ liệu đã duyệt. Không dùng task thật để diễn tập Reopen, Cancel, crash hoặc restore.

| Thông tin | Owner ghi |
|---|---|
| Người kiểm tra, ngày giờ, timezone | |
| SHA release, Windows, SDK, Edge | |
| Workspace UUID, project UUID, revision trước/sau | |
| File import, SHA256, số phase/milestone/task, số leaf đã nghiệm thu | |
| Repo hoặc bản sao đã duyệt, file nguồn, SHA256 trước/sau | |
| Backup, restore riêng, manifest, hash, kết quả integrity/FK | |
| Vị trí bằng chứng đã loại thông tin nhạy cảm | |

Ghi PASS khi đối chiếu đúng kết quả, PARTIAL khi chỉ kiểm tra được một phần, FAIL khi lệch và NOT_RUN khi chưa thực hiện. Mỗi mục ghi kèm ảnh, UUID, thời điểm hoặc kết quả truy vấn. Dừng nếu sai workspace, nguồn bị thay đổi, rollback thất bại, mất/trùng bản ghi hoặc trạng thái tự chuyển trái phép.

## Luồng sử dụng cá nhân

1. Mở [DevPilot](http://127.0.0.1:51842/). Host đã chạy bằng BAT --serve, Edge trả HTTP 200, Web v9 trống. Chọn Add Project và nhập mã, tên, mục tiêu, scope, priority và ngày xem lại. Kích hoạt Active.
2. Dùng Roadmap để nhập bản đã duyệt hoặc tạo milestone và task đang làm. Chọn Next Task, kiểm tra Board, Current Work và ghi checkpoint. Chỉ chuyển trạng thái theo công việc thực tế.
3. Kiểm tra History, Reminders và mở lại sau khi dừng host. Ghi nhận khả năng sử dụng, lỗi và giới hạn gặp thực tế. Nguồn chỉ bật khi Owner chọn file. Backup Settings chỉ mô phỏng, không tạo backup.
4. Owner xác nhận sử dụng được để chốt DP14 PASS với giới hạn đã biết. Các ca diễn tập bên dưới dùng khi phù hợp trên bản sao riêng. Không bắt buộc tạo lỗi hoặc thay trạng thái task thật để hoàn thành walkthrough.

## Chuẩn bị

- [ ] 01 · Xác nhận bản sao và quyền đọc nguồn. Dừng writer, kiểm tra đủ dung lượng. Tạo backup riêng và restore thử. Đối chiếu toàn bộ bảng, dòng, UUID, FK, hash và identity. Kết quả —
- [ ] 02 · Chạy BAT, kiểm tra địa chỉ loopback, không có lỗi console. Mở lại lần hai phải bị chặn. Ngắt mạng sau khi đã chuẩn bị package, kiểm tra app vẫn dùng được. Kết quả —
- [ ] 03 · So sánh dự án và scope với dữ liệu Owner duyệt. Ghi số lượng độc lập theo UUID, các task chưa có bằng chứng, dependency và ngày hạn. Không dùng ledger phát triển làm dữ liệu UAT. Kết quả —

## Nghiệp vụ

- [ ] 04 · Tạo dự án UAT, kích hoạt, chỉnh priority và Next Task. Đổi giữa hai project, kiểm tra list, tree, board, progress và History không lẫn dữ liệu. Kết quả —
- [ ] 05 · Xuất JSON, đối chiếu UUID/revision. Nhập bản được duyệt, xem diff và hủy preview lần đầu. Xác nhận revision không đổi. Preview lại, nhập lý do và lưu. Xuất JSON/Markdown, đối chiếu số node và dependency. Kết quả —
- [ ] 06 · Dùng bản sao thử duplicate code, dependency vòng, preview cũ và thiếu xác nhận. Phải từ chối và giữ nguyên dữ liệu. Node thiếu trong file chỉ được đề xuất hủy. Kết quả —
- [ ] 07 · Chuyển task qua To Do, In Progress, Review. Blocked giữ cột, chặn Submit và Accept. Chưa thỏa dependency thì không Start. Chỉ Owner được nghiệm thu với lý do và tham chiếu chứng cứ. Kết quả —
- [ ] 08 · Reopen, Cancel/Restore và chỉnh nội dung trên task thử. Đối chiếu từng nhóm với phép đếm độc lập. N/A khi tổng bằng 0. Kiểm tra history vẫn giữ quyết định trước đó. Kết quả —
- [ ] 09 · Kiểm tra History theo task/ngày, ghi chú, heatmap, 7/14/30 ngày và ranh giới ngày theo timezone workspace. Kết quả —

## Nguồn và nhắc việc

- [ ] 10 · Cấu hình file có mapping xác định ở chế độ quan sát, đối chiếu hash trước/sau. Kiểm tra giờ đọc, eventAt, executor, status và locator. Thử nguồn thiếu, lỗi, sai project, sai code, event trùng, event cũ và xung đột trên dữ liệu thử. Kết quả —
- [ ] 11 · Khi Owner cho phép, bật tin cậy trên bản sao. Kiểm tra cập nhật hợp lệ và đúng một Activity mỗi mutation. Done, Cancelled và thay đổi scope phải được bảo vệ. Unblocked chỉ gỡ blocker đúng nguồn. Kết quả —
- [ ] 12 · Current Work hiển thị hai task song song, tách trạng thái task và bằng chứng AI. Thiếu startedAt phải hiện Unknown. Kiểm tra ngưỡng stale, nhập checkpoint Owner, Selected Project và All Projects. Kết quả —
- [ ] 13 · Kiểm tra deadline project/task, Review, Blocked, Inactivity, Stale, Paused. Đánh dấu đã đọc, đổi ngưỡng, khởi động lại. Không trùng mục, đóng khi hết điều kiện, không tự đổi task. Kết quả —
- [ ] 14 · Dừng host, kiểm tra không có nhắc ngoài app. Mở lại, kiểm tra bù các điều kiện còn hiệu lực. Đối chiếu sau restart và replay với audit, receipt, acceptance và UUID. Kết quả —

## Giới hạn cần xác nhận trước phát hành

- [ ] Ghi nhận file giữ nguyên size và mtime có thể bị bỏ qua. Với file thử, xác nhận hash mới được nhận khi mtime đổi. Không dựa vào Quét ngay để bỏ qua bộ lọc này.
- [ ] Xác nhận nguồn phù hợp giới hạn 1 MiB và 1.000 sự kiện mỗi lượt. Kiểm tra JSONL nối thêm, source lỗi và mapping không xác định. Settings chỉ hiện 10 quan sát gần nhất, API giới hạn 100.
- [ ] Xác nhận mỗi nguồn có UUID project, UUID task hoặc code duy nhất, timestamp có timezone và executor nếu dùng Current Work. Tắt cập nhật trạng thái nếu không đủ bằng chứng. Không dựa trên văn bản tự do hoặc log session chưa xác minh.
- [ ] Xác nhận backup riêng đã kiểm tra bằng SQLite đi kèm Web. Settings chỉ mô phỏng lịch backup. Ghi rõ phương án phục hồi và người chịu trách nhiệm trước khi dùng dữ liệu thật.

## Kết luận Owner

- [ ] 15 · Kiểm tra repo không đổi và số bản ghi sau thử nghiệm. Ghi rõ mọi giới hạn chấp nhận và bước còn thiếu. Kết quả —
- [ ] 16 · Quyết định Owner, ngày, phạm vi chấp nhận và blocker còn mở —

Việc nghiệm thu DP14 không cấp quyền cutover. Nếu cần chuyển workspace cũ, thực hiện kiểm kê, mapping và đối soát delta theo quyết định riêng của Owner.
