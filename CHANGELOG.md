# PROJECT OS — Changelog

Record meaningful changes, decisions and acceptance, not imagined implementation. Use local date/time with timezone when actually known; include author, task/CR, artifact/evidence and owner disposition. Do not silently rewrite prior records. No release tag implied by this file.

## Unreleased — Kickoff candidate (2026-12-08)
- Design drafts: v1.0 10, shared 3, v1.1 12; existing scope unchanged.
- Added AGENTS.md, PM_AGENT.md, PROJECT_STATUS.md, CHECKPOINT.md, CHANGELOG.md, README.md, START_PROMPT.md and development templates/ledger.
- Prepared D2 review checklist/findings and source hash inventory. Exact design CR and freeze not approved; no implementation started or test run on Windows. v1.1 locked.
- Prior reference validations are historical; see their original files. Do not represent as application PASS.

## 2026-12-08 — Owner design freeze

- Owner accepted revision `v1.0-d2-freeze-2026-12-08` with the dispositions in `docs/review/D2_FREEZE_V1_0_2026-12-08.json`. The ledger records `DESIGN_APPROVED = Accepted`.
- D2-01 permits technical kickoff with calendar and capacity Unknown. The design inventory verified 93 of 93 hashes. The Windows x64 SDK smoke built a temporary WPF project with .NET SDK 10.0.404.

## 2026-12-08 — T001 InReview

- Tạo solution sáu project, khóa SDK và restore, bật nullable và build x64. PM xác minh locked restore, Release x64 build và đồ thị project reference từ checkout tạm; xem `docs/dev/T001_PM_VERIFICATION.json`. Chờ Owner nghiệm thu.

## 2026-12-09 — T001 nghiệm thu

- Owner nghiệm thu T001 tại `0912681567097699c56f0b99493a8931c0aaeb62`. Ledger chuyển T001 sang Done. Xem `docs/dev/decisions/T001_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — Giao T002

- Theo yêu cầu Owner, chat riêng bắt đầu T002 (Windows CI và architecture tests). Ledger ghi InProgress. Phạm vi và AC trong `docs/dev/T002_ASSIGNMENT.md`.

## 2026-12-09 — T002 chờ bằng chứng CI

- CI Windows x64, architecture tests và fixture đã được bàn giao. PM chạy lại Windows local và đối chiếu thử âm Domain → WPF. Ledger ghi Blocked vì chưa có kết quả GitHub-hosted trên ứng viên.

## 2026-12-09 — Quy trình nhánh và pull request

- Owner cấp quyền thường trực từ lần giao Txxx mới tiếp theo: chat triển khai tạo nhánh task trước khi sửa, commit và push phần task sau khi kiểm tra trước PR đạt, mở draft PR và bàn giao URL cùng head SHA cho PM.

## 2026-12-09 — T002 InReview

- GitHub Windows x64 CI run 48210528309 thành công trên `7aa577f`, đúng ứng viên T002. Đã bổ sung bằng chứng hosted và chuyển T002 sang InReview, chờ Owner nghiệm thu.

## 2026-12-09 — T002 nghiệm thu

- Owner nghiệm thu T002 trên commit `7aa577f` với kiểm chứng Windows x64 local và GitHub Actions. Ledger ghi Done, xem `docs/dev/decisions/T002_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — T003 nghiệm thu

- Owner nghiệm thu T003, ledger ghi Done. PM kiểm tra PR #1 và GitHub Windows x64 CI run 48215546835 thành công trên cùng head `c378c54`. Xem `docs/dev/decisions/T003_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — Cập nhật quy trình đọc tài liệu

- Chat triển khai mặc định đọc AGENTS và packet, rồi mở đúng nguồn bắt buộc theo task. Status và checkpoint giữ trạng thái hiện hành. Lịch sử cũ và hồ sơ theo task được tra từ `docs/dev/README.md`. PM đã đối soát, chờ Owner nghiệm thu trước T004.

## 2026-12-09 — Owner duyệt quy trình và giao T004

- Owner duyệt đợt tài liệu trước T004 và đặt mốc nén khi context chat PM còn 25% hoặc ít hơn. Quy tắc trong `PM_AGENT.md`; đối chiếu quyết định `docs/dev/decisions/CONTEXT_WORKFLOW_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — T004 nghiệm thu

- Owner nghiệm thu T004. Ledger ghi Done. PM kiểm tra PR #2 đã merge và Windows x64 CI run 48220789328 thành công trên head `4f67419`. Xem `docs/dev/decisions/T004_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — T005 InReview

- PR #3 đã merge. GitHub CI Windows x64 đạt và PM chạy lại locked restore, Release build và 20/20 test trên main. T005 chờ Owner nghiệm thu. Xem `docs/dev/T005_PM_VERIFICATION.json`.

## 2026-12-09 — T005 nghiệm thu

- Owner nghiệm thu T005, ledger ghi Done. Xem `docs/dev/decisions/T005_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — T006 nghiệm thu

- Owner nghiệm thu T006. PR #4 đã merge, GitHub Windows x64 CI đạt trên head `de86322`. Sau khi xác minh index và working tree khớp cây trước merge, PM đồng bộ đúng 23 tệp sang merge commit `54e23d9`. Xem `docs/dev/decisions/T006_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — T007 nghiệm thu

- Owner nghiệm thu T007. PR #5 đã merge và Windows x64 CI đạt trên head `6c59784`. Xem `docs/dev/decisions/T007_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — T008 InReview

- PR #6 đã merge. PM xác minh run Windows x64 48286234080 trên head `098078d`, build và 34/34 test đạt. Hồ sơ smoke và G-M0 sẵn sàng trình Owner. Xem `docs/dev/T008_PM_VERIFICATION.json`.

## 2026-12-09 — T008 nghiệm thu

- Owner nghiệm thu T008; ledger ghi Done. M0 có 8/8 task Done. G-M0 chờ Owner xác nhận riêng trước T009. Xem `docs/dev/decisions/T008_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — G-M0 nghiệm thu

- Owner nghiệm thu G-M0 sau khi T001–T008 Done. Ledger ghi G-M0 Accepted. Quyết định và bằng chứng trong `docs/dev/decisions/G-M0_ACCEPTED_2026-12-09.json`.

## 2026-12-09 — T009 nghiệm thu

- Owner nghiệm thu T009. PR #7 đã merge, GitHub Windows x64 CI đạt trên head `4d79ba8`. Xem `docs/dev/decisions/T009_ACCEPTED_2026-12-09.json`.

## 2026-12-10 — T010 Blocked

- PM xác minh PR #8 chỉ merge hồ sơ bàn giao, chưa có source/test T010. Thiếu bằng chứng AC và cần quyết định về truy vấn Persistence cùng allocation metadata. Ledger ghi Blocked; T011 chờ T010 Done.

## 2026-12-10 — Chốt phạm vi rework T010

- Owner duyệt truy vấn danh sách Portfolio chỉ đọc theo workspace và cho nhập/lưu giờ dự kiến tùy chọn mỗi tuần. Giờ thực tế bổ sung ở task sau. Cập nhật packet, ledger ghi T010 Ready. Xem `docs/dev/decisions/T010_SCOPE_2026-12-10.json`.

## 2026-12-10 — T010 nghiệm thu

- Owner nghiệm thu T010 sau rework. PR #9 đã merge, GitHub Windows x64 CI đạt trên head `d70e14c`. Ledger ghi Done. Xem `docs/dev/decisions/T010_ACCEPTED_2026-12-10.json`.

## 2026-12-10 — T011 nghiệm thu

- Owner nghiệm thu T011. PR #10 đã merge, GitHub Windows x64 CI đạt trên head `87ba7ab`. Xem `docs/dev/decisions/T011_ACCEPTED_2026-12-10.json`.

## 2026-12-10 — Chọn model khi giao task

- Owner yêu cầu PM tra `docs/Model-Codex.txt` theo Task ID, ghi model và mức suy luận trong packet, rồi dùng cấu hình đó khi mở chat triển khai mới. Quy tắc ở `PM_AGENT.md`.

## 2026-12-10 — T012 nghiệm thu

- Owner nghiệm thu T012. PR #11 đã merge, GitHub Windows x64 CI đạt trên head `8486a0e`. Xem `docs/dev/decisions/T012_ACCEPTED_2026-12-10.json`.

## 2026-12-10 — T013 nghiệm thu

- Owner nghiệm thu T013. PR #12 đã merge và GitHub Windows x64 CI đạt trên head `34021fe`. Xem `docs/dev/decisions/T013_ACCEPTED_2026-12-10.json`.

## Entry template
- Date/time and timezone:
- Task/CR/milestone:
- Change / reason:
- Files / artifact ref:
- Test/evidence and limitations:
- Owner decision / acceptance record:
